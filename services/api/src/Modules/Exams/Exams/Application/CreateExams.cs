using System.Security.Cryptography;
using SikkhaMontri.BuildingBlocks.Http;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Exams.Domain;
using SikkhaMontri.Modules.Exams.Infrastructure;
using SikkhaMontri.Modules.Questions.Contracts;

namespace SikkhaMontri.Modules.Exams.Application;

public sealed record MockScopeRequest(string? Chapter, IReadOnlyList<string>? Topics);

public sealed record CreateMockRequest(
    IReadOnlyList<MockScopeRequest>? Scopes, IReadOnlyList<string>? Standards, string? Syllabus, string? QuestionType,
    int? QuestionCount, int? DurationMin, bool? NegativeMarking, bool? IncludePastMistakes);

public sealed record CreatePracticeRequest(string? Topic, string? Chapter);

/// <summary>A built exam. <c>MocksLeftToday</c> is set for mocks (free daily limit); null otherwise.</summary>
public sealed record ExamCreatedDto(
    string ExamId, string Kind, string Title, int QuestionCount, int? DurationMin, decimal TotalMarks, bool NegativeMarking,
    decimal NegativeMarkValue, int? MocksLeftToday);

internal static class ExamRules
{
    public const int MaxScopes = 30;
    public const int MaxKeyLength = 64;

    /// <summary>Builder limits per question family (counts) and for time.</summary>
    public static (int Min, int Max) CountRange(string type) => type switch
    {
        ExamQuestionTypes.Cq => (1, 10),
        ExamQuestionTypes.Written => (1, 30),
        _ => (5, 100),
    };

    public const int MinMinutes = 1, MaxMinutes = 300;

    public static ExamCreatedDto ToDto(Exam e, int? mocksLeft) =>
        new(e.PublicId, e.Kind, e.Title, e.QuestionCount, e.DurationMin, e.TotalMarks, e.NegativeMarking, e.NegativeMarkValue, mocksLeft);

    public static void AddQuestions(Exam exam, IReadOnlyList<(PickedQuestion Q, decimal Marks)> items)
    {
        exam.Questions = items.Select((x, i) => new ExamQuestion
        {
            QuestionId = x.Q.QuestionId, QuestionVersion = x.Q.Version, Position = i + 1, Marks = x.Marks, ChapterId = x.Q.ChapterId, TopicId = x.Q.TopicId,
            SubjectId = x.Q.SubjectId, PaperId = x.Q.PaperId, QuestionPublicId = x.Q.PublicId, QuestionType = x.Q.Type,
        }).ToList();
        exam.QuestionCount = items.Count;
        exam.TotalMarks = items.Sum(x => x.Marks);
    }

    public static string Hash(object request) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(request))));
}

/// <summary>Free daily mock limit (free.mocks_per_day, Dhaka day). Premium (M8) will skip it here.</summary>
public sealed class MockQuota(ExamsDbContext db, ISettings settings, IClock clock)
{
    public DateTimeOffset ResetAt => new(DhakaTime.NextDayStartUtc(clock.UtcNow), TimeSpan.Zero);

    public async Task<int> RemainingAsync(string userPublicId, CancellationToken ct)
    {
        var limit = await settings.GetAsync(SettingKeys.FreeMocksPerDay, ct);
        var from = DhakaTime.DayStartUtc(clock.UtcNow);
        var used = await db.Exams.CountAsync(e => e.CreatedBy == userPublicId && e.Kind == ExamKinds.Mock && e.CreatedAt >= from, ct);
        return Math.Max(0, limit - used);
    }
}

