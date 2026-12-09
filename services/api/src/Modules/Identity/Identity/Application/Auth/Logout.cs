using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Identity.Infrastructure;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

/// <summary>POST /auth/logout — revokes this device's session (the sid in the access token).</summary>
public sealed class Logout(IdentityDbContext db, ICurrentUser current, IClock clock)
{
    public async Task HandleAsync(CancellationToken ct)
    {
        var userId = current.PublicId;
        var sid = current.SessionId;
        if (sid is null) return;
        var now = clock.UtcNow;
        await db.Sessions
            .Where(s => s.PublicId == sid && s.User!.PublicId == userId && s.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now).SetProperty(x => x.UpdatedAt, now), ct);
    }
}
