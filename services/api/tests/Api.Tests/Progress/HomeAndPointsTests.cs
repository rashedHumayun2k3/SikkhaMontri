using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Exams.Application;
using SikkhaMontri.Modules.Progress.Application;
using SikkhaMontri.Modules.Progress.Contracts;
using SikkhaMontri.Modules.Progress.Domain;
using SikkhaMontri.Modules.Progress.Infrastructure;
using SikkhaMontri.Modules.Questions.Application;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Api.Tests.Progress;

/// <summary>T6.1 and T6.3 (GM-01, GM-02): points ledger, daily goal, streak with freezes, and GET /home.</summary>
[Collection(ApiCollection.Name)]
public class HomeAndPointsTests(ApiFactory api)
{
    private static async Task<HomeDto> Home(HttpClient client)
    {
        var res = await client.GetAsync("/v1/home");
        res.StatusCode.Should().Be(HttpStatusCode.OK, await res.Content.ReadAsStringAsync());
        return (await res.Content.ReadFromJsonAsync<Envelope<HomeDto>>())!.Data;
    }

    private async Task<ActivityResult> Record(string user, string refId, int answered, int correct, TimeSpan? at = null)
    {
        using var scope = api.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IProgressRecorder>()
            .RecordAsync(new ActivityRecord(user, "test", refId, DateTime.UtcNow + (at ?? TimeSpan.Zero), answered, correct, true));
    }

    [Fact]
    public async Task New_student_home_is_empty_with_locked_league_and_report()
    {
        var (client, _) = await api.SignInAsync();
        var home = await Home(client);

        home.Stats.Should().BeEquivalentTo(new { TotalPoints = 0, CurrentStreak = 0, ExamsTaken = 0, ActiveToday = false });
        home.DailyGoal.Should().BeEquivalentTo(new { Target = 20, Answered = 0, Bonus = 5, Met = false });
        home.Week.Should().HaveCount(7);
        home.Week[0].Date.DayOfWeek.Should().Be(DayOfWeek.Saturday);
        home.Week.Should().ContainSingle(d => d.Status == "today");
        home.RecentExams.Should().BeEmpty();
        home.Resume.Should().BeNull();
        home.League.Should().BeEquivalentTo(new { Unlocked = false, ExamsNeeded = 1, Code = "iron" });
        home.Report.Should().BeEquivalentTo(new { Unlocked = false, ExamsNeeded = 3 });
        home.Setup.Percent.Should().Be(0);
        home.Setup.Tasks.Select(t => t.Code).Should().Equal("profile", "mocks", "practice", "streak");
        home.Lessons.Available.Should().BeFalse();
    }

    [Fact]
    public async Task Submitting_an_exam_fills_home_points_streak_recent_and_league()
    {
        var (client, _) = await api.SignInAsync();
        var paperId = QuestionsSeed.SourcePapers.Single(p => p.Id == 10).PublicId;
        var paper = (await client.GetFromJsonAsync<Envelope<PaperDetailDto>>($"/v1/papers/{paperId}?includeAnswers=true"))!.Data;
        var exam = (await (await client.PostAsync($"/v1/exams/from-paper/{paperId}", null)).Content.ReadFromJsonAsync<Envelope<ExamCreatedDto>>())!.Data;
        var attempt = (await (await client.PostAsync($"/v1/exams/{exam.ExamId}/attempts", null)).Content.ReadFromJsonAsync<Envelope<AttemptDto>>())!.Data;

        (await Home(client)).Resume!.AttemptId.Should().Be(attempt.Id);

        var answers = paper.Questions.Select(q => new { questionId = q.Question.Id, option = q.Question.Options.Single(o => o.IsCorrect == true).Label });
        var req = new HttpRequestMessage(HttpMethod.Post, $"/v1/attempts/{attempt.Id}/submit") { Content = JsonContent.Create(new { answers }) };
        req.Headers.Add("Idempotency-Key", "home-1");
        (await client.SendAsync(req)).StatusCode.Should().Be(HttpStatusCode.OK);

        var home = await Home(client);
        home.Stats.TotalPoints.Should().Be(paper.Questions.Count);
        home.Stats.CurrentStreak.Should().Be(1);
        home.Stats.ActiveToday.Should().BeTrue();
        home.Stats.ExamsTaken.Should().Be(1);
        home.DailyGoal.Answered.Should().Be(paper.Questions.Count);
        home.Week.Should().ContainSingle(d => d.Status == "active");
        home.Resume.Should().BeNull();
        home.RecentExams.Should().ContainSingle().Which.Should().BeEquivalentTo(new { AttemptId = attempt.Id, Correct = paper.Questions.Count, AccuracyPct = 100 });
        home.League.Unlocked.Should().BeTrue();
        home.League.Rank.Should().NotBeNull();
        home.League.Rows.Should().ContainSingle(r => r.IsMe);
        home.Report.ExamsNeeded.Should().Be(2);
    }

