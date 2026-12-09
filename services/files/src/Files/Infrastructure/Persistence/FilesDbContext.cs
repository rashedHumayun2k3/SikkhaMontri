using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SikkhaMontri.Files.Domain;

namespace SikkhaMontri.Files.Infrastructure.Persistence;

/// <summary>The File Service's own database (SikkhaMontriFiles). The main API never connects to it.</summary>
public sealed class FilesDbContext(DbContextOptions<FilesDbContext> options) : DbContext(options)
{
    public DbSet<FileRecord> Files => Set<FileRecord>();
    public DbSet<FileVariant> Variants => Set<FileVariant>();
    public DbSet<UploadPurpose> Purposes => Set<UploadPurpose>();
    public DbSet<FileEvent> Events => Set<FileEvent>();

    protected override void ConfigureConventions(ModelConfigurationBuilder b)
    {
        b.Properties<DateTime>().HaveConversion<UtcConverter>();
        b.Properties<DateTime?>().HaveConversion<NullableUtcConverter>();
    }

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<FileRecord>(b =>
        {
            b.ToTable("files", t =>
            {
                t.HasCheckConstraint("ck_files_status", "status IN ('pending','processing','ready','rejected','deleted')");
                t.HasCheckConstraint("ck_files_visibility", "visibility IN ('public','private')");
            });
            b.Property(x => x.PublicId).HasMaxLength(16).IsUnicode(false);
            b.HasIndex(x => x.PublicId).IsUnique();
            b.Property(x => x.OwnerUserId).HasMaxLength(20).IsUnicode(false);
            b.Property(x => x.Purpose).HasMaxLength(30).IsUnicode(false);
            b.Property(x => x.Status).HasMaxLength(12).IsUnicode(false);
            b.Property(x => x.Visibility).HasMaxLength(8).IsUnicode(false);
            b.Property(x => x.Bucket).HasMaxLength(12).IsUnicode(false);
            b.Property(x => x.ObjectKey).HasMaxLength(300).IsUnicode(false);
            b.Property(x => x.OriginalName).HasMaxLength(255);
            b.Property(x => x.ContentType).HasMaxLength(100).IsUnicode(false);
            b.Property(x => x.Sha256).HasMaxLength(64).IsUnicode(false);
            b.Property(x => x.ScanResult).HasMaxLength(100);
            b.Property(x => x.RefType).HasMaxLength(40).IsUnicode(false);
            b.Property(x => x.RefId).HasMaxLength(40).IsUnicode(false);
            b.HasIndex(x => new { x.OwnerUserId, x.CreatedAt });
            b.HasIndex(x => new { x.Status, x.AttachedAt, x.CreatedAt });
            b.HasMany(x => x.Variants).WithOne().HasForeignKey(v => v.FileId).OnDelete(DeleteBehavior.Cascade);
        });

        m.Entity<FileVariant>(b =>
        {
            b.ToTable("file_variants", t => t.HasCheckConstraint("ck_file_variants_variant", "variant IN ('thumb_200','md_800')"));
            b.Property(x => x.Variant).HasMaxLength(20).IsUnicode(false);
            b.Property(x => x.ObjectKey).HasMaxLength(300).IsUnicode(false);
            b.HasIndex(x => new { x.FileId, x.Variant }).IsUnique();
        });

        m.Entity<UploadPurpose>(b =>
        {
            b.ToTable("upload_purposes", t => t.HasCheckConstraint("ck_upload_purposes_visibility", "visibility IN ('public','private')"));
            b.Property(x => x.Purpose).HasMaxLength(30).IsUnicode(false);
            b.HasIndex(x => x.Purpose).IsUnique();
            b.Property(x => x.AllowedTypes).HasMaxLength(500).IsUnicode(false);
            b.Property(x => x.Visibility).HasMaxLength(8).IsUnicode(false);
            b.Property(x => x.AllowedRoles).HasMaxLength(200).IsUnicode(false);
            b.Ignore(x => x.Types);
            b.Ignore(x => x.Roles);
            b.HasData(PurposeSeed.All);
        });

        m.Entity<FileEvent>(b =>
        {
            b.ToTable("file_events", t => t.HasCheckConstraint("ck_file_events_event",
                "event IN ('requested','uploaded','scanned','rejected','attached','detached','downloaded','deleted')"));
            b.Property(x => x.Event).HasMaxLength(12).IsUnicode(false);
            b.Property(x => x.Actor).HasMaxLength(40).IsUnicode(false);
            b.HasIndex(x => x.FileId);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var e in ChangeTracker.Entries<FileRecord>())
        {
            if (e.State == EntityState.Added) e.Entity.CreatedAt = e.Entity.CreatedAt == default ? now : e.Entity.CreatedAt;
            if (e.State is EntityState.Added or EntityState.Modified) e.Entity.UpdatedAt = now;
        }
        foreach (var e in ChangeTracker.Entries<FileEvent>())
            if (e.State == EntityState.Added && e.Entity.CreatedAt == default) e.Entity.CreatedAt = now;
        return base.SaveChangesAsync(cancellationToken);
    }

    private sealed class UtcConverter() : ValueConverter<DateTime, DateTime>(v => v.ToUniversalTime(), v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
    private sealed class NullableUtcConverter() : ValueConverter<DateTime?, DateTime?>(
        v => v == null ? v : v.Value.ToUniversalTime(), v => v == null ? v : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc));
}

/// <summary>Starting purpose rules (docs/system-architecture.md, "Purpose rules"). 200 MB per student per day.</summary>
internal static class PurposeSeed
{
    private const string Images = "image/jpeg,image/png,image/webp";
    private const long Mb = 1024 * 1024;

    // SVG for question_image waits for the sanitiser (T2.4); until then question images are JPG/PNG/WebP only.
    public static readonly UploadPurpose[] All =
    [
        new() { Id = 1, Purpose = "avatar", AllowedTypes = Images, MaxBytes = 2 * Mb, Visibility = Visibilities.Public, AllowedRoles = "student", RetentionDays = null, DailyQuotaMb = 200 },
        new() { Id = 2, Purpose = "ai_input", AllowedTypes = Images, MaxBytes = 5 * Mb, Visibility = Visibilities.Private, AllowedRoles = "student", RetentionDays = 90, DailyQuotaMb = 200 },
        new() { Id = 3, Purpose = "support_image", AllowedTypes = Images, MaxBytes = 10 * Mb, Visibility = Visibilities.Private, AllowedRoles = "student", RetentionDays = 365, DailyQuotaMb = 200 },
        new() { Id = 4, Purpose = "support_video", AllowedTypes = "video/mp4,video/quicktime", MaxBytes = 100 * Mb, Visibility = Visibilities.Private, AllowedRoles = "student", RetentionDays = 365, DailyQuotaMb = 200 },
        new() { Id = 5, Purpose = "question_image", AllowedTypes = Images, MaxBytes = 5 * Mb, Visibility = Visibilities.Public, AllowedRoles = "content_editor,teacher", RetentionDays = null, DailyQuotaMb = 500 },
        new() { Id = 6, Purpose = "question_import", AllowedTypes = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,text/csv,application/vnd.openxmlformats-officedocument.wordprocessingml.document", MaxBytes = 20 * Mb, Visibility = Visibilities.Private, AllowedRoles = "content_editor", RetentionDays = 30, DailyQuotaMb = 500 },
        new() { Id = 7, Purpose = "blog_image", AllowedTypes = Images, MaxBytes = 5 * Mb, Visibility = Visibilities.Public, AllowedRoles = "admin", RetentionDays = null, DailyQuotaMb = 500 },
    ];
}
