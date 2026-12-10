using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Http;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Exams.Domain;
using SikkhaMontri.Modules.Exams.Infrastructure;

namespace SikkhaMontri.Modules.Exams.Application;

/// <summary>
/// Titles of the exams the server builds (mock, quick practice, mistakes revision), in the request language. They are made
/// from the exam's scopes each time they are read, so an exam created in Bangla reads in English after the student switches.
/// Paper exams keep their stored title (it is the paper's own name).
/// </summary>
public sealed class ExamTitles(ExamsDbContext db, ICatalogueApi catalogue, IRequestLocale locale)
{
    public string Mock(IEnumerable<string> subjectNames) => $"{locale.Pick("মক পরীক্ষা", "Mock exam")} · {string.Join(", ", subjectNames)}";

    public string Practice(string name) => $"{locale.Pick("দ্রুত প্র্যাকটিস", "Quick practice")} · {name}";

    public string Revision() => locale.Pick("ভুলগুলোর রিভিশন", "Mistakes revision");

    public string Name(string bn, string? en) => locale.Pick(bn, en);

    public async Task<string> ForAsync(Exam exam, CancellationToken ct) =>
        (await ForAsync([new ExamTitleSource(exam.Id, exam.Kind, exam.Title)], ct))[exam.Id];

    /// <summary>Exam id → title for each exam given (the stored title when it cannot be rebuilt).</summary>
    public async Task<IReadOnlyDictionary<long, string>> ForAsync(IReadOnlyCollection<ExamTitleSource> exams, CancellationToken ct)
    {
        var result = new Dictionary<long, string>();
        foreach (var e in exams) result[e.ExamId] = e.Title;
        var built = exams.Where(e => e.Kind is ExamKinds.Mock or ExamKinds.QuickPractice).Select(e => e.ExamId).Distinct().ToList();
        if (built.Count == 0) return result;

        var scopes = await db.Scopes.AsNoTracking().Where(s => built.Contains(s.ExamId)).ToListAsync(ct);
        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Subjects: scopes.Select(s => s.SubjectId).Distinct().ToList(),
            Chapters: scopes.Select(s => s.ChapterId).Distinct().ToList(),
            Topics: scopes.Where(s => s.TopicId != null).Select(s => s.TopicId!.Value).Distinct().ToList()), ct);

        foreach (var e in exams.Where(e => built.Contains(e.ExamId)))
        {
            var own = scopes.Where(s => s.ExamId == e.ExamId).ToList();
            if (e.Kind == ExamKinds.Mock)
            {
                var subjects = own.Select(s => s.SubjectId).Distinct()
                    .Select(id => names.Subjects.TryGetValue(id, out var n) ? Name(n.NameBn, n.NameEn) : null)
                    .OfType<string>().ToList();
                if (subjects.Count > 0) result[e.ExamId] = Mock(subjects);
            }
            else if (own.Count == 0)
            {
                result[e.ExamId] = Revision(); // the revision drill is the only quick practice without scopes
            }
            else
            {
                var s = own[0];
                NodeName? node = s.TopicId is { } t && names.Topics.TryGetValue(t, out var tn) ? tn
                    : names.Chapters.TryGetValue(s.ChapterId, out var cn) ? cn : null;
                if (node is not null) result[e.ExamId] = Practice(Name(node.NameBn, node.NameEn));
            }
        }
        return result;
    }
}

public sealed record ExamTitleSource(long ExamId, string Kind, string Title);