    [Fact]
    public async Task Daily_goal_bonus_is_paid_once_and_recording_is_idempotent()
    {
        var (_, auth) = await api.SignInAsync();
        var user = auth.User.Id;

        (await Record(user, "a1", answered: 12, correct: 10)).PointsAwarded.Should().Be(10);
        (await Record(user, "a1", answered: 12, correct: 10)).Should().BeEquivalentTo(new { PointsAwarded = 10, AlreadyRecorded = true });
        (await Record(user, "a2", answered: 10, correct: 4)).PointsAwarded.Should().Be(4 + 5, "the 20th question meets the goal");
        (await Record(user, "a3", answered: 5, correct: 5)).PointsAwarded.Should().Be(5, "the bonus is once a day");

        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProgressDbContext>();
        var stats = await db.UserStats.SingleAsync(s => s.UserPublicId == user);
        stats.TotalPoints.Should().Be(24);
        stats.TotalPoints.Should().Be(await db.PointTransactions.Where(t => t.UserPublicId == user).SumAsync(t => t.Points), "the cache matches the ledger");
        stats.ExamsTaken.Should().Be(3);
    }

    [Fact]
    public async Task Streak_continues_daily_and_resets_after_a_gap()
    {
        var (_, auth) = await api.SignInAsync();
        var user = auth.User.Id;
        await Record(user, "d0", 1, 1, TimeSpan.FromDays(-3));
        await Record(user, "d1", 1, 1, TimeSpan.FromDays(-2));
        await Record(user, "d1b", 1, 0, TimeSpan.FromDays(-2)); // same day counts once
        await Record(user, "d3", 1, 1);                          // yesterday missed, no freezes

        using var scope = api.Services.CreateScope();
        var stats = await scope.ServiceProvider.GetRequiredService<ProgressDbContext>().UserStats.SingleAsync(s => s.UserPublicId == user);
        stats.CurrentStreak.Should().Be(1);
        stats.LongestStreak.Should().Be(2);
    }

    [Fact]
    public void Streak_rules_use_freezes_and_earn_one_per_seven_days()
    {
        var s = new UserStats { UserPublicId = "u_test" };
        var day = new DateOnly(2026, 12, 1);
        for (var i = 0; i < 7; i++) StreakRules.Touch(s, day.AddDays(i), 7, 5);
        s.CurrentStreak.Should().Be(7);
        s.FreezesLeft.Should().Be(1);

        var rows = StreakRules.Touch(s, day.AddDays(8), 7, 5); // one day missed, covered by the freeze
        rows.Select(r => r.Status).Should().Equal("frozen", "active");
        s.CurrentStreak.Should().Be(8);
        s.FreezesLeft.Should().Be(0);

        StreakRules.Current(s, day.AddDays(9)).Should().Be(8);
        StreakRules.Current(s, day.AddDays(10)).Should().Be(0, "a missed day with no freeze ends the streak");
        StreakRules.Touch(s, day.AddDays(8), 7, 5).Should().BeEmpty("the same day twice changes nothing");
    }

    [Fact]
    public async Task Home_needs_a_token()
    {
        (await api.CreateClient().GetAsync("/v1/home")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
