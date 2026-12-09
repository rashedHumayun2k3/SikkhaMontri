using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Integrations.Files;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Identity.Domain;
using SikkhaMontri.Modules.Identity.Infrastructure;

namespace SikkhaMontri.Modules.Identity.Application.Me;

internal static class CurrentUserQuery
{
    public static async Task<User> LoadAsync(this IdentityDbContext db, ICurrentUser current, CancellationToken ct, bool withDetails = false)
    {
        var id = current.PublicId;
        var query = db.Users.AsQueryable();
        if (withDetails) query = query.Include(u => u.AcademicProfile).Include(u => u.Settings).Include(u => u.OptionalSubjects);
        var user = await query.FirstOrDefaultAsync(u => u.PublicId == id, ct);
        if (user is null || user.Status == UserStatuses.Deleted) throw Errors.Unauthenticated();
        if (user.Status == UserStatuses.Blocked) throw Errors.Forbidden(ErrorCodes.AccountBlocked);
        return user;
    }
}

/// <summary>GET /me — profile and academic info.</summary>
public sealed class GetMe(IdentityDbContext db, ICurrentUser current, ICatalogueApi catalogue)
{
    public async Task<MeDto> HandleAsync(CancellationToken ct)
    {
        var user = await db.LoadAsync(current, ct, withDetails: true);
        return await ToDto(user, catalogue, ct);
    }

    internal static async Task<MeDto> ToDto(User user, ICatalogueApi catalogue, CancellationToken ct)
    {
        AcademicDto? academic = null;
        if (user.AcademicProfile is { } p)
        {
            var d = await catalogue.DescribeAsync(p.LevelId, p.GroupId, p.BatchId, ct);
            var institution = p.InstitutionId is { } iid ? await catalogue.DescribeInstitutionAsync(iid, ct) : null;
            var optional = await catalogue.DescribeSubjectsAsync(user.OptionalSubjects.Select(o => o.SubjectId).ToList(), ct);
            academic = new AcademicDto(d.Level, d.Group, d.Batch,
                institution is null ? null : new InstitutionRefDto(institution.PublicId, institution.NameBn, institution.NameEn),
                optional.Select(s => new OptionalSubjectDto(s.Code, s.NameBn, s.NameEn)).ToList(),
                p.InstitutionName, p.SscRoll, p.SscRegNo, p.SscBoard,
                p.SscPassingYear, p.CompletedAt);
        }
        return new MeDto(user.PublicId, user.FullName, user.Phone, user.Email, user.AvatarUrl, user.DateOfBirth, user.Gender,
            user.Address, user.Role, user.AcademicProfile?.CompletedAt is not null, academic);
    }
}

/// <summary>PUT /me — name, birth date, gender, address (ACC-04).</summary>
public sealed class UpdateProfile(IdentityDbContext db, ICurrentUser current, ICatalogueApi catalogue)
{
    public async Task<MeDto> HandleAsync(UpdateProfileRequest request, CancellationToken ct)
    {
        var user = await db.LoadAsync(current, ct, withDetails: true);
        user.FullName = request.Name.Trim();
        user.DateOfBirth = request.DateOfBirth;
        user.Gender = request.Gender;
        user.Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
        await db.SaveChangesAsync(ct);
        return await GetMe.ToDto(user, catalogue, ct);
    }
}

/// <summary>
/// PUT /me/photo — sets the profile photo from a File Service file (purpose avatar). The File Service checks the
/// file is ready and belongs to this student; the previous photo is released so its cleanup job can remove it.
/// </summary>
public sealed class SetPhoto(IdentityDbContext db, ICurrentUser current, IFileServiceClient files)
{
    public const string Purpose = "avatar";

    public async Task<PhotoResponse> HandleAsync(SetPhotoRequest request, CancellationToken ct)
    {
        var user = await db.LoadAsync(current, ct);
        if (user.AvatarFileId == request.FileId) return new PhotoResponse(user.AvatarUrl);

        var attached = await files.AttachAsync(request.FileId, new AttachFileRequest(user.PublicId, Purpose, "user", user.PublicId), ct);
        var previous = user.AvatarFileId;
        user.AvatarFileId = attached.FileId;
        user.AvatarUrl = attached.Variants.TryGetValue("md_800", out var md) ? md : attached.Url;
        await db.SaveChangesAsync(ct);

        if (previous is not null) await files.DetachAsync(previous, ct);
        return new PhotoResponse(user.AvatarUrl);
    }
}

