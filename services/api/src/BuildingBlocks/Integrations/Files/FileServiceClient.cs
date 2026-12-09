using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using SikkhaMontri.BuildingBlocks.Errors;

namespace SikkhaMontri.BuildingBlocks.Integrations.Files;

/// <summary>
/// The main API's only way to the File Service (its /internal routes, with the service key).
/// The main API never reads the file database or storage itself (CLAUDE.md, rule 1).
/// </summary>
public interface IFileServiceClient
{
    /// <summary>Verifies the file is ready and owned by <see cref="AttachFileRequest.OwnerUserId"/>, then marks it attached.</summary>
    Task<AttachedFile> AttachAsync(string fileId, AttachFileRequest request, CancellationToken ct = default);
    Task DetachAsync(string fileId, CancellationToken ct = default);
    Task<IReadOnlyDictionary<string, string>> GetUrlsAsync(IReadOnlyCollection<string> fileIds, CancellationToken ct = default);
    Task DeleteByOwnerAsync(string ownerUserId, CancellationToken ct = default);
}

public sealed record AttachFileRequest(string OwnerUserId, string Purpose, string RefType, string RefId);

/// <param name="Url">Permanent URL for public files; null for private files (ask for a signed link instead).</param>
public sealed record AttachedFile(string FileId, string Purpose, string Visibility, string? Url, IReadOnlyDictionary<string, string> Variants);

public sealed class FileServiceOptions
{
    public const string Section = "FileService";
    public string BaseUrl { get; set; } = "http://localhost:5100";
    public string ServiceKey { get; set; } = "";
}

public sealed class HttpFileServiceClient(HttpClient http) : IFileServiceClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<AttachedFile> AttachAsync(string fileId, AttachFileRequest request, CancellationToken ct = default)
    {
        using var res = await http.PostAsJsonAsync($"internal/files/{Uri.EscapeDataString(fileId)}/attach", request, Json, ct);
        await EnsureOk(res, ct);
        var body = await res.Content.ReadFromJsonAsync<Envelope<AttachedFile>>(Json, ct);
        return body?.Data ?? throw new InvalidOperationException("Empty attach response from the File Service.");
    }

    public async Task DetachAsync(string fileId, CancellationToken ct = default)
    {
        using var res = await http.PostAsync($"internal/files/{Uri.EscapeDataString(fileId)}/detach", null, ct);
        if (res.StatusCode == HttpStatusCode.NotFound) return; // already gone
        await EnsureOk(res, ct);
    }

    public async Task<IReadOnlyDictionary<string, string>> GetUrlsAsync(IReadOnlyCollection<string> fileIds, CancellationToken ct = default)
    {
        using var res = await http.PostAsJsonAsync("internal/files/urls", new { fileIds }, Json, ct);
        await EnsureOk(res, ct);
        var body = await res.Content.ReadFromJsonAsync<Envelope<Dictionary<string, string>>>(Json, ct);
        return body?.Data ?? new Dictionary<string, string>();
    }

    public async Task DeleteByOwnerAsync(string ownerUserId, CancellationToken ct = default)
    {
        using var res = await http.DeleteAsync($"internal/files/by-owner/{Uri.EscapeDataString(ownerUserId)}", ct);
        await EnsureOk(res, ct);
    }

    /// <summary>Client errors from the File Service keep their status and code, so the app sees e.g. 409 file_not_ready.</summary>
    private static async Task EnsureOk(HttpResponseMessage res, CancellationToken ct)
    {
        if (res.IsSuccessStatusCode) return;
        var status = (int)res.StatusCode;
        if (status is >= 400 and < 500 && status != 401)
        {
            string code = ErrorCodes.ValidationFailed;
            string? detail = null;
            try
            {
                var problem = await res.Content.ReadFromJsonAsync<JsonElement>(Json, ct);
                if (problem.TryGetProperty("code", out var c)) code = c.GetString() ?? code;
                if (problem.TryGetProperty("detail", out var d)) detail = d.GetString();
            }
            catch (JsonException) { }
            throw new AppException(res.StatusCode, code, detail);
        }
        throw new HttpRequestException($"File Service returned {status}.", null, res.StatusCode);
    }

    private sealed record Envelope<T>(T Data);
}

public static class FileServiceClientRegistration
{
    /// <summary>Typed client with the service key, a 3-second timeout and retries (docs/system-architecture.md).</summary>
    public static IServiceCollection AddFileServiceClient(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<FileServiceOptions>(config.GetSection(FileServiceOptions.Section));
        var options = config.GetSection(FileServiceOptions.Section).Get<FileServiceOptions>() ?? new FileServiceOptions();

        services.AddHttpClient<IFileServiceClient, HttpFileServiceClient>(c =>
            {
                c.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
                c.DefaultRequestHeaders.Add("X-Service-Key", options.ServiceKey);
            })
            .AddStandardResilienceHandler(o =>
            {
                o.AttemptTimeout.Timeout = TimeSpan.FromSeconds(3);
                o.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(10);
                o.Retry.MaxRetryAttempts = 2;
            });
        return services;
    }
}
