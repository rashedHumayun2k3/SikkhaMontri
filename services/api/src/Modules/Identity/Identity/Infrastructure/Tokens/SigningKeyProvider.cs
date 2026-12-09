using System.Security.Cryptography;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace SikkhaMontri.Modules.Identity.Infrastructure.Tokens;

/// <summary>
/// The RS256 key that signs access tokens. The public half is published as JWKS so the File Service can
/// check tokens without a user database. Rotation (every 90 days) will add a second key here.
/// </summary>
public sealed class SigningKeyProvider
{
    public RsaSecurityKey PrivateKey { get; }
    public RsaSecurityKey PublicKey { get; }
    public string KeyId { get; }

    public SigningKeyProvider(IOptions<JwtOptions> options, IHostEnvironment env)
    {
        var o = options.Value;
        var rsa = RSA.Create();
        if (string.IsNullOrWhiteSpace(o.PrivateKeyPath))
        {
            if (!o.CreateKeyIfMissing) throw new InvalidOperationException("Jwt:PrivateKeyPath is not set.");
            rsa.KeySize = 2048; // throwaway key kept in memory (tests)
        }
        else
        {
            var path = Path.IsPathRooted(o.PrivateKeyPath) ? o.PrivateKeyPath : Path.Combine(env.ContentRootPath, o.PrivateKeyPath);
            if (!File.Exists(path))
            {
                if (!o.CreateKeyIfMissing) throw new InvalidOperationException($"Signing key not found at {o.PrivateKeyPath}.");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using var created = RSA.Create(2048);
                File.WriteAllText(path, created.ExportPkcs8PrivateKeyPem());
            }
            rsa.ImportFromPem(File.ReadAllText(path));
        }

        var parameters = rsa.ExportParameters(false);
        KeyId = Base64UrlEncoder.Encode(SHA256.HashData(parameters.Modulus!))[..16];
        PrivateKey = new RsaSecurityKey(rsa) { KeyId = KeyId };
        PublicKey = new RsaSecurityKey(RSA.Create(parameters)) { KeyId = KeyId };
    }

    /// <summary>The public key as a JSON Web Key Set.</summary>
    public object Jwks()
    {
        var p = PublicKey.Rsa.ExportParameters(false);
        return new
        {
            keys = new[]
            {
                new
                {
                    kty = "RSA", use = "sig", alg = SecurityAlgorithms.RsaSha256, kid = KeyId,
                    n = Base64UrlEncoder.Encode(p.Modulus), e = Base64UrlEncoder.Encode(p.Exponent),
                },
            },
        };
    }
}
