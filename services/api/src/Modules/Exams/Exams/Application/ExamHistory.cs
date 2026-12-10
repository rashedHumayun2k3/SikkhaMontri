using SikkhaMontri.BuildingBlocks.Http;
using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Exams.Contracts;
using SikkhaMontri.Modules.Exams.Domain;
using SikkhaMontri.Modules.Exams.Infrastructure;

namespace SikkhaMontri.Modules.Exams.Application;

/// <summary><see cref="IExamHistory"/>: counts by kind, recent submitted attempts, the open sitting and weakest topics.</summary>
internal sealed class ExamHistory(ExamsDbContext db, ICatalogueApi catalogue, AttemptEngine engine, AttemptDescriber describer, ExamTitles titles) : IExamHistory
{
    /// <summary>A topic needs this many answers before it can be called weak.</summary>
    public const int WeakTopicMinAnswers = 3;

    public async Task<ExamHistorySummary> GetSummaryAsync(string userPublicId, int recentCount, CancellationToken ct = default)
    {
        var submitted = db.Attempts.AsNoTracking().Where(a => a.UserPublicId == userPublicId && a.Status == AttemptStatuses.Submitted);
        var byKind = await submitted.GroupBy(a => a.Exam!.Kind).Select(g => new { Kind = g.Key, Count = g.Count() }).ToListAsync(ct);
        int Count(string kind) => byKind.FirstOrDefault(k => k.Kind == kind)?.Count ?? 0;

        var recent = await submitted.OrderByDescending(a => a.SubmittedAt).Take(recentCount).Select(AttemptRow.Projection).ToListAsync(ct);

        // Weakest topics: lowest accuracy among topics with enough answers.
        var weak = await db.TopicProgress.AsNoTracking()
            .Where(t => t.UserPublicId == userPublicId && t.Attempted >= WeakTopicMinAnswers && t.Correct < t.Attempted)
            .OrderBy(t => (double)t.Correct / t.Attempted).ThenByDescending(t => t.Attempted).Take(3).ToListAsync(ct);

        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Subjects: weak.Where(w => w.SubjectId != null).Select(w => w.SubjectId!.Value).Distinct().ToList(),
            Chapters: weak.Where(w => w.ChapterId != null).Select(w => w.ChapterId!.Value).Distinct().ToList(),
            Topics: weak.Select(w => w.TopicId).ToList()), ct);

        var recentDtos = await describer.DescribeAsync(recent, ct);

        // Points still owed (Progress was down at submit time): record them now so Home shows the right totals.
        foreach (var owed in recent.Where(r => r.PointsAwarded is null))
            await engine.EnsureRecordedAsync(await engine.LoadOwnAsync(owed.AttemptId, userPublicId, ct), ct);

        var open = await db.Attempts.AsNoTracking()
            .Where(a => a.UserPublicId == userPublicId && a.Status == AttemptStatuses.InProgress
                && (a.DeadlineAt == null || a.DeadlineAt > engine.Now))
            .OrderByDescending(a => a.StartedAt)
            .Select(a => new { a.PublicId, a.ExamId, a.Exam!.Kind, a.Exam.Title, a.Exam.QuestionCount, a.DeadlineAt, Answered = a.Answers.Count(x => x.SelectedOption != null) })
            .FirstOrDefaultAsync(ct);

        var weakDtos = weak.Select(w => new WeakTopic(
            names.Topics.TryGetValue(w.TopicId, out var tn) ? tn.Code : "", tn?.NameBn ?? "",
            w.ChapterId is { } ch && names.Chapters.TryGetValue(ch, out var cn) ? cn.NameBn : null,
            w.SubjectId is { } s && names.Subjects.TryGetValue(s, out var sn) ? sn.Code : null,
            w.Attempted, w.Correct, (int)Math.Round(w.Correct * 100m / w.Attempted),
            tn?.NameEn ?? "", w.ChapterId is { } ch2 && names.Chapters.TryGetValue(ch2, out var cn2) ? cn2.NameEn : null)).ToList();

        return new ExamHistorySummary(
            byKind.Sum(k => k.Count), Count(ExamKinds.Mock), Count(ExamKinds.QuickPractice), Count(ExamKinds.SourcePaper),
            recentDtos, open is null ? null : new ResumeAttempt(open.PublicId, open.Kind,
                (await titles.ForAsync([new ExamTitleSource(open.ExamId, open.Kind, open.Title)], ct))[open.ExamId], open.Answered, open.QuestionCount, open.DeadlineAt),
            weakDtos);
    }
}

