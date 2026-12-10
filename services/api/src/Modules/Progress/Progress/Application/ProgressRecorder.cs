using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Progress.Contracts;
using SikkhaMontri.Modules.Progress.Domain;
using SikkhaMontri.Modules.Progress.Infrastructure;

namespace SikkhaMontri.Modules.Progress.Application;

/// <summary>
/// <see cref="IProgressRecorder"/>: one ledger row per activity, the daily-goal bonus once per Dhaka day, the streak and the cached
/// totals — all in one transaction, with the student's user_stats row locked so parallel submits cannot lose points.
/// </summary>
internal sealed class ProgressRecorder(ProgressDbContext db, ISettings settings) : IProgressRecorder
{
    public async Task<ActivityResult> RecordAsync(ActivityRecord r, CancellationToken ct = default)
    {
        var perCorrect = await settings.GetAsync(SettingKeys.PointsPerCorrect, ct);
        var goal = await settings.GetAsync(SettingKeys.DailyGoalQuestions, ct);
        var goalBonus = await settings.GetAsync(SettingKeys.DailyGoalBonus, ct);
        var streakMin = await settings.GetAsync(SettingKeys.StreakMinQuestions, ct);
        var freezeEvery = await settings.GetAsync(SettingKeys.StreakFreezeEveryDays, ct);
        var freezeMax = await settings.GetAsync(SettingKeys.StreakFreezeMax, ct);
        var user = r.UserPublicId;
        var day = DhakaTime.Today(r.OccurredAtUtc);

        await EnsureStatsRowAsync(user, ct);

        // The retrying strategy reruns the whole unit (lock, check, write) if SQL Server drops the connection.
        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync(ct);
            var stats = await db.UserStats
                .FromSqlInterpolated($"SELECT * FROM [progress].[user_stats] WITH (UPDLOCK, ROWLOCK) WHERE [user_public_id] = {user}")
                .FirstAsync(ct);

            var previous = await db.PointTransactions.AsNoTracking()
                .FirstOrDefaultAsync(t => t.UserPublicId == user && t.Reason == PointReasons.CorrectAnswer && t.RefType == r.RefType && t.RefId == r.RefId, ct);
            if (previous is not null) return new ActivityResult(previous.Points, AlreadyRecorded: true);

            var points = Math.Max(0, r.CorrectForPoints) * perCorrect;
            db.PointTransactions.Add(new PointTransaction
            {
                UserPublicId = user, Points = points, Reason = PointReasons.CorrectAnswer, RefType = r.RefType, RefId = r.RefId, EarnedOn = day,
            });

            var daily = await db.DailyPoints.FirstOrDefaultAsync(d => d.UserPublicId == user && d.PointDate == day, ct);
            if (daily is null) db.DailyPoints.Add(daily = new UserDailyPoints { UserPublicId = user, PointDate = day });
            daily.Points += points;
            daily.QuestionsAnswered += Math.Max(0, r.QuestionsAnswered);

            var bonus = 0;
            if (!daily.GoalMet && daily.QuestionsAnswered >= goal)
            {
                daily.GoalMet = true;
                bonus = goalBonus;
                daily.Points += bonus;
                db.PointTransactions.Add(new PointTransaction
                {
                    UserPublicId = user, Points = bonus, Reason = PointReasons.DailyGoal, RefType = "day", RefId = day.ToString("yyyy-MM-dd"), EarnedOn = day,
                });
            }

            stats.TotalPoints += points + bonus;
            if (r.IsExam) stats.ExamsTaken++;
            if (r.QuestionsAnswered >= streakMin) db.StreakDays.AddRange(StreakRules.Touch(stats, day, freezeEvery, freezeMax));

            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new ActivityResult(points + bonus, AlreadyRecorded: false);
        });
    }

    private async Task EnsureStatsRowAsync(string user, CancellationToken ct)
    {
        if (await db.UserStats.AnyAsync(s => s.UserPublicId == user, ct)) return;
        db.UserStats.Add(new UserStats { UserPublicId = user });
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException) { /* created by a parallel request */ }
        db.ChangeTracker.Clear();
    }
}
