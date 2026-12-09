namespace SikkhaMontri.Modules.Identity.Infrastructure.Tokens;

public sealed class JwtOptions
{
    public const string Section = "Jwt";
    public string Issuer { get; set; } = "sikkhamontri-api";
    public string Audience { get; set; } = "sm-app";
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 30;

    /// <summary>PEM file with the RSA private key. Relative paths are under the API's content root.</summary>
    public string? PrivateKeyPath { get; set; }

    /// <summary>Local runs only: create the key file when it does not exist. Never true in production.</summary>
    public bool CreateKeyIfMissing { get; set; }
}
