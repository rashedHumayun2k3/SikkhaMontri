using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Exams.Application.Dev;
using SikkhaMontri.Modules.Identity.Application.Dev;
using SikkhaMontri.Modules.Progress.Contracts;
using SikkhaMontri.Modules.Questions.Application.Dev;

namespace SikkhaMontri.Api.Hosting;

/// <summary>
/// Development only (Development environment and DemoData:Enabled): a demo student with two weeks of real exam history and
/// classmates in the same weekly league, so Home, Progress and History have data. Names and phones are made up.
/// Sign in with 01700000001; the OTP code is at /dev/sms-outbox. Runs once: skipped when the demo student has history.
/// </summary>
public static class DemoData
{
    public const string DemoPhone = "01700000001";

    private static readonly DemoAccount Student = new(DemoPhone, "রাফি আহমেদ", "male");

    private static readonly DemoAccount[] Classmates =
    [
        new("01700000002", "তানভীর হাসান", "male"),
        new("01700000003", "নাফিসা রহমান", "female"),
        new("01700000004", "আরিফ হোসেন", "male"),
        new("01700000005", "মিম আক্তার", "female"),
        new("01700000006", "রাকিব ইসলাম", "male"),
        new("01700000007", "সুমাইয়া খান", "female"),
        new("01700000008", "ফাহিম চৌধুরী", "male"),
        new("01700000009", "তাসনিম জাহান", "female"),
        new("01700000010", "ইমরান কবির", "male"),
        new("01700000011", "জান্নাতুল ফেরদৌস", "female"),
        new("01700000012", "শাহরিয়ার নাফিস", "male"),
        new("01700000013", "লামিয়া ইসলাম", "female"),
        new("01700000014", "মেহেদী হাসান", "male"),
        new("01700000015", "নুসরাত জাহান", "female"),
    ];

    public static async Task SeedAsync(IServiceProvider services, ILogger logger, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var clock = sp.GetRequiredService<IClock>();
        var accounts = sp.GetRequiredService<DemoAccounts>();
        var history = sp.GetRequiredService<DemoExamHistory>();
        var progress = sp.GetRequiredService<IProgressRecorder>();

        var ids = await accounts.EnsureAsync([Student, .. Classmates], ct);
        var student = ids[DemoPhone];
        await sp.GetRequiredService<DemoBookmarks>().EnsureAsync(student, ct);
        if (await history.HasHistoryAsync(student, ct)) return;

        var now = clock.UtcNow;
        var todayStart = DhakaTime.DayStartUtc(now);
        // 20:00 Dhaka on past days; today's sittings sit a little before now.
        DateTime Day(int daysAgo, int hour = 20) => todayStart.AddDays(-daysAgo).AddHours(hour);
        DateTime Today(int minutesAgo) => new[] { now.AddMinutes(-minutesAgo), todayStart.AddMinutes(5) }.Max();

        // Sample past papers by seed number: 1 Dhaka physics, 6 Rajshahi chemistry, 7 Chattogram higher maths, 8 Madrasa biology, 10 DU ka.
        static string Paper(long seedId) => SeedPapers.PublicId(seedId);
        var plan = new List<DemoSitting>
        {
            new("quick_practice", "phys_1_2", Day(11), 0.72),
            new("source_paper", Paper(1), Day(10), 0.70),
            new("quick_practice", "chem_1_2", Day(9), 0.65),
            new("quick_practice", "hmath_1_1", Day(8), 0.72),
            new("source_paper", Paper(6), Day(7), 0.65),
            new("quick_practice", "phys_1_3", Day(6), 0.70),
            new("mock", "phys_1_2,phys_1_3,chem_1_2", Day(5), 0.70),
            new("quick_practice", "bio_1_1", Day(4, 19), 0.80),
            new("source_paper", Paper(7), Day(4, 21), 0.72),
            new("quick_practice", "chem_1_2", Day(3), 0.70),
            new("source_paper", Paper(10), Day(2), 0.75),
            new("quick_practice", "phys_1_2", Day(1, 19), 0.80),
            new("quick_practice", "chem_1_2,chem_1_3", Day(1, 21), 0.65),
            new("source_paper", Paper(8), Today(180), 0.70),
            new("quick_practice", "phys_1_3", Today(60), 0.65),
            new("quick_practice", "hmath_1_1,hmath_1_3", Today(10), 0.72, LeaveOpen: true),
        };
        await history.SeedAsync(student, plan, seed: 42, ct);

        // Classmates: a few days of points this week (Saturday to today) so the league card has neighbours.
        var weekStart = DhakaTime.WeekStart(now);
        var daysThisWeek = Math.Max(1, DhakaTime.Today(now).DayNumber - weekStart.DayNumber + 1);
        var rng = new Random(7);
        for (var i = 0; i < Classmates.Length; i++)
        {
            var user = ids[Classmates[i].LocalPhone];
            for (var d = 0; d < daysThisWeek; d++)
            {
                if (rng.NextDouble() < 0.35) continue;
                var at = weekStart.ToDateTime(new TimeOnly(14, 0), DateTimeKind.Utc).AddDays(d) > now ? now.AddMinutes(-30)
                    : weekStart.ToDateTime(new TimeOnly(14, 0), DateTimeKind.Utc).AddDays(d);
                var answered = rng.Next(6, 22);
                await progress.RecordAsync(new ActivityRecord(user, "demo", $"week-{weekStart:yyyyMMdd}-{d}", at, answered, rng.Next(2, answered), true), ct);
            }
        }

        logger.LogInformation("Demo data ready: sign in with {Phone} (OTP code at /dev/sms-outbox)", DemoPhone);
    }
}
