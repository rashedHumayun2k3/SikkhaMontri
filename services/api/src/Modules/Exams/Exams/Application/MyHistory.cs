using SikkhaMontri.BuildingBlocks.Http;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Exams.Contracts;
using SikkhaMontri.Modules.Exams.Domain;
using SikkhaMontri.Modules.Exams.Infrastructure;
using SikkhaMontri.Modules.Questions.Contracts;

namespace SikkhaMontri.Modules.Exams.Application;

/// <summary>A subject chip in History: how many items of the open tab are in that subject.</summary>
public sealed record SubjectCountDto(string Code, string NameBn, string NameEn, int Count);

/// <param name="Question">The version the student last answered, with its correct options.</param>
/// <param name="Selected">The student's last (wrong) answer; null when it was skipped in a later sitting.</param>
public sealed record MistakeItemDto(ExamQuestionDto Question, string? Selected, int WrongCount, DateTime LastAttemptedAt, ExamNodeDto? Topic, string? SubjectCode);

public sealed record MistakesDto(int Total, IReadOnlyList<SubjectCountDto> Subjects, IReadOnlyList<MistakeItemDto> Items);

public sealed record MyAttemptsDto(int Total, IReadOnlyList<SubjectCountDto> Subjects, IReadOnlyList<MyAttemptItemDto> Items);

/// <summary>A sitting in History: the attempt, the subjects it covered and its chapters with how many questions each had.</summary>
public sealed record MyAttemptItemDto(RecentAttempt Attempt, IReadOnlyList<SubjectCountDto> Subjects, IReadOnlyList<ChapterCountDto> Chapters);

public sealed record ChapterCountDto(string Code, string NameBn, string NameEn, int Count);

public sealed record CreateRevisionRequest(string? Subject);

/// <summary>Offset cursors for the History lists (small, per-student lists).</summary>
internal static class OffsetCursor
{
    public static int Decode(string? cursor)
    {
        if (string.IsNullOrEmpty(cursor)) return 0;
        try { return Math.Max(0, int.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(cursor)))); }
        catch (FormatException) { throw Errors.Validation("cursor", "Invalid cursor."); }
    }

    public static string? Next(int offset, int taken, int total) =>
        offset + taken < total ? Convert.ToBase64String(Encoding.UTF8.GetBytes((offset + taken).ToString())) : null;

    public static int Limit(int? limit)
    {
        var l = limit ?? 20;
        if (l is < 1 or > 50) throw Errors.Validation("limit", "Must be between 1 and 50.");
        return l;
    }
}

internal static class SubjectChips
{
    public static async Task<List<SubjectCountDto>> BuildAsync(ICatalogueApi catalogue, IEnumerable<long?> subjectIds, CancellationToken ct)
    {
        var counts = subjectIds.Where(s => s != null).GroupBy(s => s!.Value).ToDictionary(g => g.Key, g => g.Count());
        if (counts.Count == 0) return [];
        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(Subjects: counts.Keys.ToList()), ct);
        return counts.Where(c => names.Subjects.ContainsKey(c.Key))
            .Select(c => new SubjectCountDto(names.Subjects[c.Key].Code, names.Subjects[c.Key].NameBn, names.Subjects[c.Key].NameEn, c.Value))
            .OrderByDescending(c => c.Count).ThenBy(c => c.Code).ToList();
    }
}

