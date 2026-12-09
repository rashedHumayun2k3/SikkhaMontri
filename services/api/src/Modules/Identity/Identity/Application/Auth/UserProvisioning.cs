using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Identity.Contracts;
using SikkhaMontri.Modules.Identity.Domain;
using SikkhaMontri.Modules.Identity.Infrastructure;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

/// <summary>Creates a new student with the linked sign-in method and default settings, then raises <see cref="UserSignedUp"/>.</summary>
public sealed class UserProvisioning(IdentityDbContext db, IEnumerable<IUserSignedUpHandler> handlers, IClock clock)
{
    public async Task<User> CreateAsync(string provider, string providerUserId, string? phone, string? email, string? name,
        string language, CancellationToken ct)
    {
        var now = clock.UtcNow;
        var user = new User
        {
            PublicId = PublicId.New("u"),
            Phone = phone,
            Email = email,
            FullName = name,
            Role = UserRoles.Student,
            Status = UserStatuses.Active,
            Settings = new UserSettings { Language = language },
        };
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        db.AuthProviders.Add(new UserAuthProvider { UserId = user.Id, Provider = provider, ProviderUserId = providerUserId, LinkedAt = now });
        await db.SaveChangesAsync(ct);

        var e = new UserSignedUp(user.PublicId, now);
        foreach (var h in handlers) await h.HandleAsync(e, ct);
        return user;
    }

    public static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true
        || ex.InnerException?.Message.Contains("UNIQUE", StringComparison.Ordinal) == true;
}
