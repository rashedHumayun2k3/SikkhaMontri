using SikkhaMontri.BuildingBlocks.Persistence;

namespace SikkhaMontri.Modules.Questions.Domain;

public static class QuestionTypes
{
    public const string Mcq = "mcq";
    /// <summary>The i/ii/iii "which is correct?" format.</summary>
    public const string McqStatement = "mcq_statement";
    /// <summary>Creative question with four parts (ka, kha, ga, gha).</summary>
    public const string Cq = "cq";
    public const string Written = "written";
    /// <summary>Ka bhandar: short knowledge question.</summary>
    public const string Knowledge = "knowledge";
    /// <summary>Kha bhandar: short comprehension question.</summary>
    public const string Comprehension = "comprehension";
    public static readonly string[] All = [Mcq, McqStatement, Cq, Written, Knowledge, Comprehension];
    public static bool HasOptions(string type) => type is Mcq or McqStatement;
}

/// <summary>Content workflow (admin doc): only <see cref="Published"/> questions reach students.</summary>
public static class QuestionStatuses
{
    public const string Draft = "draft";
    public const string InReview = "in_review";
    public const string ChangesRequested = "changes_requested";
    public const string Approved = "approved";
    public const string Published = "published";
    public const string Archived = "archived";
    public static readonly string[] All = [Draft, InReview, ChangesRequested, Approved, Published, Archived];
}

