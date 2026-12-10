using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Exams.Domain;
using SikkhaMontri.Modules.Exams.Infrastructure;
using SikkhaMontri.Modules.Questions.Contracts;

namespace SikkhaMontri.Modules.Exams.Application.Dev;

/// <summary>One past sitting for the demo student.</summary>
/// <param name="Kind">quick_practice, mock or source_paper.</param>
/// <param name="Source">Chapter codes (comma-separated) for practice and mocks; a paper public id for source_paper.</param>
/// <param name="Accuracy">Share of answers that are right (0–1); a few questions are left blank.</param>
/// <param name="LeaveOpen">Start it but do not submit (shows as "continue" on Home).</param>
public sealed record DemoSitting(string Kind, string Source, DateTime AtUtc, double Accuracy, bool LeaveOpen = false);

/// <summary>
/// Development only: replays sittings through the real <see cref="AttemptEngine"/>, so scores, stats, points and streaks are exactly
/// what students would get. Uses only published questions from the seed.
/// </summary>
public sealed class DemoExamHistory(ExamsDbContext db, IExamQuestionSource source, ICatalogueApi catalogue, AttemptEngine engine, CreateFromPaper fromPaper)
{
    public Task<bool> HasHistoryAsync(string user, CancellationToken ct) => db.Attempts.AnyAsync(a => a.UserPublicId == user, ct);

    public async Task SeedAsync(string user, IReadOnlyList<DemoSitting> plan, int seed, CancellationToken ct)
    {
        var rng = new Random(seed);
        foreach (var s in plan.OrderBy(p => p.AtUtc))
        {
            var exam = s.Kind == ExamKinds.SourcePaper ? await PaperExamAsync(s.Source, ct) : await BuiltExamAsync(user, s, ct);
            if (exam is null || exam.Questions.Count == 0) continue;

            var started = s.AtUtc.AddMinutes(-Math.Min(exam.DurationMin ?? 12, 12));
            var attempt = new ExamAttempt
            {
                PublicId = PublicId.New("at"), ExamId = exam.Id, UserPublicId = user, StartedAt = started,
                DeadlineAt = exam.DurationMin is { } m ? started.AddMinutes(m) : null,
            };
            db.Attempts.Add(attempt);
            await db.SaveChangesAsync(ct);

            db.ChangeTracker.Clear();
            var a = await engine.LoadOwnAsync(attempt.PublicId, user, ct);
            var views = await engine.ViewsAsync(a.Exam!, ct);
            // An open sitting looks half done: only the first ~40% answered.
            var answerUpTo = s.LeaveOpen ? Math.Max(1, (int)Math.Round(a.Exam!.Questions.Count * 0.4)) : int.MaxValue;
            foreach (var q in a.Exam!.Questions.OrderBy(q => q.Position).Take(answerUpTo))
            {
                if (!AttemptEngine.IsOptionType(q.QuestionType) || !views.TryGetValue(q.QuestionId, out var v) || rng.NextDouble() < 0.08) continue;
                var correct = v.Options.First(o => o.IsCorrect).Label;
                var wrong = v.Options.Where(o => !o.IsCorrect).Select(o => o.Label).ToList();
                var option = rng.NextDouble() < s.Accuracy || wrong.Count == 0 ? correct : wrong[rng.Next(wrong.Count)];
                a.Answers.Add(new AttemptAnswer { QuestionId = q.QuestionId, SelectedOption = option, AnsweredAt = started.AddMinutes(1) });
            }
            await db.SaveChangesAsync(ct);
            if (!s.LeaveOpen) await engine.SubmitAsync(a, auto: false, ct, at: s.AtUtc);
            db.ChangeTracker.Clear();
        }
    }

    private async Task<Exam?> PaperExamAsync(string paperId, CancellationToken ct)
    {
        var dto = await fromPaper.HandleAsync(paperId, ct);
        return await db.Exams.Include(e => e.Questions).FirstAsync(e => e.PublicId == dto.ExamId, ct);
    }

    private async Task<Exam?> BuiltExamAsync(string user, DemoSitting s, CancellationToken ct)
    {
        var chapters = new List<ChapterInfo>();
        foreach (var code in s.Source.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            if (await catalogue.ResolveChapterAsync(code, ct) is { } c) chapters.Add(c);
        if (chapters.Count == 0) return null;

        var picks = await source.PickAsync(new QuestionPickRequest(chapters.Select(c => new ScopeFilter(c.Id)).ToList(), [], ExamQuestionTypes.Mcq, 10), ct);
        if (picks.Count == 0) return null;

        var mock = s.Kind == ExamKinds.Mock;
        var subjects = await catalogue.DescribeSubjectsAsync(chapters.Select(c => c.SubjectId).Distinct().ToList(), ct);
        var exam = new Exam
        {
            PublicId = PublicId.New("ex"), Kind = mock ? ExamKinds.Mock : ExamKinds.QuickPractice, CreatedBy = user,
            Title = mock ? $"মক পরীক্ষা · {string.Join(", ", subjects.Select(x => x.NameBn))}" : $"দ্রুত প্র্যাকটিস · {chapters[0].NameBn}",
            DurationMin = mock ? 10 : null, CreatedAt = s.AtUtc.AddMinutes(-15),
            IdempotencyKey = mock ? $"demo-{Guid.NewGuid():N}" : null,
            Scopes = chapters.Select(c => new ExamScope { SubjectId = c.SubjectId, PaperId = c.PaperId, ChapterId = c.Id }).ToList(),
        };
        ExamRules.AddQuestions(exam, picks.Select(p => (p, p.Marks)).ToList());
        db.Exams.Add(exam);
        await db.SaveChangesAsync(ct);
        return exam;
    }
}
