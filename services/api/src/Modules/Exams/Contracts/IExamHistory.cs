namespace SikkhaMontri.Modules.Exams.Contracts;

/// <summary>A student's exam history for Home, Progress and unlock rules. Names are Bangla catalogue names.</summary>
public interface IExamHistory
{
    Task<ExamHistorySummary> GetSummaryAsync(string userPublicId, int recentCount, CancellationToken ct = default);
}

public sealed record ExamHistorySummary(
    int Submitted, int MocksSubmitted, int PracticesSubmitted, int PapersSubmitted,
    IReadOnlyList<RecentAttempt> Recent, ResumeAttempt? Resume, IReadOnlyList<WeakTopic> WeakTopics);

/// <param name="Heading">Paper or subject name when the exam covers one ("পদার্থবিজ্ঞান ১ম পত্র"), otherwise the exam title; in the request language.</param>
/// <param name="Detail">Chapter name when it covers one chapter ("ভেক্টর"), otherwise null; in the request language.</param>
public sealed record RecentAttempt(
    string AttemptId, string Kind, string Title, string Heading, string? Detail, string? SubjectCode, DateTime SubmittedAt,
    int Correct, int Wrong, int Skipped, int QuestionCount, decimal Score, decimal TotalMarks, int AccuracyPct);

public sealed record ResumeAttempt(string AttemptId, string Kind, string Title, int Answered, int QuestionCount, DateTime? DeadlineAt);

public sealed record WeakTopic(string TopicId, string TopicBn, string? ChapterBn, string? SubjectCode, int Attempted, int Correct, int AccuracyPct,
    string TopicEn = "", string? ChapterEn = null);

/// <summary>Facts for the Progress screen (GM-05): per-subject totals and what the badges need.</summary>
public interface IExamProgressFacts
{
    Task<ExamFacts> GetAsync(string userPublicId, CancellationToken ct = default);
}

/// <param name="Answered">Questions answered correctly or wrongly (skips not counted).</param>
/// <param name="PerfectExams">Submitted sittings of 5+ questions with every answer right.</param>
public sealed record ExamFacts(int Submitted, int Answered, int PerfectExams, IReadOnlyList<SubjectFacts> Subjects);

public sealed record SubjectFacts(string Code, string NameBn, int Correct, int Wrong, int Skipped, string NameEn = "");
