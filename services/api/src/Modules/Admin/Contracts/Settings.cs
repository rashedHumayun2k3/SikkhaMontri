namespace SikkhaMontri.Modules.Admin.Contracts;

/// <summary>A business-rule number or flag stored in admin.settings, with the default from docs/requirement-analysis.md.</summary>
public sealed record SettingKey<T>(string Name, T Default, string Description);

/// <summary>Reads settings (cached briefly). Business-rule numbers come from here, never from constants (CLAUDE.md, rule 6).</summary>
public interface ISettings
{
    Task<T> GetAsync<T>(SettingKey<T> key, CancellationToken ct = default);
}

/// <summary>All known settings. New keys get a seed row through an Admin migration.</summary>
public static class SettingKeys
{
    // Points and streaks (business rules)
    public static readonly SettingKey<int> PointsPerCorrect = new("points.per_correct", 1, "Points per correct answer");
    public static readonly SettingKey<int> DailyGoalQuestions = new("points.daily_goal_questions", 20, "Questions needed for the daily goal");
    public static readonly SettingKey<int> DailyGoalBonus = new("points.daily_goal_bonus", 5, "Bonus points when the daily goal is met");
    public static readonly SettingKey<int> RepeatWindowDays = new("points.repeat_window_days", 7, "No points for a question answered correctly within this many days");
    public static readonly SettingKey<int> StreakMinQuestions = new("streak.min_questions", 1, "Questions answered for a day to count");
    public static readonly SettingKey<int> StreakMinWatchMinutes = new("streak.min_watch_minutes", 10, "Minutes of class watched for a day to count");
    public static readonly SettingKey<int> StreakFreezeEveryDays = new("streak.freeze_every_days", 7, "One freeze earned per this many streak days");
    public static readonly SettingKey<int> StreakFreezeMax = new("streak.freeze_max", 5, "Most freezes held at once");

    // Leagues
    public static readonly SettingKey<int> LeagueGroupSize = new("league.group_size", 50, "Students per weekly league group");
    public static readonly SettingKey<int> LeaguePromote = new("league.promote", 10, "Top places promoted each week");
    public static readonly SettingKey<int> LeagueDemote = new("league.demote", 5, "Bottom places demoted each week");

    // Free limits and premium
    public static readonly SettingKey<int> FreeExplanationsPerDay = new("free.explanations_per_day", 5, "Free explanations per day");
    public static readonly SettingKey<int> FreeMocksPerDay = new("free.mocks_per_day", 3, "Free mock exams per day");
    public static readonly SettingKey<int> SignupAiCredits = new("ai.signup_credits", 50, "AI credits given once on sign-up");
    public static readonly SettingKey<int> PremiumAiCreditsPerMonth = new("premium.ai_credits_per_month", 500, "AI credits per month on premium");

    // Unlocks
    public static readonly SettingKey<int> UnlockLeaderboardExams = new("unlock.leaderboard_exams", 1, "Submitted exams before the leaderboard unlocks");
    public static readonly SettingKey<int> UnlockProgressExams = new("unlock.progress_exams", 1, "Submitted exams before Progress unlocks");
    public static readonly SettingKey<int> UnlockReportExams = new("unlock.report_exams", 3, "Submitted exams before the personalised report unlocks");

    // Exams
    public static readonly SettingKey<decimal> NegativeMark = new("exam.negative_mark", 0.25m, "Marks off per wrong answer when negative marking is on");

    // AI credit costs
    public static readonly SettingKey<int> AiCostChat = new("ai.cost.chat", 1, "Credits per chat reply");
    public static readonly SettingKey<int> AiCostPhoto = new("ai.cost.photo", 3, "Credits per photo question");
    public static readonly SettingKey<int> AiCostExam = new("ai.cost.exam", 2, "Credits per generated exam");
    public static readonly SettingKey<int> AiCostCanvas = new("ai.cost.canvas", 10, "Credits per Canvas video");

    // Reports
    public static readonly SettingKey<int> ReportAutoHide = new("reports.auto_hide_threshold", 3, "Reports from different students that hide a question from exams");

    // Sign-in (docs/backend-api "Rate limits"; OTP lifetime and resend wait are our starting values)
    public static readonly SettingKey<int> OtpTtlMinutes = new("auth.otp.ttl_minutes", 5, "Minutes an OTP code stays valid");
    public static readonly SettingKey<int> OtpResendAfterSeconds = new("auth.otp.resend_after_seconds", 60, "Seconds before the app offers to resend a code");
    public static readonly SettingKey<int> OtpSendPerPhonePer10Min = new("auth.otp.send_per_phone_10min", 3, "OTP sends per phone per 10 minutes");
    public static readonly SettingKey<int> OtpSendPerIpPerHour = new("auth.otp.send_per_ip_hour", 10, "OTP sends per IP address per hour");
    public static readonly SettingKey<int> OtpMaxWrongAttempts = new("auth.otp.max_wrong", 5, "Wrong codes before a code is void");

    // App
    public static readonly SettingKey<string> AppMinVersion = new("app.min_version", "0.0.0", "Oldest app version allowed (X-App-Version); older gets 426");

    // Guests (requirement analysis: guests browse subjects and "a sample of questions")
    public static readonly SettingKey<int> GuestQuestionSample = new("guest.question_sample", 10, "Questions a guest sees per list without signing in");

    // Practice (new keys go last: seed ids follow this order)
    public static readonly SettingKey<int> PracticeQuestionCount = new("practice.question_count", 10, "Questions in a quick-practice drill");

    /// <summary>Every key with its default, for seeding.</summary>
    public static IEnumerable<(string Name, object Default, string Description)> All() =>
        typeof(SettingKeys).GetFields()
            .Select(f => f.GetValue(null))
            .Select(v => v switch
            {
                SettingKey<int> k => (k.Name, (object)k.Default, k.Description),
                SettingKey<decimal> k => (k.Name, (object)k.Default, k.Description),
                SettingKey<string> k => (k.Name, (object)k.Default, k.Description),
                SettingKey<bool> k => (k.Name, (object)k.Default, k.Description),
                _ => throw new InvalidOperationException("Unsupported setting type"),
            });
}
