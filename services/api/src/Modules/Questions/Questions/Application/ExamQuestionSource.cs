using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Modules.Questions.Contracts;
using SikkhaMontri.Modules.Questions.Domain;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Modules.Questions.Application;

/// <summary><see cref="IExamQuestionSource"/>: published, not on report hold, matching scope, standard and type.</summary>
internal sealed class ExamQuestionSource(QuestionsDbContext db) : IExamQuestionSource
{
    private static string[] TypesFor(string family) => family switch
    {
        ExamQuestionTypes.Mcq => [QuestionTypes.Mcq, QuestionTypes.McqStatement],
        ExamQuestionTypes.Cq => [QuestionTypes.Cq],
        ExamQuestionTypes.Written => [QuestionTypes.Written, QuestionTypes.Knowledge, QuestionTypes.Comprehension],
        _ => throw new ArgumentOutOfRangeException(nameof(family), family, "Unknown question family."),
    };

    /// <summary>Exam-ready: published and not held back by reports.</summary>
    private IQueryable<Question> Ready() =>
        db.Questions.AsNoTracking().Where(q => q.Status == QuestionStatuses.Published && q.PublishedVersion != null && q.ReportHoldAt == null);

    private IQueryable<Question> Matching(QuestionPickRequest r)
    {
        var types = TypesFor(r.QuestionType);
        var q = Ready().Where(x => types.Contains(x.Type));

        // Whole chapters, plus chapters narrowed to topics: (chapter in wholeChapters) OR (topic in topics).
        var whole = r.Scopes.Where(s => s.TopicIds is not { Count: > 0 }).Select(s => s.ChapterId).Distinct().ToList();
        var topics = r.Scopes.Where(s => s.TopicIds is { Count: > 0 }).SelectMany(s => s.TopicIds!).Distinct().ToList();
        q = q.Where(x => (x.ChapterId != null && whole.Contains(x.ChapterId.Value)) || (x.TopicId != null && topics.Contains(x.TopicId.Value)));

        if (r.StandardIds.Count > 0)
        {
            var standards = r.StandardIds.ToList();
            q = q.Where(x => db.StandardTags.Any(t => t.QuestionId == x.Id && standards.Contains(t.StandardId)));
        }
        return q;
    }

    private static PickedQuestion ToPick(Question x) =>
        new(x.Id, x.PublicId, x.PublishedVersion!.Value, x.Type, x.Marks, x.SubjectId, x.ChapterId, x.TopicId, x.PaperId);

    public Task<int> CountAsync(QuestionPickRequest request, CancellationToken ct = default) => Matching(request).CountAsync(ct);

    public async Task<IReadOnlyList<PickedQuestion>> PickAsync(QuestionPickRequest request, CancellationToken ct = default)
    {
        if (request.Count <= 0) return [];
        var matching = Matching(request);
        var picked = new List<Question>();

        if (request.PreferQuestionIds is { Count: > 0 } prefer)
        {
            var ids = prefer.ToList();
            picked.AddRange(await matching.Where(x => ids.Contains(x.Id)).OrderBy(_ => EF.Functions.Random()).Take(request.Count).ToListAsync(ct));
        }
        var rest = request.Count - picked.Count;
        if (rest > 0)
        {
            var taken = picked.Select(p => p.Id).ToList();
            picked.AddRange(await matching.Where(x => !taken.Contains(x.Id)).OrderBy(_ => EF.Functions.Random()).Take(rest).ToListAsync(ct));
        }

        // A stimulus set reads best in order: keep set members together, by stimulus order.
        return picked
            .OrderBy(x => x.StimulusId is null ? 0 : 1).ThenBy(x => x.StimulusId).ThenBy(x => x.StimulusOrder)
            .Select(ToPick).ToList();
    }

    public async Task<PaperForExam?> GetPaperAsync(string paperPublicId, CancellationToken ct = default)
    {
        var paper = await db.SourcePapers.AsNoTracking().FirstOrDefaultAsync(p => p.PublicId == paperPublicId && p.IsPublished, ct);
        if (paper is null) return null;
        var rows = await db.SourcePaperQuestions.AsNoTracking()
            .Where(x => x.SourcePaperId == paper.Id)
            .Join(Ready(), x => x.QuestionId, q => q.Id, (x, q) => new { x.QuestionNo, x.Marks, Question = q })
            .OrderBy(x => x.QuestionNo)
            .ToListAsync(ct);

        var family = paper.Kind switch
        {
            "board_cq" => ExamQuestionTypes.Cq,
            "admission_written" => ExamQuestionTypes.Written,
            _ => ExamQuestionTypes.Mcq,
        };
        return new PaperForExam(paper.Id, paper.PublicId, paper.Kind, paper.TitleBn, paper.SubjectId, paper.DurationMin, paper.TotalMarks, family,
            rows.Select(x => new PaperExamItem(x.QuestionNo, x.Marks ?? x.Question.Marks, ToPick(x.Question))).ToList());
    }

    public async Task<IReadOnlyDictionary<long, ExamQuestionView>> LoadAsync(IReadOnlyCollection<QuestionVersionRef> refs, CancellationToken ct = default)
    {
        if (refs.Count == 0) return new Dictionary<long, ExamQuestionView>();
        var ids = refs.Select(r => r.QuestionId).Distinct().ToList();
        var wanted = refs.ToDictionary(r => r.QuestionId, r => r.Version);

        var questions = await db.Questions.IgnoreQueryFilters().AsNoTracking().Where(q => ids.Contains(q.Id))
            .Select(q => new { q.Id, q.PublicId, q.Type, q.StimulusId, q.StimulusOrder, q.Difficulty }).ToListAsync(ct);
        var versions = (await db.Versions.AsNoTracking().Where(v => ids.Contains(v.QuestionId)).ToListAsync(ct))
            .Where(v => wanted[v.QuestionId] == v.VersionNo).ToDictionary(v => v.QuestionId);
        var stimulusIds = questions.Where(q => q.StimulusId != null).Select(q => q.StimulusId!.Value).Distinct().ToList();
        var stimuli = stimulusIds.Count == 0 ? [] : await db.Stimuli.AsNoTracking().Where(s => stimulusIds.Contains(s.Id)).ToDictionaryAsync(s => s.Id, ct);

        var result = new Dictionary<long, ExamQuestionView>();
        foreach (var q in questions)
        {
            if (!versions.TryGetValue(q.Id, out var v)) continue;
            var c = QuestionContent.FromJson(v.BodyJson);
            var st = q.StimulusId is { } sid && stimuli.TryGetValue(sid, out var s) ? s : null;
            result[q.Id] = new ExamQuestionView(q.Id, q.PublicId, v.VersionNo, q.Type, c.Body, st?.PublicId, st?.BodyMd, q.StimulusOrder,
                c.Options.Select(o => new ExamOptionView(o.Label, o.Body, o.IsCorrect)).ToList(),
                c.Statements.Select(x => new ExamStatementView(x.Numeral, x.Body)).ToList(),
                c.CqParts.Select(p => new ExamCqPartView(p.Part, p.Kind, p.Marks, p.Body, p.Answer)).ToList(),
                c.Answer, q.Difficulty);
        }
        return result;
    }
}
