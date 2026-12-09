using System.Net;
using System.Net.Http.Json;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Catalogue.Application;
using SikkhaMontri.Modules.Identity.Application.Me;

namespace SikkhaMontri.Api.Tests.Identity;

/// <summary>ACC-04: optional (4th) subject and an institution picked from the catalogue (added with T2.1).</summary>
[Collection(ApiCollection.Name)]
public class AcademicChoiceTests(ApiFactory api)
{
    private static object Academic(string[]? optional = null, string? institutionId = null, string group = "science") => new
    {
        levelCode = "hsc_admission", groupCode = group, batchId = "b_Hs27qK4m", institutionName = (string?)null,
        optionalSubjectCodes = optional, institutionId,
    };

    [Fact]
    public async Task Optional_subject_and_institution_are_saved_and_returned()
    {
        var (client, _) = await api.SignInAsync();
        var college = (await client.GetFromJsonAsync<Envelope<List<InstitutionDto>>>("/v1/institutions?type=college"))!.Data[0];

        var res = await client.PutAsJsonAsync("/v1/me/academic", Academic(["hmath"], college.Id));
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var me = (await res.Content.ReadFromJsonAsync<Envelope<MeDto>>())!.Data;
        me.Academic!.OptionalSubjects.Select(s => s.Code).Should().Equal("hmath");
        me.Academic.Institution!.Id.Should().Be(college.Id);
        me.Academic.InstitutionName.Should().Be(college.NameBn); // filled from the pick when no name is typed

        // Changing the choice replaces it; GET /me reads it back.
        (await client.PutAsJsonAsync("/v1/me/academic", Academic(["bio"]))).StatusCode.Should().Be(HttpStatusCode.OK);
        var again = (await client.GetFromJsonAsync<Envelope<MeDto>>("/v1/me"))!.Data;
        again.Academic!.OptionalSubjects.Select(s => s.Code).Should().Equal("bio");
        again.Academic.Institution.Should().BeNull();

        (await client.PutAsJsonAsync("/v1/me/academic", Academic([]))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetFromJsonAsync<Envelope<MeDto>>("/v1/me"))!.Data.Academic!.OptionalSubjects.Should().BeEmpty();
    }

    [Theory]
    [InlineData("phys", "science")]     // compulsory, not optional
    [InlineData("hmath", "humanities")] // optional only for science
    [InlineData("nope", "science")]
    public async Task Only_optional_subjects_of_the_batch_and_group_are_accepted(string code, string group)
    {
        var (client, _) = await api.SignInAsync();
        var res = await client.PutAsJsonAsync("/v1/me/academic", Academic([code], group: group));
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await res.Content.ReadFromJsonAsync<Problem>())!.Errors.Should().ContainKey("optionalSubjectCodes");
    }

    [Fact]
    public async Task At_most_one_optional_subject_and_a_known_institution()
    {
        var (client, _) = await api.SignInAsync();
        var two = await client.PutAsJsonAsync("/v1/me/academic", Academic(["hmath", "bio"]));
        two.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await two.Content.ReadFromJsonAsync<Problem>())!.Errors.Should().ContainKey("optionalSubjectCodes");

        var badInst = await client.PutAsJsonAsync("/v1/me/academic", Academic(institutionId: "in_Missing00"));
        badInst.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await badInst.Content.ReadFromJsonAsync<Problem>())!.Errors.Should().ContainKey("institutionId");
    }
}
