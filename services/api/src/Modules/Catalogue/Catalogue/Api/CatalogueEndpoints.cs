using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Caching.Memory;
using SikkhaMontri.BuildingBlocks.Http;
using SikkhaMontri.Modules.Catalogue.Application;

namespace SikkhaMontri.Modules.Catalogue.Api;

public static class CatalogueEndpoints
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>In-process copy of each catalogue answer; admins' edits (T2.2) show up within this time.</summary>
    public static readonly TimeSpan ServerCacheTime = TimeSpan.FromMinutes(5);

    public static IEndpointRouteBuilder MapCatalogueEndpoints(this IEndpointRouteBuilder app)
    {
        // Catalogue answers change rarely, so they are cached hard (24 h + ETag) as the API doc asks.
        var g = app.MapGroup("/v1/catalog").WithTags("Catalogue").AllowAnonymous();

        g.MapGet("/levels", (HttpContext http, GetLevels useCase, IMemoryCache cache, CancellationToken ct) =>
                Cached(http, cache, "catalogue:levels", () => useCase.HandleAsync(ct)))
            .WithName("GetCatalogLevels")
            .Produces<ApiResponse<LevelsResponse>>()
            .Produces(StatusCodes.Status304NotModified);

        g.MapGet("/subjects", (HttpContext http, string batchId, string? group, GetSubjects useCase, IMemoryCache cache, CancellationToken ct) =>
                Cached(http, cache, $"catalogue:subjects:{batchId}:{group}", () => useCase.HandleAsync(batchId, group, ct)))
            .WithName("GetCatalogSubjects")
            .WithSummary("Subjects for a batch and (optionally) a group.")
            .Produces<ApiResponse<SubjectsResponse>>()
            .Produces(StatusCodes.Status304NotModified)
            .ProducesProblem(StatusCodes.Status404NotFound);

        g.MapGet("/subjects/{code}/tree", (HttpContext http, string code, GetSubjectTree useCase, IMemoryCache cache, CancellationToken ct) =>
                Cached(http, cache, $"catalogue:tree:{code}", () => useCase.HandleAsync(code, ct)))
            .WithName("GetCatalogSubjectTree")
            .WithSummary("Papers > chapters > topics of a subject.")
            .Produces<ApiResponse<SubjectTreeResponse>>()
            .Produces(StatusCodes.Status304NotModified)
            .ProducesProblem(StatusCodes.Status404NotFound);

        g.MapGet("/standards", (HttpContext http, GetStandards useCase, IMemoryCache cache, CancellationToken ct) =>
                Cached(http, cache, "catalogue:standards", () => useCase.HandleAsync(ct)))
            .WithName("GetCatalogStandards")
            .Produces<ApiResponse<StandardsResponse>>()
            .Produces(StatusCodes.Status304NotModified);

        app.MapGet("/v1/institutions", async (HttpContext http, [AsParameters] InstitutionQuery query, GetInstitutions useCase, CancellationToken ct) =>
            {
                var (items, next) = await useCase.HandleAsync(query, ct);
                http.Response.Headers.CacheControl = "public, max-age=3600";
                return Results.Ok(ApiResponse.Of(items, next));
            })
            .AllowAnonymous()
            .WithTags("Catalogue")
            .WithName("GetInstitutions")
            .WithSummary("Institutions: filter by type, admission category, admission target or text (q); cursor paged.")
            .Produces<ApiResponse<IReadOnlyList<InstitutionDto>>>()
            .ProducesProblem(StatusCodes.Status400BadRequest);

        return app;
    }

    /// <summary>Serves from the server cache with a content ETag; answers 304 when the app already has this version.</summary>
    private static async Task<IResult> Cached<T>(HttpContext http, IMemoryCache cache, string key, Func<Task<T>> load)
    {
        var (data, etag) = await cache.GetOrCreateAsync(key, async e =>
        {
            e.AbsoluteExpirationRelativeToNow = ServerCacheTime;
            var value = await load();
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value, Json))))[..16];
            return (value, "\"" + hash + "\"");
        });

        http.Response.Headers.ETag = etag;
        http.Response.Headers.CacheControl = "public, max-age=86400";
        if (http.Request.Headers.IfNoneMatch.ToString() == etag)
            return Results.StatusCode(StatusCodes.Status304NotModified);
        return Results.Ok(ApiResponse.Of(data));
    }
}
