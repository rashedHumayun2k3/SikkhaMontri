using System.Net;
using System.Net.Http.Json;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Exams.Application;
using SikkhaMontri.Modules.Progress.Application;
using SikkhaMontri.Modules.Questions.Application;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Api.Tests.Progress;

/// <summary>T6.2 (GM-05, GM-07): Progress, bookmarks, previous mistakes, exam history and the revision drill.</summary>
[Collection(ApiCollection.Name)]
public class ProgressHistoryTests(ApiFactory api)
{
    private sealed record Page<T>(T Data, PageMeta Meta);
    private sealed record PageMeta(string? NextCursor);

    private static string Paper(long id) => QuestionsSeed.SourcePapers.Single(p => p.Id == id).PublicId;

    /// <summary>Sits paper 1 (physics, 5 MCQs): first answer right, second wrong, rest skipped.</summary>
    private static async Task<(string AttemptId, string WrongQuestion, string WrongOption)> SitPaperAsync(HttpClient client)
    {
        var paperId = Paper(1);
        var paper = (await client.GetFromJsonAsync<Envelope<PaperDetailDto>>($"/v1/papers/{paperId}?includeAnswers=true"))!.Data;
        var key = paper.Questions.ToDictionary(q => q.Question.Id, q => q.Question.Options.Single(o => o.IsCorrect == true).Label);
        var exam = (await (await client.PostAsync($"/v1/exams/from-paper/{paperId}", null)).Content.ReadFromJsonAsync<Envelope<ExamCreatedDto>>())!.Data;
        var attempt = (await (await client.PostAsync($"/v1/exams/{exam.ExamId}/attempts", null)).Content.ReadFromJsonAsync<Envelope<AttemptDto>>())!.Data;
        var ids = attempt.Items.Select(i => i.Question.Id).ToList();
        var wrong = key[ids[1]] == "ka" ? "kha" : "ka";
        var req = new HttpRequestMessage(HttpMethod.Post, $"/v1/attempts/{attempt.Id}/submit")
        {
            Content = JsonContent.Create(new { answers = new[] { new { questionId = ids[0], option = key[ids[0]] }, new { questionId = ids[1], option = wrong } } }),
        };
        req.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
        (await client.SendAsync(req)).StatusCode.Should().Be(HttpStatusCode.OK);
        return (attempt.Id, ids[1], wrong);
    }

    [Fact]
    public async Task Progress_is_locked_until_the_first_exam_then_shows_stats_week_month_subjects_and_badges()
    {
        var (client, _) = await api.SignInAsync();
        var locked = await client.GetAsync("/v1/me/progress");
        locked.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await locked.Content.ReadAsStringAsync()).Should().Contain("not_unlocked");

        await SitPaperAsync(client);
        var p = (await client.GetFromJsonAsync<Envelope<ProgressDto>>("/v1/me/progress"))!.Data;
        p.Stats.ExamsTaken.Should().Be(1);
        p.Stats.TotalPoints.Should().BeGreaterThan(0);
        p.Stats.Rank.Should().BeInRange(1, p.Stats.Students);
        p.Stats.CurrentStreak.Should().Be(1);
        p.Week.Days.Should().HaveCount(7);
        p.Week.Total.Should().Be(p.Stats.TotalPoints);
        p.Week.Start.DayOfWeek.Should().Be(DayOfWeek.Saturday);
        p.Month.ActiveDays.Should().Be(1);
        p.Subjects.Should().ContainSingle(s => s.Code == "phys").Which.Should().BeEquivalentTo(new { Correct = 1, Wrong = 1, Skipped = 3, AccuracyPct = 20 });
        p.Badges.Should().HaveCount(12).And.OnlyContain(b => !b.Earned);

        var lastWeek = (await client.GetFromJsonAsync<Envelope<ProgressDto>>("/v1/me/progress?weekOffset=-1&month=2026-11"))!.Data;
        lastWeek.Week.Total.Should().Be(0);
        lastWeek.Month.Should().BeEquivalentTo(new { Year = 2026, Month = 11, ActiveDays = 0 });

        (await client.GetAsync("/v1/me/progress?weekOffset=1")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.GetAsync("/v1/me/progress?month=2099-01")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await api.CreateClient().GetAsync("/v1/me/progress")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Mistakes_show_the_wrong_answer_and_the_right_one_and_feed_a_revision_drill()
    {
        var (client, _) = await api.SignInAsync();
        (await client.PostAsJsonAsync("/v1/exams/revision", new { })).StatusCode.Should().Be(HttpStatusCode.BadRequest, "no mistakes yet");

        var (_, wrongQ, wrongOption) = await SitPaperAsync(client);
        var page = (await client.GetFromJsonAsync<Envelope<MistakesDto>>("/v1/me/mistakes"))!.Data;
        page.Total.Should().Be(1);
        page.Subjects.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Code = "phys", Count = 1 });
        var item = page.Items.Should().ContainSingle().Subject;
        item.Question.Id.Should().Be(wrongQ);
        item.Selected.Should().Be(wrongOption);
        item.WrongCount.Should().Be(1);
        item.Question.Options.Should().Contain(o => o.IsCorrect == true);

