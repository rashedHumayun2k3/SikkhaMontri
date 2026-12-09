using FluentValidation;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Identity.Domain;

namespace SikkhaMontri.Modules.Identity.Application.Me;

/// <summary>GET /me. Plan, entitlements, unlocks and stats join this response in later milestones.</summary>
public sealed record MeDto(
    string Id,
    string? Name,
    string? Phone,
    string? Email,
    string? AvatarUrl,
    DateOnly? DateOfBirth,
    string? Gender,
    string? Address,
    string Role,
    bool OnboardingCompleted,
    AcademicDto? Academic);

public sealed record AcademicDto(
    LevelRef? Level,
    GroupRef? Group,
    BatchRef? Batch,
    InstitutionRefDto? Institution,
    IReadOnlyList<OptionalSubjectDto> OptionalSubjects,
    string? InstitutionName,
    string? SscRoll,
    string? SscRegNo,
    string? SscBoard,
    int? SscPassingYear,
    DateTime? CompletedAt);

/// <summary>An institution picked from the catalogue list (id is its public id, in_…).</summary>
public sealed record InstitutionRefDto(string Id, string NameBn, string NameEn);
public sealed record OptionalSubjectDto(string Code, string NameBn, string NameEn);

public sealed record UpdateProfileRequest(string Name, DateOnly? DateOfBirth, string? Gender, string? Address);
public sealed record SetPhotoRequest(string FileId);
public sealed record PhotoResponse(string? AvatarUrl);

public sealed record UpdateAcademicRequest(
    string LevelCode,
    string? GroupCode,
    string BatchId,
    string? InstitutionName,
    string? SscRoll,
    string? SscRegNo,
    string? SscBoard,
    int? SscPassingYear,
    /// <summary>Optional (4th) subject codes; must be optional subjects of the batch. Null or empty = none.</summary>
    IReadOnlyList<string>? OptionalSubjectCodes = null,
    /// <summary>Institution picked from GET /institutions (in_…); null = only the typed name.</summary>
    string? InstitutionId = null);

public sealed record SettingsDto(
    string Language,
    string Theme,
    bool SoundEnabled,
    string CorrectSound,
    string WrongSound,
    string? WhatsappPhone,
    bool WhatsappOptIn);

public sealed class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Must(n => n.Trim().Length is >= 2 and <= 100).WithMessage("Name must be 2 to 100 characters.");
        RuleFor(x => x.Gender).Must(g => g is null || Genders.All.Contains(g)).WithMessage("Gender is male or female.");
        RuleFor(x => x.DateOfBirth)
            .Must(d => d is null || (d.Value.Year >= 1950 && d.Value < DateOnly.FromDateTime(DateTime.UtcNow)))
            .WithMessage("Enter a real date of birth.");
        RuleFor(x => x.Address).MaximumLength(300);
    }
}

public sealed class SetPhotoRequestValidator : AbstractValidator<SetPhotoRequest>
{
    public SetPhotoRequestValidator() => RuleFor(x => x.FileId).NotEmpty().Matches("^f_[0-9A-Za-z]{12}$").WithMessage("Unknown file id.");
}

public sealed class UpdateAcademicRequestValidator : AbstractValidator<UpdateAcademicRequest>
{
    public UpdateAcademicRequestValidator()
    {
        RuleFor(x => x.LevelCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.GroupCode).MaximumLength(40);
        RuleFor(x => x.BatchId).NotEmpty().MaximumLength(12);
        RuleFor(x => x.InstitutionName).MaximumLength(200);
        RuleFor(x => x.SscRoll).MaximumLength(20).Matches("^[0-9]*$").WithMessage("Roll has digits only.");
        RuleFor(x => x.SscRegNo).MaximumLength(20).Matches("^[0-9]*$").WithMessage("Registration number has digits only.");
        RuleFor(x => x.SscBoard).MaximumLength(50);
        RuleFor(x => x.SscPassingYear).InclusiveBetween(1990, 2100).When(x => x.SscPassingYear is not null);
        RuleFor(x => x.OptionalSubjectCodes!.Count).LessThanOrEqualTo(MaxOptionalSubjects)
            .OverridePropertyName(nameof(UpdateAcademicRequest.OptionalSubjectCodes))
            .When(x => x.OptionalSubjectCodes is not null)
            .WithMessage("Choose at most one optional (4th) subject.");
        RuleForEach(x => x.OptionalSubjectCodes).NotEmpty().MaximumLength(20);
        RuleFor(x => x.InstitutionId).MaximumLength(12);
    }

    /// <summary>HSC and SSC have one 4th subject (mockup 03: "ঐচ্ছিক বিষয় (৪র্থ বিষয়)").</summary>
    public const int MaxOptionalSubjects = 1;
}

public sealed class SettingsDtoValidator : AbstractValidator<SettingsDto>
{
    public SettingsDtoValidator()
    {
        RuleFor(x => x.Language).Must(l => l is "bn" or "en").WithMessage("Language is bn or en.");
        RuleFor(x => x.Theme).Must(t => Themes.All.Contains(t)).WithMessage("Theme is light, dark or system.");
        RuleFor(x => x.CorrectSound).NotEmpty().MaximumLength(30);
        RuleFor(x => x.WrongSound).NotEmpty().MaximumLength(30);
        RuleFor(x => x.WhatsappPhone).Must(p => p is null || BdPhone.Normalize(p) is not null)
            .WithMessage("Enter a valid Bangladesh mobile number.");
    }
}
