using System.Security.Cryptography;

namespace SikkhaMontri.Files.Common;

public static class FileIds
{
    private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

    /// <summary>"f_" + 12 random characters.</summary>
    public static string New()
    {
        Span<char> chars = stackalloc char[12];
        for (var i = 0; i < chars.Length; i++) chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        return "f_" + new string(chars);
    }
}

/// <summary>Daily quota boundaries use the Bangladesh day (UTC+6).</summary>
public static class DhakaTime
{
    private static readonly TimeSpan Offset = TimeSpan.FromHours(6);
    public static DateTime DayStartUtc(DateTime utcNow) => DateOnly.FromDateTime(utcNow + Offset).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) - Offset;
    public static DateTime NextDayStartUtc(DateTime utcNow) => DayStartUtc(utcNow).AddDays(1);
}
