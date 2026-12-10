using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Exams.Infrastructure;

namespace SikkhaMontri.Modules.Exams.Application;

/// <param name="Topic">Topic public id (t_…).</param>
/// <param name="Chapter">Chapter code.</param>
/// <param name="ProgressPct">correct ÷ max(attempted, one drill), 0–100: one lucky answer is not mastery.</param>
public sealed record TopicProgressDto(string Topic, string Chapter, int Attempted, int Correct, int ProgressPct, DateTime LastPracticedAt);

/// <param name="MasteredPct">From this progress a topic shows as mastered (green).</param>
/// <param name="DrillSize">Questions in one quick-practice drill.</param>
public sealed record PracticeProgressDto(int MasteredPct, int DrillSize, IReadOnlyList<TopicProgressDto> Topics);

/// <summary>GET /practice/progress: the signed-in student's topic progress in a subject or a chapter (mockup 10). Untouched topics are left out.</summary>
public sealed class GetPracticeProgress(ExamsDbContext db, ICatalogueApi catalogue, ICurrentUser current, ISettings settings)
{
    public const int MasteredPct = 80;

    public async Task<PracticeProgressDto> HandleAsync(string? subject, string? chapter, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(subject) == string.IsNullOrWhiteSpace(chapter))
            throw Errors.Validation("subject", "Give a subject or a chapter.");

        var user = current.PublicId;
        var rows = db.TopicProgress.AsNoTracking().Where(p => p.UserPublicId == user);
        if (!string.IsNullOrWhiteSpace(chapter))
        {
            var c = await catalogue.ResolveChapterAsync(chapter, ct) ?? throw Errors.NotFound("Chapter not found.");
            rows = rows.Where(p => p.ChapterId == c.Id);
        }
        else
        {
            var s = await catalogue.ResolveSubjectAsync(subject!, ct) ?? throw Errors.NotFound("Subject not found.");
            rows = rows.Where(p => p.SubjectId == s.Id);
        }

        var list = await rows.Where(p => p.ChapterId != null).ToListAsync(ct);
        var drill = await settings.GetAsync(SettingKeys.PracticeQuestionCount, ct);
        var names = list.Count == 0
            ? null
            : await catalogue.DescribeNodesAsync(new CatalogueIds(
                Topics: list.Select(p => p.TopicId).Distinct().ToList(),
                Chapters: list.Select(p => p.ChapterId!.Value).Distinct().ToList()), ct);

        var topics = list
            .Where(p => names!.Topics.ContainsKey(p.TopicId) && names.Chapters.ContainsKey(p.ChapterId!.Value))
            .Select(p => new TopicProgressDto(
                names!.Topics[p.TopicId].Code, names.Chapters[p.ChapterId!.Value].Code, p.Attempted, p.Correct,
                Pct(p.Correct, p.Attempted, drill), p.LastPracticedAt))
            .OrderByDescending(t => t.LastPracticedAt)
            .ToList();
        return new PracticeProgressDto(MasteredPct, drill, topics);
    }

    internal static int Pct(int correct, int attempted, int drill) =>
        Math.Clamp((int)Math.Round(100.0 * correct / Math.Max(Math.Max(attempted, drill), 1)), 0, 100);
}
