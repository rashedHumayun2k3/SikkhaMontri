using System.Net;
using System.Net.Http.Json;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Catalogue.Application;

namespace SikkhaMontri.Api.Tests.Catalogue;

/// <summary>T2.1: subjects, subject tree, standards and institutions over the seeded sample syllabus.</summary>
[Collection(ApiCollection.Name)]
public class SyllabusTests(ApiFactory api)
{
    private const string Hsc2027 = "b_Hs27qK4m";

    private sealed record Page<T>(T Data, PageMeta Meta);
    private sealed record PageMeta(string? NextCursor);

    [Fact]
    public async Task Hsc_science_subjects_come_in_order_with_counts()
    {
        var res = await api.CreateClient().GetAsync($"/v1/catalog/subjects?batchId={Hsc2027}&group=science");
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = (await res.Content.ReadFromJsonAsync<Envelope<SubjectsResponse>>())!.Data;

        body.Batch.Id.Should().Be(Hsc2027);
        body.GroupCode.Should().Be("science");
        body.Subjects.Select(s => s.Code).Should().Equal("phys", "chem", "hmath", "bio", "bangla", "eng", "ict");
        var phys = body.Subjects[0];
        phys.NameBn.Should().Be("পদার্থবিজ্ঞান");
        phys.PaperCount.Should().Be(2);
        phys.ChapterCount.Should().Be(21);
        phys.IsOptional.Should().BeFalse();
        body.Subjects.Single(s => s.Code == "hmath").IsOptional.Should().BeTrue();
        body.Subjects.Single(s => s.Code == "ict").PaperCount.Should().Be(1);
    }

    [Fact]
    public async Task Another_group_sees_only_the_shared_subjects()
    {
        var body = (await api.CreateClient().GetFromJsonAsync<Envelope<SubjectsResponse>>(
            $"/v1/catalog/subjects?batchId={Hsc2027}&group=humanities"))!.Data;
        body.Subjects.Select(s => s.Code).Should().Equal("bangla", "eng", "ict");
    }

    [Fact]
    public async Task Admission_batch_includes_admission_only_subjects()
    {
        var body = (await api.CreateClient().GetFromJsonAsync<Envelope<SubjectsResponse>>("/v1/catalog/subjects?batchId=b_Ad26Wn3c"))!.Data;
        body.Subjects.Should().Contain(s => s.Code == "gk" && s.IsAdmissionOnly);
    }

