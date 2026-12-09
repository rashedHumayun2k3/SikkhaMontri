using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using SikkhaMontri.Files.Application;
using SikkhaMontri.Files.Common;
using SikkhaMontri.Files.Infrastructure.Storage;

namespace SikkhaMontri.Files.Api;

public static class Endpoints
{
    public static void MapFileEndpoints(this IEndpointRouteBuilder app)
    {
        var v1 = app.MapGroup("/v1").WithTags("Uploads").RequireAuthorization();

        v1.MapPost("/uploads", async (CreateUploadRequest body, HttpContext http, Uploads uploads, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await uploads.CreateAsync(body, CallerOf(http), ct))))
            .AddEndpointFilter<ValidationFilter<CreateUploadRequest>>()
            .WithName("CreateUpload").Produces<ApiResponse<CreateUploadResponse>>();

        v1.MapPost("/uploads/{fileId}/complete", async (string fileId, HttpContext http, Uploads uploads, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await uploads.CompleteAsync(fileId, CallerOf(http), ct))))
            .WithName("CompleteUpload").Produces<ApiResponse<FileDto>>();

        v1.MapGet("/files/{fileId}", async (string fileId, HttpContext http, Uploads uploads, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await uploads.GetAsync(fileId, CallerOf(http), ct))))
            .WithName("GetFile").Produces<ApiResponse<FileDto>>();

        v1.MapGet("/files/{fileId}/url", async (string fileId, string? variant, HttpContext http, Uploads uploads, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await uploads.GetUrlAsync(fileId, variant, CallerOf(http), ct))))
            .WithName("GetFileUrl").Produces<ApiResponse<FileUrlResponse>>();

        v1.MapDelete("/files/{fileId}", async (string fileId, HttpContext http, Uploads uploads, CancellationToken ct) =>
            {
                await uploads.DeleteAsync(fileId, CallerOf(http), ct);
                return Results.NoContent();
            })
            .WithName("DeleteFile").Produces(StatusCodes.Status204NoContent);

        // Main API only: service key required (and, in production, reachable only on the private network).
        var internalApi = app.MapGroup("/internal/files").WithTags("Internal").AllowAnonymous()
            .AddEndpointFilter<ServiceKeyFilter>();

        internalApi.MapPost("/{fileId}/attach", async (string fileId, AttachRequest body, InternalFiles files, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await files.AttachAsync(fileId, body, ct))))
            .AddEndpointFilter<ValidationFilter<AttachRequest>>()
            .WithName("AttachFile").Produces<ApiResponse<AttachedFileDto>>();

        internalApi.MapPost("/{fileId}/detach", async (string fileId, InternalFiles files, CancellationToken ct) =>
            {
                await files.DetachAsync(fileId, ct);
                return Results.NoContent();
            })
            .WithName("DetachFile").Produces(StatusCodes.Status204NoContent);

        internalApi.MapPost("/urls", async (UrlsRequest body, InternalFiles files, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await files.UrlsAsync(body, ct))))
            .AddEndpointFilter<ValidationFilter<UrlsRequest>>()
            .WithName("GetFileUrls").Produces<ApiResponse<IReadOnlyDictionary<string, string>>>();

        internalApi.MapDelete("/by-owner/{userId}", async (string userId, InternalFiles files, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(new { deleted = await files.DeleteByOwnerAsync(userId, ct) })))
            .WithName("DeleteFilesByOwner");

        MapLocalStorage(app);
    }

    /// <summary>
    /// Stand-in for S3 presigned links and the CDN while storage is a local folder. With S3 these routes go away:
    /// the app uploads to and downloads from the storage host directly.
    /// </summary>
    private static void MapLocalStorage(IEndpointRouteBuilder app)
    {
        var storage = app.MapGroup("").ExcludeFromDescription().AllowAnonymous();
        var types = new FileExtensionContentTypeProvider();

        storage.MapPut("/storage/upload", async (string? token, HttpContext http, UrlSigner signer, LocalDiskStorage disk, CancellationToken ct) =>
        {
            var obj = signer.Verify(token, DateTime.UtcNow);
            if (obj is not { Op: "put" }) return Results.Problem(statusCode: 403, title: "Upload link is not valid or has expired.");
            if (!string.Equals(http.Request.ContentType?.Split(';')[0].Trim(), obj.ContentType, StringComparison.OrdinalIgnoreCase))
                return Results.Problem(statusCode: 400, title: "Content-Type must match the upload request.");

            var sizeFeature = http.Features.Get<IHttpMaxRequestBodySizeFeature>();
            if (sizeFeature is { IsReadOnly: false }) sizeFeature.MaxRequestBodySize = obj.MaxBytes + 1;
            if (http.Request.ContentLength > obj.MaxBytes) return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);

            using var limited = new MemoryStream();
            var buffer = new byte[81920];
            int n;
            while ((n = await http.Request.Body.ReadAsync(buffer, ct)) > 0)
            {
                if (limited.Length + n > obj.MaxBytes) return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);
                limited.Write(buffer, 0, n);
            }
            limited.Position = 0;
            await disk.WriteAsync(obj.Bucket, obj.Key, limited, ct);
            return Results.Ok();
        });

        storage.MapGet("/storage/download", async (string? token, HttpContext http, UrlSigner signer, LocalDiskStorage disk, CancellationToken ct) =>
        {
            var obj = signer.Verify(token, DateTime.UtcNow);
            if (obj is not { Op: "get" }) return Results.Problem(statusCode: 403, title: "Link is not valid or has expired.");
            if (await disk.GetSizeAsync(obj.Bucket, obj.Key, ct) is null) return Results.NotFound();
            http.Response.Headers.CacheControl = "private, no-store";
            return Results.Stream(await disk.OpenReadAsync(obj.Bucket, obj.Key, ct), obj.ContentType);
        });

        storage.MapGet("/public/{**key}", async (string key, HttpContext http, LocalDiskStorage disk, CancellationToken ct) =>
        {
            string path;
            try { path = disk.PathFor("public", key); }
            catch (ArgumentException) { return Results.NotFound(); }
            if (!File.Exists(path)) return Results.NotFound();
            http.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
            var contentType = types.TryGetContentType(path, out var t) ? t : "application/octet-stream";
            return Results.Stream(await disk.OpenReadAsync("public", key, ct), contentType);
        });
    }

    private static Caller CallerOf(HttpContext http)
    {
        var sub = http.User.FindFirst("sub")?.Value ?? throw new AppException(System.Net.HttpStatusCode.Unauthorized, ErrorCodes.Unauthenticated);
        return new Caller(sub, http.User.FindFirst("role")?.Value ?? "student");
    }
}

