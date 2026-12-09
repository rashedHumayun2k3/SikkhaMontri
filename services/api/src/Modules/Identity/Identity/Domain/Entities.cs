using SikkhaMontri.BuildingBlocks.Persistence;

namespace SikkhaMontri.Modules.Identity.Domain;

public static class UserStatuses
{
    public const string Active = "active";
    public const string Blocked = "blocked";
    public const string Deleted = "deleted";
}

public static class UserRoles
{
    public const string Student = "student";
    public const string Affiliate = "affiliate";
}

public static class Genders
{
    public const string Male = "male";
    public const string Female = "female";
    public static readonly string[] All = [Male, Female];
}

public static class AuthProviders
{
    public const string Phone = "phone";
    public const string Google = "google";
    public const string Facebook = "facebook";
}

public static class Platforms
{
    public const string Web = "web";
    public const string Android = "android";
    public const string Ios = "ios";
    public static readonly string[] All = [Web, Android, Ios];
}

/// <summary>identity.users — one row per person. Email or phone may be null, but not both.</summary>
public sealed class User : Entity, IHasPublicId
{
    public string PublicId { get; set; } = "";
    public string? FullName { get; set; }
    public string? Email { get; set; }
    /// <summary>E.164, e.g. +8801712345678.</summary>
    public string? Phone { get; set; }
    public string? PasswordHash { get; set; }
    /// <summary>File Service id (f_…) of the profile photo; the URL below is the cached public link.</summary>
    public string? AvatarFileId { get; set; }
    public string? AvatarUrl { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public string Role { get; set; } = UserRoles.Student;
    public bool IsBot { get; set; }
    public string Status { get; set; } = UserStatuses.Active;
    public DateTime? LastActiveAt { get; set; }

    public UserAcademicProfile? AcademicProfile { get; set; }
    public UserSettings? Settings { get; set; }
    public List<UserOptionalSubject> OptionalSubjects { get; set; } = [];
}

/// <summary>identity.user_auth_providers — sign-in methods linked to a user.</summary>
public sealed class UserAuthProvider : Entity
{
    public long UserId { get; set; }
    public string Provider { get; set; } = "";
    public string ProviderUserId { get; set; } = "";
    public DateTime LinkedAt { get; set; }
}

public static class OtpPurposes
{
    public const string Login = "login";
    public const string Verify = "verify";
    public const string Reset = "reset";
}

/// <summary>identity.otp_codes — only a keyed hash of the code is stored.</summary>
public sealed class OtpCode : Entity
{
    public string Phone { get; set; } = "";
    public string CodeHash { get; set; } = "";
    public string Purpose { get; set; } = OtpPurposes.Login;
    public DateTime ExpiresAt { get; set; }
    public int AttemptCount { get; set; }
    /// <summary>Set when the code is used, replaced by a newer code, or made void after too many wrong tries.</summary>
    public DateTime? UsedAt { get; set; }
}

/// <summary>identity.user_sessions — one per signed-in device; the refresh token is stored hashed and rotated on every refresh.</summary>
public sealed class UserSession : Entity, IHasPublicId
{
    public string PublicId { get; set; } = "";
    public long UserId { get; set; }
    public User? User { get; set; }
    public string RefreshTokenHash { get; set; } = "";
    public string? DeviceName { get; set; }
    public string Platform { get; set; } = Platforms.Web;
    public string? Ip { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}

/// <summary>identity.user_academic_profiles — the batch decides all content shown.</summary>
public sealed class UserAcademicProfile : Entity
{
    public long UserId { get; set; }
    /// <summary>Catalogue institution, when the student picked one from the list; otherwise only <see cref="InstitutionName"/>.</summary>
    public long? InstitutionId { get; set; }
    public string? InstitutionName { get; set; }
    public long? LevelId { get; set; }
    public long? GroupId { get; set; }
    public long? BatchId { get; set; }
    public string? SscRoll { get; set; }
    public string? SscRegNo { get; set; }
    public string? SscBoard { get; set; }
    public int? SscPassingYear { get; set; }
    /// <summary>Set the first time a batch is chosen: onboarding is done.</summary>
    public DateTime? CompletedAt { get; set; }
}

/// <summary>identity.user_optional_subjects — the optional (4th) subject choice (ACC-04).</summary>
public sealed class UserOptionalSubject : Entity
{
    public long UserId { get; set; }
    /// <summary>catalogue.subjects id, checked through ICatalogueApi (no cross-module foreign key).</summary>
    public long SubjectId { get; set; }
}

public static class Themes
{
    public static readonly string[] All = ["light", "dark", "system"];
}

/// <summary>identity.user_settings — app settings.</summary>
public sealed class UserSettings : Entity
{
    public long UserId { get; set; }
    public string Language { get; set; } = "bn";
    public string Theme { get; set; } = "system";
    public bool SoundEnabled { get; set; } = true;
    public string CorrectSound { get; set; } = "default";
    public string WrongSound { get; set; } = "default";
    public string? WhatsappPhone { get; set; }
    public bool WhatsappOptIn { get; set; }
}
