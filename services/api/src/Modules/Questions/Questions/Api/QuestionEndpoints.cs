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

        // Registered before /questions/{id} so "search" is never read as an id.
        g.MapGet("/questions/search", async ([AsParameters] SearchQuery query, SearchQuestions useCase, CancellationToken ct) =>
            {
                var (items, next) = await useCase.HandleAsync(query, ct);
                return Results.Ok(ApiResponse.Of(items, next));
            })
            .WithName("SearchQuestions")
            .WithSummary("Text search across published questions (q, Bangla-aware); every word must match. Optional subject filter.")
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

        // Signed in only: unlocking counts toward the student's daily free limit.
        var auth = app.MapGroup("/v1").WithTags("Questions").RequireAuthorization();
        auth.MapPost("/questions/{id}/explanation", async (string id, UnlockExplanationRequest? body, UnlockExplanation useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(id, body ?? new UnlockExplanationRequest(), ct))))
            .WithName("UnlockExplanation")
            .WithSummary("Unlock and return a question's (or CQ part's) explanation; counts toward the daily free limit, re-opening today is free.")
            .Produces<ApiResponse<ExplanationDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        auth.MapPost("/questions/{id}/bookmark", async (string id, SetBookmark useCase, CancellationToken ct) =>
            {
                await useCase.HandleAsync(id, bookmarked: true, ct);
                return Results.NoContent();
            })
            .WithName("AddBookmark")
            .WithSummary("Bookmark a question (idempotent).")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        auth.MapDelete("/questions/{id}/bookmark", async (string id, SetBookmark useCase, CancellationToken ct) =>
            {
                await useCase.HandleAsync(id, bookmarked: false, ct);
                return Results.NoContent();
            })
            .WithName("RemoveBookmark")
            .WithSummary("Remove a bookmark (idempotent).")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        auth.MapGet("/me/bookmarks", async (string? subject, string? cursor, int? limit, GetBookmarks useCase, CancellationToken ct) =>
            {
                var (data, next) = await useCase.HandleAsync(subject, cursor, limit, ct);
                return Results.Ok(ApiResponse.Of(data, next));
            })
            .WithTags("History")
            .WithName("GetMyBookmarks")
            .WithSummary("Bookmarked questions, newest first, with answers and subject counts.")
            .Produces<ApiResponse<BookmarksDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        auth.MapPost("/questions/{id}/reports", async (string id, ReportQuestionRequest body, ReportQuestion useCase, CancellationToken ct) =>
            {
                var (report, created) = await useCase.HandleAsync(id, body, ct);
                return created
                    ? Results.Created($"/v1/questions/{id}", ApiResponse.Of(report))
                    : Results.Ok(ApiResponse.Of(report));
            })
            .WithName("ReportQuestion")
            .WithSummary("Report a question with a reason and optional note; reporting again while one is open returns the open report.")
            .Produces<ApiResponse<QuestionReportDto>>(StatusCodes.Status201Created)
            .Produces<ApiResponse<QuestionReportDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
