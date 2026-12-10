using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Progress.Domain;

namespace SikkhaMontri.Modules.Progress.Infrastructure;

public sealed class ProgressDbContext(DbContextOptions<ProgressDbContext> options) : ModuleDbContext(options)
{
    public const string SchemaName = "progress";
    protected override string Schema => SchemaName;

    public DbSet<PointTransaction> PointTransactions => Set<PointTransaction>();
    public DbSet<UserDailyPoints> DailyPoints => Set<UserDailyPoints>();
    public DbSet<UserStats> UserStats => Set<UserStats>();
    public DbSet<StreakDay> StreakDays => Set<StreakDay>();
    public DbSet<League> Leagues => Set<League>();
}

internal sealed class PointTransactionConfiguration : IEntityTypeConfiguration<PointTransaction>
{
    public void Configure(EntityTypeBuilder<PointTransaction> b)
    {
        b.ToTable("point_transactions", t =>
            t.HasCheckConstraint("ck_point_transactions_reason", "reason IN ('correct_answer','daily_goal','practice','streak_bonus','setup_task','admin')"));
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.Property(x => x.Reason).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.RefType).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.RefId).HasMaxLength(40).IsUnicode(false);
        // One award per thing: recording the same attempt (or the same day's goal) twice is a no-op.
        b.HasIndex(x => new { x.UserPublicId, x.Reason, x.RefType, x.RefId }).IsUnique();
        b.HasIndex(x => new { x.UserPublicId, x.EarnedOn });
    }
}

internal sealed class UserDailyPointsConfiguration : IEntityTypeConfiguration<UserDailyPoints>
{
    public void Configure(EntityTypeBuilder<UserDailyPoints> b)
    {
        b.ToTable("user_daily_points");
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.HasIndex(x => new { x.UserPublicId, x.PointDate }).IsUnique();
        // Weekly league: everyone's points from Saturday.
        b.HasIndex(x => x.PointDate).IncludeProperties(x => new { x.UserPublicId, x.Points });
    }
}

internal sealed class UserStatsConfiguration : IEntityTypeConfiguration<UserStats>
{
    public void Configure(EntityTypeBuilder<UserStats> b)
    {
        b.ToTable("user_stats");
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.Property(x => x.LeagueCode).HasMaxLength(10).IsUnicode(false);
        b.HasIndex(x => x.UserPublicId).IsUnique();
        b.HasIndex(x => x.LeagueCode);
    }
}

internal sealed class StreakDayConfiguration : IEntityTypeConfiguration<StreakDay>
{
    public void Configure(EntityTypeBuilder<StreakDay> b)
    {
        b.ToTable("streak_days", t => t.HasCheckConstraint("ck_streak_days_status", "status IN ('active','frozen')"));
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.Property(x => x.Status).HasMaxLength(10).IsUnicode(false);
        b.HasIndex(x => new { x.UserPublicId, x.StreakDate }).IsUnique();
    }
}

internal sealed class LeagueConfiguration : IEntityTypeConfiguration<League>
{
    private static readonly DateTime At = new(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<League> b)
    {
        b.ToTable("leagues");
        b.Property(x => x.Code).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.NameBn).HasMaxLength(40);
        b.Property(x => x.NameEn).HasMaxLength(40);
        b.HasIndex(x => x.Code).IsUnique();
        b.HasData(
            new League { Id = 1, Code = "iron", NameBn = "আয়রন লীগ", NameEn = "Iron League", RankOrder = 1, CreatedAt = At, UpdatedAt = At },
            new League { Id = 2, Code = "bronze", NameBn = "ব্রোঞ্জ লীগ", NameEn = "Bronze League", RankOrder = 2, CreatedAt = At, UpdatedAt = At },
            new League { Id = 3, Code = "silver", NameBn = "সিলভার লীগ", NameEn = "Silver League", RankOrder = 3, CreatedAt = At, UpdatedAt = At },
            new League { Id = 4, Code = "gold", NameBn = "গোল্ড লীগ", NameEn = "Gold League", RankOrder = 4, CreatedAt = At, UpdatedAt = At },
            new League { Id = 5, Code = "diamond", NameBn = "ডায়মন্ড লীগ", NameEn = "Diamond League", RankOrder = 5, CreatedAt = At, UpdatedAt = At },
            new League { Id = 6, Code = "infinity", NameBn = "ইনফিনিটি লীগ", NameEn = "Infinity League", RankOrder = 6, CreatedAt = At, UpdatedAt = At });
    }
}
