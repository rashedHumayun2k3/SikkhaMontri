using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SikkhaMontri.BuildingBlocks.Http;
using SikkhaMontri.Modules.Questions.Application;

namespace SikkhaMontri.Modules.Questions.Api;

public static class QuestionEndpoints
{
    /// <summary>Guest endpoints: they work without a token; a token gives the full list instead of the guest sample.</summary>
    public static IEndpointRouteBuilder MapQuestionEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/v1").WithTags("Questions").AllowAnonymous();

        g.MapGet("/questions", async ([AsParameters] QuestionQuery query, GetQuestions useCase, CancellationToken ct) =>
            {
                var (items, next) = await useCase.HandleAsync(query, ct);
                return Results.Ok(ApiResponse.Of(items, next));
            })
            .WithName("GetQuestions")
            .WithSummary("Published questions by subject, chapter, topic, standard, type or difficulty; answers only with includeAnswers=true.")
            .Produces<ApiResponse<IReadOnlyList<QuestionDto>>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        g.MapGet("/questions/{id}", async (string id, bool? includeAnswers, GetQuestion useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(id, includeAnswers == true, ct))))
            .WithName("GetQuestion")
            .Produces<ApiResponse<QuestionDto>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        g.MapGet("/papers", async ([AsParameters] PaperQuery query, GetPapers useCase, CancellationToken ct) =>
            {
                var (items, next) = await useCase.HandleAsync(query, ct);
                return Results.Ok(ApiResponse.Of(items, next));
            })
            .WithName("GetPapers")
            .WithSummary("Past board and admission papers, newest first.")
            .Produces<ApiResponse<IReadOnlyList<PaperSummaryDto>>>()
            .ProducesProblem(StatusCodes.Status400BadRequest);

        g.MapGet("/papers/{id}", async (string id, bool? includeAnswers, GetPaper useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(id, includeAnswers == true, ct))))
            .WithName("GetPaper")
            .WithSummary("A paper with its questions in order (read mode).")
            .Produces<ApiResponse<PaperDetailDto>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
