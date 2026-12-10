using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Exams.Application;
using SikkhaMontri.Modules.Exams.Infrastructure;
using SikkhaMontri.Modules.Questions.Application;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Api.Tests.Exams;

/// <summary>T4.2 and T4.3 (EX-05, EX-06): sittings with a server deadline, saving, submit, scoring, rank and stats.</summary>
[Collection(ApiCollection.Name)]
public class AttemptTests(ApiFactory api)
{
    private static string Paper(long id) => QuestionsSeed.SourcePapers.Single(p => p.Id == id).PublicId;

    /// <summary>Correct option per question public id, from the paper read with answers.</summary>
    private static async Task<Dictionary<string, string>> Key(HttpClient client, string paperId)
    {
        var paper = (await client.GetFromJsonAsync<Envelope<PaperDetailDto>>($"/v1/papers/{paperId}?includeAnswers=true"))!.Data;
        return paper.Questions.ToDictionary(q => q.Question.Id, q => q.Question.Options.Single(o => o.IsCorrect == true).Label);
    }

    private static string Wrong(string correct) => correct == "ka" ? "kha" : "ka";

    private static async Task<AttemptDto> Start(HttpClient client, string paperId, HttpStatusCode expected = HttpStatusCode.Created)
    {
        var exam = (await (await client.PostAsync($"/v1/exams/from-paper/{paperId}", null)).Content.ReadFromJsonAsync<Envelope<ExamCreatedDto>>())!.Data;
        var res = await client.PostAsync($"/v1/exams/{exam.ExamId}/attempts", null);
        res.StatusCode.Should().Be(expected, await res.Content.ReadAsStringAsync());
        return (await res.Content.ReadFromJsonAsync<Envelope<AttemptDto>>())!.Data;
    }

    private static Task<HttpResponseMessage> Save(HttpClient client, string attemptId, params (string Q, string? Option)[] answers) =>
        client.PutAsJsonAsync($"/v1/attempts/{attemptId}/answers", new { answers = answers.Select(a => new { questionId = a.Q, option = a.Option }) });

