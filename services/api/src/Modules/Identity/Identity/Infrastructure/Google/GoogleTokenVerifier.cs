using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace SikkhaMontri.Modules.Identity.Infrastructure.Google;

public sealed class GoogleOptions
{
    public const string Section = "Google";
    /// <summary>OAuth client ids (web, Android, iOS) whose ID tokens we accept.</summary>
    public string[] ClientIds { get; set; } = [];
    /// <summary>Local and test runs: accept "fake-google:{sub}:{email}:{name}" instead of a real ID token.</summary>
    public bool UseFakeVerifier { get; set; }
}

public sealed record GoogleIdentity(string Subject, string? Email, bool EmailVerified, string? Name);

public interface IGoogleTokenVerifier
{
    /// <summary>Returns the identity, or null when the token is not valid for our client ids.</summary>
    Task<GoogleIdentity?> VerifyAsync(string idToken, CancellationToken ct);
}

public sealed class GoogleTokenVerifier(IOptions<GoogleOptions> options) : IGoogleTokenVerifier
{
    public async Task<GoogleIdentity?> VerifyAsync(string idToken, CancellationToken ct)
    {
        if (options.Value.ClientIds.Length == 0) return null;
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken,
                new GoogleJsonWebSignature.ValidationSettings { Audience = options.Value.ClientIds });
            return new GoogleIdentity(payload.Subject, payload.Email, payload.EmailVerified, payload.Name);
        }
        catch (InvalidJwtException)
        {
            return null;
        }
    }
}

public sealed class FakeGoogleTokenVerifier : IGoogleTokenVerifier
{
    public const string Prefix = "fake-google:";

    public Task<GoogleIdentity?> VerifyAsync(string idToken, CancellationToken ct)
    {
        if (!idToken.StartsWith(Prefix, StringComparison.Ordinal)) return Task.FromResult<GoogleIdentity?>(null);
        var parts = idToken[Prefix.Length..].Split(':');
        if (parts.Length < 2 || parts[0].Length == 0) return Task.FromResult<GoogleIdentity?>(null);
        var name = parts.Length > 2 && parts[2].Length > 0 ? parts[2] : null;
        return Task.FromResult<GoogleIdentity?>(new GoogleIdentity(parts[0], parts[1], true, name));
    }
}