/// <summary>A submitted attempt as listed on Home and in History.</summary>
public sealed record AttemptRow(
    long ExamId, string AttemptId, string Kind, string Title, DateTime SubmittedAt, int Correct, int Wrong, int Skipped, int QuestionCount,
    decimal Score, decimal TotalMarks, int AccuracyPct, int? PointsAwarded)
{
    public static readonly System.Linq.Expressions.Expression<Func<ExamAttempt, AttemptRow>> Projection = a => new AttemptRow(
        a.ExamId, a.PublicId, a.Exam!.Kind, a.Exam.Title, a.SubmittedAt!.Value, a.CorrectCount, a.WrongCount, a.SkippedCount, a.Exam.QuestionCount,
        a.Score, a.Exam.TotalMarks, a.AccuracyPct, a.PointsAwarded);
}

/// <summary>Headings for attempts: the paper or subject when an exam covers one, and the chapter when it covers one.</summary>
public sealed class AttemptDescriber(ExamsDbContext db, ICatalogueApi catalogue, IRequestLocale locale, ExamTitles titles)
{
    public async Task<List<RecentAttempt>> DescribeAsync(IReadOnlyList<AttemptRow> rows, CancellationToken ct)
    {
        if (rows.Count == 0) return [];
        var examIds = rows.Select(r => r.ExamId).Distinct().ToList();
        var examTitles = await titles.ForAsync(rows.Select(r => new ExamTitleSource(r.ExamId, r.Kind, r.Title)).ToList(), ct);
        var coverage = await db.Questions.AsNoTracking().Where(q => examIds.Contains(q.ExamId))
            .GroupBy(q => q.ExamId)
            .Select(g => new
            {
                ExamId = g.Key,
                Subjects = g.Select(q => q.SubjectId).Distinct().Count(), SubjectId = g.Max(q => q.SubjectId),
                Papers = g.Select(q => q.PaperId).Distinct().Count(), PaperId = g.Max(q => q.PaperId),
                Chapters = g.Select(q => q.ChapterId).Distinct().Count(), ChapterId = g.Max(q => q.ChapterId),
            })
            .ToDictionaryAsync(x => x.ExamId, ct);
        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Subjects: coverage.Values.Where(c => c.SubjectId != null).Select(c => c.SubjectId!.Value).Distinct().ToList(),
            Papers: coverage.Values.Where(c => c.PaperId != null).Select(c => c.PaperId!.Value).Distinct().ToList(),
            Chapters: coverage.Values.Where(c => c.ChapterId != null).Select(c => c.ChapterId!.Value).Distinct().ToList()), ct);

        return rows.Select(r =>
        {
            var c = coverage.GetValueOrDefault(r.ExamId);
            string? heading = null, detail = null, subjectCode = null;
            if (c is not null)
            {
                if (c.Subjects == 1 && c.SubjectId is { } s && names.Subjects.TryGetValue(s, out var sn)) { heading = locale.Pick(sn.NameBn, sn.NameEn); subjectCode = sn.Code; }
                if (c.Papers == 1 && c.PaperId is { } p && names.Papers.TryGetValue(p, out var pn)) heading = locale.Pick(pn.NameBn, pn.NameEn);
                if (c.Chapters == 1 && c.ChapterId is { } ch && names.Chapters.TryGetValue(ch, out var cn)) detail = locale.Pick(cn.NameBn, cn.NameEn);
            }
            var title = examTitles[r.ExamId];
            return new RecentAttempt(r.AttemptId, r.Kind, title, heading ?? title, detail, subjectCode, r.SubmittedAt,
                r.Correct, r.Wrong, r.Skipped, r.QuestionCount, r.Score, r.TotalMarks, r.AccuracyPct);
        }).ToList();
    }
}