    private static async Task<AttemptResultDto> Submit(HttpClient client, string attemptId, string? key = null, object? body = null)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, $"/v1/attempts/{attemptId}/submit") { Content = JsonContent.Create(body ?? new { }) };
        req.Headers.Add("Idempotency-Key", key ?? Guid.NewGuid().ToString("N"));
        var res = await client.SendAsync(req);
        res.StatusCode.Should().Be(HttpStatusCode.OK, await res.Content.ReadAsStringAsync());
        return (await res.Content.ReadFromJsonAsync<Envelope<AttemptResultDto>>())!.Data;
    }

    [Fact]
    public async Task Sitting_hides_answers_saves_and_scores_with_review_and_topics()
    {
        var (client, _) = await api.SignInAsync();
        var paper = Paper(1); // board MCQ, 5 questions, 25 minutes, no negative marking
        var key = await Key(client, paper);
        var attempt = await Start(client, paper);

        attempt.Status.Should().Be("in_progress");
        attempt.Items.Should().HaveCount(5);
        attempt.Items.SelectMany(i => i.Question.Options).Should().OnlyContain(o => o.IsCorrect == null);
        attempt.DeadlineAt.Should().BeCloseTo(attempt.StartedAt.AddMinutes(25), TimeSpan.FromSeconds(1));

        var ids = attempt.Items.Select(i => i.Question.Id).ToList();
        (await Save(client, attempt.Id, (ids[0], key[ids[0]]), (ids[1], Wrong(key[ids[1]])), (ids[2], "ga"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await Save(client, attempt.Id, (ids[2], null))).StatusCode.Should().Be(HttpStatusCode.OK); // cleared again

        var again = (await client.GetFromJsonAsync<Envelope<AttemptDto>>($"/v1/attempts/{attempt.Id}"))!.Data;
        again.Answers.Should().HaveCount(2);

        // Final answer arrives with submit.
        var result = await Submit(client, attempt.Id, body: new { answers = new[] { new { questionId = ids[3], option = key[ids[3]] } } });
        result.Correct.Should().Be(2);
        result.Wrong.Should().Be(1);
        result.Skipped.Should().Be(2);
        result.Score.Should().Be(2);
        result.TotalMarks.Should().Be(5);
        result.AccuracyPct.Should().Be(40);
        result.PointsAwarded.Should().Be(2);
        result.Rank.Should().NotBeNull();
        result.Review.Should().HaveCount(5);
        result.Review.Single(r => r.Question.Id == ids[1]).IsCorrect.Should().BeFalse();
        result.Review.SelectMany(r => r.Question.Options).Should().Contain(o => o.IsCorrect == true);
        result.Topics.Sum(t => t.Total).Should().Be(5);

        (await client.GetFromJsonAsync<Envelope<AttemptDto>>($"/v1/attempts/{attempt.Id}"))!.Data.Status.Should().Be("submitted");
        (await Save(client, attempt.Id, (ids[4], "ka"))).StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Negative_marking_takes_a_quarter_per_wrong_and_never_goes_below_zero()
    {
        var (a, _) = await api.SignInAsync();
        var paper = Paper(2); // BUET MCQ, 2 questions, negative marking
        var key = await Key(a, paper);

        var first = await Start(a, paper);
        var ids = first.Items.Select(i => i.Question.Id).ToList();
        await Save(a, first.Id, (ids[0], key[ids[0]]), (ids[1], Wrong(key[ids[1]])));
        (await Submit(a, first.Id)).Score.Should().Be(0.75m);

        var (b, _) = await api.SignInAsync();
        var second = await Start(b, paper);
        await Save(b, second.Id, (ids[0], Wrong(key[ids[0]])), (ids[1], Wrong(key[ids[1]])));
        var zero = await Submit(b, second.Id);
        zero.Score.Should().Be(0);
        zero.Rank.Should().BeGreaterThan(1, "a's 0.75 ranks above b's 0");
    }

    [Fact]
    public async Task Resume_keeps_the_deadline_and_late_answers_are_attempt_closed_then_auto_submitted()
    {
        var (client, _) = await api.SignInAsync();
        var paper = Paper(6);
        var started = await Start(client, paper);
        var resumed = await Start(client, paper, HttpStatusCode.OK);
        resumed.Id.Should().Be(started.Id);
        resumed.DeadlineAt.Should().Be(started.DeadlineAt);

        try
        {
            api.Clock.Offset = TimeSpan.FromMinutes(26);
            var late = await Save(client, started.Id, (started.Items[0].Question.Id, "ka"));
            late.StatusCode.Should().Be(HttpStatusCode.Conflict);
            (await late.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("attempt_closed");

            var result = (await client.GetFromJsonAsync<Envelope<AttemptResultDto>>($"/v1/attempts/{started.Id}/result"))!.Data;
            result.AutoSubmitted.Should().BeTrue();
            result.Skipped.Should().Be(started.Items.Count);
            result.TimeTakenSec.Should().Be(25 * 60, "time is capped at the deadline");

            // Starting again after time-up opens a new sitting.
            (await Start(client, paper)).Id.Should().NotBe(started.Id);
        }
        finally { api.Clock.Offset = TimeSpan.Zero; }
    }

    [Fact]
    public async Task Submit_is_idempotent_and_repeats_inside_seven_days_earn_no_points()
    {
        var (client, _) = await api.SignInAsync();
        var paper = Paper(7);
        var key = await Key(client, paper);

        var first = await Start(client, paper);
        await Save(client, first.Id, first.Items.Select(i => (i.Question.Id, (string?)key[i.Question.Id])).ToArray());
        var result = await Submit(client, first.Id, "k1");
        result.PointsAwarded.Should().Be(first.Items.Count);
        (await Submit(client, first.Id, "k2")).PointsAwarded.Should().Be(result.PointsAwarded, "a closed attempt just returns its result");

        var second = await Start(client, paper);
        await Save(client, second.Id, second.Items.Select(i => (i.Question.Id, (string?)key[i.Question.Id])).ToArray());
        var repeat = await Submit(client, second.Id);
        repeat.Correct.Should().Be(second.Items.Count);
        repeat.PointsAwarded.Should().Be(0);
        repeat.Rank.Should().BeNull("only the first attempt is ranked");
    }

    [Fact]
    public async Task Stats_mark_mistakes_and_topic_and_subject_progress()
    {
        var (client, auth) = await api.SignInAsync();
        var paper = Paper(1);
        var key = await Key(client, paper);
        var attempt = await Start(client, paper);
        var ids = attempt.Items.Select(i => i.Question.Id).ToList();
        await Save(client, attempt.Id, (ids[0], key[ids[0]]), (ids[1], Wrong(key[ids[1]])));
        await Submit(client, attempt.Id);

        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ExamsDbContext>();
        var user = auth.User.Id;
        var stats = await db.QuestionStats.Where(s => s.UserPublicId == user).ToListAsync();
        stats.Should().HaveCount(2);
        stats.Count(s => s.IsMistake).Should().Be(1);
        (await db.SubjectStats.SingleAsync(s => s.UserPublicId == user)).Should().BeEquivalentTo(new { Correct = 1, Wrong = 1, Skipped = 3 });
        (await db.TopicProgress.Where(t => t.UserPublicId == user).SumAsync(t => t.Attempted)).Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public async Task Validation_ownership_and_auth()
    {
        var (owner, _) = await api.SignInAsync();
        var (other, _) = await api.SignInAsync();
        var attempt = await Start(owner, Paper(8));
        var q = attempt.Items[0].Question.Id;

        (await Save(owner, attempt.Id, (q, "x"))).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await Save(owner, attempt.Id, ("q_nope", "ka"))).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await owner.PostAsJsonAsync($"/v1/attempts/{attempt.Id}/submit", new { })).StatusCode.Should().Be(HttpStatusCode.BadRequest, "Idempotency-Key is required");
        (await owner.GetAsync($"/v1/attempts/{attempt.Id}/result")).StatusCode.Should().Be(HttpStatusCode.Conflict, "not submitted yet");

        (await other.GetAsync($"/v1/attempts/{attempt.Id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await Save(other, attempt.Id, (q, "ka"))).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await api.CreateClient().GetAsync($"/v1/attempts/{attempt.Id}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // Someone else's mock is not startable.
        var req = new HttpRequestMessage(HttpMethod.Post, "/v1/exams/practice") { Content = JsonContent.Create(new { chapter = "phys_1_2" }) };
        var mine = (await (await owner.SendAsync(req)).Content.ReadFromJsonAsync<Envelope<ExamCreatedDto>>())!.Data;
        (await other.PostAsync($"/v1/exams/{mine.ExamId}/attempts", null)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await owner.PostAsync($"/v1/exams/{mine.ExamId}/attempts", null)).StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Auto_submit_job_closes_expired_attempts()
    {
        var (client, _) = await api.SignInAsync();
        var attempt = await Start(client, Paper(9));
        try
        {
            api.Clock.Offset = TimeSpan.FromMinutes(61);
            using var scope = api.Services.CreateScope();
            (await scope.ServiceProvider.GetRequiredService<AutoSubmitExpiredAttempts>().RunAsync(CancellationToken.None)).Should().BeGreaterThan(0);
            var db = scope.ServiceProvider.GetRequiredService<ExamsDbContext>();
            (await db.Attempts.SingleAsync(a => a.PublicId == attempt.Id)).Should().BeEquivalentTo(new { Status = "submitted", AutoSubmitted = true });
        }
        finally { api.Clock.Offset = TimeSpan.Zero; }
    }

    [Fact]
    public async Task Practice_gives_instant_feedback_locks_answers_and_feeds_topic_progress()
    {
        var (client, _) = await api.SignInAsync();
        var req = new HttpRequestMessage(HttpMethod.Post, "/v1/exams/practice") { Content = JsonContent.Create(new { chapter = "phys_1_2" }) };
        var exam = (await (await client.SendAsync(req)).Content.ReadFromJsonAsync<Envelope<ExamCreatedDto>>())!.Data;
        var attempt = (await (await client.PostAsync($"/v1/exams/{exam.ExamId}/attempts", null)).Content.ReadFromJsonAsync<Envelope<AttemptDto>>())!.Data;
        attempt.DeadlineAt.Should().BeNull("practice is untimed");
        var q = attempt.Items[0].Question.Id;

        var first = (await (await Save(client, attempt.Id, (q, "ka"))).Content.ReadFromJsonAsync<Envelope<SaveAnswersResult>>())!.Data;
        var fb = first.Feedback.Should().ContainSingle().Subject;
        fb.Selected.Should().Be("ka");
        fb.CorrectOptions.Should().NotBeEmpty();
        fb.IsCorrect.Should().Be(fb.CorrectOptions.Contains("ka"));

        // A checked practice answer cannot be changed.
        var second = (await (await Save(client, attempt.Id, (q, "gha"), (q, null))).Content.ReadFromJsonAsync<Envelope<SaveAnswersResult>>())!.Data;
        second.Feedback!.Single().Selected.Should().Be("ka");

        // On resume only the answered question shows its answer.
        var again = (await client.GetFromJsonAsync<Envelope<AttemptDto>>($"/v1/attempts/{attempt.Id}"))!.Data;
        again.Items[0].Question.Options.Should().Contain(o => o.IsCorrect == true);
        again.Items.Skip(1).SelectMany(i => i.Question.Options).Should().OnlyContain(o => o.IsCorrect == null);

        await Submit(client, attempt.Id);
        var progress = (await client.GetFromJsonAsync<Envelope<PracticeProgressDto>>("/v1/practice/progress?chapter=phys_1_2"))!.Data;
        progress.MasteredPct.Should().Be(80);
        progress.DrillSize.Should().Be(10);
        progress.Topics.Should().ContainSingle();
        progress.Topics[0].Should().BeEquivalentTo(new { Chapter = "phys_1_2", Attempted = 1, Correct = fb.IsCorrect ? 1 : 0, ProgressPct = fb.IsCorrect ? 10 : 0 });
        progress.Topics[0].Topic.Should().StartWith("t_");

        (await client.GetAsync("/v1/practice/progress")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.GetAsync("/v1/practice/progress?chapter=nope")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await api.CreateClient().GetAsync("/v1/practice/progress?chapter=phys_1_2")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
