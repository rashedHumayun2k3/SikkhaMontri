using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Identity.Infrastructure;

namespace SikkhaMontri.Modules.Identity.Application.Jobs;

/// <summary>Daily: removes OTP rows older than a day and sessions that ended more than 30 days ago.</summary>
public sealed class IdentityCleanup(IdentityDbContext db, IClock clock)
{
    public async Task RunAsync(CancellationToken ct)
    {
        var now = clock.UtcNow;
        await db.OtpCodes.Where(o => o.CreatedAt < now.AddDays(-1)).ExecuteDeleteAsync(ct);
        await db.Sessions.Where(s => s.ExpiresAt < now.AddDays(-30) || (s.RevokedAt != null && s.RevokedAt < now.AddDays(-30)))
            .ExecuteDeleteAsync(ct);
    }
}