/// <summary>GET /me/mistakes (GM-07): questions whose last answer was wrong, newest first, with the answer given and how often it went wrong.</summary>
public sealed class GetMistakes(ExamsDbContext db, ICatalogueApi catalogue, IExamQuestionSource source, ICurrentUser current)
{
    public async Task<(MistakesDto Data, string? NextCursor)> HandleAsync(string? subject, string? cursor, int? limit, CancellationToken ct)
    {
        var user = current.PublicId;
        var take = OffsetCursor.Limit(limit);
        var offset = OffsetCursor.Decode(cursor);

        var all = await db.QuestionStats.AsNoTracking()
            .Where(s => s.UserPublicId == user && s.IsMistake)
            .Select(s => new
            {
                s.QuestionId, s.LastAttemptedAt,
                SubjectId = db.Questions.Where(q => q.QuestionId == s.QuestionId).Select(q => q.SubjectId).FirstOrDefault(),
            })
            .ToListAsync(ct);
        var chips = await SubjectChips.BuildAsync(catalogue, all.Select(a => a.SubjectId), ct);

        var filtered = all;
        if (!string.IsNullOrWhiteSpace(subject))
        {
            var s = await catalogue.ResolveSubjectAsync(subject, ct) ?? throw Errors.NotFound("Subject not found.");
            filtered = all.Where(a => a.SubjectId == s.Id).ToList();
        }
        var page = filtered.OrderByDescending(a => a.LastAttemptedAt).ThenBy(a => a.QuestionId).Skip(offset).Take(take).ToList();
        var ids = page.Select(p => p.QuestionId).ToList();

        // The student's submitted answers to these questions, and the versions they saw.
        var answers = await db.Answers.AsNoTracking()
            .Where(a => ids.Contains(a.QuestionId)
                && db.Attempts.Any(t => t.Id == a.AttemptId && t.UserPublicId == user && t.Status == AttemptStatuses.Submitted))
            .Select(a => new { a.QuestionId, a.SelectedOption, a.IsCorrect, a.AnsweredAt })
            .ToListAsync(ct);
        var seen = await db.Questions.AsNoTracking()
            .Where(q => ids.Contains(q.QuestionId) && db.Attempts.Any(t => t.ExamId == q.ExamId && t.UserPublicId == user))
            .Select(q => new { q.QuestionId, q.QuestionVersion, q.TopicId, q.SubjectId })
            .ToListAsync(ct);
        var latest = seen.GroupBy(x => x.QuestionId).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.QuestionVersion).First());
        var views = await source.LoadAsync(latest.Values.Select(v => new QuestionVersionRef(v.QuestionId, v.QuestionVersion)).ToList(), ct);
        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Topics: latest.Values.Where(v => v.TopicId != null).Select(v => v.TopicId!.Value).Distinct().ToList(),
            Subjects: latest.Values.Where(v => v.SubjectId != null).Select(v => v.SubjectId!.Value).Distinct().ToList()), ct);

        var items = page.Where(p => views.ContainsKey(p.QuestionId) && latest.ContainsKey(p.QuestionId)).Select(p =>
        {
            var mine = answers.Where(a => a.QuestionId == p.QuestionId).ToList();
            var last = mine.Where(a => a.SelectedOption != null).OrderByDescending(a => a.AnsweredAt).FirstOrDefault();
            var v = latest[p.QuestionId];
            var topic = v.TopicId is { } t && names.Topics.TryGetValue(t, out var tn) ? new ExamNodeDto(tn.Code, tn.NameBn, tn.NameEn) : null;
            var subjectCode = v.SubjectId is { } s && names.Subjects.TryGetValue(s, out var sn) ? sn.Code : null;
            return new MistakeItemDto(AttemptEngine.ToDto(views[p.QuestionId], withAnswers: true), last?.IsCorrect == false ? last.SelectedOption : null,
                Math.Max(1, mine.Count(a => a.IsCorrect == false)), p.LastAttemptedAt, topic, subjectCode);
        }).ToList();

        return (new MistakesDto(filtered.Count, chips, items), OffsetCursor.Next(offset, page.Count, filtered.Count));
    }
}

/// <summary>GET /me/attempts (GM-07): submitted exams and drills, newest first.</summary>
public sealed class GetMyAttempts(ExamsDbContext db, ICatalogueApi catalogue, AttemptDescriber describer, ICurrentUser current)
{
    /// <summary>Kinds the History filter offers ("all" when null).</summary>
    public static readonly string[] Kinds = [ExamKinds.Mock, ExamKinds.QuickPractice, ExamKinds.SourcePaper];

