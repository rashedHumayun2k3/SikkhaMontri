using System.Threading.Channels;

namespace SikkhaMontri.Files.Infrastructure.Processing;

public sealed class ProcessingOptions
{
    public const string Section = "Processing";
    /// <summary>Process inside the complete call instead of in the background (tests).</summary>
    public bool Inline { get; set; }
}

/// <summary>In-process queue of files waiting for processing. A restart re-queues files left in "processing".</summary>
public sealed class ProcessingQueue
{
    private readonly Channel<long> _channel = Channel.CreateUnbounded<long>();
    public ValueTask EnqueueAsync(long fileId, CancellationToken ct = default) => _channel.Writer.WriteAsync(fileId, ct);
    public IAsyncEnumerable<long> ReadAllAsync(CancellationToken ct) => _channel.Reader.ReadAllAsync(ct);
}

public sealed class ProcessingWorker(ProcessingQueue queue, IServiceScopeFactory scopes, ILogger<ProcessingWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RequeueLeftoversAsync(stoppingToken);
        await foreach (var id in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = scopes.CreateScope();
                await scope.ServiceProvider.GetRequiredService<FileProcessor>().ProcessAsync(id, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Processing failed for file {Id}", id);
            }
        }
    }

    private async Task RequeueLeftoversAsync(CancellationToken ct)
    {
        try
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<Persistence.FilesDbContext>();
            var ids = db.Files.Where(f => f.Status == Domain.FileStatuses.Processing).Select(f => f.Id).ToList();
            foreach (var id in ids) await queue.EnqueueAsync(id, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not re-queue files left in processing");
        }
    }
}
