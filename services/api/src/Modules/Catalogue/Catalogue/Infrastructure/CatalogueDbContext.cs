using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Catalogue.Domain;

namespace SikkhaMontri.Modules.Catalogue.Infrastructure;

public sealed class CatalogueDbContext(DbContextOptions<CatalogueDbContext> options) : ModuleDbContext(options)
{
    public const string SchemaName = "catalogue";
    protected override string Schema => SchemaName;

    public DbSet<Level> Levels => Set<Level>();
    public DbSet<AcademicGroup> AcademicGroups => Set<AcademicGroup>();
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<BatchSubject> BatchSubjects => Set<BatchSubject>();
    public DbSet<Paper> Papers => Set<Paper>();
    public DbSet<Chapter> Chapters => Set<Chapter>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<QuestionStandard> QuestionStandards => Set<QuestionStandard>();
    public DbSet<Institution> Institutions => Set<Institution>();
    public DbSet<AdmissionUnit> AdmissionUnits => Set<AdmissionUnit>();
}

internal sealed class LevelConfiguration : IEntityTypeConfiguration<Level>
{
    public void Configure(EntityTypeBuilder<Level> b)
    {
        b.ToTable("levels");
        b.Property(x => x.Code).HasMaxLength(40).IsUnicode(false);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.NameBn).HasMaxLength(100);
        b.Property(x => x.NameEn).HasMaxLength(100);
        b.HasData(CatalogueSeed.Levels);
    }
}

internal sealed class AcademicGroupConfiguration : IEntityTypeConfiguration<AcademicGroup>
{
    public void Configure(EntityTypeBuilder<AcademicGroup> b)
    {
        b.ToTable("academic_groups");
        b.Property(x => x.Code).HasMaxLength(40).IsUnicode(false);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.NameBn).HasMaxLength(100);
        b.Property(x => x.NameEn).HasMaxLength(100);
        b.HasData(CatalogueSeed.Groups);
    }
}

internal sealed class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> b)
    {
        b.ToTable("batches", t => t.HasCheckConstraint("ck_batches_kind", "kind IN ('academic','admission','readmission')"));
        b.Property(x => x.NameBn).HasMaxLength(100);
        b.Property(x => x.NameEn).HasMaxLength(100);
        b.Property(x => x.Kind).HasMaxLength(20).IsUnicode(false);
        b.HasOne(x => x.Level).WithMany(l => l.Batches).HasForeignKey(x => x.LevelId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.LevelId, x.IsActive });
        b.HasData(CatalogueSeed.Batches);
    }
}

internal sealed class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> b)
    {
        b.ToTable("subjects");
        b.Property(x => x.Code).HasMaxLength(20).IsUnicode(false);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.NameBn).HasMaxLength(100);
        b.Property(x => x.NameEn).HasMaxLength(100);
        b.Property(x => x.Glyph).HasMaxLength(4);
        b.Property(x => x.Colour).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.IconFileId).HasMaxLength(20).IsUnicode(false);
        b.HasData(CatalogueSeed.Subjects);
    }
}

internal sealed class BatchSubjectConfiguration : IEntityTypeConfiguration<BatchSubject>
{
    public void Configure(EntityTypeBuilder<BatchSubject> b)
    {
        b.ToTable("batch_subjects");
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.BatchId, x.GroupId, x.SubjectId }).IsUnique();
        b.HasQueryFilter(x => x.Batch!.DeletedAt == null && x.Subject!.DeletedAt == null); // match the parents' soft delete
        b.HasData(CatalogueSeed.BatchSubjects);
    }
}

internal sealed class PaperConfiguration : IEntityTypeConfiguration<Paper>
{
    public void Configure(EntityTypeBuilder<Paper> b)
    {
        b.ToTable("papers");
        b.Property(x => x.Code).HasMaxLength(20).IsUnicode(false);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.NameBn).HasMaxLength(100);
        b.Property(x => x.NameEn).HasMaxLength(100);
        b.HasOne(x => x.Subject).WithMany(s => s.Papers).HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.SubjectId, x.PaperNo }).IsUnique();
        b.HasData(CatalogueSeed.Papers);
    }
}

internal sealed class ChapterConfiguration : IEntityTypeConfiguration<Chapter>
{
    public void Configure(EntityTypeBuilder<Chapter> b)
    {
        b.ToTable("chapters");
        b.Property(x => x.Code).HasMaxLength(30).IsUnicode(false);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.NameBn).HasMaxLength(200);
        b.Property(x => x.NameEn).HasMaxLength(200);
        b.HasOne(x => x.Paper).WithMany(p => p.Chapters).HasForeignKey(x => x.PaperId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.PaperId, x.SortOrder });
        b.HasData(CatalogueSeed.Chapters);
    }
}

internal sealed class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> b)
    {
        b.ToTable("topics");
        b.Property(x => x.NameBn).HasMaxLength(200);
        b.Property(x => x.NameEn).HasMaxLength(200);
        b.HasOne(x => x.Chapter).WithMany(c => c.Topics).HasForeignKey(x => x.ChapterId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.ChapterId, x.SortOrder });
        b.HasData(CatalogueSeed.Topics);
    }
}

internal sealed class QuestionStandardConfiguration : IEntityTypeConfiguration<QuestionStandard>
{
    public void Configure(EntityTypeBuilder<QuestionStandard> b)
    {
        b.ToTable("question_standards");
        b.Property(x => x.Code).HasMaxLength(20).IsUnicode(false);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.NameBn).HasMaxLength(100);
        b.Property(x => x.NameEn).HasMaxLength(100);
        b.HasData(CatalogueSeed.Standards);
    }
}

internal sealed class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
{
    public void Configure(EntityTypeBuilder<Institution> b)
    {
        b.ToTable("institutions", t =>
        {
            t.HasCheckConstraint("ck_institutions_type", "type IN ('school','college','madrasa','university','medical','board','exam_body')");
            t.HasCheckConstraint("ck_institutions_admission_category",
                "admission_category IS NULL OR admission_category IN ('engineering','medical','university','business','job')");
        });
        b.Property(x => x.Type).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.NameBn).HasMaxLength(200);
        b.Property(x => x.NameEn).HasMaxLength(200);
        b.Property(x => x.ShortName).HasMaxLength(40);
        b.Property(x => x.District).HasMaxLength(60);
        b.Property(x => x.LogoFileId).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.AdmissionCategory).HasMaxLength(20).IsUnicode(false);
        b.HasIndex(x => new { x.IsAdmissionTarget, x.AdmissionCategory, x.SortOrder });
        b.HasIndex(x => new { x.Type, x.SortOrder });
        b.HasData(CatalogueSeed.Institutions);
    }
}

internal sealed class AdmissionUnitConfiguration : IEntityTypeConfiguration<AdmissionUnit>
{
    public void Configure(EntityTypeBuilder<AdmissionUnit> b)
    {
        b.ToTable("admission_units");
        b.Property(x => x.NameBn).HasMaxLength(100);
        b.Property(x => x.NameEn).HasMaxLength(100);
        b.HasOne(x => x.Institution).WithMany(i => i.Units).HasForeignKey(x => x.InstitutionId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
        b.HasQueryFilter(x => x.Institution!.DeletedAt == null);
        b.HasData(CatalogueSeed.AdmissionUnits);
    }
}
