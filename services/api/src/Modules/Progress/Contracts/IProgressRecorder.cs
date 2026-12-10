namespace SikkhaMontri.Modules.Progress.Contracts;

/// <summary>
/// Points, daily goal and streak (GM-01, GM-02). Other modules report finished work here; Progress owns the ledger.
/// Recording is idempotent per (user, refType, refId): calling again returns the first result and changes nothing.
/// </summary>
public interface IProgressRecorder
{
    Task<ActivityResult> RecordAsync(ActivityRecord activity, CancellationToken ct = default);
}

/// <param name="RefType">What the activity is, e.g. "attempt".</param>
/// <param name="RefId">Its public id, e.g. "at_…".</param>
/// <param name="QuestionsAnswered">Questions answered (counts toward the daily goal and the streak).</param>
/// <param name="CorrectForPoints">Correct answers that earn points (repeats inside the repeat window already removed).</param>
/// <param name="IsExam">A submitted exam or practice (counts toward unlocks and "exams taken").</param>
public sealed record ActivityRecord(
    string UserPublicId, string RefType, string RefId, DateTime OccurredAtUtc, int QuestionsAnswered, int CorrectForPoints, bool IsExam);

public sealed record ActivityResult(int PointsAwarded, bool AlreadyRecorded);
