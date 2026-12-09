using System.Net;
using System.Net.Http.Json;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Modules.Identity.Application.Me;

namespace SikkhaMontri.Api.Tests.Identity;

[Collection(ApiCollection.Name)]
public class ProfileTests(ApiFactory api)
{
    [Fact]
    public async Task Me_requires_sign_in()
    {
        var res = await api.CreateClient().GetAsync("/v1/me");
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task New_user_has_no_profile_until_onboarding()
    {
        var (client, auth) = await api.SignInAsync();
        var me = (await client.GetFromJsonAsync<Envelope<MeDto>>("/v1/me"))!.Data;
        me.Id.Should().Be(auth.User.Id);
        me.OnboardingCompleted.Should().BeFalse();
        me.Academic.Should().BeNull();
        me.Phone.Should().StartWith("+8801");
    }

    [Fact]
    public async Task Profile_update_validates_and_saves()
    {
        var (client, _) = await api.SignInAsync();

        var bad = await client.PutAsJsonAsync("/v1/me", new { name = "A", gender = "other" });
        bad.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var p = await bad.Content.ReadFromJsonAsync<Problem>();
        p!.Errors.Should().ContainKeys("name", "gender");

        var ok = await client.PutAsJsonAsync("/v1/me", new { name = "  Nusrat Jahan  ", gender = "female", dateOfBirth = "2008-03-14", address = "Sample Road" });
        ok.StatusCode.Should().Be(HttpStatusCode.OK);
        var me = (await ok.Content.ReadFromJsonAsync<Envelope<MeDto>>())!.Data;
        me.Name.Should().Be("Nusrat Jahan");
        me.Gender.Should().Be("female");
        me.DateOfBirth.Should().Be(new DateOnly(2008, 3, 14));
    }

    [Fact]
    public async Task Academic_choice_completes_onboarding_and_shows_in_sign_in()
    {
        var phone = Phones.Next();
        var (client, _) = await api.SignInAsync(phone);

        var wrongLevel = await client.PutAsJsonAsync("/v1/me/academic", new { levelCode = "ssc", batchId = "b_Hs27qK4m" });
        wrongLevel.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await wrongLevel.Content.ReadFromJsonAsync<Problem>())!.Errors.Should().ContainKey("batchId");

        var ok = await client.PutAsJsonAsync("/v1/me/academic", new
        {
            levelCode = "hsc_admission", groupCode = "science", batchId = "b_Hs27qK4m", institutionName = "Sample College",
            sscRoll = "123456", sscBoard = "Dhaka", sscPassingYear = 2025,
        });
        ok.StatusCode.Should().Be(HttpStatusCode.OK);
        var me = (await ok.Content.ReadFromJsonAsync<Envelope<MeDto>>())!.Data;
        me.OnboardingCompleted.Should().BeTrue();
        me.Academic!.Batch!.NameEn.Should().Be("HSC 2027");
        me.Academic.Group!.Code.Should().Be("science");

        // A returning user's sign-in carries the batch, so the app skips onboarding.
        var (_, again) = await api.SignInAsync(phone);
        again.IsNew.Should().BeFalse();
        again.User.Batch.Should().NotBeNull();
    }

    [Fact]
    public async Task Settings_round_trip()
    {
        var (client, _) = await api.SignInAsync();
        var defaults = (await client.GetFromJsonAsync<Envelope<SettingsDto>>("/v1/me/settings"))!.Data;
        defaults.Language.Should().Be("bn");
        defaults.Theme.Should().Be("system");

        var bad = await client.PutAsJsonAsync("/v1/me/settings", defaults with { Theme = "blue" });
        bad.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var saved = await client.PutAsJsonAsync("/v1/me/settings", defaults with { Language = "en", Theme = "dark", SoundEnabled = false, WhatsappPhone = "01712345678", WhatsappOptIn = true });
        var s = (await saved.Content.ReadFromJsonAsync<Envelope<SettingsDto>>())!.Data;
        s.Theme.Should().Be("dark");
        s.WhatsappPhone.Should().Be("+8801712345678");
        (await client.GetFromJsonAsync<Envelope<SettingsDto>>("/v1/me/settings"))!.Data.Language.Should().Be("en");
    }
}
