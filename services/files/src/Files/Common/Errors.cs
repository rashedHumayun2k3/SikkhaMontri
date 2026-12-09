using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace SikkhaMontri.Files.Common;

/// <summary>Same problem JSON shape and codes as the main API (kept as a copy: the services share no code).</summary>
public sealed class AppException(HttpStatusCode status, string code, string? detail = null) : Exception(detail ?? code)
{
    public HttpStatusCode Status { get; } = status;
    public string Code { get; } = code;
    public string? Detail { get; } = detail;
    public Dictionary<string, object?> Extensions { get; } = new();

    public AppException With(string key, object? value)
    {
        Extensions[key] = value;
        return this;
    }
}

public static class ErrorCodes
{
    public const string ValidationFailed = "validation_failed";
    public const string TokenExpired = "token_expired";
    public const string Unauthenticated = "unauthenticated";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not_found";
    public const string Conflict = "conflict";
    public const string LimitReached = "limit_reached";
    public const string InternalError = "internal_error";
    public const string FileTypeNotAllowed = "file_type_not_allowed";
    public const string FileTooLarge = "file_too_large";
    public const string FileNotReady = "file_not_ready";
    public const string FileRejected = "file_rejected";
    public const string UploadExpired = "upload_expired";
}

public static class Errors
{
    public static AppException NotFound() => new(HttpStatusCode.NotFound, ErrorCodes.NotFound);
    public static AppException Forbidden(string? detail = null) => new(HttpStatusCode.Forbidden, ErrorCodes.Forbidden, detail);
    public static AppException Conflict(string code, string? detail = null) => new(HttpStatusCode.Conflict, code, detail);
    public static AppException Bad(string code, string? detail = null) => new(HttpStatusCode.BadRequest, code, detail);

    public static AppException Validation(IDictionary<string, string[]> errors) =>
        new AppException(HttpStatusCode.BadRequest, ErrorCodes.ValidationFailed).With("errors", errors);
}

public static class ProblemWriter
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };

    private static readonly Dictionary<string, (string Bn, string En)> Titles = new()
    {
        [ErrorCodes.ValidationFailed] = ("তথ্যগুলো আবার দেখো", "Please check the details"),
        [ErrorCodes.TokenExpired] = ("সেশনের মেয়াদ শেষ", "Session expired"),
        [ErrorCodes.Unauthenticated] = ("আবার লগইন করো", "Please sign in"),
        [ErrorCodes.Forbidden] = ("অনুমতি নেই", "Not allowed"),
        [ErrorCodes.NotFound] = ("খুঁজে পাওয়া যায়নি", "Not found"),
        [ErrorCodes.Conflict] = ("ফাইলটি অন্য জায়গায় ব্যবহার হচ্ছে", "The file is already in use"),
        [ErrorCodes.LimitReached] = ("আজকের আপলোড সীমা শেষ", "Today's upload limit is used"),
        [ErrorCodes.InternalError] = ("কিছু একটা ভুল হয়েছে", "Something went wrong"),
        [ErrorCodes.FileTypeNotAllowed] = ("এই ধরনের ফাইল চলবে না", "This file type is not allowed"),
        [ErrorCodes.FileTooLarge] = ("ফাইলটি অনেক বড়", "The file is too large"),
        [ErrorCodes.FileNotReady] = ("ফাইল এখনো তৈরি হয়নি", "The file is not ready yet"),
        [ErrorCodes.FileRejected] = ("ফাইলটি গ্রহণ করা যায়নি", "The file was rejected"),
        [ErrorCodes.UploadExpired] = ("আপলোডের সময় শেষ", "The upload link has expired"),
    };

    public static Task WriteAsync(HttpContext context, int status, string code, string? detail = null,
        IReadOnlyDictionary<string, object?>? extensions = null)
    {
        var lang = context.Request.Headers.AcceptLanguage.ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "bn";
        var body = new Dictionary<string, object?>
        {
            ["type"] = $"https://sikkhamontri.app/errors/{code}",
            ["status"] = status,
            ["code"] = code,
            ["title"] = Titles.TryGetValue(code, out var t) ? (lang == "en" ? t.En : t.Bn) : code,
        };
        if (detail is not null) body["detail"] = detail;
        if (extensions is not null) foreach (var (k, v) in extensions) body[k] = v;
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(body, Json));
    }
}

public sealed class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex) when (!context.Response.HasStarted)
        {
            await ProblemWriter.WriteAsync(context, (int)ex.Status, ex.Code, ex.Detail, ex.Extensions);
        }
        catch (BadHttpRequestException ex) when (!context.Response.HasStarted)
        {
            await ProblemWriter.WriteAsync(context, ex.StatusCode, ErrorCodes.ValidationFailed, ex.Message);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
            await ProblemWriter.WriteAsync(context, StatusCodes.Status500InternalServerError, ErrorCodes.InternalError);
        }
    }
}

public sealed record ApiResponse<T>(T Data, ApiMeta Meta);
public sealed record ApiMeta(string? NextCursor, DateTime ServerTime);

public static class ApiResponse
{
    public static ApiResponse<T> Of<T>(T data) => new(data, new ApiMeta(null, DateTime.UtcNow));
}
