namespace SikkhaMontri.Modules.Questions.Contracts;

/// <summary>
/// Published questions for exams (M4). The Exams module freezes what it gets here (question id + version + marks) and never
/// reads question tables. Questions on report hold (3+ open reports) are always left out.
/// </summary>
public interface IExamQuestionSource
{
    /// <summary>Random published questions matching the request, at most <see cref="QuestionPickRequest.Count"/>.</summary>
    Task<IReadOnlyList<PickedQuestion>> PickAsync(QuestionPickRequest request, CancellationToken ct = default);

    /// <summary>How many published questions match (for "only N available").</summary>
    Task<int> CountAsync(QuestionPickRequest request, CancellationToken ct = default);

    /// <summary>A published past paper with its exam-ready questions in paper order; null when missing or unpublished.</summary>
    Task<PaperForExam?> GetPaperAsync(string paperPublicId, CancellationToken ct = default);

    /// <summary>
    /// The wording of exactly these question versions (what an exam froze), with the correct options and model answers.
    /// The Exams module decides what a student may see; held or later-edited questions still load, so old exams stay readable.
    /// </summary>
    Task<IReadOnlyDictionary<long, ExamQuestionView>> LoadAsync(IReadOnlyCollection<QuestionVersionRef> refs, CancellationToken ct = default);
}

public sealed record QuestionVersionRef(long QuestionId, int Version);

/// <summary>One frozen question version, answers included (the caller strips them before submit).</summary>
public sealed record ExamQuestionView(
    long QuestionId, string PublicId, int Version, string Type, string Body, string? StimulusId, string? StimulusBody, int? StimulusOrder,
    IReadOnlyList<ExamOptionView> Options, IReadOnlyList<ExamStatementView> Statements, IReadOnlyList<ExamCqPartView> CqParts,
    string? ModelAnswer, int Difficulty);

public sealed record ExamOptionView(string Label, string Body, bool IsCorrect);
public sealed record ExamStatementView(string Numeral, string Body);
public sealed record ExamCqPartView(string Part, string Kind, decimal Marks, string Body, string? Answer);

/// <summary>Question families the exam builder offers.</summary>
public static class ExamQuestionTypes
{
    /// <summary>MCQ and multi-statement MCQ.</summary>
    public const string Mcq = "mcq";
    /// <summary>Creative questions (4 parts).</summary>
    public const string Cq = "cq";
    /// <summary>Written, knowledge (ক ভাণ্ডার) and comprehension (খ ভাণ্ডার).</summary>
    public const string Written = "written";
    public static readonly string[] All = [Mcq, Cq, Written];
}

/// <summary>One scope from builder step 1: a chapter, optionally narrowed to some of its topics.</summary>
public sealed record ScopeFilter(long ChapterId, IReadOnlyList<long>? TopicIds = null);

/// <param name="Scopes">Chapters (and topics); a question matches if it is in any scope.</param>
/// <param name="StandardIds">If any, the question must carry at least one of them.</param>
/// <param name="QuestionType">One of <see cref="ExamQuestionTypes"/>.</param>
/// <param name="PreferQuestionIds">Picked first when they match (past mistakes); the rest is random.</param>
public sealed record QuestionPickRequest(
    IReadOnlyList<ScopeFilter> Scopes,
    IReadOnlyList<long> StandardIds,
    string QuestionType,
    int Count,
    IReadOnlyCollection<long>? PreferQuestionIds = null);

/// <summary>A frozen pick: internal question id, the published version used, its type and marks, and where it sits.</summary>
public sealed record PickedQuestion(long QuestionId, string PublicId, int Version, string Type, decimal Marks, long SubjectId, long? ChapterId, long? TopicId, long? PaperId = null);

public sealed record PaperForExam(
    long Id, string PublicId, string Kind, string TitleBn, long? SubjectId, int? DurationMin, decimal? TotalMarks, string QuestionType,
    IReadOnlyList<PaperExamItem> Items);

public sealed record PaperExamItem(int No, decimal Marks, PickedQuestion Question);
