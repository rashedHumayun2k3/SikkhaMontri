namespace SikkhaMontri.Modules.Questions.Contracts;

/// <summary>Published-question counts for the catalogue (subject tiles, chapter and topic rows).</summary>
public interface IQuestionStats
{
    /// <summary>Counts of published questions per subject, chapter and topic id.</summary>
    Task<QuestionCounts> CountPublishedAsync(CancellationToken ct = default);
}

public sealed record QuestionCounts(
    IReadOnlyDictionary<long, int> BySubject,
    IReadOnlyDictionary<long, int> ByChapter,
    IReadOnlyDictionary<long, int> ByTopic)
{
    public static readonly QuestionCounts Empty = new(new Dictionary<long, int>(), new Dictionary<long, int>(), new Dictionary<long, int>());
}
