using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Exams.Contracts;
using SikkhaMontri.Modules.Identity.Contracts;
using SikkhaMontri.Modules.Progress.Domain;
using SikkhaMontri.Modules.Progress.Infrastructure;

namespace SikkhaMontri.Modules.Progress.Application;

// ---------- DTOs ----------

public sealed record HomeDto(
    HomeStatsDto Stats, DailyGoalDto DailyGoal, IReadOnlyList<StreakDayDto> Week, ResumeAttempt? Resume,
    IReadOnlyList<RecentAttempt> RecentExams, LeagueCardDto League, SetupCardDto Setup, ReportCardDto Report, LessonsCardDto Lessons);

/// <param name="ActiveToday">Today already counts for the streak.</param>
public sealed record HomeStatsDto(int TotalPoints, int CurrentStreak, int LongestStreak, int FreezesLeft, int ExamsTaken, bool ActiveToday);

public sealed record DailyGoalDto(int Target, int Answered, int PointsToday, int Bonus, bool Met);

/// <param name="Status">active, frozen, missed, today (not yet active) or upcoming.</param>
public sealed record StreakDayDto(DateOnly Date, string Status);

/// <param name="PointsToPromotion">Points needed to enter the promotion zone; 0 when already in it.</param>
public sealed record LeagueCardDto(
    bool Unlocked, int ExamsNeeded, string Code, string NameBn, string NameEn, string? NextNameBn, string? NextNameEn, int? Rank, int Members, int WeekPoints,
    int PointsToPromotion, int PromoteCount, IReadOnlyList<LeagueRowDto> Rows);

public sealed record LeagueRowDto(int Rank, string Name, string? AvatarUrl, int Points, bool IsMe);

public sealed record SetupCardDto(int Percent, IReadOnlyList<SetupTaskDto> Tasks);

/// <param name="Code">profile, mocks, practice or streak; the app holds the Bangla wording.</param>
public sealed record SetupTaskDto(string Code, int Progress, int Target, bool Done);

public sealed record ReportCardDto(bool Unlocked, int ExamsNeeded, IReadOnlyList<WeakTopic> WeakTopics);

/// <summary>Lessons and live classes arrive with M5; until then the app shows a "coming soon" card.</summary>
public sealed record LessonsCardDto(bool Available);

// ---------- use case ----------

