using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Catalogue.Application;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Questions.Application;
using SikkhaMontri.Modules.Questions.Domain;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Api.Tests.Questions;

/// <summary>T2.3 (QB-04, QB-05): question model and read API over the sample seed.</summary>
[Collection(ApiCollection.Name)]
public class QuestionBankTests(ApiFactory api)
{
    private sealed record Page<T>(T Data, PageMeta Meta);
    private sealed record PageMeta(string? NextCursor);

    private async Task<List<QuestionDto>> List(HttpClient client, string query) =>
        (await client.GetFromJsonAsync<Page<List<QuestionDto>>>($"/v1/questions?{query}"))!.Data;

    [Fact]
    public async Task Seed_points_at_the_right_catalogue_rows_and_is_valid()
    {
        using var scope = api.Services.CreateScope();
        var catalogue = scope.ServiceProvider.GetRequiredService<ICatalogueApi>();
        (await catalogue.ResolveChapterAsync("phys_1_2"))!.Id.Should().Be(2);
        (await catalogue.ResolveChapterAsync("phys_1_3"))!.Id.Should().Be(3);
        (await catalogue.ResolveChapterAsync("chem_1_2"))!.Id.Should().Be(23);
        (await catalogue.ResolvePaperAsync("chem_1"))!.Id.Should().Be(3);
        (await catalogue.ResolveStandardAsync("engineering"))!.Id.Should().Be(3);
        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(Topics: [1, 2, 8, 9, 10, 14, 18, 21], Institutions: [1, 21]));
        names.Topics[9].NameBn.Should().Be("ডট গুণন");
        names.Topics[14].NameBn.Should().Be("পড়ন্ত বস্তু");
        names.Topics[18].NameBn.Should().Be("কোয়ান্টাম সংখ্যা ও অরবিটাল");
        names.Topics[21].NameBn.Should().Be("শিখা পরীক্ষা");
        names.Institutions[1].ShortName.Should().Be("বুয়েট");
        names.Institutions[21].NameBn.Should().Be("ঢাকা বোর্ড");

