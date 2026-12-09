using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.AspNetCore.Http;
using SikkhaMontri.BuildingBlocks.Errors;

namespace SikkhaMontri.BuildingBlocks.Http;

/// <summary>Writes RFC 7807 problem JSON: type, status, code, title (translated), detail, plus extensions.</summary>
public static class ProblemWriter
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All), // Bangla titles stay readable
    };

    public static Task WriteAsync(HttpContext context, int status, string code, string? detail = null,
        IReadOnlyDictionary<string, object?>? extensions = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["type"] = $"https://sikkhamontri.app/errors/{code}",
            ["status"] = status,
            ["code"] = code,
            ["title"] = ProblemTitles.For(code, RequestLanguage.Of(context)),
        };
        if (detail is not null) body["detail"] = detail;
        if (extensions is not null)
            foreach (var (k, v) in extensions) body[k] = v;

        if (status == StatusCodes.Status429TooManyRequests && extensions?.TryGetValue("retryAfter", out var ra) == true)
            context.Response.Headers.RetryAfter = ra?.ToString();

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(body, Json));
    }
}
