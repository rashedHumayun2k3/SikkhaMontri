namespace SikkhaMontri.Files.Infrastructure.Storage;

/// <summary>
/// Object storage with three buckets (quarantine, public, private). Locally it is a folder on disk; in production an
/// S3-compatible store (R2 / S3) replaces <see cref="LocalDiskStorage"/> without changing callers.
/// </summary>
public interface IObjectStorage
{
    Task<long?> GetSizeAsync(string bucket, string key, CancellationToken ct);
    Task<Stream> OpenReadAsync(string bucket, string key, CancellationToken ct);
    Task WriteAsync(string bucket, string key, Stream content, CancellationToken ct);
    Task DeleteAsync(string bucket, string key, CancellationToken ct);

    /// <summary>A link the app PUTs the bytes to. Valid until <paramref name="expiresAt"/>, for exactly this key.</summary>
    string CreateUploadUrl(string bucket, string key, string contentType, long maxBytes, DateTime expiresAt);

    /// <summary>A short-lived link for a private object.</summary>
    string CreateDownloadUrl(string bucket, string key, string contentType, DateTime expiresAt);

    /// <summary>Permanent, cache-forever link for an object in the public bucket (the CDN path in production).</summary>
    string PublicUrl(string key);
}

public sealed class StorageOptions
{
    public const string Section = "Storage";
    /// <summary>Folder for the buckets; relative paths are under the content root.</summary>
    public string Root { get; set; } = "App_Data/storage";
    /// <summary>Base URL the links point at (this service locally; the CDN / storage host in production).</summary>
    public string PublicBaseUrl { get; set; } = "http://localhost:5100";
    /// <summary>HMAC key for upload and download links.</summary>
    public string SigningKey { get; set; } = "";
}
