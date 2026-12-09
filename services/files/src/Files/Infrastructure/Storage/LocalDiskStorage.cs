using Microsoft.Extensions.Options;

namespace SikkhaMontri.Files.Infrastructure.Storage;

/// <summary>Buckets as folders under <see cref="StorageOptions.Root"/>. Keys are created by this service only, never by callers.</summary>
public sealed class LocalDiskStorage(IOptions<StorageOptions> options, IHostEnvironment env, UrlSigner signer) : IObjectStorage
{
    private readonly string _root = Path.GetFullPath(Path.IsPathRooted(options.Value.Root)
        ? options.Value.Root : Path.Combine(env.ContentRootPath, options.Value.Root));
    private readonly string _base = options.Value.PublicBaseUrl.TrimEnd('/');

    public Task<long?> GetSizeAsync(string bucket, string key, CancellationToken ct)
    {
        var f = new FileInfo(PathFor(bucket, key));
        return Task.FromResult<long?>(f.Exists ? f.Length : null);
    }

    public Task<Stream> OpenReadAsync(string bucket, string key, CancellationToken ct) =>
        Task.FromResult<Stream>(new FileStream(PathFor(bucket, key), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true));

    public async Task WriteAsync(string bucket, string key, Stream content, CancellationToken ct)
    {
        var path = PathFor(bucket, key);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temp = path + ".part";
        await using (var fs = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            await content.CopyToAsync(fs, ct);
        File.Move(temp, path, overwrite: true);
    }

    public Task DeleteAsync(string bucket, string key, CancellationToken ct)
    {
        var path = PathFor(bucket, key);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }

    public string CreateUploadUrl(string bucket, string key, string contentType, long maxBytes, DateTime expiresAt) =>
        $"{_base}/storage/upload?token={signer.Sign(new SignedObject("put", bucket, key, contentType, maxBytes, Unix(expiresAt)))}";

    public string CreateDownloadUrl(string bucket, string key, string contentType, DateTime expiresAt) =>
        $"{_base}/storage/download?token={signer.Sign(new SignedObject("get", bucket, key, contentType, 0, Unix(expiresAt)))}";

    public string PublicUrl(string key) => $"{_base}/public/{key}";

    /// <summary>Resolves a key inside a bucket folder; refuses anything that escapes it.</summary>
    public string PathFor(string bucket, string key)
    {
        if (bucket is not ("quarantine" or "public" or "private")) throw new ArgumentException("Unknown bucket.", nameof(bucket));
        var bucketRoot = Path.Combine(_root, bucket);
        var full = Path.GetFullPath(Path.Combine(bucketRoot, key.Replace('/', Path.DirectorySeparatorChar)));
        if (!full.StartsWith(bucketRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Invalid key.", nameof(key));
        return full;
    }

    private static long Unix(DateTime utc) => new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc)).ToUnixTimeSeconds();
}
