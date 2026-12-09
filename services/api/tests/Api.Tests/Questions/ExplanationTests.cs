using System.Net;
using System.Net.Http.Json;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Questions.Application;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Api.Tests.Questions;

/// <summary>T2.7 (QB-06): explanations unlock against the daily free limit.</summary>
[Collection(ApiCollection.Name)]
public class ExplanationTests(ApiFactory api)
{
    private sealed record LimitProblem(string Code, int Status, string Limit, DateTime ResetAt);

    private static string Q(long id) => QuestionsSeed.Questions.Single(q => q.Id == id).PublicId;

    private static Task<HttpResponseMessage> Unlock(HttpClient client, long question, string? part = null) =>
        client.PostAsJsonAsync($"/v1/questions/{Q(question)}/explanation", new UnlockExplanationRequest(part));

    private static async Task<ExplanationDto> Ok(HttpResponseMessage res)
    {
        res.StatusCode.Should().Be(HttpStatusCode.OK, await res.Content.ReadAsStringAsync());
        return (await res.Content.ReadFromJsonAsync<Envelope<ExplanationDto>>())!.Data;
    }

    [Fact]
    public async Task Sixth_explanation_in_a_day_returns_limit_reached_with_reset_at()
    {
        var (client, _) = await api.SignInAsync();
        long[] five = [1, 2, 4, 5, 6];
        for (var i = 0; i < five.Length; i++)
            (await Ok(await Unlock(client, five[i]))).RemainingToday.Should().Be(4 - i);

        // Re-opening one already unlocked today is free.
        (await Ok(await Unlock(client, 1))).RemainingToday.Should().Be(0);

        var res = await Unlock(client, 11);
        res.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        var problem = (await res.Content.ReadFromJsonAsync<LimitProblem>())!;
        problem.Code.Should().Be("limit_reached");
        problem.Limit.Should().Be("explanations");
        problem.ResetAt.Should().BeAfter(DateTime.UtcNow).And.BeBefore(DateTime.UtcNow.AddHours(24.1));
        (problem.ResetAt.ToUniversalTime().Hour).Should().Be(18, "the limit resets at Dhaka midnight (18:00 UTC)");

        // Next Dhaka day: the limit is back.
        try
        {
            api.Clock.Offset = TimeSpan.FromDays(1);
            (await Ok(await Unlock(client, 11))).RemainingToday.Should().Be(4);
        }
        finally { api.Clock.Offset = TimeSpan.Zero; }
    }

    [Fact]
    public async Task Explanation_returns_body_and_answer_and_cq_parts_unlock_separately()
    {
        var (client, _) = await api.SignInAsync();
        var mcq = await Ok(await Unlock(client, 2));
        mcq.Body.Should().Contain(@"\vec{A} \cdot \vec{B}");
        mcq.AuthorType.Should().Be("teacher");
        mcq.CorrectOptions.Should().Equal("ka");

        var gha = await Ok(await Unlock(client, 7, "gha"));
        gha.Part.Should().Be("gha");
        gha.Answer.Should().Contain(@"\cos\theta");
        gha.RemainingToday.Should().Be(3);
        (await Ok(await Unlock(client, 7, "ga"))).RemainingToday.Should().Be(2);
    }

    [Fact]
    public async Task Missing_or_draft_explanations_are_404_and_do_not_count()
    {
        var (client, _) = await api.SignInAsync();
        (await Unlock(client, 3)).StatusCode.Should().Be(HttpStatusCode.NotFound); // draft only
        (await Unlock(client, 8)).StatusCode.Should().Be(HttpStatusCode.NotFound); // none
        (await Unlock(client, 7, "ka")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await Unlock(client, 1, "ka")).StatusCode.Should().Be(HttpStatusCode.BadRequest); // MCQ has no parts
        (await Unlock(client, 7, "x")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await Ok(await Unlock(client, 1))).RemainingToday.Should().Be(4);
    }

    [Fact]
    public async Task Guests_cannot_unlock_and_see_no_explanation_state()
    {
        var guest = api.CreateClient();
        (await Unlock(guest, 1)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var q = (await guest.GetFromJsonAsync<Envelope<QuestionDto>>($"/v1/questions/{Q(1)}"))!.Data;
        q.Explanation.Should().BeNull();
    }

    [Fact]
    public async Task Question_shows_explanation_state_for_signed_in_students()
    {
        var (client, _) = await api.SignInAsync();
        var before = (await client.GetFromJsonAsync<Envelope<QuestionDto>>($"/v1/questions/{Q(7)}"))!.Data.Explanation!;
        before.Available.Should().BeTrue();
        before.Parts.Should().BeEquivalentTo("ga", "gha");
        before.Unlocked.Should().BeEmpty();
        before.RemainingToday.Should().Be(5);

        await Ok(await Unlock(client, 7, "gha"));
        var after = (await client.GetFromJsonAsync<Envelope<QuestionDto>>($"/v1/questions/{Q(7)}"))!.Data.Explanation!;
        after.Unlocked.Should().Equal("gha");
        after.RemainingToday.Should().Be(4);

        var none = (await client.GetFromJsonAsync<Envelope<QuestionDto>>($"/v1/questions/{Q(8)}"))!.Data.Explanation!;
        none.Available.Should().BeFalse();
    }
}
