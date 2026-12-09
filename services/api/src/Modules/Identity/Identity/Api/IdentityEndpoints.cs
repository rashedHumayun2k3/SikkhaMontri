using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SikkhaMontri.BuildingBlocks.Http;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.Modules.Identity.Application.Auth;
using SikkhaMontri.Modules.Identity.Application.Me;
using SikkhaMontri.Modules.Identity.Infrastructure.Sms;
using SikkhaMontri.Modules.Identity.Infrastructure.Tokens;

namespace SikkhaMontri.Modules.Identity.Api;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app, IHostEnvironment env)
    {
        var auth = app.MapGroup("/v1/auth").WithTags("Auth");

        auth.MapPost("/otp/send", async (SendOtpRequest body, HttpContext http, SendOtp useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(body, Ip(http), ct))))
            .AllowAnonymous().Validate<SendOtpRequest>()
            .WithName("SendOtp").Produces<ApiResponse<SendOtpResponse>>().ProducesProblem(StatusCodes.Status429TooManyRequests);

        auth.MapPost("/otp/verify", async (VerifyOtpRequest body, HttpContext http, VerifyOtp useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(body, Ip(http), RequestLanguage.Of(http), ct))))
            .AllowAnonymous().Validate<VerifyOtpRequest>()
            .WithName("VerifyOtp").Produces<ApiResponse<AuthResponse>>().ProducesProblem(StatusCodes.Status403Forbidden);

        auth.MapPost("/google", async (GoogleSignInRequest body, HttpContext http, SignInWithGoogle useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(body, Ip(http), RequestLanguage.Of(http), ct))))
            .AllowAnonymous().Validate<GoogleSignInRequest>()
            .WithName("SignInWithGoogle").Produces<ApiResponse<AuthResponse>>().ProducesProblem(StatusCodes.Status401Unauthorized);

        auth.MapPost("/refresh", async (RefreshRequest body, RefreshSession useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(body, ct))))
            .AllowAnonymous().Validate<RefreshRequest>()
            .WithName("RefreshSession").Produces<ApiResponse<TokenPairResponse>>().ProducesProblem(StatusCodes.Status401Unauthorized);

        auth.MapPost("/logout", async (Logout useCase, CancellationToken ct) =>
            {
                await useCase.HandleAsync(ct);
                return Results.NoContent();
            })
            .RequireAuthorization().WithName("Logout").Produces(StatusCodes.Status204NoContent);

        var me = app.MapGroup("/v1/me").WithTags("Me").RequireAuthorization();

        me.MapGet("", async (GetMe useCase, CancellationToken ct) => Results.Ok(ApiResponse.Of(await useCase.HandleAsync(ct))))
            .WithName("GetMe").Produces<ApiResponse<MeDto>>();

        me.MapPut("", async (UpdateProfileRequest body, UpdateProfile useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(body, ct))))
            .Validate<UpdateProfileRequest>().WithName("UpdateMe").Produces<ApiResponse<MeDto>>();

        me.MapPut("/photo", async (SetPhotoRequest body, SetPhoto useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(body, ct))))
            .Validate<SetPhotoRequest>().WithName("SetMyPhoto").Produces<ApiResponse<PhotoResponse>>()
            .ProducesProblem(StatusCodes.Status403Forbidden).ProducesProblem(StatusCodes.Status409Conflict);

        me.MapPut("/academic", async (UpdateAcademicRequest body, UpdateAcademic useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(body, ct))))
            .Validate<UpdateAcademicRequest>().WithName("UpdateMyAcademic").Produces<ApiResponse<MeDto>>();

        me.MapGet("/settings", async (AppSettings useCase, CancellationToken ct) => Results.Ok(ApiResponse.Of(await useCase.GetAsync(ct))))
            .WithName("GetMySettings").Produces<ApiResponse<SettingsDto>>();

        me.MapPut("/settings", async (SettingsDto body, AppSettings useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.UpdateAsync(body, ct))))
            .Validate<SettingsDto>().WithName("UpdateMySettings").Produces<ApiResponse<SettingsDto>>();

        // Public key for other services (the File Service) to check our access tokens.
        app.MapGet("/.well-known/jwks.json", (SigningKeyProvider keys) => Results.Json(keys.Jwks()))
            .AllowAnonymous().ExcludeFromDescription();
        app.MapGet("/.well-known/openid-configuration", (HttpContext http, IOptions<JwtOptions> jwt) =>
                Results.Json(new
                {
                    issuer = jwt.Value.Issuer,
                    jwks_uri = $"{http.Request.Scheme}://{http.Request.Host}/.well-known/jwks.json",
                    id_token_signing_alg_values_supported = new[] { "RS256" },
                }))
            .AllowAnonymous().ExcludeFromDescription();

        if (env.IsDevelopment())
        {
            // Local runs only: read the codes the fake SMS sender "sent". Never mapped outside Development.
            app.MapGet("/dev/sms-outbox", (DevSmsOutbox outbox) => Results.Ok(ApiResponse.Of(outbox.Latest())))
                .AllowAnonymous().ExcludeFromDescription();
        }

        return app;
    }

    private static string? Ip(HttpContext http) => http.Connection.RemoteIpAddress?.ToString();
}
