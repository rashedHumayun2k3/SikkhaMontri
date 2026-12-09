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
