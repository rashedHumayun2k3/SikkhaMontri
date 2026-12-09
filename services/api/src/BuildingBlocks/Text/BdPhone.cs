using System.Text.RegularExpressions;

namespace SikkhaMontri.BuildingBlocks.Text;

/// <summary>Bangladesh mobile numbers in E.164: "01712 345678", "8801712345678", "+880 1712-345678" → "+8801712345678".</summary>
public static partial class BdPhone
{
    /// <summary>Returns the E.164 form, or null when it is not a valid Bangladesh mobile number.</summary>
    public static string? Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        var digits = NonDigits().Replace(input, "");
        if (digits.StartsWith("880")) digits = digits[3..];
        else if (digits.StartsWith("0")) digits = digits[1..];
        // now "1XXXXXXXXX" (10 digits), operator digit 3–9
        return Local().IsMatch(digits) ? "+880" + digits : null;
    }

    /// <summary>For logs and screens that must not show the full number: "+88017*****678".</summary>
    public static string Mask(string? phone)
    {
        if (string.IsNullOrEmpty(phone) || phone.Length < 8) return "***";
        return phone[..6] + new string('*', phone.Length - 9) + phone[^3..];
    }

    [GeneratedRegex(@"\D")] private static partial Regex NonDigits();
    [GeneratedRegex(@"^1[3-9]\d{8}$")] private static partial Regex Local();
}