        (await client.GetFromJsonAsync<Envelope<MistakesDto>>("/v1/me/mistakes?subject=chem"))!.Data.Items.Should().BeEmpty();

        var res = await client.PostAsJsonAsync("/v1/exams/revision", new { subject = "phys" });
        res.StatusCode.Should().Be(HttpStatusCode.Created);
        var exam = (await res.Content.ReadFromJsonAsync<Envelope<ExamCreatedDto>>())!.Data;
        exam.Should().BeEquivalentTo(new { Kind = "quick_practice", QuestionCount = 1 });
        (await client.PostAsync($"/v1/exams/{exam.ExamId}/attempts", null)).StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Attempts_and_bookmarks_list_newest_first_with_subject_chips_and_paging()
    {
        var (client, _) = await api.SignInAsync();
        var (attemptId, wrongQ, _) = await SitPaperAsync(client);
        var attempts = (await client.GetFromJsonAsync<Envelope<MyAttemptsDto>>("/v1/me/attempts"))!.Data;
        attempts.Total.Should().Be(1);
        var item = attempts.Items.Should().ContainSingle().Subject;
        item.Attempt.AttemptId.Should().Be(attemptId);
        item.Subjects.Should().ContainSingle(s => s.Code == "phys").Which.Count.Should().Be(5, "paper 1 has 5 questions");
        item.Chapters.Should().NotBeEmpty().And.OnlyContain(c => c.Count > 0);
        item.Chapters.Sum(c => c.Count).Should().Be(5);
        attempts.Subjects.Should().ContainSingle(s => s.Code == "phys");
        (await client.GetFromJsonAsync<Envelope<MyAttemptsDto>>("/v1/me/attempts?kind=source_paper"))!.Data.Total.Should().Be(1);
        (await client.GetFromJsonAsync<Envelope<MyAttemptsDto>>("/v1/me/attempts?kind=mock"))!.Data.Total.Should().Be(0);
        (await client.GetAsync("/v1/me/attempts?kind=weekly")).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // Two bookmarks, one page of 1 each.
        var other = QuestionsSeed.Questions.First(q => q.Status == "published" && q.SubjectId == QuestionsSeed.Chem).PublicId;
        (await client.PostAsync($"/v1/questions/{wrongQ}/bookmark", null)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.PostAsync($"/v1/questions/{other}/bookmark", null)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        var first = (await client.GetFromJsonAsync<Page<BookmarksDto>>("/v1/me/bookmarks?limit=1"))!;
        first.Data.Total.Should().Be(2);
        first.Data.Subjects.Should().HaveCount(2);
        first.Data.Items.Single().Question.Id.Should().Be(other, "newest first");
        first.Data.Items.Single().Question.Options.Should().Contain(o => o.IsCorrect == true);
        var second = (await client.GetFromJsonAsync<Page<BookmarksDto>>($"/v1/me/bookmarks?limit=1&cursor={first.Meta.NextCursor}"))!;
        second.Data.Items.Single().Question.Id.Should().Be(wrongQ);
        second.Meta.NextCursor.Should().BeNull();

        (await client.GetFromJsonAsync<Envelope<BookmarksDto>>("/v1/me/bookmarks?subject=chem"))!.Data.Items.Should().ContainSingle();
        (await client.GetAsync("/v1/me/bookmarks?limit=0")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.GetAsync("/v1/me/attempts?subject=nope")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await api.CreateClient().GetAsync("/v1/me/mistakes")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task English_requests_get_english_names_headings_and_exam_titles()
    {
        var (client, _) = await api.SignInAsync();
        await SitPaperAsync(client);
        var made = await client.PostAsJsonAsync("/v1/exams/revision", new { }); // made while the app is in Bangla
        made.StatusCode.Should().Be(HttpStatusCode.Created);
        var revisionExam = (await made.Content.ReadFromJsonAsync<Envelope<ExamCreatedDto>>())!.Data;
        revisionExam.Title.Should().Be("ভুলগুলোর রিভিশন");
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("en");

        var progress = (await client.GetFromJsonAsync<Envelope<ProgressDto>>("/v1/me/progress"))!.Data;
        var phys = progress.Subjects.Single(s => s.Code == "phys");
        phys.NameEn.Should().NotBeNullOrWhiteSpace().And.NotBe(phys.NameBn);

        var attempts = (await client.GetFromJsonAsync<Envelope<MyAttemptsDto>>("/v1/me/attempts"))!.Data;
        attempts.Subjects.Single().NameEn.Should().Be(phys.NameEn);
        attempts.Items.Single().Attempt.Heading.Should().MatchRegex("^[ -~]+$", "the heading is in English");

        var revision = await client.PostAsJsonAsync("/v1/exams/revision", new { });
        revision.StatusCode.Should().Be(HttpStatusCode.Created);
        (await revision.Content.ReadAsStringAsync()).Should().Contain("Mistakes revision");

        // The exam made in Bangla reads in English now.
        var attempt = (await (await client.PostAsync($"/v1/exams/{revisionExam.ExamId}/attempts", null)).Content.ReadFromJsonAsync<Envelope<AttemptDto>>())!.Data;
        attempt.Exam.Title.Should().Be("Mistakes revision");
    }
}
