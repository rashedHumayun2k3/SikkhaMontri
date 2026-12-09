using Microsoft.AspNetCore.Http;

namespace SikkhaMontri.BuildingBlocks.Http;

public static class RequestLanguage
{
    /// <summary>"bn" (default) or "en", from Accept-Language.</summary>
    public static string Of(HttpContext context)
    {
        var header = context.Request.Headers.AcceptLanguage.ToString();
        return header.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "bn";
    }
}
