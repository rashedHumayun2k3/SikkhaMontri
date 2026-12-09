using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Admin.Infrastructure;

namespace SikkhaMontri.Modules.Admin.Application;

/// <summary>Loads all settings into memory for one minute. A missing or unreadable row falls back to the key's default.</summary>
internal sealed class SettingsReader(IMemoryCache cache, IServiceScopeFactory scopes) : ISettings
{
    private const string CacheKey = "admin:settings";
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(1);

    public async Task<T> GetAsync<T>(SettingKey<T> key, CancellationToken ct = default)
    {
        var all = await cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = Ttl;
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AdminDbContext>();
            return await db.Settings.AsNoTracking().ToDictionaryAsync(s => s.Key, s => s.Value, ct);
        }) ?? new Dictionary<string, string>();

        if (!all.TryGetValue(key.Name, out var json)) return key.Default;
        try
        {
            return JsonSerializer.Deserialize<T>(json) ?? key.Default;
        }
        catch (JsonException)
        {
            return key.Default;
        }
    }
}
