using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace SikkhaMontri.Files.Infrastructure.Storage;

/// <summary>Signed link payloads for the local storage stand-in: base64url(json) + "." + base64url(hmac).</summary>
public sealed class UrlSigner(IOptions<StorageOptions> options)
{
    private readonly byte[] _key = Encoding.UTF8.GetBytes(
        string.IsNullOrEmpty(options.Value.SigningKey) ? throw new InvalidOperationException("Storage:SigningKey is not set.") : options.Value.SigningKey);

    public string Sign(SignedObject payload)
    {
        var body = Base64UrlEncoder.Encode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var mac = Base64UrlEncoder.Encode(HMACSHA256.HashData(_key, Encoding.ASCII.GetBytes(body)));
        return body + "." + mac;
    }

    /// <summary>Returns the payload when the signature is right and it has not expired.</summary>
    public SignedObject? Verify(string? token, DateTime utcNow)
    {
        if (string.IsNullOrEmpty(token)) return null;
        var dot = token.IndexOf('.');
        if (dot <= 0) return null;
        var body = token[..dot];
        byte[] given;
        try { given = Base64UrlEncoder.DecodeBytes(token[(dot + 1)..]); }
        catch (FormatException) { return null; }
        var expected = HMACSHA256.HashData(_key, Encoding.ASCII.GetBytes(body));
        if (!CryptographicOperations.FixedTimeEquals(given, expected)) return null;
        var payload = JsonSerializer.Deserialize<SignedObject>(Base64UrlEncoder.DecodeBytes(body));
        return payload is null || payload.Exp < new DateTimeOffset(utcNow).ToUnixTimeSeconds() ? null : payload;
    }
}

/// <param name="Op">"put" (upload) or "get" (download).</param>
/// <param name="Exp">Unix seconds.</param>
public sealed record SignedObject(string Op, string Bucket, string Key, string ContentType, long MaxBytes, long Exp);
