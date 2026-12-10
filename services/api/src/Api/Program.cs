using System.Threading.RateLimiting;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Serilog;
using SikkhaMontri.Api.Hosting;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Http;
using SikkhaMontri.BuildingBlocks.Integrations.Files;
using SikkhaMontri.BuildingBlocks.RateLimiting;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin;
using SikkhaMontri.Modules.Catalogue;
using SikkhaMontri.Modules.Catalogue.Api;
using SikkhaMontri.Modules.Exams;
using SikkhaMontri.Modules.Exams.Api;
using SikkhaMontri.Modules.Exams.Application;
using SikkhaMontri.Modules.Progress;
using SikkhaMontri.Modules.Progress.Api;
using SikkhaMontri.Modules.Questions;
using SikkhaMontri.Modules.Questions.Api;
using SikkhaMontri.Modules.Identity;
using SikkhaMontri.Modules.Identity.Api;
using SikkhaMontri.Modules.Identity.Application.Jobs;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.secrets.json", optional: true, reloadOnChange: false);

builder.Host.UseSerilog((ctx, services, log) => log
    .ReadFrom.Configuration(ctx.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console());

var connectionString = builder.Configuration.GetConnectionString("Main")
    ?? throw new InvalidOperationException("ConnectionStrings:Main is not set.");

// Shared plumbing
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IRequestLocale, RequestLocale>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
builder.Services.AddSingleton<IRateLimitStore, InMemoryRateLimitStore>();
builder.Services.AddFileServiceClient(builder.Configuration);
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never);

// Modules
builder.Services.AddAdminModule(connectionString);
builder.Services.AddCatalogueModule(connectionString);
builder.Services.AddQuestionsModule(connectionString);
builder.Services.AddExamsModule(connectionString);
builder.Services.AddProgressModule(connectionString);
builder.Services.AddIdentityModule(builder.Configuration, connectionString);

// Auth: student tokens (aud sm-app). Admin tokens (sm-admin) arrive with T1.8.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.Events = AuthProblems.Events());
builder.Services.AddAuthorization();

// Everything else: 300 requests per minute per user (or per IP when signed out). OTP has its own limits in SendOtp.
builder.Services.AddRateLimiter(o =>
{
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.User.FindFirst(TokenClaims.Subject)?.Value ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "anon",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 300, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    o.OnRejected = (ctx, _) =>
    {
        var retry = ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var r) ? (int)r.TotalSeconds : 60;
        return new ValueTask(ProblemWriter.WriteAsync(ctx.HttpContext, StatusCodes.Status429TooManyRequests, ErrorCodes.RateLimited,
            extensions: new Dictionary<string, object?> { ["retryAfter"] = retry }));
    };
});

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddApiOpenApi();
builder.Services.AddHealthChecks().AddCheck("sql", () =>
{
    try
    {
        using var conn = new SqlConnection(connectionString);
        conn.Open();
        return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy();
    }
    catch (SqlException ex)
    {
        return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy("SQL Server is not reachable", ex);
    }
});

var buildTimeDocs = Database.IsBuildTimeDocumentGeneration();
var jobsEnabled = builder.Configuration.GetValue("Jobs:Enabled", true) && !buildTimeDocs;
if (jobsEnabled)
{
    builder.Services.AddHangfire(h => h
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(connectionString, new SqlServerStorageOptions { SchemaName = "hangfire", PrepareSchemaIfNecessary = true }));
    builder.Services.AddHangfireServer();
}

var app = builder.Build();

if (!buildTimeDocs && app.Configuration.GetValue("Database:MigrateOnStartup", false))
    await Database.MigrateAllAsync(app.Services);

// Local demo student and classmates (made-up names and phones) so Home, Progress and History have data.
if (!buildTimeDocs && app.Environment.IsDevelopment() && app.Configuration.GetValue("DemoData:Enabled", false))
    await DemoData.SeedAsync(app.Services, app.Logger);

app.UseSerilogRequestLogging(o => o.GetLevel = (_, _, ex) => ex is null ? Serilog.Events.LogEventLevel.Information : Serilog.Events.LogEventLevel.Error);
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseCors();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.UseMiddleware<AppVersionMiddleware>();

app.MapOpenApi("/openapi/{documentName}.json");
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/openapi/v1.json", "SikkhaMontri API v1");
        o.RoutePrefix = "swagger";
    });
}

app.MapHealthChecks("/health").AllowAnonymous();
app.MapCatalogueEndpoints();
app.MapQuestionEndpoints();
app.MapExamEndpoints();
app.MapProgressEndpoints();
app.MapIdentityEndpoints(app.Environment);

if (jobsEnabled)
{
    if (app.Environment.IsDevelopment()) app.MapHangfireDashboard("/hangfire");
    RecurringJob.AddOrUpdate<IdentityCleanup>("identity-cleanup", j => j.RunAsync(CancellationToken.None), "5 18 * * *"); // 00:05 Dhaka
    RecurringJob.AddOrUpdate<AutoSubmitExpiredAttempts>("exams-auto-submit", j => j.RunAsync(CancellationToken.None), "* * * * *");
}

app.Run();
