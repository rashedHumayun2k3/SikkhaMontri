using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SikkhaMontri.BuildingBlocks.Security;

namespace SikkhaMontri.Modules.Identity.Infrastructure.Tokens;

/// <summary>Creates access tokens (RS256, 15 minutes, aud sm-app) and opaque refresh tokens.</summary>
public sealed class TokenIssuer(SigningKeyProvider keys, IOptions<JwtOptions> options)
{
    private readonly JwtOptions _o = options.Value;
    private readonly JsonWebTokenHandler _handler = new();

    public int AccessTokenSeconds => _o.AccessTokenMinutes * 60;

    public string CreateAccessToken(string userPublicId, string sessionPublicId, string role, DateTime utcNow)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _o.Issuer,
            Audience = _o.Audience,
            IssuedAt = utcNow,
            NotBefore = utcNow,
            Expires = utcNow.AddMinutes(_o.AccessTokenMinutes),
            Subject = new ClaimsIdentity(
            [
                new Claim(TokenClaims.Subject, userPublicId),
                new Claim(TokenClaims.SessionId, sessionPublicId),
                new Claim(TokenClaims.Role, role),
            ]),
            SigningCredentials = new SigningCredentials(keys.PrivateKey, SecurityAlgorithms.RsaSha256),
        };
        return _handler.CreateToken(descriptor);
    }

    /// <summary>"rt_" + 256 random bits. Only its SHA-256 hash is stored.</summary>
    public static string NewRefreshToken() => "rt_" + Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));

    public static string Hash(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken))).ToLowerInvariant();

    public TokenValidationParameters ValidationParameters() => new()
    {
        ValidIssuer = _o.Issuer,
        ValidAudience = _o.Audience,
        IssuerSigningKey = keys.PublicKey,
        ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
        ClockSkew = TimeSpan.FromSeconds(30),
        NameClaimType = TokenClaims.Subject,
        RoleClaimType = TokenClaims.Role,
    };
}
