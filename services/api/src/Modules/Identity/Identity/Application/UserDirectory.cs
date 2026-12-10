using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Modules.Identity.Contracts;
using SikkhaMontri.Modules.Identity.Infrastructure;

namespace SikkhaMontri.Modules.Identity.Application;

internal sealed class UserDirectory(IdentityDbContext db) : IUserDirectory
{
    public async Task<IReadOnlyDictionary<string, UserCard>> GetCardsAsync(IReadOnlyCollection<string> userPublicIds, CancellationToken ct = default)
    {
        if (userPublicIds.Count == 0) return new Dictionary<string, UserCard>();
        var ids = userPublicIds.Distinct().ToList();
        return await db.Users.AsNoTracking().Where(u => ids.Contains(u.PublicId))
            .Select(u => new UserCard(u.PublicId, u.FullName, u.AvatarUrl))
            .ToDictionaryAsync(u => u.UserPublicId, ct);
    }

    public async Task<ProfileFacts?> GetProfileFactsAsync(string userPublicId, CancellationToken ct = default) =>
        await db.Users.AsNoTracking().Where(u => u.PublicId == userPublicId)
            .Select(u => new ProfileFacts(
                u.FullName,
                u.Gender != null && u.AcademicProfile != null && (u.AcademicProfile.InstitutionId != null || u.AcademicProfile.InstitutionName != null),
                u.AvatarUrl != null,
                u.AcademicProfile == null ? null : u.AcademicProfile.BatchId))
            .FirstOrDefaultAsync(ct);
}
