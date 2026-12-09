using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Files.Common;
using SikkhaMontri.Files.Domain;
using SikkhaMontri.Files.Infrastructure.Persistence;
using SikkhaMontri.Files.Infrastructure.Processing;
using SikkhaMontri.Files.Infrastructure.Storage;

namespace SikkhaMontri.Files.Application;

/// <summary>/internal routes, called only by the main API with the service key.</summary>
public sealed class InternalFiles(FilesDbContext db, IObjectStorage storage, FileCleanup cleanup)
{
    private static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(10);

    /// <summary>Verifies the file is ready, owned by the user and of the expected purpose, then attaches it to the record.</summary>
    public async Task<AttachedFileDto> AttachAsync(string fileId, AttachRequest r, CancellationToken ct)
    {
        var file = await db.Files.Include(f => f.Variants).FirstOrDefaultAsync(f => f.PublicId == fileId && f.Status != FileStatuses.Deleted, ct)
            ?? throw Errors.NotFound();
        if (file.OwnerUserId != r.OwnerUserId) throw Errors.Forbidden("The file belongs to someone else.");
        if (file.Purpose != r.Purpose)
            throw Errors.Validation(new Dictionary<string, string[]> { ["fileId"] = [$"The file was uploaded for {file.Purpose}, not {r.Purpose}."] });
        if (file.Status == FileStatuses.Rejected) throw Errors.Conflict(ErrorCodes.FileRejected);
        if (file.Status != FileStatuses.Ready) throw Errors.Conflict(ErrorCodes.FileNotReady);

        if (file.AttachedAt is not null && (file.RefType != r.RefType || file.RefId != r.RefId))
            throw Errors.Conflict(ErrorCodes.Conflict, "The file is already attached to another record.");

        if (file.AttachedAt is null)
        {
            file.RefType = r.RefType;
            file.RefId = r.RefId;
            file.AttachedAt = DateTime.UtcNow;
            db.Events.Add(new FileEvent { FileId = file.Id, Event = FileEventTypes.Attached, Actor = "main-api" });
            await db.SaveChangesAsync(ct);
        }

        var isPublic = file.Visibility == Visibilities.Public;
        return new AttachedFileDto(file.PublicId, file.Purpose, file.Visibility,
            isPublic ? storage.PublicUrl(file.ObjectKey) : null,
            isPublic ? file.Variants.ToDictionary(v => v.Variant, v => storage.PublicUrl(v.ObjectKey)) : new Dictionary<string, string>());
    }

    /// <summary>Releases the file from its record; the cleanup job removes it later.</summary>
    public async Task DetachAsync(string fileId, CancellationToken ct)
    {
        var file = await db.Files.FirstOrDefaultAsync(f => f.PublicId == fileId && f.Status != FileStatuses.Deleted, ct) ?? throw Errors.NotFound();
        if (file.AttachedAt is null) return;
        file.AttachedAt = null;
        file.RefType = null;
        file.RefId = null;
        db.Events.Add(new FileEvent { FileId = file.Id, Event = FileEventTypes.Detached, Actor = "main-api" });
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Links for many ready files at once: permanent for public, signed 10-minute for private.</summary>
    public async Task<IReadOnlyDictionary<string, string>> UrlsAsync(UrlsRequest r, CancellationToken ct)
    {
        var ids = r.FileIds.Distinct().ToList();
        var files = await db.Files.AsNoTracking().Where(f => ids.Contains(f.PublicId) && f.Status == FileStatuses.Ready).ToListAsync(ct);
        var expires = DateTime.UtcNow + LinkLifetime;
        return files.ToDictionary(f => f.PublicId, f => f.Visibility == Visibilities.Public
            ? storage.PublicUrl(f.ObjectKey)
            : storage.CreateDownloadUrl(f.Bucket, f.ObjectKey, f.ContentType, expires));
    }

    /// <summary>Account deletion: removes every file of the user.</summary>
    public async Task<int> DeleteByOwnerAsync(string userId, CancellationToken ct)
    {
        var files = await db.Files.Include(f => f.Variants).Where(f => f.OwnerUserId == userId && f.Status != FileStatuses.Deleted).ToListAsync(ct);
        foreach (var f in files) await cleanup.DeleteAsync(f, "main-api", ct);
        await db.SaveChangesAsync(ct);
        return files.Count;
    }
}
