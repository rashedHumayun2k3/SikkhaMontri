using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Identity.Domain;

namespace SikkhaMontri.Modules.Identity.Infrastructure;

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : ModuleDbContext(options)
{
    public const string SchemaName = "identity";
    protected override string Schema => SchemaName;

    public DbSet<User> Users => Set<User>();
    public DbSet<UserAuthProvider> AuthProviders => Set<UserAuthProvider>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
    public DbSet<UserSession> Sessions => Set<UserSession>();
    public DbSet<UserAcademicProfile> AcademicProfiles => Set<UserAcademicProfile>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<UserOptionalSubject> OptionalSubjects => Set<UserOptionalSubject>();
}

internal sealed class UserOptionalSubjectConfiguration : IEntityTypeConfiguration<UserOptionalSubject>
{
    public void Configure(EntityTypeBuilder<UserOptionalSubject> b)
    {
        b.ToTable("user_optional_subjects");
        b.HasIndex(x => new { x.UserId, x.SubjectId }).IsUnique();
    }
}

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("users", t =>
        {
            t.HasCheckConstraint("ck_users_contact", "email IS NOT NULL OR phone IS NOT NULL");
            t.HasCheckConstraint("ck_users_gender", "gender IS NULL OR gender IN ('male','female')");
            t.HasCheckConstraint("ck_users_role", "role IN ('student','affiliate')");
            t.HasCheckConstraint("ck_users_status", "status IN ('active','blocked','deleted')");
        });
        b.Property(x => x.FullName).HasMaxLength(100);
        b.Property(x => x.Email).HasMaxLength(254);
        b.HasIndex(x => x.Email).IsUnique().HasFilter("email IS NOT NULL");
        b.Property(x => x.Phone).HasMaxLength(16).IsUnicode(false);
        b.HasIndex(x => x.Phone).IsUnique().HasFilter("phone IS NOT NULL");
        b.Property(x => x.PasswordHash).HasMaxLength(200);
        b.Property(x => x.AvatarFileId).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.AvatarUrl).HasMaxLength(500);
        b.Property(x => x.Gender).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.Address).HasMaxLength(300);
        b.Property(x => x.Role).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.Status).HasMaxLength(20).IsUnicode(false);
        b.HasOne(x => x.AcademicProfile).WithOne().HasForeignKey<UserAcademicProfile>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Settings).WithOne().HasForeignKey<UserSettings>(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.OptionalSubjects).WithOne().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class UserAuthProviderConfiguration : IEntityTypeConfiguration<UserAuthProvider>
{
    public void Configure(EntityTypeBuilder<UserAuthProvider> b)
    {
        b.ToTable("user_auth_providers", t => t.HasCheckConstraint("ck_user_auth_providers_provider", "provider IN ('google','facebook','phone')"));
        b.Property(x => x.Provider).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.ProviderUserId).HasMaxLength(200);
        b.HasIndex(x => new { x.Provider, x.ProviderUserId }).IsUnique();
        b.HasIndex(x => x.UserId);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
{
    public void Configure(EntityTypeBuilder<OtpCode> b)
    {
        b.ToTable("otp_codes", t => t.HasCheckConstraint("ck_otp_codes_purpose", "purpose IN ('login','verify','reset')"));
        b.Property(x => x.Phone).HasMaxLength(16).IsUnicode(false);
        b.Property(x => x.CodeHash).HasMaxLength(64).IsUnicode(false);
        b.Property(x => x.Purpose).HasMaxLength(10).IsUnicode(false);
        b.HasIndex(x => new { x.Phone, x.Purpose, x.CreatedAt });
    }
}

internal sealed class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> b)
    {
        b.ToTable("user_sessions", t => t.HasCheckConstraint("ck_user_sessions_platform", "platform IN ('web','android','ios')"));
        b.Property(x => x.RefreshTokenHash).HasMaxLength(64).IsUnicode(false);
        b.HasIndex(x => x.RefreshTokenHash).IsUnique();
        b.Property(x => x.DeviceName).HasMaxLength(100);
        b.Property(x => x.Platform).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.Ip).HasMaxLength(45).IsUnicode(false);
        b.HasIndex(x => x.UserId);
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class UserAcademicProfileConfiguration : IEntityTypeConfiguration<UserAcademicProfile>
{
    public void Configure(EntityTypeBuilder<UserAcademicProfile> b)
    {
        // level_id / group_id / batch_id / institution_id point at catalogue rows; another module owns them,
        // so they are checked through ICatalogueApi, not with database foreign keys.
        b.ToTable("user_academic_profiles");
        b.HasIndex(x => x.UserId).IsUnique();
        b.HasIndex(x => x.BatchId);
        b.Property(x => x.InstitutionName).HasMaxLength(200);
        b.Property(x => x.SscRoll).HasMaxLength(20);
        b.Property(x => x.SscRegNo).HasMaxLength(20);
        b.Property(x => x.SscBoard).HasMaxLength(50);
    }
}

internal sealed class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
{
    public void Configure(EntityTypeBuilder<UserSettings> b)
    {
        b.ToTable("user_settings", t =>
        {
            t.HasCheckConstraint("ck_user_settings_language", "language IN ('bn','en')");
            t.HasCheckConstraint("ck_user_settings_theme", "theme IN ('light','dark','system')");
        });
        b.HasIndex(x => x.UserId).IsUnique();
        b.Property(x => x.Language).HasMaxLength(2).IsUnicode(false);
        b.Property(x => x.Theme).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.CorrectSound).HasMaxLength(30).IsUnicode(false);
        b.Property(x => x.WrongSound).HasMaxLength(30).IsUnicode(false);
        b.Property(x => x.WhatsappPhone).HasMaxLength(16).IsUnicode(false);
    }
}