    public async Task<(MyAttemptsDto Data, string? NextCursor)> HandleAsync(string? subject, string? kind, string? cursor, int? limit, CancellationToken ct)
    {
        if (kind is not null && !Kinds.Contains(kind)) throw Errors.Validation("kind", "Kind is mock, quick_practice or source_paper.");
        var user = current.PublicId;
        var take = OffsetCursor.Limit(limit);
        var offset = OffsetCursor.Decode(cursor);

        var mine = await db.Attempts.AsNoTracking()
            .Where(a => a.UserPublicId == user && a.Status == AttemptStatuses.Submitted)
            .Select(a => new { a.Id, a.ExamId, a.SubmittedAt, a.Exam!.Kind })
            .ToListAsync(ct);
        var examIds = mine.Select(m => m.ExamId).Distinct().ToList();
        var examSubjects = (await db.Questions.AsNoTracking().Where(q => examIds.Contains(q.ExamId) && q.SubjectId != null)
                .Select(q => new { q.ExamId, q.SubjectId }).Distinct().ToListAsync(ct))
            .GroupBy(x => x.ExamId).ToDictionary(g => g.Key, g => g.Select(x => x.SubjectId!.Value).ToHashSet());
        var chips = await SubjectChips.BuildAsync(catalogue,
            mine.SelectMany(m => examSubjects.GetValueOrDefault(m.ExamId) ?? []).Select(s => (long?)s), ct);

        var filtered = kind is null ? mine : mine.Where(m => m.Kind == kind).ToList();
        if (!string.IsNullOrWhiteSpace(subject))
        {
            var s = await catalogue.ResolveSubjectAsync(subject, ct) ?? throw Errors.NotFound("Subject not found.");
            filtered = filtered.Where(m => examSubjects.GetValueOrDefault(m.ExamId)?.Contains(s.Id) == true).ToList();
        }
        var pageIds = filtered.OrderByDescending(m => m.SubmittedAt).ThenByDescending(m => m.Id).Skip(offset).Take(take).Select(m => m.Id).ToList();
        var rows = await db.Attempts.AsNoTracking().Where(a => pageIds.Contains(a.Id)).Select(AttemptRow.Projection).ToListAsync(ct);
        var ordered = rows.OrderByDescending(r => r.SubmittedAt).ToList();
        var described = await describer.DescribeAsync(ordered, ct);

        // Subjects and chapters of each sitting on this page, with question counts (the chips on the History card).
        var pageExams = ordered.Select(r => r.ExamId).Distinct().ToList();
        var coverage = await db.Questions.AsNoTracking().Where(q => pageExams.Contains(q.ExamId))
            .GroupBy(q => new { q.ExamId, q.SubjectId, q.ChapterId })
            .Select(g => new { g.Key.ExamId, g.Key.SubjectId, g.Key.ChapterId, Count = g.Count() })
            .ToListAsync(ct);
        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Subjects: coverage.Where(c => c.SubjectId != null).Select(c => c.SubjectId!.Value).Distinct().ToList(),
            Chapters: coverage.Where(c => c.ChapterId != null).Select(c => c.ChapterId!.Value).Distinct().ToList()), ct);
        var items = ordered.Select((r, i) =>
        {
            var own = coverage.Where(c => c.ExamId == r.ExamId).ToList();
            var subjects = own.Where(c => c.SubjectId is { } s && names.Subjects.ContainsKey(s))
                .GroupBy(c => c.SubjectId!.Value)
                .Select(g => new SubjectCountDto(names.Subjects[g.Key].Code, names.Subjects[g.Key].NameBn, names.Subjects[g.Key].NameEn, g.Sum(x => x.Count)))
                .OrderByDescending(x => x.Count).ToList();
            var chapters = own.Where(c => c.ChapterId is { } ch && names.Chapters.ContainsKey(ch))
                .GroupBy(c => c.ChapterId!.Value)
                .Select(g => new ChapterCountDto(names.Chapters[g.Key].Code, names.Chapters[g.Key].NameBn, names.Chapters[g.Key].NameEn, g.Sum(x => x.Count)))
                .OrderByDescending(x => x.Count).ToList();
            return new MyAttemptItemDto(described[i], subjects, chapters);
        }).ToList();
        return (new MyAttemptsDto(filtered.Count, chips, items), OffsetCursor.Next(offset, pageIds.Count, filtered.Count));
    }
}

