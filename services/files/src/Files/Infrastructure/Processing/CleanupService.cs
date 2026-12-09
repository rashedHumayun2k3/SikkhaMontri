using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Files.Domain;
using SikkhaMontri.Files.Infrastructure.Persistence;
using SikkhaMontri.Files.Infrastructure.Storage;

namespace SikkhaMontri.Files.Infrastructure.Processing;

/// <summary>
/// Deletes files never attached within 24 hours (and released ones), and attached files past their purpose's
/// retention (e.g. ai_input after 90 days).
/// </summary>
public sealed class FileCleanup(FilesDbContext db, IObjectStorage storage, ILogger<FileCleanup> logger)
{
    public async Task<int> RunAsync(DateTime utcNow, CancellationToken ct)
    {
        var cutoff = utcNow.AddHours(-24);
        var stale = await db.Files.Include(f => f.Variants)
            .Where(f => f.Status != FileStatuses.Deleted && f.AttachedAt == null && f.CreatedAt < cutoff).OrderBy(f => f.Id)
            .Take(500).ToListAsync(ct);

        var retention = await db.Purposes.Where(p => p.RetentionDays != null).ToDictionaryAsync(p => p.Purpose, p => p.RetentionDays!.Value, ct);
        foreach (var (purpose, days) in retention)
        {
            var before = utcNow.AddDays(-days);
            stale.AddRange(await db.Files.Include(f => f.Variants)
                .Where(f => f.Purpose == purpose && f.Status != FileStatuses.Deleted && f.AttachedAt != null && f.CreatedAt < before).OrderBy(f => f.Id)
                .Take(500).ToListAsync(ct));
        }

        foreach (var f in stale) await DeleteAsync(f, "cleanup", ct);
        await db.SaveChangesAsync(ct);
        if (stale.Count > 0) logger.LogInformation("Cleanup removed {Count} files", stale.Count);
        return stale.Count;
    }

    /// <summary>Removes the bytes and marks the row deleted (the row stays for history). Caller saves.</summary>
    public async Task DeleteAsync(FileRecord f, string actor, CancellationToken ct)
    {
        await storage.DeleteAsync(f.Bucket, f.ObjectKey, ct);
        foreach (var v in f.Variants) await storage.DeleteAsync(f.Bucket, v.ObjectKey, ct);
        f.Status = FileStatuses.Deleted;
        f.DeletedAt = DateTime.UtcNow;
        f.RefType = null;
        f.RefId = null;
        f.AttachedAt = null;
        db.Events.Add(new FileEvent { FileId = f.Id, Event = FileEventTypes.Deleted, Actor = actor });
    }
}

public sealed class CleanupWorker(IServiceScopeFactory scopes, ILogger<CleanupWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        do
        {
            try
            {
                using var scope = scopes.CreateScope();
                await scope.ServiceProvider.GetRequiredService<FileCleanup>().RunAsync(DateTime.UtcNow, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "File cleanup failed");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
