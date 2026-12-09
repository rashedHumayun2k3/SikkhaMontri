using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SikkhaMontri.Api.Tests.Infrastructure;

namespace SikkhaMontri.Api.Tests.Identity;

[Collection(ApiCollection.Name)]
public class SessionTests(ApiFactory api)
{
    [Fact]
    public async Task Refresh_rotates_and_the_old_token_stops_working()
    {
        var (_, auth) = await api.SignInAsync();
        var client = api.CreateClient();

        var res = await client.PostAsJsonAsync("/v1/auth/refresh", new { refreshToken = auth.RefreshToken });
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var pair = (await res.Content.ReadFromJsonAsync<Envelope<AuthData>>())!.Data;
        pair.RefreshToken.Should().NotBe(auth.RefreshToken);

        var reuse = await client.PostAsJsonAsync("/v1/auth/refresh", new { refreshToken = auth.RefreshToken });
        reuse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", pair.AccessToken);
        (await client.GetAsync("/v1/me")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Logout_revokes_this_device()
    {
        var (client, auth) = await api.SignInAsync();
        (await client.PostAsync("/v1/auth/logout", null)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        var res = await api.CreateClient().PostAsJsonAsync("/v1/auth/refresh", new { refreshToken = auth.RefreshToken });
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Expired_access_token_returns_token_expired()
    {
        api.Clock.Offset = TimeSpan.FromMinutes(-20); // token issued 20 minutes ago, valid for 15
        (HttpClient client, AuthData _) signedIn;
        try { signedIn = await api.SignInAsync(); }
        finally { api.Clock.Offset = TimeSpan.Zero; }

        var res = await signedIn.client.GetAsync("/v1/me");
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await res.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("token_expired");
    }

    [Fact]
    public async Task Tampered_or_missing_token_is_unauthenticated()
    {
        var (_, auth) = await api.SignInAsync();
        var client = api.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken[..^3] + "abc");
        var res = await client.GetAsync("/v1/me");
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await res.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("unauthenticated");

        (await api.CreateClient().PostAsync("/v1/auth/logout", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Jwks_publishes_the_signing_key()
    {
        var json = await api.CreateClient().GetStringAsync("/.well-known/jwks.json");
        json.Should().Contain("\"kty\":\"RSA\"").And.Contain("\"alg\":\"RS256\"");
        var meta = await api.CreateClient().GetStringAsync("/.well-known/openid-configuration");
        meta.Should().Contain("jwks_uri").And.Contain("sikkhamontri-api");
    }
}
