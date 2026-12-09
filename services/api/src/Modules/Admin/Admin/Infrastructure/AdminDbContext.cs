using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Admin.Domain;

namespace SikkhaMontri.Modules.Admin.Infrastructure;

public sealed class AdminDbContext(DbContextOptions<AdminDbContext> options) : ModuleDbContext(options)
{
    public const string SchemaName = "admin";
    protected override string Schema => SchemaName;

    public DbSet<Setting> Settings => Set<Setting>();
}

internal sealed class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    private static readonly DateTime SeededAt = new(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Setting> b)
    {
        b.ToTable("settings");
        b.Property(x => x.Key).HasMaxLength(100).IsUnicode(false);
        b.HasIndex(x => x.Key).IsUnique();
        b.Property(x => x.Value).HasMaxLength(4000);
        b.Property(x => x.Description).HasMaxLength(300);

        // Defaults from the requirements doc. Admins change the value; the code default is only a fallback.
        long id = 1;
        b.HasData(SettingKeys.All().Select(s => new Setting
        {
            Id = id++,
            Key = s.Name,
            Value = JsonSerializer.Serialize(s.Default),
            Description = s.Description,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
        }));
    }
}