/// <summary>PUT /me/academic — level, group, batch and SSC details (ACC-03, ACC-04). The first save completes onboarding.</summary>
public sealed class UpdateAcademic(IdentityDbContext db, ICurrentUser current, ICatalogueApi catalogue, IClock clock)
{
    public async Task<MeDto> HandleAsync(UpdateAcademicRequest request, CancellationToken ct)
    {
        var user = await db.LoadAsync(current, ct, withDetails: true);
        var choice = await catalogue.ResolveAcademicChoiceAsync(request.LevelCode, request.GroupCode, request.BatchId, ct)
            ?? throw Errors.Validation("batchId", "Choose a batch that belongs to the selected level.");

        var optional = await catalogue.ResolveOptionalSubjectsAsync(choice.BatchId, choice.GroupId,
                (request.OptionalSubjectCodes ?? []).Distinct().ToList(), ct)
            ?? throw Errors.Validation("optionalSubjectCodes", "Choose an optional subject of your batch and group.");

        InstitutionInfo? institution = null;
        if (!string.IsNullOrEmpty(request.InstitutionId))
        {
            institution = await catalogue.ResolveInstitutionAsync(request.InstitutionId, ct)
                ?? throw Errors.Validation("institutionId", "Institution not found.");
        }

        var p = user.AcademicProfile ??= new UserAcademicProfile { UserId = user.Id };
        p.InstitutionId = institution?.Id;
        p.LevelId = choice.LevelId;
        p.GroupId = choice.GroupId;
        p.BatchId = choice.BatchId;
        p.InstitutionName = Clean(request.InstitutionName) ?? institution?.NameBn;
        p.SscRoll = Clean(request.SscRoll);
        p.SscRegNo = Clean(request.SscRegNo);
        p.SscBoard = Clean(request.SscBoard);
        p.SscPassingYear = request.SscPassingYear;
        p.CompletedAt ??= clock.UtcNow;

        var keep = optional.Select(s => s.Id).ToHashSet();
        user.OptionalSubjects.RemoveAll(o => !keep.Contains(o.SubjectId));
        foreach (var id in keep.Where(id => user.OptionalSubjects.All(o => o.SubjectId != id)))
            user.OptionalSubjects.Add(new UserOptionalSubject { UserId = user.Id, SubjectId = id });

        await db.SaveChangesAsync(ct);
        return await GetMe.ToDto(user, catalogue, ct);
    }

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}

/// <summary>GET /me/settings and PUT /me/settings (ACC-06).</summary>
public sealed class AppSettings(IdentityDbContext db, ICurrentUser current)
{
    public async Task<SettingsDto> GetAsync(CancellationToken ct)
    {
        var user = await db.LoadAsync(current, ct, withDetails: true);
        return ToDto(user.Settings ?? new UserSettings());
    }

    public async Task<SettingsDto> UpdateAsync(SettingsDto request, CancellationToken ct)
    {
        var user = await db.LoadAsync(current, ct, withDetails: true);
        var s = user.Settings ??= new UserSettings { UserId = user.Id };
        s.Language = request.Language;
        s.Theme = request.Theme;
        s.SoundEnabled = request.SoundEnabled;
        s.CorrectSound = request.CorrectSound;
        s.WrongSound = request.WrongSound;
        s.WhatsappPhone = BdPhone.Normalize(request.WhatsappPhone);
        s.WhatsappOptIn = request.WhatsappOptIn && s.WhatsappPhone is not null;
        await db.SaveChangesAsync(ct);
        return ToDto(s);
    }

    private static SettingsDto ToDto(UserSettings s) =>
        new(s.Language, s.Theme, s.SoundEnabled, s.CorrectSound, s.WrongSound, s.WhatsappPhone, s.WhatsappOptIn);
}