        var db = scope.ServiceProvider.GetRequiredService<QuestionsDbContext>();
        var questions = await db.Questions.Include(q => q.Versions).ToListAsync();
        foreach (var q in questions)
            foreach (var v in q.Versions)
                QuestionContentRules.Check(q.Type, QuestionContent.FromJson(v.BodyJson)).Should().BeEmpty($"question {q.Id} v{v.VersionNo}");
    }

    [Fact]
    public async Task All_six_types_come_back_with_their_parts()
    {
        var (client, _) = await api.SignInAsync();
        var all = await List(client, "subject=phys&includeAnswers=true&limit=50");
        all.Select(q => q.Type).Distinct().Should().BeEquivalentTo(QuestionTypes.All);

        var mcq = all.First(q => q.Type == "mcq");
        mcq.Options.Select(o => o.Label).Should().Equal("ka", "kha", "ga", "gha");
        mcq.Options.Count(o => o.IsCorrect == true).Should().Be(1);

        var statement = all.Single(q => q.Type == "mcq_statement");
        statement.Statements.Select(s => s.Numeral).Should().Equal("i", "ii", "iii");
        statement.Options.Single(o => o.IsCorrect == true).Label.Should().Be("kha");

        var cq = all.First(q => q.Type == "cq");
        cq.CqParts.Select(p => p.Part).Should().Equal("ka", "kha", "ga", "gha");
        cq.CqParts.Select(p => p.Kind).Should().Equal("knowledge", "comprehension", "application", "higher");
        cq.CqParts.Should().OnlyContain(p => p.Answer != null);
        cq.Options.Should().BeEmpty();

        all.Single(q => q.Type == "written").Answer.Should().Contain("20");
        all.Single(q => q.Type == "knowledge").Answer.Should().NotBeNullOrEmpty();
        all.Single(q => q.Type == "comprehension").Answer.Should().NotBeNullOrEmpty();
        all.Should().OnlyContain(q => q.Id.StartsWith("q_") && q.Subject.Id == "phys");
    }

    [Fact]
    public async Task Answers_never_leak_unless_asked()
    {
        var (client, _) = await api.SignInAsync();
        var all = await List(client, "subject=phys&limit=50");
        all.SelectMany(q => q.Options).Should().OnlyContain(o => o.IsCorrect == null);
        all.SelectMany(q => q.CqParts).Should().OnlyContain(p => p.Answer == null);
        all.Should().OnlyContain(q => q.Answer == null);

        var id = all.First(q => q.Type == "mcq").Id;
        (await client.GetFromJsonAsync<Envelope<QuestionDto>>($"/v1/questions/{id}"))!.Data.Options.Should().OnlyContain(o => o.IsCorrect == null);
        (await client.GetFromJsonAsync<Envelope<QuestionDto>>($"/v1/questions/{id}?includeAnswers=true"))!.Data.Options
            .Should().ContainSingle(o => o.IsCorrect == true);
    }

    [Fact]
    public async Task Students_see_only_published_versions()
    {
        var (client, _) = await api.SignInAsync();
        var vectors = await List(client, "chapter=phys_1_2&limit=50");
        vectors.Should().HaveCount(42); // question 13 is a draft
        vectors.Should().NotContain(q => q.Body.Contains("খসড়া"));

        var first = vectors.Single(q => q.Body == "নিচের কোনটি ভেক্টর রাশি?");
        first.Version.Should().Be(1); // version 2 is a newer draft

        var draftId = QuestionsSeed.Questions.Single(q => q.Id == 13).PublicId;
        (await client.GetAsync($"/v1/questions/{draftId}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Filters_by_topic_standard_type_and_difficulty()
    {
        var (client, _) = await api.SignInAsync();
        var tree = (await client.GetFromJsonAsync<Envelope<SubjectTreeResponse>>("/v1/catalog/subjects/phys/tree"))!.Data;
        var riverBoat = tree.Papers[0].Chapters[1].Topics.Single(t => t.NameBn == "নদী-নৌকা সমস্যা");

        var set = await List(client, $"topic={riverBoat.Id}");
        set.Should().HaveCount(2).And.OnlyContain(q => q.Stimulus != null && q.Topic!.Id == riverBoat.Id);
        set.Select(q => q.Stimulus!.Id).Distinct().Should().ContainSingle();
        set.Select(q => q.StimulusOrder).Should().Equal(1, 2);

        (await List(client, "subject=phys&standard=engineering&limit=50")).Should().HaveCount(13)
            .And.OnlyContain(q => q.Standards.Contains("engineering"));
        (await List(client, "chapter=phys_1_2&type=mcq_statement")).Should().ContainSingle();
        (await List(client, "subject=phys&difficulty=1&limit=50")).Should().OnlyContain(q => q.Difficulty == 1);
        (await List(client, "subject=chem&standard=medical")).Should().HaveCount(3);
    }

    [Fact]
    public async Task Source_tags_name_the_papers_a_question_appeared_in()
    {
        var (client, _) = await api.SignInAsync();
        // The first sample question on each topic (later sample questions sit in no paper).
        static string First(long topic) => QuestionsSeed.Questions.Where(q => q.TopicId == topic).MinBy(q => q.Id)!.PublicId;
        var dot = (await List(client, "chapter=phys_1_2&limit=50")).Single(q => q.Id == First(QuestionsSeed.TDot));
        dot.Sources.Select(s => s.Label).Should().Equal("বুয়েট ২৪-২৫"); // its unpublished 2024 paper is not a source tag
        var flame = (await List(client, "chapter=chem_1_2&limit=50")).Single(q => q.Id == First(QuestionsSeed.TFlame));
        flame.Sources.Select(s => s.Label).Should().Equal("রাজশাহী ২০২৫");
        var solubility = (await List(client, "chapter=chem_1_2&limit=50")).Single(q => q.Id == First(QuestionsSeed.TSolubility));
        solubility.Sources.Should().BeEmpty(); // in no paper
    }

    [Fact]
    public async Task Signed_in_students_page_with_a_cursor()
    {
        var (client, _) = await api.SignInAsync();
        var ids = new List<string>();
        string? cursor = null;
        var pages = 0;
        do
        {
            var page = (await client.GetFromJsonAsync<Page<List<QuestionDto>>>(
                "/v1/questions?chapter=phys_1_2&limit=4" + (cursor is null ? "" : $"&cursor={cursor}")))!;
            ids.AddRange(page.Data.Select(q => q.Id));
            cursor = page.Meta.NextCursor;
            pages++;
        } while (cursor is not null);
        pages.Should().Be(11);
        ids.Should().HaveCount(42).And.OnlyHaveUniqueItems();
    }

    [Fact]
    public async Task Guests_get_a_sample_without_paging()
    {
        var guest = api.CreateClient();
        var page = (await guest.GetFromJsonAsync<Page<List<QuestionDto>>>("/v1/questions?subject=phys&limit=50"))!;
        page.Data.Should().HaveCount(10); // guest.question_sample
        page.Meta.NextCursor.Should().BeNull();
        var withCursor = await guest.GetAsync("/v1/questions?chapter=phys_1_2&cursor=MQ");
        withCursor.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("/v1/questions", HttpStatusCode.BadRequest)]
    [InlineData("/v1/questions?chapter=nope", HttpStatusCode.NotFound)]
    [InlineData("/v1/questions?chapter=phys_1_2&type=essay", HttpStatusCode.BadRequest)]
    [InlineData("/v1/questions?chapter=phys_1_2&difficulty=9", HttpStatusCode.BadRequest)]
    [InlineData("/v1/questions?chapter=phys_1_2&standard=space", HttpStatusCode.BadRequest)]
    [InlineData("/v1/questions?chapter=phys_1_2&limit=500", HttpStatusCode.BadRequest)]
    [InlineData("/v1/questions/q_Nope000000", HttpStatusCode.NotFound)]
    public async Task Bad_question_requests(string url, HttpStatusCode expected)
    {
        var (client, _) = await api.SignInAsync();
        (await client.GetAsync(url)).StatusCode.Should().Be(expected);
    }

    [Fact]
    public async Task Papers_list_newest_first_and_hide_unpublished()
    {
        var client = api.CreateClient();
        var buet = (await client.GetFromJsonAsync<Page<List<InstitutionDto>>>("/v1/institutions?q=বুয়েট"))!.Data.Single();
        var buetPapers = (await client.GetFromJsonAsync<Page<List<PaperSummaryDto>>>($"/v1/papers?institution={buet.Id}"))!.Data;
        buetPapers.Select(p => p.Kind).Should().BeEquivalentTo(["admission_mcq", "admission_written"]);
        buetPapers.Should().OnlyContain(p => p.SessionLabel == "24-25" && p.Institution!.ShortName == "বুয়েট");

        var board = (await client.GetFromJsonAsync<Page<List<PaperSummaryDto>>>("/v1/papers?subject=phys&kind=board_mcq"))!.Data;
        board.Should().ContainSingle().Which.QuestionCount.Should().Be(5); // the 2024 draft paper is hidden
        (await client.GetAsync("/v1/papers?kind=castle")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Paper_detail_lists_questions_in_order()
    {
        var client = api.CreateClient();
        var board = (await client.GetFromJsonAsync<Page<List<PaperSummaryDto>>>("/v1/papers?subject=phys&kind=board_mcq"))!.Data.Single();
        var detail = (await client.GetFromJsonAsync<Envelope<PaperDetailDto>>($"/v1/papers/{board.Id}?includeAnswers=true"))!.Data;
        detail.Paper.TitleBn.Should().Be("ঢাকা বোর্ড ২০২৫ · পদার্থবিজ্ঞান ১ম পত্র");
        detail.Questions.Select(q => q.No).Should().Equal(1, 2, 3, 4, 5);
        detail.Questions[0].Question.Body.Should().Be("নিচের কোনটি ভেক্টর রাশি?");
        detail.Questions.Should().OnlyContain(q => q.Question.Options.Any(o => o.IsCorrect == true));

        var hidden = QuestionsSeed.SourcePapers.Single(p => !p.IsPublished).PublicId;
        (await client.GetAsync($"/v1/papers/{hidden}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Catalogue_counts_published_questions()
    {
        var client = api.CreateClient();
        var subjects = (await client.GetFromJsonAsync<Envelope<SubjectsResponse>>("/v1/catalog/subjects?batchId=b_Hs27qK4m&group=science"))!.Data;
        subjects.Subjects.Single(s => s.Code == "phys").QuestionCount.Should().Be(57);
        subjects.Subjects.Single(s => s.Code == "chem").QuestionCount.Should().Be(18);

        var tree = (await client.GetFromJsonAsync<Envelope<SubjectTreeResponse>>("/v1/catalog/subjects/phys/tree"))!.Data;
        var vectors = tree.Papers[0].Chapters[1];
        vectors.QuestionCount.Should().Be(42);
        vectors.Topics.Single(t => t.NameBn == "ডট গুণন").QuestionCount.Should().Be(3);
    }
}