public sealed class ServiceKeyFilter(IOptions<InternalApiOptions> options) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var expected = options.Value.ServiceKey;
        var given = context.HttpContext.Request.Headers["X-Service-Key"].ToString();
        if (string.IsNullOrEmpty(expected) ||
            !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(given), Encoding.UTF8.GetBytes(expected)))
            return new ProblemResult(StatusCodes.Status401Unauthorized, ErrorCodes.Unauthenticated);
        return await next(context);
    }
}

/// <summary>Problem JSON as an IResult, for endpoint filters that stop the request.</summary>
public sealed class ProblemResult(int status, string code) : IResult
{
    public Task ExecuteAsync(HttpContext httpContext) => ProblemWriter.WriteAsync(httpContext, status, code);
}

public sealed class InternalApiOptions
{
    public const string Section = "InternalApi";
    public string ServiceKey { get; set; } = "";
}

public sealed class ValidationFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var validator = context.HttpContext.RequestServices.GetService<IValidator<T>>();
        var arg = context.Arguments.OfType<T>().FirstOrDefault();
        if (validator is not null && arg is not null)
        {
            var result = await validator.ValidateAsync(arg, context.HttpContext.RequestAborted);
            if (!result.IsValid)
                throw Errors.Validation(result.Errors.GroupBy(e => char.ToLowerInvariant(e.PropertyName[0]) + e.PropertyName[1..])
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }
        return await next(context);
    }
}
