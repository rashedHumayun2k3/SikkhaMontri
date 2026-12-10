using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Identity.Domain;
using SikkhaMontri.Modules.Identity.Infrastructure;

namespace SikkhaMontri.Modules.Identity.Application.Dev;

/// <summary>A made-up student for local demo data. Phones use the 01700-0000xx range, never a real person's number.</summary>
public sealed record DemoAccount(string LocalPhone, string Name, string Gender);

/// <summary>
/// Development only: creates onboarded HSC 2027 science students (fake names, fake phones) so screens have data.
/// Sign in as one with its phone number; the OTP code appears at /dev/sms-outbox. Existing accounts are reused.
/// </summary>
public sealed class DemoAccounts(IdentityDbContext db, ICatalogueApi catalogue, IClock clock)
{
    public const string InstitutionName = "নমুনা কলেজ, ঢাকা";

    public async Task<IReadOnlyDictionary<string, string>> EnsureAsync(IReadOnlyList<DemoAccount> accounts, CancellationToken ct)
    {
        var choice = await catalogue.ResolveAcademicChoiceAsync("hsc_admission", "science", "b_Hs27qK4m", ct)
            ?? throw new InvalidOperationException("Demo data needs the HSC 2027 science batch from the catalogue seed.");
        var result = new Dictionary<string, string>();
        foreach (var a in accounts)
        {
            var phone = BdPhone.Normalize(a.LocalPhone) ?? throw new ArgumentException($"Bad demo phone {a.LocalPhone}");
            var user = await db.Users.FirstOrDefaultAsync(u => u.Phone == phone, ct);
            if (user is null)
            {
                user = new User
                {
                    PublicId = PublicId.New("u"), Phone = phone, FullName = a.Name, Gender = a.Gender,
                    Role = UserRoles.Student, Status = UserStatuses.Active, Settings = new UserSettings { Language = "bn" },
                    AcademicProfile = new UserAcademicProfile
                    {
                        LevelId = choice.LevelId, GroupId = choice.GroupId, BatchId = choice.BatchId, InstitutionName = InstitutionName,
                        CompletedAt = clock.UtcNow,
                    },
                };
                db.Users.Add(user);
                await db.SaveChangesAsync(ct);
                db.AuthProviders.Add(new UserAuthProvider { UserId = user.Id, Provider = AuthProviders.Phone, ProviderUserId = phone, LinkedAt = clock.UtcNow });
                await db.SaveChangesAsync(ct);
            }
            result[a.LocalPhone] = user.PublicId;
        }
        return result;
    }
}
