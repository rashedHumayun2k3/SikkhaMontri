using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Exams.Contracts;
using SikkhaMontri.Modules.Progress.Domain;
using SikkhaMontri.Modules.Progress.Infrastructure;

namespace SikkhaMontri.Modules.Progress.Application;

/// <param name="Rank">Place among all students by total points (1 = most).</param>
public sealed record ProgressStatsDto(int TotalPoints, int Rank, int Students, int ExamsTaken, int CurrentStreak, int LongestStreak, int FreezesLeft);

public sealed record DayPointsDto(DateOnly Date, int Points);

/// <param name="Offset">0 = this week (Saturday–Friday, Dhaka), −1 = last week …</param>
public sealed record PointsWeekDto(int Offset, DateOnly Start, int Total, IReadOnlyList<DayPointsDto> Days);

/// <param name="Status">active or frozen; days not listed had no activity.</param>
public sealed record CalendarDayDto(DateOnly Date, string Status);

public sealed record StreakMonthDto(int Year, int Month, int ActiveDays, IReadOnlyList<CalendarDayDto> Days);

public sealed record SubjectProgressDto(string Code, string NameBn, string NameEn, int Correct, int Wrong, int Skipped, int AccuracyPct);

/// <param name="Code">The app holds the Bangla name and icon for each code.</param>
public sealed record BadgeDto(string Code, bool Earned);

public sealed record ProgressDto(
    ProgressStatsDto Stats, PointsWeekDto Week, StreakMonthDto Month, IReadOnlyList<SubjectProgressDto> Subjects,
    IReadOnlyList<BadgeDto> Badges, ReportCardDto Report);

/// <summary>
/// GET /me/progress (GM-05) — the Progress screen: header stats, daily points for a week, the streak calendar for a month,
/// accuracy per subject and badges. 403 <c>not_unlocked</c> until the first submitted exam.
/// Badges (GM-04, P2) are worked out from the stats on the fly; there is no badge table yet.
/// </summary>
public sealed class GetProgress(ProgressDbContext db, IExamProgressFacts facts, ISettings settings, ICurrentUser current, IClock clock)
{
    public const int MaxWeeksBack = 52;

    public async Task<ProgressDto> HandleAsync(int? weekOffset, string? month, CancellationToken ct)
    {
        var user = current.PublicId;
        var now = clock.UtcNow;
        var today = DhakaTime.Today(now);

        var offset = weekOffset ?? 0;
        if (offset is > 0 or < -MaxWeeksBack) throw Errors.Validation("weekOffset", $"Must be between -{MaxWeeksBack} and 0.");
        var (year, mon) = (today.Year, today.Month);
        if (!string.IsNullOrWhiteSpace(month))
        {
            if (!DateOnly.TryParseExact(month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var m) || m > today)
                throw Errors.Validation("month", "Use yyyy-MM, not in the future.");
            (year, mon) = (m.Year, m.Month);
        }

        var exam = await facts.GetAsync(user, ct);
        if (exam.Submitted == 0) throw Errors.Forbidden("not_unlocked", "Progress opens after the first exam.");

        var stats = await db.UserStats.AsNoTracking().FirstOrDefaultAsync(s => s.UserPublicId == user, ct);
        var points = stats?.TotalPoints ?? 0;
        var students = await db.UserStats.CountAsync(ct);
        var rank = await db.UserStats.CountAsync(s => s.TotalPoints > points, ct) + 1;

        var weekStart = DhakaTime.WeekStart(now).AddDays(7 * offset);
        var weekPoints = await db.DailyPoints.AsNoTracking()
            .Where(d => d.UserPublicId == user && d.PointDate >= weekStart && d.PointDate <= weekStart.AddDays(6))
            .ToDictionaryAsync(d => d.PointDate, d => d.Points, ct);
        var days = Enumerable.Range(0, 7).Select(i => weekStart.AddDays(i))
            .Select(d => new DayPointsDto(d, weekPoints.GetValueOrDefault(d))).ToList();

        var first = new DateOnly(year, mon, 1);
        var calendar = await db.StreakDays.AsNoTracking()
            .Where(d => d.UserPublicId == user && d.StreakDate >= first && d.StreakDate <= first.AddMonths(1).AddDays(-1))
            .OrderBy(d => d.StreakDate)
            .Select(d => new CalendarDayDto(d.StreakDate, d.Status))
            .ToListAsync(ct);

        var goalDays = await db.DailyPoints.CountAsync(d => d.UserPublicId == user && d.GoalMet, ct);
        var longest = Math.Max(stats?.LongestStreak ?? 0, StreakRules.Current(stats, today));
        var subjectsTouched = exam.Subjects.Count(s => s.Correct + s.Wrong > 0);
        var badges = new List<BadgeDto>
        {
            new("streak_7", longest >= 7),
            new("first_perfect", exam.PerfectExams >= 1),
            new("questions_100", exam.Answered >= 100),
            new("goal_7", goalDays >= 7),
            new("exams_10", exam.Submitted >= 10),
            new("subjects_5", subjectsTouched >= 5),
            new("points_500", points >= 500),
            new("streak_30", longest >= 30),
            new("perfect_5", exam.PerfectExams >= 5),
            new("questions_500", exam.Answered >= 500),
            new("exams_50", exam.Submitted >= 50),
            new("points_2000", points >= 2000),
        };

        var unlockReport = await settings.GetAsync(SettingKeys.UnlockReportExams, ct);
        return new ProgressDto(
            new ProgressStatsDto(points, rank, Math.Max(students, rank), exam.Submitted, StreakRules.Current(stats, today), longest, stats?.FreezesLeft ?? 0),
            new PointsWeekDto(offset, weekStart, days.Sum(d => d.Points), days),
            new StreakMonthDto(year, mon, calendar.Count(c => c.Status == StreakStatuses.Active), calendar),
            exam.Subjects.Select(s => new SubjectProgressDto(s.Code, s.NameBn, s.NameEn, s.Correct, s.Wrong, s.Skipped,
                s.Correct + s.Wrong + s.Skipped == 0 ? 0 : (int)Math.Round(100.0 * s.Correct / (s.Correct + s.Wrong + s.Skipped)))).ToList(),
            badges,
            new ReportCardDto(exam.Submitted >= unlockReport, Math.Max(0, unlockReport - exam.Submitted), []));
    }
}
