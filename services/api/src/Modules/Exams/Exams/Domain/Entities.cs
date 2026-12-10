using SikkhaMontri.BuildingBlocks.Persistence;

namespace SikkhaMontri.Modules.Exams.Domain;

public static class ExamKinds
{
    public const string Mock = "mock";
    public const string SourcePaper = "source_paper";
    public const string QuickPractice = "quick_practice";
    /// <summary>Later: live and weekly exams (P2), AI-made exams (M7).</summary>
    public static readonly string[] All = [Mock, SourcePaper, QuickPractice, "live", "weekly", "ai_generated"];
}

public static class Syllabi
{
    public const string Full = "full";
    public const string Short = "short";
    public static readonly string[] All = [Full, Short];
}

/// <summary>
/// exams.exams — one test of any kind with a frozen question list (<see cref="ExamQuestion"/>), so a result never changes later.
/// Mocks and practice drills belong to the student who built them; a past-paper exam is shared by everyone who takes that paper.
/// </summary>
public sealed class Exam : Entity, IHasPublicId
{
    public string PublicId { get; set; } = "";
    public string Kind { get; set; } = ExamKinds.Mock;
    public string Title { get; set; } = "";
    /// <summary>questions.source_papers id (Questions module) for past-paper exams.</summary>
    public long? SourcePaperId { get; set; }
    /// <summary>Student public id (u_…) who built it; null for shared exams.</summary>
    public string? CreatedBy { get; set; }
    public string QuestionType { get; set; } = "mcq";
    public string Syllabus { get; set; } = Syllabi.Full;
    public int QuestionCount { get; set; }
    /// <summary>Null = untimed (quick practice).</summary>
    public int? DurationMin { get; set; }
    public decimal TotalMarks { get; set; }
    public bool NegativeMarking { get; set; }
    public decimal NegativeMarkValue { get; set; }
    public bool IncludePastMistakes { get; set; }
    /// <summary>Client Idempotency-Key for built exams, unique per student; a retry returns the same exam.</summary>
    public string? IdempotencyKey { get; set; }
    /// <summary>Hash of the request body: the same key with a different body is 409 duplicate_request.</summary>
    public string? RequestHash { get; set; }
    public List<ExamScope> Scopes { get; set; } = [];
    public List<ExamStandard> Standards { get; set; } = [];
    public List<ExamQuestion> Questions { get; set; } = [];
}

/// <summary>exams.exam_scopes — builder step 1. Catalogue ids; null topic = the whole chapter.</summary>
public sealed class ExamScope : Entity
{
    public long ExamId { get; set; }
    public long SubjectId { get; set; }
    public long? PaperId { get; set; }
    public long ChapterId { get; set; }
    public long? TopicId { get; set; }
}

/// <summary>exams.exam_standards — builder step 2 (academic, engineering …).</summary>
public sealed class ExamStandard : Entity
{
    public long ExamId { get; set; }
    public long StandardId { get; set; }
}

/// <summary>exams.exam_questions — the frozen list: question id and the published version used, position and marks.</summary>
public sealed class ExamQuestion : Entity
{
    public long ExamId { get; set; }
    public long QuestionId { get; set; }
    public int QuestionVersion { get; set; }
    /// <summary>Question public id (q_…) and type, copied so saving answers needs no question lookup.</summary>
    public string QuestionPublicId { get; set; } = "";
    public string QuestionType { get; set; } = "mcq";
    public int Position { get; set; }
    public decimal Marks { get; set; }
    public long? ChapterId { get; set; }
    public long? TopicId { get; set; }
    /// <summary>Catalogue subject and paper, copied at build time for history headings and subject stats.</summary>
    public long? SubjectId { get; set; }
    public long? PaperId { get; set; }
}

public static class AttemptStatuses
{
    public const string InProgress = "in_progress";
    public const string Submitted = "submitted";
    public static readonly string[] All = [InProgress, Submitted];
}

/// <summary>
/// exams.exam_attempts — one sitting. The server holds the start time and deadline; scores are computed on submit and never change.
/// </summary>
public sealed class ExamAttempt : Entity, IHasPublicId
{
    public string PublicId { get; set; } = "";
    public long ExamId { get; set; }
    public Exam? Exam { get; set; }
    public string UserPublicId { get; set; } = "";
    public string Status { get; set; } = AttemptStatuses.InProgress;
    public DateTime StartedAt { get; set; }
    /// <summary>Null for untimed practice.</summary>
    public DateTime? DeadlineAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    /// <summary>Closed by the server at time-up rather than by the student.</summary>
    public bool AutoSubmitted { get; set; }
    public int? TimeTakenSec { get; set; }
    public int CorrectCount { get; set; }
    public int WrongCount { get; set; }
    public int SkippedCount { get; set; }
    public decimal Score { get; set; }
    public int AccuracyPct { get; set; }
    /// <summary>Correct answers that earned points (not repeated inside the repeat window).</summary>
    public int CorrectForPoints { get; set; }
    /// <summary>Set once Progress has recorded the attempt; null means "record again" (retried on read).</summary>
    public int? PointsAwarded { get; set; }
    /// <summary>The student's first submitted attempt on this exam; only these are ranked.</summary>
    public bool IsRanked { get; set; }
    public string? SubmitKey { get; set; }
    public List<AttemptAnswer> Answers { get; set; } = [];
}

/// <summary>exams.attempt_answers — one row per answered question; MCQ answers are marked on submit.</summary>
public sealed class AttemptAnswer : Entity
{
    public long AttemptId { get; set; }
    public long QuestionId { get; set; }
    /// <summary>ka, kha, ga or gha.</summary>
    public string? SelectedOption { get; set; }
    public bool? IsCorrect { get; set; }
    public decimal MarksAwarded { get; set; }
    public DateTime AnsweredAt { get; set; }
}

/// <summary>exams.user_question_stats — drives solved counts, previous mistakes, past-mistake picks and the 7-day repeat rule.</summary>
public sealed class UserQuestionStat : Entity
{
    public string UserPublicId { get; set; } = "";
    public long QuestionId { get; set; }
    public int AttemptCount { get; set; }
    public bool LastAnswerCorrect { get; set; }
    public DateTime LastAttemptedAt { get; set; }
    public DateTime? LastCorrectAt { get; set; }
    public bool IsMistake { get; set; }
}

/// <summary>exams.user_topic_progress — per-topic practice bars and weak topics.</summary>
public sealed class UserTopicProgress : Entity
{
    public string UserPublicId { get; set; } = "";
    public long TopicId { get; set; }
    public long? ChapterId { get; set; }
    public long? SubjectId { get; set; }
    public int Attempted { get; set; }
    public int Correct { get; set; }
    public DateTime LastPracticedAt { get; set; }
}

/// <summary>exams.user_subject_stats — subject-wise report.</summary>
public sealed class UserSubjectStat : Entity
{
    public string UserPublicId { get; set; } = "";
    public long SubjectId { get; set; }
    public int Correct { get; set; }
    public int Wrong { get; set; }
    public int Skipped { get; set; }
}
