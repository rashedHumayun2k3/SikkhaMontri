using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Files;

namespace SikkhaMontri.Api.Tests.EndToEnd;

/// <summary>The File Service in memory: its own test database, a temp folder for storage, processing inline.</summary>
public sealed class FilesFactory(Func<HttpMessageHandler> apiHandler) : WebApplicationFactory<FilesAssemblyMarker>
{
    public string ConnectionString { get; } = TestDatabase.NewConnectionString("SmFiles");
    public string StorageRoot { get; } = Path.Combine(Path.GetTempPath(), "sm-files-test-" + Guid.NewGuid().ToString("N")[..8]);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        // UseSetting, not ConfigureAppConfiguration: Program reads some values before Build().
        builder.UseSetting("ConnectionStrings:Files", ConnectionString);
        builder.UseSetting("Auth:MetadataAddress", "http://api.test/.well-known/openid-configuration");
        builder.UseSetting("Auth:RequireHttpsMetadata", "false");
        builder.UseSetting("Auth:Issuer", "sikkhamontri-api");
        builder.UseSetting("Auth:Audiences:0", "sm-app");
        builder.UseSetting("InternalApi:ServiceKey", ApiFactory.ServiceKey);
        builder.UseSetting("Storage:Root", StorageRoot);
        builder.UseSetting("Storage:PublicBaseUrl", "http://files.test");
        builder.UseSetting("Storage:SigningKey", "test-storage-signing-key-0123456789");
        builder.UseSetting("Processing:Inline", "true");
        builder.UseSetting("Workers:Enabled", "false");
        builder.UseSetting("Database:MigrateOnStartup", "true");
        // Fetch the main API's JWKS from the in-memory main API.
        builder.ConfigureServices(s => s.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme,
            o => o.BackchannelHttpHandler = apiHandler()));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        TestDatabase.Drop(ConnectionString);
        if (Directory.Exists(StorageRoot)) Directory.Delete(StorageRoot, recursive: true);
    }
}

public sealed class EndToEndFixture : IDisposable
{
    public ApiFactory Api { get; }
    public FilesFactory Files { get; }

    public EndToEndFixture()
    {
        Api = new ApiFactory();
        Files = new FilesFactory(() => Api.Server.CreateHandler());
        Api.FileServiceHandler = () => Files.Server.CreateHandler();
        _ = Api.Server;   // start (and migrate) the main API first
        _ = Files.Server;
    }

    public void Dispose()
    {
        Files.Dispose();
        Api.Dispose();
    }
}