/// <summary>
/// POST /exams/mock (EX-02) — build a mock from chapters/topics, standards, type, count, time and negative marking.
/// Needs an Idempotency-Key: a retry with the same key and body returns the same exam; a different body is 409.
/// When fewer questions match than asked for, the exam uses what there is; none at all is a validation error.
/// </summary>
public sealed class CreateMock(ExamsDbContext db, ICatalogueApi catalogue, IExamQuestionSource source, ICurrentUser current, ISettings settings, MockQuota quota, IClock clock,
    ExamTitles titles)
{
    public async Task<(ExamCreatedDto Exam, bool Created)> HandleAsync(CreateMockRequest body, string? idempotencyKey, CancellationToken ct)
    {
        var user = current.PublicId;
        var key = CheckKey(idempotencyKey);
        var hash = ExamRules.Hash(body);

        var existing = await db.Exams.AsNoTracking().FirstOrDefaultAsync(e => e.CreatedBy == user && e.IdempotencyKey == key, ct);
        if (existing is not null) return (Replay(existing, hash, await quota.RemainingAsync(user, ct)), false);

        var type = body.QuestionType ?? ExamQuestionTypes.Mcq;
        if (!ExamQuestionTypes.All.Contains(type)) throw Errors.Validation("questionType", "Unknown question type.");
        var syllabus = body.Syllabus ?? Syllabi.Full;
        if (!Syllabi.All.Contains(syllabus)) throw Errors.Validation("syllabus", "Use full or short.");
        var (min, max) = ExamRules.CountRange(type);
        var count = body.QuestionCount ?? 25;
        if (count < min || count > max) throw Errors.Validation("questionCount", $"Must be between {min} and {max}.");
        var minutes = body.DurationMin ?? count;
        if (minutes is < ExamRules.MinMinutes or > ExamRules.MaxMinutes)
            throw Errors.Validation("durationMin", $"Must be between {ExamRules.MinMinutes} and {ExamRules.MaxMinutes}.");

        var (scopes, filters) = await ResolveScopesAsync(body.Scopes, ct);
        var standardIds = new List<long>();
        foreach (var code in (body.Standards ?? []).Distinct())
            standardIds.Add((await catalogue.ResolveStandardAsync(code, ct) ?? throw Errors.Validation("standards", $"Unknown standard '{code}'.")).Id);

        if (await quota.RemainingAsync(user, ct) <= 0)
            throw Errors.LimitReached("mocks", quota.ResetAt, "Today's free mock exams are used.");

        // Past mistakes are preferred once student stats exist (T4.3); until then every pick is random.
        var picks = await source.PickAsync(new QuestionPickRequest(filters, standardIds, type, count), ct);
        if (picks.Count == 0) throw Errors.Validation("scopes", "No questions in the chosen chapters and standards yet.");

        var negative = body.NegativeMarking ?? false;
        var subjects = await catalogue.DescribeSubjectsAsync(scopes.Select(s => s.SubjectId).Distinct().ToList(), ct);
        var exam = new Exam
        {
            PublicId = PublicId.New("ex"), Kind = ExamKinds.Mock, CreatedBy = user,
            CreatedAt = clock.UtcNow, // the daily limit counts by this, so it follows IClock QuestionType = type, Syllabus = syllabus,
            Title = titles.Mock(subjects.Select(s => titles.Name(s.NameBn, s.NameEn))),
            DurationMin = minutes, NegativeMarking = negative && type == ExamQuestionTypes.Mcq,
            NegativeMarkValue = negative && type == ExamQuestionTypes.Mcq ? await settings.GetAsync(SettingKeys.NegativeMark, ct) : 0,
            IncludePastMistakes = body.IncludePastMistakes ?? false, IdempotencyKey = key, RequestHash = hash,
            Scopes = scopes, Standards = standardIds.Select(id => new ExamStandard { StandardId = id }).ToList(),
        };
        ExamRules.AddQuestions(exam, picks.Select(p => (p, p.Marks)).ToList());
        db.Exams.Add(exam);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // The same key from a parallel retry won the race: answer with that exam.
            db.ChangeTracker.Clear();
            var winner = await db.Exams.AsNoTracking().FirstOrDefaultAsync(e => e.CreatedBy == user && e.IdempotencyKey == key, ct);
            if (winner is null) throw;
            return (Replay(winner, hash, await quota.RemainingAsync(user, ct)), false);
        }
        return (ExamRules.ToDto(exam, await quota.RemainingAsync(user, ct)), true);
    }

    private static string CheckKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key)) throw Errors.Validation("Idempotency-Key", "This header is required.");
        key = key.Trim();
        if (key.Length > ExamRules.MaxKeyLength) throw Errors.Validation("Idempotency-Key", $"At most {ExamRules.MaxKeyLength} characters.");
        return key;
    }

    private static ExamCreatedDto Replay(Exam existing, string hash, int mocksLeft) =>
        existing.RequestHash == hash
            ? ExamRules.ToDto(existing, mocksLeft)
            : throw Errors.Conflict(ErrorCodes.DuplicateRequest, "This Idempotency-Key was used with a different request.");

    private async Task<(List<ExamScope> Scopes, List<ScopeFilter> Filters)> ResolveScopesAsync(IReadOnlyList<MockScopeRequest>? input, CancellationToken ct)
    {
        if (input is not { Count: > 0 }) throw Errors.Validation("scopes", "Choose at least one chapter.");
        if (input.Count > ExamRules.MaxScopes) throw Errors.Validation("scopes", $"At most {ExamRules.MaxScopes} chapters.");
        var scopes = new List<ExamScope>();
        var filters = new List<ScopeFilter>();
        foreach (var s in input)
        {
            if (string.IsNullOrWhiteSpace(s.Chapter)) throw Errors.Validation("scopes", "Every scope needs a chapter.");
            var chapter = await catalogue.ResolveChapterAsync(s.Chapter, ct) ?? throw Errors.Validation("scopes", $"Unknown chapter '{s.Chapter}'.");
            var topicIds = new List<long>();
            foreach (var t in (s.Topics ?? []).Distinct())
            {
                var topic = await catalogue.ResolveTopicAsync(t, ct);
                if (topic is null || topic.ChapterId != chapter.Id) throw Errors.Validation("scopes", $"Topic '{t}' is not in chapter '{s.Chapter}'.");
                topicIds.Add(topic.Id);
            }
            filters.Add(new ScopeFilter(chapter.Id, topicIds.Count > 0 ? topicIds : null));
            if (topicIds.Count == 0)
                scopes.Add(new ExamScope { SubjectId = chapter.SubjectId, PaperId = chapter.PaperId, ChapterId = chapter.Id });
            else
                scopes.AddRange(topicIds.Select(id => new ExamScope { SubjectId = chapter.SubjectId, PaperId = chapter.PaperId, ChapterId = chapter.Id, TopicId = id }));
        }
        return (scopes, filters);
    }
}

