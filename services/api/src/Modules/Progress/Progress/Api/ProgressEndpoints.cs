using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SikkhaMontri.BuildingBlocks.Http;
using SikkhaMontri.Modules.Progress.Application;

namespace SikkhaMontri.Modules.Progress.Api;

public static class ProgressEndpoints
{
    public static IEndpointRouteBuilder MapProgressEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/v1").WithTags("Progress").RequireAuthorization();

        g.MapGet("/home", async (GetHome useCase, CancellationToken ct) => Results.Ok(ApiResponse.Of(await useCase.HandleAsync(ct))))
            .WithName("GetHome")
            .WithSummary("Home in one call: points, streak and week strip, daily goal, open exam, recent exams, league, setup checklist, report.")
            .Produces<ApiResponse<HomeDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        g.MapGet("/me/progress", async (int? weekOffset, string? month, GetProgress useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(weekOffset, month, ct))))
            .WithName("GetMyProgress")
            .WithSummary("Progress screen: points, rank, exams, streak, a week of daily points, a month of streak days, subject accuracy, badges. 403 not_unlocked before the first exam.")
            .Produces<ApiResponse<ProgressDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        return app;
    }
}
