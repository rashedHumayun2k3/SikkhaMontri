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

    public static IEndpointRouteBuilder MapCatalogueEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/v1/catalog").WithTags("Catalogue");

        // Public; changes rarely, so cached hard (24 h + ETag) as the API doc asks.
        g.MapGet("/levels", async (HttpContext http, GetLevels useCase, IMemoryCache cache, CancellationToken ct) =>
            {
                var cached = await cache.GetOrCreateAsync("catalogue:levels", async e =>
                {
                    e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                    var data = await useCase.HandleAsync(ct);
                    var etag = "\"" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(data, Json))))[..16] + "\"";
                    return (data, etag);
                });

                http.Response.Headers.ETag = cached.etag;
                http.Response.Headers.CacheControl = "public, max-age=86400";
                if (http.Request.Headers.IfNoneMatch.ToString() == cached.etag)
                    return Results.StatusCode(StatusCodes.Status304NotModified);
                return Results.Ok(ApiResponse.Of(cached.data));
            })
            .AllowAnonymous()
            .WithName("GetCatalogLevels")
            .Produces<ApiResponse<LevelsResponse>>()
            .Produces(StatusCodes.Status304NotModified);

        return app;
    }
}
