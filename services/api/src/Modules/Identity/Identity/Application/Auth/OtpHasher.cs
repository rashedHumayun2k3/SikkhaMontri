using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

public sealed class OtpOptions
{
    public const string Section = "Otp";
    /// <summary>Secret mixed into the code hash, so a leaked table cannot be brute-forced offline.</summary>
    public string Pepper { get; set; } = "";
}

/// <summary>HMAC-SHA256(pepper, phone:code). Codes are never stored or logged in clear text.</summary>
public sealed class OtpHasher(IOptions<OtpOptions> options)
{
    private readonly byte[] _key = Encoding.UTF8.GetBytes(
        string.IsNullOrEmpty(options.Value.Pepper) ? throw new InvalidOperationException("Otp:Pepper is not set.") : options.Value.Pepper);

    public string Hash(string phone, string code) =>
        Convert.ToHexString(HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(phone + ":" + code))).ToLowerInvariant();

    public bool Matches(string phone, string code, string storedHash) =>
        CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(Hash(phone, code)), Encoding.ASCII.GetBytes(storedHash));

    public static string NewCode() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}