    [Fact]
    public async Task Subjects_need_a_known_batch_and_group()
    {
        var client = api.CreateClient();
        (await client.GetAsync("/v1/catalog/subjects?batchId=b_Nope00000")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        var bad = await client.GetAsync($"/v1/catalog/subjects?batchId={Hsc2027}&group=nope");
        bad.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await bad.Content.ReadFromJsonAsync<Problem>())!.Errors!.Should().ContainKey("group");
        (await client.GetAsync("/v1/catalog/subjects")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Subject_tree_has_papers_chapters_and_topics_in_order()
    {
        var res = await api.CreateClient().GetAsync("/v1/catalog/subjects/phys/tree");
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        res.Headers.ETag.Should().NotBeNull();
        var tree = (await res.Content.ReadFromJsonAsync<Envelope<SubjectTreeResponse>>())!.Data;

        tree.Subject.Code.Should().Be("phys");
        tree.Papers.Select(p => p.Code).Should().Equal("phys_1", "phys_2");
        tree.Papers[0].NameBn.Should().Be("পদার্থবিজ্ঞান ১ম পত্র");
        tree.Papers[0].Chapters.Should().HaveCount(10);
        tree.Papers[1].Chapters.Should().HaveCount(11);
        var vectors = tree.Papers[0].Chapters[1];
        vectors.Code.Should().Be("phys_1_2");
        vectors.NameBn.Should().Be("ভেক্টর");
        vectors.Topics.Should().HaveCount(11);
        vectors.Topics.Should().OnlyContain(t => t.Id.StartsWith("t_") && t.Id.Length == 12);
        vectors.Topics.Select(t => t.Id).Should().OnlyHaveUniqueItems();
        tree.Papers.SelectMany(p => p.Chapters).Select(c => c.ChapterNo).Should().NotContain(0);
    }

    [Fact]
    public async Task Subject_tree_supports_etag_and_404()
    {
        var client = api.CreateClient();
        var first = await client.GetAsync("/v1/catalog/subjects/chem/tree");
        var req = new HttpRequestMessage(HttpMethod.Get, "/v1/catalog/subjects/chem/tree");
        req.Headers.IfNoneMatch.ParseAdd(first.Headers.ETag!.Tag);
        (await client.SendAsync(req)).StatusCode.Should().Be(HttpStatusCode.NotModified);
        (await client.GetAsync("/v1/catalog/subjects/nope/tree")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Standards_are_the_five_tracks()
    {
        var body = (await api.CreateClient().GetFromJsonAsync<Envelope<StandardsResponse>>("/v1/catalog/standards"))!.Data;
        body.Standards.Select(s => s.Code).Should().Equal("academic", "main_book", "engineering", "medical", "varsity");
        body.Standards[1].NameBn.Should().Be("মূলবই");
    }

    [Fact]
    public async Task Institutions_filter_by_admission_category()
    {
        var page = (await api.CreateClient().GetFromJsonAsync<Page<List<InstitutionDto>>>("/v1/institutions?category=engineering"))!;
        page.Data.Should().NotBeEmpty().And.OnlyContain(i => i.AdmissionCategory == "engineering" && i.IsAdmissionTarget);
        page.Data[0].ShortName.Should().Be("বুয়েট");
        page.Meta.NextCursor.Should().BeNull();
    }

    [Fact]
    public async Task Institutions_page_with_a_cursor_without_gaps_or_repeats()
    {
        var client = api.CreateClient();
        var seen = new List<string>();
        string? cursor = null;
        do
        {
            var url = "/v1/institutions?limit=7" + (cursor is null ? "" : $"&cursor={cursor}");
            var page = (await client.GetFromJsonAsync<Page<List<InstitutionDto>>>(url))!;
            page.Data.Count.Should().BeLessThanOrEqualTo(7);
            seen.AddRange(page.Data.Select(i => i.Id));
            cursor = page.Meta.NextCursor;
        } while (cursor is not null);

        var all = (await client.GetFromJsonAsync<Page<List<InstitutionDto>>>("/v1/institutions?limit=100"))!.Data;
        seen.Should().Equal(all.Select(i => i.Id));
    }

    [Fact]
    public async Task Institutions_search_and_units()
    {
        var client = api.CreateClient();
        var du = (await client.GetFromJsonAsync<Page<List<InstitutionDto>>>("/v1/institutions?q=ঢাবি"))!.Data.Single();
        du.NameEn.Should().Be("University of Dhaka");
        du.Units.Select(u => u.NameBn).Should().Equal("ক ইউনিট", "খ ইউনিট", "গ ইউনিট");
        du.Units[0].GroupCode.Should().Be("science");

        var boards = (await client.GetFromJsonAsync<Page<List<InstitutionDto>>>("/v1/institutions?type=board"))!.Data;
        boards.Should().HaveCount(10).And.OnlyContain(b => !b.IsAdmissionTarget);
    }

    [Theory]
    [InlineData("/v1/institutions?limit=0", "limit")]
    [InlineData("/v1/institutions?type=castle", "type")]
    [InlineData("/v1/institutions?category=space", "category")]
    [InlineData("/v1/institutions?cursor=%%%", "cursor")]
    public async Task Institutions_reject_bad_filters(string url, string field)
    {
        var res = await api.CreateClient().GetAsync(url);
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await res.Content.ReadFromJsonAsync<Problem>())!.Errors!.Should().ContainKey(field);
    }
}
