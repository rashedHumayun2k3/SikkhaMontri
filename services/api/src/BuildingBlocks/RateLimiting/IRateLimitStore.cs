using System.Collections.Concurrent;
using SikkhaMontri.BuildingBlocks.Time;

namespace SikkhaMontri.BuildingBlocks.RateLimiting;

/// <summary>
/// Counts hits per key in fixed windows. In-memory for a single server; swap for a Redis implementation
/// when the API runs on more than one server (docs/system-architecture.md, "Data, caching and real-time").
/// </summary>
public interface IRateLimitStore
{
    /// <summary>Records a hit. Returns whether it is within <paramref name="limit"/>, and how long until the window resets.</summary>
    RateLimitResult Hit(string key, int limit, TimeSpan window);
}

public readonly record struct RateLimitResult(bool Allowed, int Count, TimeSpan RetryAfter);

public sealed class InMemoryRateLimitStore(IClock clock) : IRateLimitStore
{
    private readonly ConcurrentDictionary<string, Window> _windows = new();

    public RateLimitResult Hit(string key, int limit, TimeSpan window)
    {
        var now = clock.UtcNow;
        var w = _windows.AddOrUpdate(key,
            _ => new Window(now, 1),
            (_, old) => now - old.Start >= window ? new Window(now, 1) : old with { Count = old.Count + 1 });

        if (_windows.Count > 50_000) Sweep(now, window);
        var retry = w.Start + window - now;
        return new RateLimitResult(w.Count <= limit, w.Count, retry < TimeSpan.Zero ? TimeSpan.Zero : retry);
    }

    private void Sweep(DateTime now, TimeSpan window)
    {
        foreach (var (k, v) in _windows)
            if (now - v.Start > window + TimeSpan.FromHours(1)) _windows.TryRemove(k, out _);
    }

    private sealed record Window(DateTime Start, int Count);
}
