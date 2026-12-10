using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Catalogue.Application;
using SikkhaMontri.Modules.Exams.Application;
using SikkhaMontri.Modules.Exams.Infrastructure;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Api.Tests.Exams;

/// <summary>T4.1 (EX-01, EX-02, EX-05): mock builder, quick practice and past papers as exams.</summary>
[Collection(ApiCollection.Name)]
public class CreateExamTests(ApiFactory api)
{
    private static object Mock(int count = 5, bool negative = true, string chapter = "phys_1_2", string type = "mcq") => new
    {
        scopes = new[] { new { chapter } }, standards = new[] { "academic" }, questionType = type, questionCount = count,
        durationMin = 10, negativeMarking = negative,
    };

    private static async Task<HttpResponseMessage> PostMock(HttpClient client, object body, string? key = null)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/v1/exams/mock") { Content = JsonContent.Create(body) };
        req.Headers.Add("Idempotency-Key", key ?? Guid.NewGuid().ToString("N"));
        return await client.SendAsync(req);
    }

    private static async Task<ExamCreatedDto> Read(HttpResponseMessage res, HttpStatusCode expected)
    {
        res.StatusCode.Should().Be(expected, await res.Content.ReadAsStringAsync());
        return (await res.Content.ReadFromJsonAsync<Envelope<ExamCreatedDto>>())!.Data;
    }

    private async Task<List<long>> QuestionIds(string examId)
    {
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ExamsDbContext>();
        return await db.Exams.Where(e => e.PublicId == examId).SelectMany(e => e.Questions).OrderBy(q => q.Position).Select(q => q.QuestionId).ToListAsync();
    }

    // ---------- mock ----------

    [Fact]
    public async Task Mock_builds_an_exam_from_published_questions_with_negative_marking()
    {
        var (client, _) = await api.SignInAsync();
        var exam = await Read(await PostMock(client, Mock()), HttpStatusCode.Created);

        exam.ExamId.Should().StartWith("ex_");
        exam.Kind.Should().Be("mock");
        exam.QuestionCount.Should().BeInRange(1, 5);
        exam.TotalMarks.Should().Be(exam.QuestionCount);
        exam.DurationMin.Should().Be(10);
        exam.NegativeMarking.Should().BeTrue();
        exam.NegativeMarkValue.Should().Be(0.25m);
        exam.MocksLeftToday.Should().Be(2);
        exam.Title.Should().Contain("পদার্থবিজ্ঞান");

        var ids = await QuestionIds(exam.ExamId);
        ids.Should().OnlyHaveUniqueItems().And.HaveCount(exam.QuestionCount);
        ids.Should().NotContain(QuestionsSeed.Questions.Where(q => q.Status != "published").Select(q => q.Id));
    }

    [Fact]
    public async Task Mock_replays_the_same_key_and_rejects_a_different_body()
    {
        var (client, _) = await api.SignInAsync();
        var key = Guid.NewGuid().ToString("N");
        var first = await Read(await PostMock(client, Mock(), key), HttpStatusCode.Created);
        var again = await Read(await PostMock(client, Mock(), key), HttpStatusCode.OK);
        again.ExamId.Should().Be(first.ExamId);
        again.MocksLeftToday.Should().Be(2, "a replay does not use another mock");

        var conflict = await PostMock(client, Mock(count: 6), key);
        conflict.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await conflict.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("duplicate_request");
    }

    [Fact]
    public async Task Fourth_mock_in_a_dhaka_day_is_limit_reached_and_resets_next_day()
    {
        var (client, _) = await api.SignInAsync();
        for (var i = 0; i < 3; i++) await Read(await PostMock(client, Mock()), HttpStatusCode.Created);

        var fourth = await PostMock(client, Mock());
        fourth.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        (await fourth.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("limit_reached");

        try
        {
            api.Clock.Offset = TimeSpan.FromDays(1);
            (await Read(await PostMock(client, Mock()), HttpStatusCode.Created)).MocksLeftToday.Should().Be(2);
        }
        finally { api.Clock.Offset = TimeSpan.Zero; }
    }

    [Fact]
    public async Task Mock_validates_input_and_needs_a_key_and_a_token()
    {
        var (client, _) = await api.SignInAsync();

        var noKey = await client.PostAsJsonAsync("/v1/exams/mock", Mock());
        noKey.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await PostMock(client, Mock(count: 4))).StatusCode.Should().Be(HttpStatusCode.BadRequest, "MCQ mocks need 5 to 100 questions");
        (await PostMock(client, Mock(count: 11, type: "cq"))).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await PostMock(client, Mock(type: "essay"))).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await PostMock(client, Mock(chapter: "nope"))).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await PostMock(client, new { scopes = Array.Empty<object>() })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await PostMock(client, Mock(chapter: "phys_2_1"))).StatusCode.Should().Be(HttpStatusCode.BadRequest, "no questions there yet");

        (await PostMock(api.CreateClient(), Mock())).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Cq_mock_has_no_negative_marking()
    {
        var (client, _) = await api.SignInAsync();
        var exam = await Read(await PostMock(client, Mock(count: 1, type: "cq")), HttpStatusCode.Created);
        exam.NegativeMarking.Should().BeFalse();
        exam.NegativeMarkValue.Should().Be(0);
        exam.TotalMarks.Should().BeGreaterThan(1, "a CQ carries its full marks");
    }

    // ---------- quick practice ----------

    [Fact]
    public async Task Practice_takes_up_to_ten_mcqs_from_a_chapter_and_skips_held_questions()
    {
        var (client, _) = await api.SignInAsync();
        long held = QuestionsSeed.Questions.First(q => q.ChapterId == QuestionsSeed.ChVectors && q.Type == "mcq" && q.Status == "published").Id;
        await SetHold(held, DateTime.UtcNow);
        try
        {
            var res = await client.PostAsJsonAsync("/v1/exams/practice", new { chapter = "phys_1_2" });
            var exam = await Read(res, HttpStatusCode.Created);
            exam.Kind.Should().Be("quick_practice");
            exam.DurationMin.Should().BeNull();
            exam.NegativeMarking.Should().BeFalse();
            exam.QuestionCount.Should().BeInRange(1, 10);
            exam.Title.Should().StartWith("দ্রুত প্র্যাকটিস");
            (await QuestionIds(exam.ExamId)).Should().NotContain(held);
        }
        finally { await SetHold(held, null); }
    }

    [Fact]
    public async Task Practice_by_topic_and_validation()
    {
        var (client, _) = await api.SignInAsync();
        var tree = (await client.GetFromJsonAsync<Envelope<SubjectTreeResponse>>("/v1/catalog/subjects/phys/tree"))!.Data;
        var dot = tree.Papers[0].Chapters[1].Topics.Single(t => t.NameBn == "ডট গুণন");

        var exam = await Read(await client.PostAsJsonAsync("/v1/exams/practice", new { topic = dot.Id }), HttpStatusCode.Created);
        exam.Title.Should().Contain("ডট গুণন");

        (await client.PostAsJsonAsync("/v1/exams/practice", new { })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.PostAsJsonAsync("/v1/exams/practice", new { topic = "t_nope" })).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await api.CreateClient().PostAsJsonAsync("/v1/exams/practice", new { chapter = "phys_1_2" })).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ---------- past paper ----------

    [Fact]
    public async Task Paper_exam_is_shared_and_keeps_paper_order_marks_and_time()
    {
        var (a, _) = await api.SignInAsync();
        var (b, _) = await api.SignInAsync();
        var buet = QuestionsSeed.SourcePapers.Single(p => p.Id == 2).PublicId;

        var first = await Read(await a.PostAsync($"/v1/exams/from-paper/{buet}", null), HttpStatusCode.OK);
        var second = await Read(await b.PostAsync($"/v1/exams/from-paper/{buet}", null), HttpStatusCode.OK);
        second.ExamId.Should().Be(first.ExamId);
        first.Kind.Should().Be("source_paper");
        first.DurationMin.Should().Be(60);
        first.NegativeMarking.Should().BeTrue("admission MCQ papers have negative marking");
        (await QuestionIds(first.ExamId)).Should().Equal(2, 11);

        var board = QuestionsSeed.SourcePapers.Single(p => p.Id == 1).PublicId;
        (await Read(await a.PostAsync($"/v1/exams/from-paper/{board}", null), HttpStatusCode.OK)).NegativeMarking.Should().BeFalse();
    }

    [Fact]
    public async Task Draft_or_unknown_paper_is_404_and_guests_are_401()
    {
        var (client, _) = await api.SignInAsync();
        var draft = QuestionsSeed.SourcePapers.Single(p => p.Id == 5).PublicId;
        (await client.PostAsync($"/v1/exams/from-paper/{draft}", null)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await client.PostAsync("/v1/exams/from-paper/sp_nope", null)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await api.CreateClient().PostAsync($"/v1/exams/from-paper/{draft}", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task SetHold(long questionId, DateTime? at)
    {
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QuestionsDbContext>();
        await db.Questions.Where(q => q.Id == questionId).ExecuteUpdateAsync(s => s.SetProperty(q => q.ReportHoldAt, at));
    }
}
