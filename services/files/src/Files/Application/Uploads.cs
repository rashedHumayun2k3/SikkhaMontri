using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SikkhaMontri.Files.Common;
using SikkhaMontri.Files.Domain;
using SikkhaMontri.Files.Infrastructure.Persistence;
using SikkhaMontri.Files.Infrastructure.Processing;
using SikkhaMontri.Files.Infrastructure.Storage;

namespace SikkhaMontri.Files.Application;

public sealed record Caller(string UserId, string Role);

/// <summary>Upload flow for apps: request a slot, PUT the bytes to storage, complete; then read, link or delete.</summary>
public sealed class Uploads(FilesDbContext db, IObjectStorage storage, ProcessingQueue queue, IServiceProvider services,
    IOptions<ProcessingOptions> processing)
{
    private static readonly TimeSpan SlotLifetime = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(10);

    /// <summary>POST /v1/uploads — checks the purpose rules and the daily quota, then returns a signed upload link.</summary>
    public async Task<CreateUploadResponse> CreateAsync(CreateUploadRequest r, Caller caller, CancellationToken ct)
    {
        var purpose = await db.Purposes.AsNoTracking().FirstOrDefaultAsync(p => p.Purpose == r.Purpose, ct)
            ?? throw Errors.Validation(new Dictionary<string, string[]> { ["purpose"] = ["Unknown purpose."] });
        if (!purpose.Roles.Contains(caller.Role)) throw Errors.Forbidden("This purpose is not allowed for your account.");

        var contentType = r.ContentType.Trim().ToLowerInvariant();
        if (contentType == "image/jpg") contentType = ContentSniffer.Jpeg;
        if (!purpose.Types.Contains(contentType))
            throw Errors.Bad(ErrorCodes.FileTypeNotAllowed).With("allowedTypes", purpose.Types);
        if (r.SizeBytes > purpose.MaxBytes)
            throw Errors.Bad(ErrorCodes.FileTooLarge).With("maxBytes", purpose.MaxBytes);

        var now = DateTime.UtcNow;
        var dayStart = DhakaTime.DayStartUtc(now);
        var usedToday = await db.Files.Where(f => f.OwnerUserId == caller.UserId && f.CreatedAt >= dayStart)
            .SumAsync(f => (long?)f.SizeBytes, ct) ?? 0;
        if (usedToday + r.SizeBytes > purpose.DailyQuotaMb * 1024L * 1024L)
            throw new AppException(HttpStatusCode.TooManyRequests, ErrorCodes.LimitReached)
                .With("limit", "upload_quota").With("resetAt", DhakaTime.NextDayStartUtc(now));

        var fileId = FileIds.New();
        var key = $"{purpose.Purpose}/{now:yyyy}/{now:MM}/{fileId}/original.{ContentSniffer.ExtensionFor(contentType)}";
        var file = new FileRecord
        {
            PublicId = fileId,
            OwnerUserId = caller.UserId,
            Purpose = purpose.Purpose,
            Status = FileStatuses.Pending,
            Visibility = purpose.Visibility,
            Bucket = Buckets.Quarantine,
            ObjectKey = key,
            OriginalName = Path.GetFileName(r.FileName),
            ContentType = contentType,
            SizeBytes = r.SizeBytes,
            ExpiresAt = now + SlotLifetime,
        };
        db.Files.Add(file);
        await db.SaveChangesAsync(ct);
        db.Events.Add(new FileEvent { FileId = file.Id, Event = FileEventTypes.Requested, Actor = caller.UserId });
        await db.SaveChangesAsync(ct);

        return new CreateUploadResponse(fileId, storage.CreateUploadUrl(Buckets.Quarantine, key, contentType, r.SizeBytes, file.ExpiresAt.Value),
            "PUT", file.ExpiresAt.Value);
    }

    /// <summary>POST /v1/uploads/{id}/complete — checks the bytes arrived and their real type, then queues processing.</summary>
    public async Task<FileDto> CompleteAsync(string fileId, Caller caller, CancellationToken ct)
    {
        var file = await OwnedAsync(fileId, caller, ct);
        if (file.Status != FileStatuses.Pending) return ToDto(file, storage);
        if (file.ExpiresAt < DateTime.UtcNow) throw Errors.Bad(ErrorCodes.UploadExpired);

        var size = await storage.GetSizeAsync(Buckets.Quarantine, file.ObjectKey, ct);
        if (size is null or 0) throw Errors.Conflict(ErrorCodes.FileNotReady, "Nothing was uploaded yet.");

        var purpose = await db.Purposes.AsNoTracking().FirstAsync(p => p.Purpose == file.Purpose, ct);
        string? detected;
        await using (var s = await storage.OpenReadAsync(Buckets.Quarantine, file.ObjectKey, ct))
            detected = await ContentSniffer.DetectAsync(s, ct);

        if (size > purpose.MaxBytes || detected is null || !purpose.Types.Contains(detected) || detected != file.ContentType)
        {
            await storage.DeleteAsync(Buckets.Quarantine, file.ObjectKey, ct);
            file.Status = FileStatuses.Rejected;
            file.ScanResult = size > purpose.MaxBytes ? "too_large" : "type_mismatch";
            db.Events.Add(new FileEvent { FileId = file.Id, Event = FileEventTypes.Rejected, Actor = "system" });
            await db.SaveChangesAsync(ct);
            throw size > purpose.MaxBytes ? Errors.Bad(ErrorCodes.FileTooLarge) : Errors.Bad(ErrorCodes.FileTypeNotAllowed);
        }

        file.SizeBytes = size.Value;
        file.Status = FileStatuses.Processing;
        file.ExpiresAt = null;
        db.Events.Add(new FileEvent { FileId = file.Id, Event = FileEventTypes.Uploaded, Actor = caller.UserId });
        await db.SaveChangesAsync(ct);

        if (processing.Value.Inline)
        {
            await services.GetRequiredService<FileProcessor>().ProcessAsync(file.Id, ct);
            await db.Entry(file).ReloadAsync(ct);
            await db.Entry(file).Collection(f => f.Variants).LoadAsync(ct);
        }
        else
        {
            await queue.EnqueueAsync(file.Id, ct);
        }
        return ToDto(file, storage);
    }

    /// <summary>GET /v1/files/{id}.</summary>
    public async Task<FileDto> GetAsync(string fileId, Caller caller, CancellationToken ct) => ToDto(await OwnedAsync(fileId, caller, ct), storage);

    /// <summary>GET /v1/files/{id}/url — signed 10-minute link (private), or the permanent link (public).</summary>
    public async Task<FileUrlResponse> GetUrlAsync(string fileId, string? variant, Caller caller, CancellationToken ct)
    {
        var file = await OwnedAsync(fileId, caller, ct);
        if (file.Status != FileStatuses.Ready) throw Errors.Conflict(ErrorCodes.FileNotReady);
        var key = variant is null ? file.ObjectKey : file.Variants.FirstOrDefault(v => v.Variant == variant)?.ObjectKey ?? throw Errors.NotFound();

        db.Events.Add(new FileEvent { FileId = file.Id, Event = FileEventTypes.Downloaded, Actor = caller.UserId });
        await db.SaveChangesAsync(ct);

        if (file.Visibility == Visibilities.Public) return new FileUrlResponse(storage.PublicUrl(key), null);
        var expires = DateTime.UtcNow + LinkLifetime;
        return new FileUrlResponse(storage.CreateDownloadUrl(file.Bucket, key, file.ContentType, expires), expires);
    }

    /// <summary>DELETE /v1/files/{id} — only while not attached to anything.</summary>
    public async Task DeleteAsync(string fileId, Caller caller, CancellationToken ct)
    {
        var file = await OwnedAsync(fileId, caller, ct);
        if (file.AttachedAt is not null) throw Errors.Conflict(ErrorCodes.Conflict, "The file is attached; remove it where it is used.");
        await services.GetRequiredService<FileCleanup>().DeleteAsync(file, caller.UserId, ct);
        await db.SaveChangesAsync(ct);
    }

    private async Task<FileRecord> OwnedAsync(string fileId, Caller caller, CancellationToken ct)
    {
        var file = await db.Files.Include(f => f.Variants).FirstOrDefaultAsync(f => f.PublicId == fileId && f.Status != FileStatuses.Deleted, ct);
        // Someone else's file looks the same as a missing one.
        if (file is null || file.OwnerUserId != caller.UserId) throw Errors.NotFound();
        return file;
    }

    internal static FileDto ToDto(FileRecord f, IObjectStorage storage)
    {
        var isPublicReady = f.Visibility == Visibilities.Public && f.Status == FileStatuses.Ready;
        return new FileDto(f.PublicId, f.Purpose, f.Status, f.Visibility, f.ContentType, f.SizeBytes, f.Width, f.Height,
            isPublicReady ? storage.PublicUrl(f.ObjectKey) : null,
            isPublicReady ? f.Variants.ToDictionary(v => v.Variant, v => storage.PublicUrl(v.ObjectKey)) : new Dictionary<string, string>(),
            f.CreatedAt);
    }
}
