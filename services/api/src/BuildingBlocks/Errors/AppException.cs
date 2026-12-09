using System.Net;

namespace SikkhaMontri.BuildingBlocks.Errors;

/// <summary>
/// A failure the client is expected to handle. Turned into RFC 7807 problem JSON with a stable
/// <see cref="Code"/> (see the error table in docs/backend-api). Extra fields go into <see cref="Extensions"/>.
/// </summary>
public class AppException(HttpStatusCode status, string code, string? detail = null) : Exception(detail ?? code)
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
    public const string InsufficientCredits = "insufficient_credits";
    public const string PremiumRequired = "premium_required";
    public const string NotUnlocked = "not_unlocked";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not_found";
    public const string AttemptClosed = "attempt_closed";
    public const string DuplicateRequest = "duplicate_request";
    public const string Conflict = "conflict";
    public const string UpdateRequired = "update_required";
    public const string LimitReached = "limit_reached";
    public const string RateLimited = "rate_limited";
    public const string Maintenance = "maintenance";
    public const string InternalError = "internal_error";

    // Identity (added in M1, listed in docs/backend-api.md)
    public const string OtpInvalid = "otp_invalid";
    public const string OtpExpired = "otp_expired";
    public const string AccountBlocked = "account_blocked";

    // File Service
    public const string FileTypeNotAllowed = "file_type_not_allowed";
    public const string FileTooLarge = "file_too_large";
    public const string FileNotReady = "file_not_ready";
    public const string FileRejected = "file_rejected";
}

public static class Errors
{
    public static AppException NotFound(string? detail = null) => new(HttpStatusCode.NotFound, ErrorCodes.NotFound, detail);
    public static AppException Unauthenticated(string? detail = null) => new(HttpStatusCode.Unauthorized, ErrorCodes.Unauthenticated, detail);
    public static AppException Forbidden(string code = ErrorCodes.Forbidden, string? detail = null) => new(HttpStatusCode.Forbidden, code, detail);
    public static AppException Conflict(string code = ErrorCodes.Conflict, string? detail = null) => new(HttpStatusCode.Conflict, code, detail);

    public static AppException Validation(string field, string message) => Validation(new Dictionary<string, string[]> { [field] = [message] });

    public static AppException Validation(IDictionary<string, string[]> errors) =>
        new AppException(HttpStatusCode.BadRequest, ErrorCodes.ValidationFailed).With("errors", errors);

    public static AppException RateLimited(TimeSpan retryAfter) =>
        new AppException(HttpStatusCode.TooManyRequests, ErrorCodes.RateLimited)
            .With("retryAfter", (int)Math.Ceiling(retryAfter.TotalSeconds));

    public static AppException LimitReached(string limit, DateTimeOffset resetAt, string? detail = null) =>
        new AppException(HttpStatusCode.TooManyRequests, ErrorCodes.LimitReached, detail)
            .With("limit", limit).With("resetAt", resetAt.UtcDateTime);
}
