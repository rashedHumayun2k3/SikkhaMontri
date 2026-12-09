namespace SikkhaMontri.BuildingBlocks.Http;

/// <summary>Success shape: <c>{ "data": ..., "meta": { "nextCursor": null, "serverTime": "..." } }</c>.</summary>
public sealed record ApiResponse<T>(T Data, ApiMeta Meta);

public sealed record ApiMeta(string? NextCursor, DateTime ServerTime);

public static class ApiResponse
{
    public static ApiResponse<T> Of<T>(T data, string? nextCursor = null) =>
        new(data, new ApiMeta(nextCursor, DateTime.UtcNow));
}