/// <summary>
/// POST /exams/practice (EX-04) — a quick-practice drill of practice.question_count (10) MCQs from a topic or a chapter.
/// Untimed, no negative marking, no daily limit; feedback after each answer happens in the attempt (T4.2).
/// </summary>
public sealed class CreatePractice(ExamsDbContext db, ICatalogueApi catalogue, IExamQuestionSource source, ICurrentUser current, ISettings settings,
    ExamTitles titles)
{
    public async Task<ExamCreatedDto> HandleAsync(CreatePracticeRequest body, CancellationToken ct)
    {
        var user = current.PublicId;
        if ((body.Topic is null) == (body.Chapter is null)) throw Errors.Validation("topic", "Give a topic or a chapter.");

        ScopeFilter filter;
        ExamScope scope;
        string name;
        if (body.Topic is not null)
        {
            var topic = await catalogue.ResolveTopicAsync(body.Topic, ct) ?? throw Errors.NotFound("Topic not found.");
            var chapter = await catalogue.DescribeNodesAsync(new CatalogueIds(Chapters: [topic.ChapterId]), ct);
            var ch = chapter.Chapters[topic.ChapterId];
            var resolved = await catalogue.ResolveChapterAsync(ch.Code, ct) ?? throw Errors.NotFound("Chapter not found.");
            filter = new ScopeFilter(resolved.Id, [topic.Id]);
            scope = new ExamScope { SubjectId = resolved.SubjectId, PaperId = resolved.PaperId, ChapterId = resolved.Id, TopicId = topic.Id };
            name = titles.Name(topic.NameBn, topic.NameEn);
        }
        else
        {
            var chapter = await catalogue.ResolveChapterAsync(body.Chapter!, ct) ?? throw Errors.NotFound("Chapter not found.");
            filter = new ScopeFilter(chapter.Id);
            scope = new ExamScope { SubjectId = chapter.SubjectId, PaperId = chapter.PaperId, ChapterId = chapter.Id };
            name = titles.Name(chapter.NameBn, chapter.NameEn);
        }

        var count = await settings.GetAsync(SettingKeys.PracticeQuestionCount, ct);
        var picks = await source.PickAsync(new QuestionPickRequest([filter], [], ExamQuestionTypes.Mcq, count), ct);
        if (picks.Count == 0) throw Errors.Validation(body.Topic is not null ? "topic" : "chapter", "No practice questions here yet.");

        var exam = new Exam
        {
            PublicId = PublicId.New("ex"), Kind = ExamKinds.QuickPractice, CreatedBy = user, QuestionType = ExamQuestionTypes.Mcq,
            Title = titles.Practice(name), Scopes = [scope],
        };
        ExamRules.AddQuestions(exam, picks.Select(p => (p, p.Marks)).ToList());
        db.Exams.Add(exam);
        await db.SaveChangesAsync(ct);
        return ExamRules.ToDto(exam, null);
    }
}

/// <summary>
/// POST /exams/from-paper/{paperId} (EX-01) — a past paper as a timed exam. One exam per paper is shared by everyone, so
/// results can be ranked; it is frozen the first time anyone opens it. Admission MCQ papers use negative marking.
/// </summary>
public sealed class CreateFromPaper(ExamsDbContext db, IExamQuestionSource source, ISettings settings)
{
    public async Task<ExamCreatedDto> HandleAsync(string paperId, CancellationToken ct)
    {
        var paper = await source.GetPaperAsync(paperId, ct) ?? throw Errors.NotFound("Paper not found.");
        var existing = await db.Exams.AsNoTracking().FirstOrDefaultAsync(e => e.Kind == ExamKinds.SourcePaper && e.SourcePaperId == paper.Id, ct);
        if (existing is not null) return ExamRules.ToDto(existing, null);
        if (paper.Items.Count == 0) throw Errors.NotFound("This paper has no questions yet.");

        var negative = paper.Kind == "admission_mcq";
        var exam = new Exam
        {
            PublicId = PublicId.New("ex"), Kind = ExamKinds.SourcePaper, SourcePaperId = paper.Id, Title = paper.TitleBn,
            QuestionType = paper.QuestionType, DurationMin = paper.DurationMin ?? paper.Items.Count,
            NegativeMarking = negative, NegativeMarkValue = negative ? await settings.GetAsync(SettingKeys.NegativeMark, ct) : 0,
        };
        ExamRules.AddQuestions(exam, paper.Items.Select(i => (i.Question, i.Marks)).ToList());
        db.Exams.Add(exam);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear(); // someone else opened the same paper at the same moment
            var winner = await db.Exams.AsNoTracking().FirstAsync(e => e.Kind == ExamKinds.SourcePaper && e.SourcePaperId == paper.Id, ct);
            return ExamRules.ToDto(winner, null);
        }
        return ExamRules.ToDto(exam, null);
    }
}
