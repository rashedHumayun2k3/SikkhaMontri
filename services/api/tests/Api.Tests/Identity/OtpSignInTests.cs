using System.Net;
using System.Net.Http.Json;
using SikkhaMontri.Api.Tests.Infrastructure;

namespace SikkhaMontri.Api.Tests.Identity;

[Collection(ApiCollection.Name)]
public class OtpSignInTests(ApiFactory api)
{
    private async Task<string> SendAsync(HttpClient client, string phone)
    {
        var res = await client.PostAsJsonAsync("/v1/auth/otp/send", new { phone });
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        return api.Outbox.LatestCodeFor(Phones.E164(phone))!;
    }

    [Fact]
    public async Task New_phone_signs_up_and_returning_phone_signs_in()
    {
        var phone = Phones.Next();
        var client = api.CreateClient();

        var code = await SendAsync(client, phone);
        code.Should().MatchRegex("^[0-9]{6}$");
        var first = await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone, code });
        first.StatusCode.Should().Be(HttpStatusCode.OK);
        var a = (await first.Content.ReadFromJsonAsync<Envelope<AuthData>>())!.Data;
        a.IsNew.Should().BeTrue();
        a.ExpiresIn.Should().Be(900);
        a.RefreshToken.Should().StartWith("rt_");
        a.User.Id.Should().MatchRegex("^u_[0-9A-Za-z]{8}$");
        a.User.Name.Should().BeNull();

        var again = await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone = "+880" + phone[1..], code = await SendAsync(client, phone) });
        var b = (await again.Content.ReadFromJsonAsync<Envelope<AuthData>>())!.Data;
        b.IsNew.Should().BeFalse();
        b.User.Id.Should().Be(a.User.Id);
    }

    [Fact]
    public async Task Wrong_code_counts_down_and_the_fifth_makes_the_code_void()
    {
        var phone = Phones.Next();
        var client = api.CreateClient();
        var code = await SendAsync(client, phone);
        var wrong = code == "000000" ? "111111" : "000000";

        for (var left = 4; left >= 0; left--)
        {
            var res = await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone, code = wrong });
            res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var p = await res.Content.ReadFromJsonAsync<Problem>();
            p!.Code.Should().Be("otp_invalid");
            p.AttemptsLeft.Should().Be(left);
        }

        var late = await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone, code });
        (await late.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("otp_expired");
    }

    [Fact]
    public async Task Expired_code_is_refused()
    {
        var phone = Phones.Next();
        var client = api.CreateClient();
        var code = await SendAsync(client, phone);
        api.Clock.Offset = TimeSpan.FromMinutes(6);
        try
        {
            var res = await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone, code });
            res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await res.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("otp_expired");
        }
        finally
        {
            api.Clock.Offset = TimeSpan.Zero;
        }
    }

    [Fact]
    public async Task A_new_code_replaces_the_old_one()
    {
        var phone = Phones.Next();
        var client = api.CreateClient();
        var oldCode = await SendAsync(client, phone);
        var newCode = await SendAsync(client, phone);
        if (oldCode == newCode) return; // 1 in a million

        (await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone, code = oldCode })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone, code = newCode })).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Fourth_send_in_ten_minutes_is_rate_limited()
    {
        var phone = Phones.Next();
        var client = api.CreateClient();
        for (var i = 0; i < 3; i++)
            (await client.PostAsJsonAsync("/v1/auth/otp/send", new { phone })).StatusCode.Should().Be(HttpStatusCode.OK);

        var res = await client.PostAsJsonAsync("/v1/auth/otp/send", new { phone });
        res.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        res.Headers.RetryAfter.Should().NotBeNull();
        var p = await res.Content.ReadFromJsonAsync<Problem>();
        p!.Code.Should().Be("rate_limited");
        p.RetryAfter.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Invalid_phone_and_code_are_validation_errors()
    {
        var client = api.CreateClient();
        var res = await client.PostAsJsonAsync("/v1/auth/otp/send", new { phone = "12345" });
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var p = await res.Content.ReadFromJsonAsync<Problem>();
        p!.Code.Should().Be("validation_failed");
        p.Errors.Should().ContainKey("phone");

        var bad = await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone = Phones.Next(), code = "12" });
        (await bad.Content.ReadFromJsonAsync<Problem>())!.Errors.Should().ContainKey("code");
    }
}
