using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Api.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Admin.Infrastructure;
using SikkhaMontri.Modules.Catalogue.Application;

namespace SikkhaMontri.Api.Tests.Catalogue;

[Collection(ApiCollection.Name)]
public class CatalogueAndPlatformTests(ApiFactory api)
{
    [Fact]
    public async Task Health_returns_200()
    {
        var res = await api.CreateClient().GetAsync("/health");
        res.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Settings_come_from_the_seeded_table()
    {
        var settings = api.Services.GetRequiredService<ISettings>();
        (await settings.GetAsync(SettingKeys.FreeExplanationsPerDay)).Should().Be(5);
        (await settings.GetAsync(SettingKeys.NegativeMark)).Should().Be(0.25m);
        (await settings.GetAsync(SettingKeys.OtpSendPerPhonePer10Min)).Should().Be(3);
    }

    [Fact]
    public async Task Levels_are_public_with_batches_and_groups()
    {
        var res = await api.CreateClient().GetAsync("/v1/catalog/levels");
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = (await res.Content.ReadFromJsonAsync<Envelope<LevelsResponse>>())!.Data;

        body.Levels.Select(l => l.Code).Should().Equal("class_5_8", "ssc", "dakhil", "hsc_admission", "alim");
        body.Groups.Select(g => g.Code).Should().Equal("science", "humanities", "commerce", "english_version");
        body.Levels.Single(l => l.Code == "hsc_admission").Batches.Select(b => b.NameEn)
            .Should().Equal("HSC 2027", "HSC 2028", "Admission 2026", "Re-admission 2025");
        body.Levels.SelectMany(l => l.Batches).Should().OnlyContain(b => b.Id.StartsWith("b_"));
    }

    [Fact]
    public async Task Levels_support_etag()
    {
        var client = api.CreateClient();
        var first = await client.GetAsync("/v1/catalog/levels");
        var etag = first.Headers.ETag!.Tag;
        first.Headers.CacheControl!.MaxAge.Should().Be(TimeSpan.FromHours(24));

        var req = new HttpRequestMessage(HttpMethod.Get, "/v1/catalog/levels");
        req.Headers.IfNoneMatch.ParseAdd(etag);
        (await client.SendAsync(req)).StatusCode.Should().Be(HttpStatusCode.NotModified);
    }

    [Fact]
    public async Task Old_app_version_gets_426()
    {
        var client = api.CreateClient();
        client.DefaultRequestHeaders.Add("X-App-Version", "1.0.0");
        (await client.GetAsync("/v1/catalog/levels")).StatusCode.Should().Be(HttpStatusCode.OK); // min is 0.0.0 by default

        await SetMinVersionAsync("2.0.0");
        try
        {
            var res = await client.GetAsync("/v1/catalog/levels");
            res.StatusCode.Should().Be(HttpStatusCode.UpgradeRequired);
            (await res.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("update_required");
        }
        finally
        {
            await SetMinVersionAsync("0.0.0");
        }
    }

    private async Task SetMinVersionAsync(string version)
    {
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AdminDbContext>();
        var json = System.Text.Json.JsonSerializer.Serialize(version);
        await db.Settings.Where(s => s.Key == SettingKeys.AppMinVersion.Name)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.Value, json));
        api.Services.GetRequiredService<IMemoryCache>().Remove("admin:settings");
    }

    [Fact]
    public async Task Problem_titles_follow_accept_language()
    {
        var client = api.CreateClient();
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("en");
        var p = await (await client.GetAsync("/v1/me")).Content.ReadFromJsonAsync<Problem>();
        p!.Code.Should().Be("unauthenticated");
        p.Title.Should().Be("Please sign in");
    }
}
