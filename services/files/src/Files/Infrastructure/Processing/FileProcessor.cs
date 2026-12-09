using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Files.Domain;
using SikkhaMontri.Files.Infrastructure.Persistence;
using SikkhaMontri.Files.Infrastructure.Storage;

namespace SikkhaMontri.Files.Infrastructure.Processing;

/// <summary>
/// After "complete": scan, re-encode images (EXIF removed) and make thumbnails, then move the file from quarantine
/// to its final bucket. Status ends as ready or rejected.
/// </summary>
public sealed class FileProcessor(FilesDbContext db, IObjectStorage storage, IVirusScanner scanner, ILogger<FileProcessor> logger)
{
    public async Task ProcessAsync(long fileId, CancellationToken ct)
    {
        var file = await db.Files.Include(f => f.Variants).FirstOrDefaultAsync(f => f.Id == fileId, ct);
        if (file is null || file.Status != FileStatuses.Processing) return;

        var quarantineKey = file.ObjectKey;
        byte[] bytes;
        await using (var s = await storage.OpenReadAsync(Buckets.Quarantine, quarantineKey, ct))
        using (var ms = new MemoryStream())
        {
            await s.CopyToAsync(ms, ct);
            bytes = ms.ToArray();
        }

        var threat = await scanner.ScanAsync(new MemoryStream(bytes), ct);
        if (threat is not null)
        {
            await RejectAsync(file, $"virus:{threat}", ct);
            return;
        }

        var bucket = file.Visibility == Visibilities.Public ? Buckets.Public : Buckets.Private;
        var folder = quarantineKey[..quarantineKey.LastIndexOf('/')];
        var ext = ContentSniffer.ExtensionFor(file.ContentType);

        if (ContentSniffer.IsImage(file.ContentType))
        {
            ImageProcessor.Result? image;
            try { image = ImageProcessor.Process(bytes, file.ContentType); }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Image {FileId} could not be decoded", file.PublicId);
                image = null;
            }
            if (image is null)
            {
                await RejectAsync(file, "invalid_image", ct);
                return;
            }

            var key = $"{folder}/original.{ext}";
            await storage.WriteAsync(bucket, key, new MemoryStream(image.Original.Bytes), ct);
            file.ObjectKey = key;
            file.SizeBytes = image.Original.Bytes.Length;
            file.Sha256 = Convert.ToHexString(SHA256.HashData(image.Original.Bytes)).ToLowerInvariant();
            file.Width = image.Original.Width;
            file.Height = image.Original.Height;

            foreach (var (name, v) in image.Variants)
            {
                var vKey = $"{folder}/{name}.{ext}";
                await storage.WriteAsync(bucket, vKey, new MemoryStream(v.Bytes), ct);
                file.Variants.Add(new FileVariant { Variant = name, ObjectKey = vKey, Width = v.Width, Height = v.Height, SizeBytes = v.Bytes.Length });
            }
        }
        else
        {
            var key = $"{folder}/original.{ext}";
            await storage.WriteAsync(bucket, key, new MemoryStream(bytes), ct);
            file.ObjectKey = key;
            file.Sha256 = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        }

        await storage.DeleteAsync(Buckets.Quarantine, quarantineKey, ct);
        file.Bucket = bucket;
        file.Status = FileStatuses.Ready;
        file.ScanResult = "clean";
        db.Events.Add(new FileEvent { FileId = file.Id, Event = FileEventTypes.Scanned, Actor = "system" });
        await db.SaveChangesAsync(ct);
    }

    private async Task RejectAsync(FileRecord file, string reason, CancellationToken ct)
    {
        await storage.DeleteAsync(Buckets.Quarantine, file.ObjectKey, ct);
        file.Status = FileStatuses.Rejected;
        file.ScanResult = reason;
        db.Events.Add(new FileEvent { FileId = file.Id, Event = FileEventTypes.Rejected, Actor = "system" });
        await db.SaveChangesAsync(ct);
        logger.LogInformation("File {FileId} rejected: {Reason}", file.PublicId, reason);
    }
}
