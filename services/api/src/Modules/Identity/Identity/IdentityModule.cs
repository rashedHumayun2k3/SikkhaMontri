using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Identity.Application;
using SikkhaMontri.Modules.Identity.Application.Auth;
using SikkhaMontri.Modules.Identity.Application.Me;
using SikkhaMontri.Modules.Identity.Infrastructure;
using SikkhaMontri.Modules.Identity.Infrastructure.Google;
using SikkhaMontri.Modules.Identity.Infrastructure.Sms;
using SikkhaMontri.Modules.Identity.Infrastructure.Tokens;

namespace SikkhaMontri.Modules.Identity;

public sealed class SmsOptions
{
    public const string Section = "Sms";
    /// <summary>Use the in-memory fake sender. No real SMS provider is wired yet.</summary>
    public bool UseFake { get; set; } = true;
}

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration config, string connectionString)
    {
        services.AddDbContext<IdentityDbContext>(o =>
            o.UseModuleSqlServer(connectionString, IdentityDbContext.SchemaName, typeof(IdentityDbContext).Assembly.GetName().Name!));

        services.Configure<JwtOptions>(config.GetSection(JwtOptions.Section));
        services.Configure<OtpOptions>(config.GetSection(OtpOptions.Section));
        services.Configure<GoogleOptions>(config.GetSection(GoogleOptions.Section));
        services.Configure<SmsOptions>(config.GetSection(SmsOptions.Section));

        services.AddSingleton<SigningKeyProvider>();
        services.AddSingleton<TokenIssuer>();
        services.AddSingleton<OtpHasher>();
        services.AddSingleton<DevSmsOutbox>();

        var sms = config.GetSection(SmsOptions.Section).Get<SmsOptions>() ?? new SmsOptions();
        if (!sms.UseFake) throw new InvalidOperationException("No SMS provider is configured yet; set Sms:UseFake=true.");
        services.AddSingleton<ISmsSender, FakeSmsSender>();

        var google = config.GetSection(GoogleOptions.Section).Get<GoogleOptions>() ?? new GoogleOptions();
        if (google.UseFakeVerifier) services.AddSingleton<IGoogleTokenVerifier, FakeGoogleTokenVerifier>();
        else services.AddSingleton<IGoogleTokenVerifier, GoogleTokenVerifier>();

        services.AddScoped<UserProvisioning>();
        services.AddScoped<SikkhaMontri.Modules.Identity.Application.Dev.DemoAccounts>();
        services.AddScoped<SikkhaMontri.Modules.Identity.Contracts.IUserDirectory, UserDirectory>();
        services.AddScoped<SessionIssuer>();
        services.AddScoped<SendOtp>();
        services.AddScoped<VerifyOtp>();
        services.AddScoped<SignInWithGoogle>();
        services.AddScoped<RefreshSession>();
        services.AddScoped<Logout>();
        services.AddScoped<GetMe>();
        services.AddScoped<UpdateProfile>();
        services.AddScoped<SetPhoto>();
        services.AddScoped<UpdateAcademic>();
        services.AddScoped<AppSettings>();
        services.AddScoped<Application.Jobs.IdentityCleanup>();

        services.AddValidatorsFromAssembly(typeof(IdentityModule).Assembly, includeInternalTypes: true);

        // Student access tokens: RS256 signed by our own key, audience sm-app.
        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtBearer>();
        return services;
    }

    private sealed class ConfigureJwtBearer(TokenIssuer tokens) : IConfigureNamedOptions<JwtBearerOptions>
    {
        public void Configure(string? name, JwtBearerOptions options)
        {
            if (name != JwtBearerDefaults.AuthenticationScheme) return;
            options.MapInboundClaims = false;
            options.TokenValidationParameters = tokens.ValidationParameters();
        }

        public void Configure(JwtBearerOptions options) => Configure(JwtBearerDefaults.AuthenticationScheme, options);
    }
}
