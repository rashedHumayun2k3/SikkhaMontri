using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SikkhaMontri.Files.Api;
using SikkhaMontri.Files.Application;
using SikkhaMontri.Files.Common;
using SikkhaMontri.Files.Infrastructure.Persistence;
using SikkhaMontri.Files.Infrastructure.Processing;
using SikkhaMontri.Files.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.secrets.json", optional: true, reloadOnChange: false);

builder.Host.UseSerilog((ctx, services, log) => log
    .ReadFrom.Configuration(ctx.Configuration).ReadFrom.Services(services).Enrich.FromLogContext().WriteTo.Console());

var connectionString = builder.Configuration.GetConnectionString("Files")
    ?? throw new InvalidOperationException("ConnectionStrings:Files is not set.");

builder.Services.AddDbContext<FilesDbContext>(o => o
    .UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(3))
    .UseSnakeCaseNamingConvention());

builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection(StorageOptions.Section));
builder.Services.Configure<ProcessingOptions>(builder.Configuration.GetSection(ProcessingOptions.Section));
builder.Services.Configure<InternalApiOptions>(builder.Configuration.GetSection(InternalApiOptions.Section));
builder.Services.AddSingleton<UrlSigner>();
builder.Services.AddSingleton<LocalDiskStorage>();
builder.Services.AddSingleton<IObjectStorage>(sp => sp.GetRequiredService<LocalDiskStorage>());
builder.Services.AddSingleton<IVirusScanner, FakeVirusScanner>();
builder.Services.AddSingleton<ProcessingQueue>();
builder.Services.AddScoped<FileProcessor>();
builder.Services.AddScoped<FileCleanup>();
builder.Services.AddScoped<Uploads>();
builder.Services.AddScoped<InternalFiles>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUploadRequestValidator>();

var buildTimeDocs = AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == "GetDocument.Insider");
if (!buildTimeDocs && builder.Configuration.GetValue("Workers:Enabled", true))
{
    builder.Services.AddHostedService<ProcessingWorker>();
    builder.Services.AddHostedService<CleanupWorker>();
}

// Same access tokens as the main API: checked with the main API's public key from its JWKS (no user database here).
var auth = builder.Configuration.GetSection("Auth");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MetadataAddress = auth["MetadataAddress"]!;
    o.RequireHttpsMetadata = auth.GetValue("RequireHttpsMetadata", true);
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = auth["Issuer"],
        ValidAudiences = auth.GetSection("Audiences").Get<string[]>() ?? ["sm-app"],
        ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
        ClockSkew = TimeSpan.FromSeconds(30),
        NameClaimType = "sub",
        RoleClaimType = "role",
    };
    o.Events = new JwtBearerEvents
    {
        OnChallenge = async ctx =>
        {
            ctx.HandleResponse();
            await ProblemWriter.WriteAsync(ctx.HttpContext, 401,
                ctx.AuthenticateFailure is SecurityTokenExpiredException ? ErrorCodes.TokenExpired : ErrorCodes.Unauthenticated);
        },
        OnForbidden = ctx => ProblemWriter.WriteAsync(ctx.HttpContext, 403, ErrorCodes.Forbidden),
    };
});
builder.Services.AddAuthorization();

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddOpenApi("v1", o => o.AddDocumentTransformer((doc, _, _) =>
{
    doc.Info = new Microsoft.OpenApi.Models.OpenApiInfo { Title = "SikkhaMontri File Service", Version = "v1" };
    return Task.CompletedTask;
}));
builder.Services.AddHealthChecks().AddCheck("sql", () =>
{
    try
    {
        using var c = new SqlConnection(connectionString);
        c.Open();
        return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy();
    }
    catch (SqlException ex)
    {
        return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy("SQL Server is not reachable", ex);
    }
});

var app = builder.Build();

if (!buildTimeDocs && app.Configuration.GetValue("Database:MigrateOnStartup", false))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<FilesDbContext>().Database.MigrateAsync();
}

app.UseSerilogRequestLogging();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi("/openapi/{documentName}.json");
if (app.Environment.IsDevelopment())
    app.UseSwaggerUI(o => { o.SwaggerEndpoint("/openapi/v1.json", "File Service v1"); o.RoutePrefix = "swagger"; });

app.MapHealthChecks("/health").AllowAnonymous();
app.MapFileEndpoints();
app.Run();
