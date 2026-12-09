using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SikkhaMontri.BuildingBlocks.Integrations.Files;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Identity.Infrastructure.Sms;

namespace SikkhaMontri.Api.Tests.Infrastructure;

/// <summary>The main API in memory against its own test database. Fake SMS, fake Google, no Hangfire.</summary>
public class ApiFactory : WebApplicationFactory<ApiAssemblyMarker>
{
    public string ConnectionString { get; } = TestDatabase.NewConnectionString("SmApi");
    public TestClock Clock { get; } = new();
    public const string ServiceKey = "test-service-key-0123456789";

    /// <summary>When set, the main API talks to this HTTP handler for the File Service (end-to-end tests).</summary>
    public Func<HttpMessageHandler>? FileServiceHandler { get; set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        // UseSetting, not ConfigureAppConfiguration: Program reads some values before Build().
        builder.UseSetting("ConnectionStrings:Main", ConnectionString);
        builder.UseSetting("Jwt:PrivateKeyPath", "");
        builder.UseSetting("Jwt:CreateKeyIfMissing", "true");
        builder.UseSetting("Otp:Pepper", "test-pepper-0123456789");
        builder.UseSetting("Google:UseFakeVerifier", "true");
        builder.UseSetting("FileService:BaseUrl", "http://files.test");
        builder.UseSetting("FileService:ServiceKey", ServiceKey);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Jobs:Enabled", "false");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IClock>();
            services.AddSingleton<IClock>(Clock);
            if (FileServiceHandler is not null)
            {
                services.RemoveAll<IFileServiceClient>();
                services.AddTransient<IFileServiceClient>(_ => new HttpFileServiceClient(new HttpClient(FileServiceHandler())
                {
                    BaseAddress = new Uri("http://files.test/"),
                    DefaultRequestHeaders = { { "X-Service-Key", ServiceKey } },
                }));
            }
        });
    }

    public DevSmsOutbox Outbox => Services.GetRequiredService<DevSmsOutbox>();

    /// <summary>Signs a new student in by OTP and returns a client with the access token, plus the token pair.</summary>
    public async Task<(HttpClient Client, AuthData Auth)> SignInAsync(string? phone = null)
    {
        phone ??= Phones.Next();
        var client = CreateClient();
        (await client.PostAsJsonAsync("/v1/auth/otp/send", new { phone })).EnsureSuccessStatusCode();
        var code = Outbox.LatestCodeFor(Phones.E164(phone))!;
        var res = await client.PostAsJsonAsync("/v1/auth/otp/verify", new { phone, code, device = new { platform = "android", name = "Test phone" } });
        res.EnsureSuccessStatusCode();
        var auth = (await res.Content.ReadFromJsonAsync<Envelope<AuthData>>())!.Data;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        return (client, auth);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) TestDatabase.Drop(ConnectionString);
    }
}

public sealed record Envelope<T>(T Data);
public sealed record AuthData(string AccessToken, string RefreshToken, int ExpiresIn, bool IsNew, AuthUser User);
public sealed record AuthUser(string Id, string? Name, object? Batch);
public sealed record Problem(string Code, int Status, string? Title, int? AttemptsLeft, int? RetryAfter, Dictionary<string, string[]>? Errors);

/// <summary>A different valid Bangladesh mobile number for every call (rate limits are per phone).</summary>
public static class Phones
{
    private static int _n = Random.Shared.Next(1_000_000, 9_000_000);
    public static string Next() => $"0171{Interlocked.Increment(ref _n):D7}";
    public static string E164(string local) => "+880" + local[1..];
}

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}