/// <summary>GET /home (T6.3) — everything the Home screen shows, in one call.</summary>
public sealed class GetHome(
    ProgressDbContext db, IExamHistory history, IUserDirectory users, ISettings settings, ICurrentUser current, IClock clock)
{
    public const int RecentCount = 3;

    public async Task<HomeDto> HandleAsync(CancellationToken ct)
    {
        var user = current.PublicId;
        var now = clock.UtcNow;
        var today = DhakaTime.Today(now);
        var weekStart = DhakaTime.WeekStart(now);

        // History first: it also records points still owed, so the totals read below are current.
        var exams = await history.GetSummaryAsync(user, RecentCount, ct);
        var stats = await db.UserStats.AsNoTracking().FirstOrDefaultAsync(s => s.UserPublicId == user, ct);
        var daily = await db.DailyPoints.AsNoTracking().FirstOrDefaultAsync(d => d.UserPublicId == user && d.PointDate == today, ct);
        var weekDays = await db.StreakDays.AsNoTracking()
            .Where(d => d.UserPublicId == user && d.StreakDate >= weekStart && d.StreakDate <= weekStart.AddDays(6))
            .ToDictionaryAsync(d => d.StreakDate, d => d.Status, ct);
        var profile = await users.GetProfileFactsAsync(user, ct);

        var goal = await settings.GetAsync(SettingKeys.DailyGoalQuestions, ct);
        var goalBonus = await settings.GetAsync(SettingKeys.DailyGoalBonus, ct);
        var unlockLeague = await settings.GetAsync(SettingKeys.UnlockLeaderboardExams, ct);
        var unlockReport = await settings.GetAsync(SettingKeys.UnlockReportExams, ct);

        var week = Enumerable.Range(0, 7).Select(i =>
        {
            var date = weekStart.AddDays(i);
            var status = weekDays.TryGetValue(date, out var s) ? s : date == today ? "today" : date > today ? "upcoming" : "missed";
            return new StreakDayDto(date, status);
        }).ToList();

        var streak = StreakRules.Current(stats, today);
        var homeStats = new HomeStatsDto(stats?.TotalPoints ?? 0, streak, stats?.LongestStreak ?? 0, stats?.FreezesLeft ?? 0,
            exams.Submitted, stats?.LastActiveDate == today);

        var setupTasks = new List<SetupTaskDto>
        {
            SetupTask("profile", profile?.ProfileComplete == true ? 1 : 0, 1),
            SetupTask("mocks", exams.MocksSubmitted, 2),
            SetupTask("practice", exams.PracticesSubmitted, 3),
            SetupTask("streak", Math.Max(streak, stats?.LongestStreak ?? 0), 3),
        };

        return new HomeDto(
            homeStats,
            new DailyGoalDto(goal, daily?.QuestionsAnswered ?? 0, daily?.Points ?? 0, goalBonus, daily?.GoalMet ?? false),
            week,
            exams.Resume,
            exams.Recent,
            await LeagueAsync(user, stats, weekStart, exams.Submitted, unlockLeague, ct),
            new SetupCardDto(setupTasks.Count(t => t.Done) * 100 / setupTasks.Count, setupTasks),
            new ReportCardDto(exams.Submitted >= unlockReport, Math.Max(0, unlockReport - exams.Submitted),
                exams.Submitted >= unlockReport ? exams.WeakTopics : []),
            new LessonsCardDto(false));
    }

    private static SetupTaskDto SetupTask(string code, int progress, int target) => new(code, Math.Min(progress, target), target, progress >= target);

    /// <summary>
    /// This week's standing among students in the same league, by points since Saturday (ties: earlier joiner first).
    /// Shows the student with one place above and below, as on the mockup.
    /// </summary>
    private async Task<LeagueCardDto> LeagueAsync(string user, UserStats? stats, DateOnly weekStart, int examsTaken, int unlockAfter, CancellationToken ct)
    {
        var code = stats?.LeagueCode ?? Leagues.Iron;
        var leagues = await db.Leagues.AsNoTracking().OrderBy(l => l.RankOrder).ToListAsync(ct);
        var league = leagues.First(l => l.Code == code);
        var next = leagues.FirstOrDefault(l => l.RankOrder == league.RankOrder + 1);
        var promote = await settings.GetAsync(SettingKeys.LeaguePromote, ct);
        var groupSize = await settings.GetAsync(SettingKeys.LeagueGroupSize, ct);

        if (examsTaken < unlockAfter)
            return new LeagueCardDto(false, unlockAfter - examsTaken, league.Code, league.NameBn, league.NameEn, next?.NameBn, next?.NameEn, null, 0, 0, 0, promote, []);

        var standings = await db.UserStats.AsNoTracking().Where(s => s.LeagueCode == code && s.ExamsTaken > 0)
            .Select(s => new
            {
                s.UserPublicId, s.Id,
                Points = db.DailyPoints.Where(d => d.UserPublicId == s.UserPublicId && d.PointDate >= weekStart).Sum(d => (int?)d.Points) ?? 0,
            })
            .OrderByDescending(x => x.Points).ThenBy(x => x.Id)
            .Take(groupSize)
            .ToListAsync(ct);

        var index = standings.FindIndex(x => x.UserPublicId == user);
        if (index < 0) return new LeagueCardDto(true, 0, league.Code, league.NameBn, league.NameEn, next?.NameBn, next?.NameEn, null, standings.Count, 0, 0, promote, []);

        var me = standings[index];
        var toPromotion = index < promote || standings.Count < promote ? 0 : standings[promote - 1].Points - me.Points + 1;
        var window = standings.Skip(Math.Max(0, index - 1)).Take(index == 0 ? 2 : 3).ToList();
        var cards = await users.GetCardsAsync(window.Select(w => w.UserPublicId).ToList(), ct);
        var rows = window.Select(w => new LeagueRowDto(
            standings.IndexOf(w) + 1, cards.GetValueOrDefault(w.UserPublicId)?.Name ?? "", cards.GetValueOrDefault(w.UserPublicId)?.AvatarUrl,
            w.Points, w.UserPublicId == user)).ToList();

        return new LeagueCardDto(true, 0, league.Code, league.NameBn, league.NameEn, next?.NameBn, next?.NameEn, index + 1, standings.Count, me.Points,
            Math.Max(0, toPromotion), promote, rows);
    }
}
