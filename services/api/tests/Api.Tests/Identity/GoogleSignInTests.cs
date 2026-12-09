using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SikkhaMontri.Api.Tests.Infrastructure;

namespace SikkhaMontri.Api.Tests.Identity;

[Collection(ApiCollection.Name)]
public class GoogleSignInTests(ApiFactory api)
{
    [Fact]
    public async Task Fake_google_token_creates_then_signs_in_the_same_user()
    {
        var sub = Guid.NewGuid().ToString("N");
        var email = $"student.{sub[..8]}@example.test";
        var client = api.CreateClient();

        var first = await client.PostAsJsonAsync("/v1/auth/google", new { idToken = $"fake-google:{sub}:{email}:Sample Student" });
        first.StatusCode.Should().Be(HttpStatusCode.OK);
        var a = (await first.Content.ReadFromJsonAsync<Envelope<AuthData>>())!.Data;
        a.IsNew.Should().BeTrue();
        a.User.Name.Should().Be("Sample Student");

        var second = await client.PostAsJsonAsync("/v1/auth/google", new { idToken = $"fake-google:{sub}:{email}:" });
        var b = (await second.Content.ReadFromJsonAsync<Envelope<AuthData>>())!.Data;
        b.IsNew.Should().BeFalse();
        b.User.Id.Should().Be(a.User.Id);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", b.AccessToken);
        var me = await client.GetFromJsonAsync<Envelope<Dictionary<string, object?>>>("/v1/me");
        me!.Data["email"]!.ToString().Should().Be(email);
    }

    [Fact]
    public async Task Invalid_google_token_is_unauthenticated()
    {
        var res = await api.CreateClient().PostAsJsonAsync("/v1/auth/google", new { idToken = "not-a-real-token" });
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await res.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("unauthenticated");
    }
}
