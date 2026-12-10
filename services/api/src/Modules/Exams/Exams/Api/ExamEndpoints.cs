using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using SikkhaMontri.BuildingBlocks.Http;
using SikkhaMontri.Modules.Exams.Application;

namespace SikkhaMontri.Modules.Exams.Api;

public static class ExamEndpoints
{
    /// <summary>Building exams (T4.1), sittings and results (T4.2, T4.3).</summary>
    public static IEndpointRouteBuilder MapExamEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/v1/exams").WithTags("Exams").RequireAuthorization();

        g.MapPost("/mock", async (CreateMockRequest body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, CreateMock useCase, CancellationToken ct) =>
            {
                var (exam, created) = await useCase.HandleAsync(body, idempotencyKey, ct);
                return created ? Results.Created($"/v1/exams/{exam.ExamId}", ApiResponse.Of(exam)) : Results.Ok(ApiResponse.Of(exam));
            })
            .WithName("CreateMockExam")
            .WithSummary("Build a mock exam from chapters/topics, standards, type, count, time and negative marking. Needs Idempotency-Key; free limit per day.")
            .Produces<ApiResponse<ExamCreatedDto>>(StatusCodes.Status201Created)
            .Produces<ApiResponse<ExamCreatedDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        g.MapPost("/practice", async (CreatePracticeRequest body, CreatePractice useCase, CancellationToken ct) =>
            {
                var exam = await useCase.HandleAsync(body, ct);
                return Results.Created($"/v1/exams/{exam.ExamId}", ApiResponse.Of(exam));
            })
            .WithName("CreatePracticeExam")
            .WithSummary("Build a quick-practice drill (10 MCQs) for a topic or a chapter.")
            .Produces<ApiResponse<ExamCreatedDto>>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        g.MapPost("/from-paper/{paperId}", async (string paperId, CreateFromPaper useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(paperId, ct))))
            .WithName("CreatePaperExam")
            .WithSummary("Open a past paper as a timed exam (one shared exam per paper).")
            .Produces<ApiResponse<ExamCreatedDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        g.MapPost("/{examId}/attempts", async (string examId, StartAttempt useCase, CancellationToken ct) =>
            {
                var (attempt, created) = await useCase.HandleAsync(examId, ct);
                return created ? Results.Created($"/v1/attempts/{attempt.Id}", ApiResponse.Of(attempt)) : Results.Ok(ApiResponse.Of(attempt));
            })
            .WithName("StartAttempt")
            .WithSummary("Start the exam, or resume the open sitting with its original deadline (200).")
            .Produces<ApiResponse<AttemptDto>>(StatusCodes.Status201Created)
            .Produces<ApiResponse<AttemptDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        var at = app.MapGroup("/v1/attempts").WithTags("Exams").RequireAuthorization();

        at.MapGet("/{attemptId}", async (string attemptId, GetAttempt useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(attemptId, ct))))
            .WithName("GetAttempt")
            .WithSummary("The sitting with its questions (no answers before submit), saved answers, deadline and server time.")
            .Produces<ApiResponse<AttemptDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        at.MapPut("/{attemptId}/answers", async (string attemptId, SaveAnswersRequest body, SaveAnswers useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(attemptId, body, ct))))
            .WithName("SaveAnswers")
            .WithSummary("Save answers ({ questionId, option }; option null clears). After the deadline: 409 attempt_closed.")
            .Produces<ApiResponse<SaveAnswersResult>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        at.MapPost("/{attemptId}/submit", async (string attemptId, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
                SubmitAttempt useCase, CancellationToken ct, [FromBody] SubmitAttemptRequest? body = null) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(attemptId, idempotencyKey, body, ct))))
            .WithName("SubmitAttempt")
            .WithSummary("Submit (with any last answers) and get the result. Needs Idempotency-Key; submitting again returns the same result.")
            .Produces<ApiResponse<AttemptResultDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        at.MapGet("/{attemptId}/result", async (string attemptId, GetAttemptResult useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(attemptId, ct))))
            .WithName("GetAttemptResult")
            .WithSummary("Marks, accuracy, time, points, rank (past papers), per-topic results and the answer review.")
            .Produces<ApiResponse<AttemptResultDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        app.MapGet("/v1/practice/progress", async (string? subject, string? chapter, GetPracticeProgress useCase, CancellationToken ct) =>
                Results.Ok(ApiResponse.Of(await useCase.HandleAsync(subject, chapter, ct))))
            .WithTags("Exams")
            .RequireAuthorization()
            .WithName("GetPracticeProgress")
            .WithSummary("The student's topic progress in a subject (?subject=) or a chapter (?chapter=); untouched topics are left out.")
            .Produces<ApiResponse<PracticeProgressDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        g.MapPost("/revision", async (CreateRevisionRequest? body, CreateRevision useCase, CancellationToken ct) =>
            {
                var exam = await useCase.HandleAsync(body, ct);
                return Results.Created($"/v1/exams/{exam.ExamId}", ApiResponse.Of(exam));
            })
            .WithName("CreateRevisionExam")
            .WithSummary("A quick-practice drill from the student's own mistakes (optionally one subject).")
            .Produces<ApiResponse<ExamCreatedDto>>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        var me = app.MapGroup("/v1/me").WithTags("History").RequireAuthorization();
        me.MapGet("/mistakes", async (string? subject, string? cursor, int? limit, GetMistakes useCase, CancellationToken ct) =>
            {
                var (data, next) = await useCase.HandleAsync(subject, cursor, limit, ct);
                return Results.Ok(ApiResponse.Of(data, next));
            })
            .WithName("GetMyMistakes")
            .WithSummary("Previous mistakes, newest first, with the answer given, the correct options and subject counts.")
            .Produces<ApiResponse<MistakesDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        me.MapGet("/attempts", async (string? subject, string? kind, string? cursor, int? limit, GetMyAttempts useCase, CancellationToken ct) =>
            {
                var (data, next) = await useCase.HandleAsync(subject, kind, cursor, limit, ct);
                return Results.Ok(ApiResponse.Of(data, next));
            })
            .WithName("GetMyAttempts")
            .WithSummary("Submitted exams and drills, newest first (filter by subject or kind), with subject counts and each sitting's chapters.")
            .Produces<ApiResponse<MyAttemptsDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
