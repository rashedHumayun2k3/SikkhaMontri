using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SikkhaMontri.BuildingBlocks.Persistence;

/// <summary>
/// Base for each module's DbContext. A module owns one schema (identity, catalogue, …) with its own
/// migrations history table, so modules can migrate independently. Names are snake_case.
/// </summary>
public abstract class ModuleDbContext(DbContextOptions options) : DbContext(options)
{
    protected abstract string Schema { get; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly); // one module per assembly
        base.OnModelCreating(modelBuilder);

        foreach (var type in modelBuilder.Model.GetEntityTypes())
        {
            var clr = type.ClrType;
            if (typeof(IHasPublicId).IsAssignableFrom(clr))
            {
                modelBuilder.Entity(clr).Property(nameof(IHasPublicId.PublicId)).HasMaxLength(12).IsUnicode(false).IsRequired();
                modelBuilder.Entity(clr).HasIndex(nameof(IHasPublicId.PublicId)).IsUnique();
            }
            if (typeof(ISoftDelete).IsAssignableFrom(clr) && type.BaseType is null)
            {
                var p = Expression.Parameter(clr, "e");
                var body = Expression.Equal(Expression.Property(p, nameof(ISoftDelete.DeletedAt)), Expression.Constant(null, typeof(DateTime?)));
                modelBuilder.Entity(clr).HasQueryFilter(Expression.Lambda(body, p));
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQL Server datetime2 has no kind; everything stored is UTC, so mark it UTC on the way out.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
        base.ConfigureConventions(configurationBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        Stamp();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        Stamp();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void Stamp()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedAt == default) entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}

public static class ModuleDbContextOptions
{
    /// <summary>SQL Server + snake_case + a migrations history table inside the module's schema.</summary>
    public static DbContextOptionsBuilder UseModuleSqlServer(this DbContextOptionsBuilder options, string connectionString,
        string schema, string migrationsAssembly) =>
        options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__ef_migrations_history", schema);
                sql.MigrationsAssembly(migrationsAssembly);
                sql.EnableRetryOnFailure(3);
            })
            .UseSnakeCaseNamingConvention();
}

public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

public sealed class NullableUtcDateTimeConverter() : ValueConverter<DateTime?, DateTime?>(
    v => v == null ? v : (v.Value.Kind == DateTimeKind.Utc ? v : v.Value.ToUniversalTime()),
    v => v == null ? v : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc));