/// <summary>
/// questions.questions — identity and placement of a question. Its wording lives in <see cref="QuestionVersion"/>:
/// editing creates a new version, and students only ever see <see cref="PublishedVersion"/>.
/// Catalogue ids (subject, paper, chapter, topic) are checked through ICatalogueApi, not database foreign keys.
/// </summary>
public sealed class Question : Entity, IHasPublicId, ISoftDelete
{
    public string PublicId { get; set; } = "";
    public string Type { get; set; } = QuestionTypes.Mcq;
    public long SubjectId { get; set; }
    public long? PaperId { get; set; }
    public long? ChapterId { get; set; }
    public long? TopicId { get; set; }
    public long? StimulusId { get; set; }
    public QuestionStimulus? Stimulus { get; set; }
    /// <summary>Position inside a stimulus set (7.1, 7.2 …).</summary>
    public int? StimulusOrder { get; set; }
    public byte Difficulty { get; set; } = 3;
    public decimal Marks { get; set; } = 1;
    public string Status { get; set; } = QuestionStatuses.Draft;
    public int CurrentVersion { get; set; } = 1;
    public int? PublishedVersion { get; set; }
    /// <summary>Staff ids (admin module, later).</summary>
    public long? AuthorId { get; set; }
    public long? ReviewerId { get; set; }
    public DateTime? PublishAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    /// <summary>Normalised text of the published version (body, options, statements, CQ parts, stimulus) for search (QB-08).</summary>
    public string SearchText { get; set; } = "";
    /// <summary>Set when reports.auto_hide_threshold students have open reports: exams (M4) leave the question out until staff resolve it.</summary>
    public DateTime? ReportHoldAt { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public List<QuestionVersion> Versions { get; set; } = [];
    public List<QuestionStandardTag> Standards { get; set; } = [];
    public List<QuestionSourceLabel> Labels { get; set; } = [];
}

/// <summary>questions.question_versions — immutable wording of one version (JSON <see cref="QuestionContent"/>).</summary>
public sealed class QuestionVersion : Entity
{
    public long QuestionId { get; set; }
    public int VersionNo { get; set; }
    public string BodyJson { get; set; } = "{}";
    public long? CreatedBy { get; set; }
}

/// <summary>questions.question_stimuli — shared passage or diagram for a stimulus set or a CQ.</summary>
public sealed class QuestionStimulus : Entity, IHasPublicId
{
    public string PublicId { get; set; } = "";
    public string BodyMd { get; set; } = "";
}

/// <summary>questions.question_standard_tags — a question can be Academic and Engineering at once.</summary>
public sealed class QuestionStandardTag : Entity
{
    public long QuestionId { get; set; }
    /// <summary>catalogue.question_standards id.</summary>
    public long StandardId { get; set; }
}

/// <summary>questions.question_source_labels — extra source tags not tied to a paper (e.g. a teacher's name).</summary>
public sealed class QuestionSourceLabel : Entity
{
    public long QuestionId { get; set; }
    public string Label { get; set; } = "";
    public long? TeacherId { get; set; }
}

public static class SourcePaperKinds
{
    public static readonly string[] All = ["board_mcq", "board_cq", "test_paper", "admission_mcq", "admission_written", "bcs", "ntrca"];
}

public static class SourcePaperFilters
{
    public static readonly string[] All = ["board", "madrasa", "college"];
}

/// <summary>questions.source_papers — past board and admission papers; they give questions their source tags.</summary>
public sealed class SourcePaper : Entity, IHasPublicId, ISoftDelete
{
    public string PublicId { get; set; } = "";
    public string Kind { get; set; } = "";
    public string TitleBn { get; set; } = "";
    public long? InstitutionId { get; set; }
    public long? AdmissionUnitId { get; set; }
    public long? SubjectId { get; set; }
    public long? PaperId { get; set; }
    public int Year { get; set; }
    /// <summary>"24-25" for admission sessions.</summary>
    public string? SessionLabel { get; set; }
    public string? Filter { get; set; }
    public int? DurationMin { get; set; }
    public decimal? TotalMarks { get; set; }
    public bool IsFree { get; set; } = true;
    public bool IsPublished { get; set; }
    public DateTime? DeletedAt { get; set; }
    public List<SourcePaperQuestion> Questions { get; set; } = [];
}

/// <summary>questions.source_paper_questions — order and marks of a question inside a paper.</summary>
public sealed class SourcePaperQuestion : Entity
{
    public long SourcePaperId { get; set; }
    public SourcePaper? SourcePaper { get; set; }
    public long QuestionId { get; set; }
    public Question? Question { get; set; }
    public int QuestionNo { get; set; }
    public decimal? Marks { get; set; }
}

public static class ExplanationAuthors
{
    public const string Ai = "ai";
    public const string Teacher = "teacher";
}

public static class ExplanationStatuses
{
    public const string Draft = "draft";
    public const string Approved = "approved";
}

/// <summary>questions.explanations — step-by-step solution for a question or one CQ part (QB-06). Only approved ones reach students.</summary>
public sealed class Explanation : Entity
{
    public long QuestionId { get; set; }
    /// <summary>CQ part label (ka … gha); null = the whole question.</summary>
    public string? CqPart { get; set; }
    public string BodyMd { get; set; } = "";
    public string AuthorType { get; set; } = ExplanationAuthors.Teacher;
    public string? AiModel { get; set; }
    public string Status { get; set; } = ExplanationStatuses.Draft;
    /// <summary>Staff id (admin module, later).</summary>
    public long? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
}

/// <summary>
/// questions.explanation_unlocks — one row per student, question, part and Dhaka day; the day's rows count toward the
/// free limit. The student is stored by public id (u_…), as modules do not share user tables.
/// </summary>
public sealed class ExplanationUnlock : Entity
{
    public string UserPublicId { get; set; } = "";
    public long QuestionId { get; set; }
    public string CqPart { get; set; } = "";
    public DateOnly UnlockedOn { get; set; }
}

/// <summary>questions.question_bookmarks — the "দাগাও" button; History › Bookmarked (QB-09, GM-07).</summary>
public sealed class QuestionBookmark : Entity
{
    public string UserPublicId { get; set; } = "";
    public long QuestionId { get; set; }
}

public static class ReportReasons
{
    public const string WrongAnswer = "wrong_answer";
    public const string WrongQuestion = "wrong_question";
    public const string Typo = "typo";
    public const string Explanation = "explanation";
    public const string Other = "other";
    public static readonly string[] All = [WrongAnswer, WrongQuestion, Typo, Explanation, Other];
}

public static class ReportStatuses
{
    public const string Open = "open";
    public const string Fixed = "fixed";
    public const string Rejected = "rejected";
}

/// <summary>questions.question_reports — a student flags a question with a reason (QB-09). Staff resolve them in the admin queue (later).</summary>
public sealed class QuestionReport : Entity, IHasPublicId
{
    public string PublicId { get; set; } = "";
    public string UserPublicId { get; set; } = "";
    public long QuestionId { get; set; }
    public string Reason { get; set; } = ReportReasons.Other;
    public string? Note { get; set; }
    public string Status { get; set; } = ReportStatuses.Open;
    public long? ResolvedBy { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolutionNote { get; set; }
}
