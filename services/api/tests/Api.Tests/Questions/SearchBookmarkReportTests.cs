using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Questions.Application;
using SikkhaMontri.Modules.Questions.Domain;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Api.Tests.Questions;

/// <summary>T2.8 (QB-08 text, QB-09): question search, bookmarks and reports with auto-hold at 3 reporters.</summary>
[Collection(ApiCollection.Name)]
public class SearchBookmarkReportTests(ApiFactory api)
{
    private static string Q(long id) => QuestionsSeed.Questions.Single(q => q.Id == id).PublicId;

    private static async Task<List<QuestionDto>> Search(HttpClient client, string query)
    {
        var res = await client.GetAsync($"/v1/questions/search?{query}");
        res.StatusCode.Should().Be(HttpStatusCode.OK, await res.Content.ReadAsStringAsync());
        return (await res.Content.ReadFromJsonAsync<Envelope<List<QuestionDto>>>())!.Data;
    }

    private static string Enc(string s) => Uri.EscapeDataString(s);

    // ---------- search ----------

    [Fact]
    public async Task Search_matches_bangla_in_body_options_and_stimulus_and_hides_drafts_and_answers()
    {
        var (client, _) = await api.SignInAsync();

        var all = await Search(client, $"q={Enc("ভেক্টর সরণ")}"); // body word + option word, both required
        all.Select(x => x.Id).Should().Contain(Q(1)).And.NotContain(Q(12));
        all.Should().OnlyContain(x => x.Options.All(o => o.IsCorrect == null) && x.Answer == null);

        (await Search(client, $"q={Enc("নদীর প্রস্থ")}")).Select(x => x.Id).Should().BeEquivalentTo([Q(5), Q(6)]); // stimulus text
        (await Search(client, $"q={Enc("২০০")}")).Select(x => x.Id).Should().Contain(Q(5), "Bangla digits match the 200 in the LaTeX");
        (await Search(client, $"q={Enc("৪০ সেকেন্ড")}")).Select(x => x.Id).Should().Contain(Q(5));
        (await Search(client, $"q={Enc("সোডিয়াম")}")).Select(x => x.Id).Should().Equal(Q(12));
        (await Search(client, $"q={Enc("খসড়া প্রশ্ন")}")).Should().BeEmpty("drafts are never searchable");
        (await Search(client, $"q={Enc("ভেক্টর")}&subject=chem")).Should().BeEmpty();
    }

    [Fact]
    public async Task Search_validates_the_query_and_limits_guests()
    {
        var guest = api.CreateClient();
        (await guest.GetAsync($"/v1/questions/search?q={Enc("ক")}")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await guest.GetAsync("/v1/questions/search")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await guest.GetAsync($"/v1/questions/search?q={Enc(new string('ক', 101))}")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await guest.GetAsync($"/v1/questions/search?q={Enc("ভেক্টর")}&cursor=MQ")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var page = await Search(guest, $"q={Enc("ভেক্টর")}");
        page.Should().NotBeEmpty();
        page.Should().OnlyContain(x => x.IsBookmarked == null && x.Explanation == null);
    }

    [Fact]
    public void Normalize_unifies_digits_case_latex_and_spacing()
    {
        QuestionSearchText.Normalize("  $\\vec{A}$  ১০‌  Text ").Should().Be("vec a 10 text");
        QuestionSearchText.Normalize("ড়").Should().Be(QuestionSearchText.Normalize("ড়"));
    }

    // ---------- bookmarks ----------

    [Fact]
    public async Task Bookmark_add_and_remove_are_idempotent_and_show_on_the_question()
    {
        var (client, _) = await api.SignInAsync();
        var url = $"/v1/questions/{Q(2)}/bookmark";

        (await client.PostAsync(url, null)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.PostAsync(url, null)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Get(client, 2)).IsBookmarked.Should().BeTrue();

        (await client.DeleteAsync(url)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.DeleteAsync(url)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Get(client, 2)).IsBookmarked.Should().BeFalse();
    }

    [Fact]
    public async Task Bookmark_needs_sign_in_and_a_published_question()
    {
        (await api.CreateClient().PostAsync($"/v1/questions/{Q(2)}/bookmark", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var (client, _) = await api.SignInAsync();
        (await client.PostAsync($"/v1/questions/{Q(13)}/bookmark", null)).StatusCode.Should().Be(HttpStatusCode.NotFound); // draft
        (await client.PostAsync("/v1/questions/q_missing0/bookmark", null)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static async Task<QuestionDto> Get(HttpClient client, long id) =>
        (await client.GetFromJsonAsync<Envelope<QuestionDto>>($"/v1/questions/{Q(id)}"))!.Data;

    // ---------- reports ----------

    private static Task<HttpResponseMessage> Report(HttpClient client, long id, string? reason, string? note = null) =>
        client.PostAsJsonAsync($"/v1/questions/{Q(id)}/reports", new ReportQuestionRequest(reason, note));

    [Fact]
    public async Task Report_is_created_once_per_student_while_open()
    {
        var (client, auth) = await api.SignInAsync();
        var first = await Report(client, 2, "wrong_answer", "উত্তর গ হবে");
        first.StatusCode.Should().Be(HttpStatusCode.Created, await first.Content.ReadAsStringAsync());
        var dto = (await first.Content.ReadFromJsonAsync<Envelope<QuestionReportDto>>())!.Data;
        dto.Id.Should().StartWith("rp_");
        dto.Status.Should().Be("open");
        dto.QuestionId.Should().Be(Q(2));

        var again = await Report(client, 2, "typo");
        again.StatusCode.Should().Be(HttpStatusCode.OK);
        (await again.Content.ReadFromJsonAsync<Envelope<QuestionReportDto>>())!.Data.Id.Should().Be(dto.Id);

        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QuestionsDbContext>();
        (await db.Reports.CountAsync(r => r.UserPublicId == auth.User.Id)).Should().Be(1);
    }

    [Fact]
    public async Task Report_validates_reason_and_note_and_needs_sign_in()
    {
        (await Report(api.CreateClient(), 2, "typo")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var (client, _) = await api.SignInAsync();
        (await Report(client, 2, null)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await Report(client, 2, "spam")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await Report(client, 2, "other")).StatusCode.Should().Be(HttpStatusCode.BadRequest); // "other" needs a note
        (await Report(client, 2, "typo", new string('ক', 501))).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await Report(client, 13, "typo")).StatusCode.Should().Be(HttpStatusCode.NotFound); // draft
    }

    [Fact]
    public async Task Third_different_reporter_puts_the_question_on_hold()
    {
        async Task<DateTime?> HoldAt()
        {
            using var scope = api.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<QuestionsDbContext>();
            return await db.Questions.Where(q => q.Id == 12).Select(q => q.ReportHoldAt).SingleAsync();
        }

        var (a, _) = await api.SignInAsync();
        var (b, _) = await api.SignInAsync();
        var (c, _) = await api.SignInAsync();
        (await Report(a, 12, "wrong_answer")).StatusCode.Should().Be(HttpStatusCode.Created);
        (await Report(a, 12, "typo")).StatusCode.Should().Be(HttpStatusCode.OK); // the same student twice still counts once
        (await Report(b, 12, "typo")).StatusCode.Should().Be(HttpStatusCode.Created);
        (await HoldAt()).Should().BeNull();

        (await Report(c, 12, "other", "ছবি নেই")).StatusCode.Should().Be(HttpStatusCode.Created);
        (await HoldAt()).Should().NotBeNull();

        // Held questions stay readable; exams (M4) leave them out.
        (await Get(a, 12)).Id.Should().Be(Q(12));
    }
}