/// <summary>
/// POST /exams/revision — "ভুলগুলো দিয়ে রিভিশন": a quick-practice drill (instant feedback, untimed) from the student's own mistakes,
/// using the versions they answered. Up to <c>practice.question_count</c> questions, newest mistakes first.
/// </summary>
public sealed class CreateRevision(ExamsDbContext db, ICatalogueApi catalogue, ICurrentUser current, ISettings settings, ExamTitles titles)
{
    public async Task<ExamCreatedDto> HandleAsync(CreateRevisionRequest? body, CancellationToken ct)
    {
        var user = current.PublicId;
        long? subjectId = null;
        if (!string.IsNullOrWhiteSpace(body?.Subject))
            subjectId = (await catalogue.ResolveSubjectAsync(body.Subject, ct) ?? throw Errors.NotFound("Subject not found.")).Id;

        var count = await settings.GetAsync(SettingKeys.PracticeQuestionCount, ct);
        var mistakes = await db.QuestionStats.AsNoTracking()
            .Where(s => s.UserPublicId == user && s.IsMistake)
            .OrderByDescending(s => s.LastAttemptedAt)
            .Select(s => s.QuestionId)
            .ToListAsync(ct);
        var rows = await db.Questions.AsNoTracking()
            .Where(q => mistakes.Contains(q.QuestionId) && db.Attempts.Any(t => t.ExamId == q.ExamId && t.UserPublicId == user)
                && (q.QuestionType == "mcq" || q.QuestionType == "mcq_statement"))
            .ToListAsync(ct);
        var picks = mistakes
            .Select(id => rows.Where(r => r.QuestionId == id).OrderByDescending(r => r.QuestionVersion).FirstOrDefault())
            .Where(r => r is not null && (subjectId is null || r.SubjectId == subjectId))
            .Take(count)
            .Select(r => r!)
            .ToList();
        if (picks.Count == 0) throw Errors.Validation("subject", "No mistakes to revise yet.");

        var exam = new Exam
        {
            PublicId = PublicId.New("ex"), Kind = ExamKinds.QuickPractice, CreatedBy = user, QuestionType = ExamQuestionTypes.Mcq,
            Title = titles.Revision(),
            Questions = picks.Select((r, i) => new ExamQuestion
            {
                QuestionId = r.QuestionId, QuestionVersion = r.QuestionVersion, QuestionPublicId = r.QuestionPublicId, QuestionType = r.QuestionType,
                Position = i + 1, Marks = r.Marks, ChapterId = r.ChapterId, TopicId = r.TopicId, SubjectId = r.SubjectId, PaperId = r.PaperId,
            }).ToList(),
            QuestionCount = picks.Count,
            TotalMarks = picks.Sum(r => r.Marks),
        };
        db.Exams.Add(exam);
        await db.SaveChangesAsync(ct);
        return ExamRules.ToDto(exam, null);
    }
}

/// <summary><see cref="IExamProgressFacts"/>: per-subject totals and badge facts for the Progress screen.</summary>
internal sealed class ExamProgressFacts(ExamsDbContext db, ICatalogueApi catalogue) : IExamProgressFacts
{
    public async Task<ExamFacts> GetAsync(string userPublicId, CancellationToken ct = default)
    {
        var subjects = await db.SubjectStats.AsNoTracking().Where(s => s.UserPublicId == userPublicId).ToListAsync(ct);
        var names = subjects.Count == 0 ? null
            : await catalogue.DescribeNodesAsync(new CatalogueIds(Subjects: subjects.Select(s => s.SubjectId).ToList()), ct);
        var perfect = await db.Attempts.AsNoTracking().CountAsync(a => a.UserPublicId == userPublicId && a.Status == AttemptStatuses.Submitted
            && a.Exam!.QuestionCount >= 5 && a.CorrectCount == a.Exam.QuestionCount, ct);
        var submitted = await db.Attempts.AsNoTracking().CountAsync(a => a.UserPublicId == userPublicId && a.Status == AttemptStatuses.Submitted, ct);
        var rows = subjects.Where(s => names!.Subjects.ContainsKey(s.SubjectId))
            .Select(s => new SubjectFacts(names!.Subjects[s.SubjectId].Code, names.Subjects[s.SubjectId].NameBn, s.Correct, s.Wrong, s.Skipped, names.Subjects[s.SubjectId].NameEn))
            .OrderByDescending(s => s.Correct + s.Wrong + s.Skipped).ToList();
        return new ExamFacts(submitted, rows.Sum(r => r.Correct + r.Wrong), perfect, rows);
    }
}
