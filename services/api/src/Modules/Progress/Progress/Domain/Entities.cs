using SikkhaMontri.BuildingBlocks.Persistence;

namespace SikkhaMontri.Modules.Progress.Domain;

public static class PointReasons
{
    public const string CorrectAnswer = "correct_answer";
    public const string DailyGoal = "daily_goal";
    public static readonly string[] All = [CorrectAnswer, DailyGoal, "practice", "streak_bonus", "setup_task", "admin"];
}

/// <summary>progress.point_transactions — the source of truth for points. Rows are only ever inserted.</summary>
public sealed class PointTransaction : Entity
{
    public string UserPublicId { get; set; } = "";
    public int Points { get; set; }
    public string Reason { get; set; } = PointReasons.CorrectAnswer;
    public string RefType { get; set; } = "";
    public string RefId { get; set; } = "";
    /// <summary>Dhaka date the points count for.</summary>
    public DateOnly EarnedOn { get; set; }
}

/// <summary>progress.user_daily_points — daily chart, daily goal and weekly league points.</summary>
public sealed class UserDailyPoints : Entity
{
    public string UserPublicId { get; set; } = "";
    public DateOnly PointDate { get; set; }
    public int Points { get; set; }
    public int QuestionsAnswered { get; set; }
    public bool GoalMet { get; set; }
}

/// <summary>progress.user_stats — cached totals, updated in the same transaction as the ledger row.</summary>
public sealed class UserStats : Entity
{
    public string UserPublicId { get; set; } = "";
    public int TotalPoints { get; set; }
    public int ExamsTaken { get; set; }
    /// <summary>Streak as of <see cref="LastActiveDate"/>; read it through <see cref="StreakRules.Current"/>.</summary>
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public int FreezesLeft { get; set; }
    public DateOnly? LastActiveDate { get; set; }
    public string LeagueCode { get; set; } = Leagues.Iron;
}

public static class StreakStatuses
{
    public const string Active = "active";
    public const string Frozen = "frozen";
}

/// <summary>progress.streak_days — week strip and month calendar.</summary>
public sealed class StreakDay : Entity
{
    public string UserPublicId { get; set; } = "";
    public DateOnly StreakDate { get; set; }
    public string Status { get; set; } = StreakStatuses.Active;
}

/// <summary>progress.leagues — six tiers.</summary>
public sealed class League : Entity
{
    public string Code { get; set; } = "";
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public int RankOrder { get; set; }
}

public static class Leagues
{
    public const string Iron = "iron";
}

/// <summary>Streak rules: a day counts once; missed days use freezes (1 earned per N streak days, at most M held).</summary>
public static class StreakRules
{
    /// <summary>Marks <paramref name="today"/> active and returns the streak_days rows to insert (frozen gap days first).</summary>
    public static List<StreakDay> Touch(UserStats s, DateOnly today, int freezeEvery, int freezeMax)
    {
        var rows = new List<StreakDay>();
        if (s.LastActiveDate is { } last && last >= today) return rows;

        if (s.LastActiveDate is not { } prev) s.CurrentStreak = 1;
        else
        {
            var missed = today.DayNumber - prev.DayNumber - 1;
            if (missed == 0) s.CurrentStreak++;
            else if (missed <= s.FreezesLeft)
            {
                for (var i = 1; i <= missed; i++)
                    rows.Add(new StreakDay { UserPublicId = s.UserPublicId, StreakDate = prev.AddDays(i), Status = StreakStatuses.Frozen });
                s.FreezesLeft -= missed;
                s.CurrentStreak++;
            }
            else s.CurrentStreak = 1;
        }

        rows.Add(new StreakDay { UserPublicId = s.UserPublicId, StreakDate = today, Status = StreakStatuses.Active });
        if (freezeEvery > 0 && s.CurrentStreak % freezeEvery == 0) s.FreezesLeft = Math.Min(freezeMax, s.FreezesLeft + 1);
        s.LongestStreak = Math.Max(s.LongestStreak, s.CurrentStreak);
        s.LastActiveDate = today;
        return rows;
    }

    /// <summary>The streak to show today: kept while the gap can still be covered by freezes, otherwise 0.</summary>
    public static int Current(UserStats? s, DateOnly today)
    {
        if (s?.LastActiveDate is not { } last) return 0;
        var missed = today.DayNumber - last.DayNumber - 1;
        return missed <= 0 || missed <= s.FreezesLeft ? s.CurrentStreak : 0;
    }
}
