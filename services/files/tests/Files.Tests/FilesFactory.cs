using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace SikkhaMontri.Files.Tests;

/// <summary>
/// The File Service alone, with its own throwaway database. Tokens are signed with a local test key here; the
/// main API's tests check the real JWKS hand-off (EndToEnd).
/// </summary>
public sealed class FilesFactory : WebApplicationFactory<FilesAssemblyMarker>
{
    private readonly RsaSecurityKey _key = new(RSA.Create(2048)) { KeyId = "test" };
    public string ConnectionString { get; }
    public string StorageRoot { get; } = Path.Combine(Path.GetTempPath(), "sm-files-unit-" + Guid.NewGuid().ToString("N")[..8]);
    public const string ServiceKey = "files-test-service-key";

    public FilesFactory()
    {
        var server = Environment.GetEnvironmentVariable("SM_TEST_SQL") ?? "Server=localhost;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";
        ConnectionString = new SqlConnectionStringBuilder(server) { InitialCatalog = $"SmFilesUnit_Test_{Guid.NewGuid():N}"[..40] }.ConnectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Files", ConnectionString);
        builder.UseSetting("Auth:MetadataAddress", "http://unused.test/.well-known/openid-configuration");
        builder.UseSetting("Auth:Issuer", "sikkhamontri-api");
        builder.UseSetting("InternalApi:ServiceKey", ServiceKey);
        builder.UseSetting("Storage:Root", StorageRoot);
        builder.UseSetting("Storage:PublicBaseUrl", "http://files.test");
        builder.UseSetting("Storage:SigningKey", "unit-test-signing-key-0123456789");
        builder.UseSetting("Processing:Inline", "true");
        builder.UseSetting("Workers:Enabled", "false");
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.ConfigureServices(s => s.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, o =>
        {
            var config = new OpenIdConnectConfiguration { Issuer = "sikkhamontri-api" };
            config.SigningKeys.Add(_key);
            o.Configuration = config; // no metadata download
        }));
    }

    public string Token(string userId, string role = "student", string audience = "sm-app", DateTime? expires = null) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "sikkhamontri-api",
            Audience = audience,
            NotBefore = (expires ?? DateTime.UtcNow.AddMinutes(15)).AddMinutes(-15),
            Expires = expires ?? DateTime.UtcNow.AddMinutes(15),
            Subject = new ClaimsIdentity([new Claim("sub", userId), new Claim("role", role)]),
            SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.RsaSha256),
        });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        var b = new SqlConnectionStringBuilder(ConnectionString);
        var name = b.InitialCatalog;
        b.InitialCatalog = "master";
        SqlConnection.ClearAllPools();
        using (var conn = new SqlConnection(b.ConnectionString))
        {
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"IF DB_ID('{name}') IS NOT NULL BEGIN ALTER DATABASE [{name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{name}]; END";
            cmd.ExecuteNonQuery();
        }
        if (Directory.Exists(StorageRoot)) Directory.Delete(StorageRoot, true);
    }
}
