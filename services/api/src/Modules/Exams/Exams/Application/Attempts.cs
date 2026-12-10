using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Exams.Domain;
using SikkhaMontri.Modules.Exams.Infrastructure;
using SikkhaMontri.Modules.Progress.Contracts;
using SikkhaMontri.Modules.Questions.Contracts;

namespace SikkhaMontri.Modules.Exams.Application;

// ---------- DTOs ----------
// Before submit, options carry isCorrect = null and CQ/written answers are null. After submit the review fills them in.

public sealed record ExamInfoDto(
    string Id, string Kind, string Title, string QuestionType, int QuestionCount, int? DurationMin, decimal TotalMarks,
    bool NegativeMarking, decimal NegativeMarkValue);

public sealed record ExamStimulusDto(string Id, string Body);
public sealed record ExamOptionDto(string Label, string Body, bool? IsCorrect);
public sealed record ExamStatementDto(string Numeral, string Body);
public sealed record ExamCqPartDto(string Part, string Kind, decimal Marks, string Body, string? Answer);

public sealed record ExamQuestionDto(
    string Id, string Type, string Body, ExamStimulusDto? Stimulus, int? StimulusOrder, IReadOnlyList<ExamOptionDto> Options,
    IReadOnlyList<ExamStatementDto> Statements, IReadOnlyList<ExamCqPartDto> CqParts, string? ModelAnswer);

public sealed record AttemptItemDto(int Position, decimal Marks, ExamQuestionDto Question);
public sealed record SavedAnswerDto(string QuestionId, string Option);

/// <summary>A sitting. <c>serverNow</c> lets the app correct its clock; the deadline is the server's.</summary>
public sealed record AttemptDto(
    string Id, ExamInfoDto Exam, string Status, DateTime StartedAt, DateTime? DeadlineAt, DateTime ServerNow,
    IReadOnlyList<AttemptItemDto> Items, IReadOnlyList<SavedAnswerDto> Answers);

public sealed record AnswerInput(string? QuestionId, string? Option);
public sealed record SaveAnswersRequest(IReadOnlyList<AnswerInput>? Answers);
/// <param name="Feedback">Quick practice only (instant feedback): every answered question with its correct options; null in timed exams.</param>
public sealed record SaveAnswersResult(int Answered, DateTime ServerNow, DateTime? DeadlineAt, IReadOnlyList<AnswerFeedbackDto>? Feedback = null);
public sealed record AnswerFeedbackDto(string QuestionId, string Selected, bool IsCorrect, IReadOnlyList<string> CorrectOptions);
public sealed record SubmitAttemptRequest(IReadOnlyList<AnswerInput>? Answers);

public sealed record ExamNodeDto(string Id, string NameBn, string NameEn);
public sealed record TopicResultDto(ExamNodeDto? Topic, ExamNodeDto? Chapter, int Correct, int Wrong, int Skipped, int Total);
public sealed record ReviewItemDto(int Position, decimal Marks, ExamQuestionDto Question, string? Selected, bool? IsCorrect, decimal MarksAwarded);

public sealed record AttemptResultDto(
    string AttemptId, ExamInfoDto Exam, DateTime StartedAt, DateTime SubmittedAt, bool AutoSubmitted, int TimeTakenSec,
    decimal Score, decimal TotalMarks, int Correct, int Wrong, int Skipped, int AccuracyPct, int PointsAwarded,
    int? Rank, int? Participants, IReadOnlyList<TopicResultDto> Topics, IReadOnlyList<ReviewItemDto> Review);

// ---------- shared engine ----------

/// <summary>Loads, closes and scores attempts. All writes for one submit happen in one SaveChanges; points follow through Progress.</summary>
public sealed class AttemptEngine(
    ExamsDbContext db, IExamQuestionSource source, ICatalogueApi catalogue, ISettings settings, IProgressRecorder progress, IClock clock,
    ILogger<AttemptEngine> log, ExamTitles titles)
{
    /// <summary>Answers a little after the deadline still count (network delay).</summary>
    public static readonly TimeSpan Grace = TimeSpan.FromSeconds(30);
    public const int MaxAnswersPerRequest = 200;

    public DateTime Now => clock.UtcNow;

    public static bool IsPastGrace(ExamAttempt a, DateTime now) => a.DeadlineAt is { } d && now > d + Grace;

    /// <summary>The student's own attempt with its exam, questions and answers (tracked), or 404.</summary>
    public async Task<ExamAttempt> LoadOwnAsync(string attemptId, string user, CancellationToken ct) =>
        await db.Attempts
            .Include(a => a.Exam!).ThenInclude(e => e.Questions)
            .Include(a => a.Answers)
            .AsSplitQuery()
            .FirstOrDefaultAsync(a => a.PublicId == attemptId && a.UserPublicId == user, ct)
        ?? throw Errors.NotFound("Attempt not found.");

    /// <summary>The exam header; built titles (mock, practice, revision) come in the request language.</summary>
    public async Task<ExamInfoDto> InfoAsync(Exam e, CancellationToken ct) =>
        new(e.PublicId, e.Kind, await titles.ForAsync(e, ct), e.QuestionType, e.QuestionCount, e.DurationMin, e.TotalMarks, e.NegativeMarking, e.NegativeMarkValue);

    public async Task<IReadOnlyDictionary<long, ExamQuestionView>> ViewsAsync(Exam exam, CancellationToken ct) =>
        await source.LoadAsync(exam.Questions.Select(q => new QuestionVersionRef(q.QuestionId, q.QuestionVersion)).ToList(), ct);

    public static ExamQuestionDto ToDto(ExamQuestionView v, bool withAnswers) => new(
        v.PublicId, v.Type, v.Body, v.StimulusId is null ? null : new ExamStimulusDto(v.StimulusId, v.StimulusBody ?? ""), v.StimulusOrder,
        v.Options.Select(o => new ExamOptionDto(o.Label, o.Body, withAnswers ? o.IsCorrect : null)).ToList(),
        v.Statements.Select(s => new ExamStatementDto(s.Numeral, s.Body)).ToList(),
        v.CqParts.Select(p => new ExamCqPartDto(p.Part, p.Kind, p.Marks, p.Body, withAnswers ? p.Answer : null)).ToList(),
        withAnswers ? v.ModelAnswer : null);

    public async Task<AttemptDto> ToAttemptDtoAsync(ExamAttempt a, CancellationToken ct)
    {
        var exam = a.Exam!;
        var views = await ViewsAsync(exam, ct);
        var submitted = a.Status == AttemptStatuses.Submitted;
        // Quick practice gives feedback per answer, so an answered practice question shows its answer on resume too.
        var practice = exam.Kind == ExamKinds.QuickPractice;
        var answered = a.Answers.Where(x => x.SelectedOption != null).Select(x => x.QuestionId).ToHashSet();
        var items = exam.Questions.OrderBy(q => q.Position)
            .Where(q => views.ContainsKey(q.QuestionId))
            .Select(q => new AttemptItemDto(q.Position, q.Marks, ToDto(views[q.QuestionId], submitted || (practice && answered.Contains(q.QuestionId)))))
            .ToList();
        var publicIds = exam.Questions.ToDictionary(q => q.QuestionId, q => q.QuestionPublicId);
        var answers = a.Answers.Where(x => x.SelectedOption != null && publicIds.ContainsKey(x.QuestionId))
            .Select(x => new SavedAnswerDto(publicIds[x.QuestionId], x.SelectedOption!)).ToList();
        return new AttemptDto(a.PublicId, await InfoAsync(exam, ct), a.Status, a.StartedAt, a.DeadlineAt, Now, items, answers);
    }

    /// <summary>Applies answers to an open attempt (upsert; a null option clears the answer). Validation errors list the bad entry.</summary>
    public void ApplyAnswers(ExamAttempt a, IReadOnlyList<AnswerInput>? input)
    {
        if (input is null || input.Count == 0) return;
        if (input.Count > MaxAnswersPerRequest) throw Errors.Validation("answers", $"At most {MaxAnswersPerRequest} answers per request.");
        var byPublicId = a.Exam!.Questions.ToDictionary(q => q.QuestionPublicId);
        var now = Now;
        foreach (var x in input)
        {
            if (x.QuestionId is null || !byPublicId.TryGetValue(x.QuestionId, out var q))
                throw Errors.Validation("answers", $"Question '{x.QuestionId}' is not in this exam.");
            if (!IsOptionType(q.QuestionType))
                throw Errors.Validation("answers", $"Question '{x.QuestionId}' has no options to choose.");
            if (x.Option is not null && !OptionLabels.Contains(x.Option))
                throw Errors.Validation("answers", "Option must be ka, kha, ga or gha.");

            var row = a.Answers.FirstOrDefault(r => r.QuestionId == q.QuestionId);
            if (a.Exam.Kind == ExamKinds.QuickPractice && row is not null) continue; // practice answers are final once checked
            if (x.Option is null)
            {
                if (row is not null) a.Answers.Remove(row);
                continue;
            }
            if (row is null) a.Answers.Add(new AttemptAnswer { QuestionId = q.QuestionId, SelectedOption = x.Option, AnsweredAt = now });
            else { row.SelectedOption = x.Option; row.AnsweredAt = now; }
        }
    }

    public static readonly string[] OptionLabels = ["ka", "kha", "ga", "gha"];
    public static bool IsOptionType(string type) => type is "mcq" or "mcq_statement";

    /// <summary>
    /// Marks the attempt, updates the student's question, topic and subject stats in the same SaveChanges, then records points.
    /// Unanswered questions (and CQ/written, which are self-checked) count as skipped. The total never goes below 0.
    /// </summary>
    /// <param name="at">Submit time; only the development demo data passes a past time.</param>
    public async Task SubmitAsync(ExamAttempt a, bool auto, CancellationToken ct, DateTime? at = null)
    {
        if (a.Status == AttemptStatuses.Submitted) return;
        var exam = a.Exam!;
        var views = await ViewsAsync(exam, ct);
        var now = at ?? Now;
        var repeatDays = await settings.GetAsync(SettingKeys.RepeatWindowDays, ct);
        var user = a.UserPublicId;

        var questionIds = exam.Questions.Select(q => q.QuestionId).ToList();
        var stats = await db.QuestionStats.Where(s => s.UserPublicId == user && questionIds.Contains(s.QuestionId)).ToDictionaryAsync(s => s.QuestionId, ct);
        var topicIds = exam.Questions.Where(q => q.TopicId != null).Select(q => q.TopicId!.Value).Distinct().ToList();
        var topics = await db.TopicProgress.Where(t => t.UserPublicId == user && topicIds.Contains(t.TopicId)).ToDictionaryAsync(t => t.TopicId, ct);
        var subjectIds = exam.Questions.Where(q => q.SubjectId != null).Select(q => q.SubjectId!.Value).Distinct().ToList();
        var subjects = await db.SubjectStats.Where(s => s.UserPublicId == user && subjectIds.Contains(s.SubjectId)).ToDictionaryAsync(s => s.SubjectId, ct);

        int correct = 0, wrong = 0, skipped = 0, earning = 0;
        decimal score = 0;
        foreach (var q in exam.Questions.OrderBy(q => q.Position))
        {
            var answer = a.Answers.FirstOrDefault(x => x.QuestionId == q.QuestionId);
            bool? isCorrect = null;
            if (IsOptionType(q.QuestionType) && answer?.SelectedOption is { } chosen && views.TryGetValue(q.QuestionId, out var v))
            {
                isCorrect = v.Options.Any(o => o.Label == chosen && o.IsCorrect);
                answer.IsCorrect = isCorrect;
                answer.MarksAwarded = isCorrect.Value ? q.Marks : exam.NegativeMarking ? -exam.NegativeMarkValue : 0;
                score += answer.MarksAwarded;
            }

            if (isCorrect is null) skipped++;
            else if (isCorrect.Value) correct++;
            else wrong++;

            if (q.SubjectId is { } sid)
            {
                if (!subjects.TryGetValue(sid, out var ss)) db.SubjectStats.Add(subjects[sid] = ss = new UserSubjectStat { UserPublicId = user, SubjectId = sid });
                if (isCorrect is null) ss.Skipped++; else if (isCorrect.Value) ss.Correct++; else ss.Wrong++;
            }
            if (isCorrect is null) continue;

            if (!stats.TryGetValue(q.QuestionId, out var st)) db.QuestionStats.Add(stats[q.QuestionId] = st = new UserQuestionStat { UserPublicId = user, QuestionId = q.QuestionId });
            if (isCorrect.Value && (st.LastCorrectAt is not { } last || last < now.AddDays(-repeatDays))) earning++;
            st.AttemptCount++;
            st.LastAnswerCorrect = isCorrect.Value;
            st.LastAttemptedAt = now;
            if (isCorrect.Value) st.LastCorrectAt = now;
            st.IsMistake = !isCorrect.Value;

            if (q.TopicId is { } tid)
            {
                if (!topics.TryGetValue(tid, out var tp))
                    db.TopicProgress.Add(topics[tid] = tp = new UserTopicProgress { UserPublicId = user, TopicId = tid, ChapterId = q.ChapterId, SubjectId = q.SubjectId });
                tp.Attempted++;
                if (isCorrect.Value) tp.Correct++;
                tp.LastPracticedAt = now;
            }
        }

        var end = a.DeadlineAt is { } d && now > d ? d : now;
        a.Status = AttemptStatuses.Submitted;
        a.SubmittedAt = now;
        a.AutoSubmitted = auto;
        a.TimeTakenSec = Math.Max(0, (int)(end - a.StartedAt).TotalSeconds);
        a.CorrectCount = correct;
        a.WrongCount = wrong;
        a.SkippedCount = skipped;
        a.Score = Math.Max(0, score);
        a.AccuracyPct = exam.QuestionCount == 0 ? 0 : (int)Math.Round(correct * 100m / exam.QuestionCount);
        a.CorrectForPoints = earning;
        a.IsRanked = !await db.Attempts.AnyAsync(x => x.ExamId == a.ExamId && x.UserPublicId == user && x.IsRanked, ct);
        await db.SaveChangesAsync(ct);

        await EnsureRecordedAsync(a, ct);
    }

    /// <summary>Records points for a submitted attempt once. Safe to call again: Progress ignores repeats.</summary>
    public async Task EnsureRecordedAsync(ExamAttempt a, CancellationToken ct)
    {
        if (a.Status != AttemptStatuses.Submitted || a.PointsAwarded is not null) return;
        try
        {
            var result = await progress.RecordAsync(new ActivityRecord(
                a.UserPublicId, "attempt", a.PublicId, a.SubmittedAt!.Value, a.CorrectCount + a.WrongCount, a.CorrectForPoints, true), ct);
            a.PointsAwarded = result.PointsAwarded;
            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The attempt is safe; points are retried the next time the result or Home is read.
            log.LogWarning(ex, "Recording points for attempt {AttemptId} failed", a.PublicId);
        }
    }

    public async Task<AttemptResultDto> ToResultAsync(ExamAttempt a, CancellationToken ct)
    {
        var exam = a.Exam!;
        var views = await ViewsAsync(exam, ct);
        var answers = a.Answers.ToDictionary(x => x.QuestionId);

        var review = exam.Questions.OrderBy(q => q.Position).Where(q => views.ContainsKey(q.QuestionId)).Select(q =>
        {
            var ans = answers.GetValueOrDefault(q.QuestionId);
            return new ReviewItemDto(q.Position, q.Marks, ToDto(views[q.QuestionId], true), ans?.SelectedOption, ans?.IsCorrect, ans?.MarksAwarded ?? 0);
        }).ToList();

        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Chapters: exam.Questions.Where(q => q.ChapterId != null).Select(q => q.ChapterId!.Value).Distinct().ToList(),
            Topics: exam.Questions.Where(q => q.TopicId != null).Select(q => q.TopicId!.Value).Distinct().ToList()), ct);
        var topics = exam.Questions.GroupBy(q => (q.ChapterId, q.TopicId)).Select(g =>
        {
            int c = 0, w = 0, s = 0;
            foreach (var q in g)
            {
                var ok = answers.GetValueOrDefault(q.QuestionId)?.IsCorrect;
                if (ok is null) s++; else if (ok.Value) c++; else w++;
            }
            var topic = g.Key.TopicId is { } t && names.Topics.TryGetValue(t, out var tn) ? new ExamNodeDto(tn.Code, tn.NameBn, tn.NameEn) : null;
            var chapter = g.Key.ChapterId is { } ch && names.Chapters.TryGetValue(ch, out var cn) ? new ExamNodeDto(cn.Code, cn.NameBn, cn.NameEn) : null;
            return new TopicResultDto(topic, chapter, c, w, s, g.Count());
        }).OrderBy(t => t.Total == 0 ? 1 : (decimal)t.Correct / t.Total).ToList();

        int? rank = null, participants = null;
        if (exam.Kind == ExamKinds.SourcePaper && a.IsRanked)
        {
            var ranked = db.Attempts.AsNoTracking().Where(x => x.ExamId == a.ExamId && x.IsRanked && x.Status == AttemptStatuses.Submitted);
            participants = await ranked.CountAsync(ct);
            // Higher score first, then less time, then earlier submission.
            rank = 1 + await ranked.CountAsync(x => x.Score > a.Score
                || (x.Score == a.Score && x.TimeTakenSec < a.TimeTakenSec)
                || (x.Score == a.Score && x.TimeTakenSec == a.TimeTakenSec && x.SubmittedAt < a.SubmittedAt), ct);
        }

        return new AttemptResultDto(a.PublicId, await InfoAsync(exam, ct), a.StartedAt, a.SubmittedAt!.Value, a.AutoSubmitted, a.TimeTakenSec ?? 0,
            a.Score, exam.TotalMarks, a.CorrectCount, a.WrongCount, a.SkippedCount, a.AccuracyPct, a.PointsAwarded ?? 0,
            rank, participants, topics, review);
    }
}

// ---------- use cases ----------

/// <summary>POST /exams/{id}/attempts (EX-05) — start, or resume the open sitting with its original deadline.</summary>
public sealed class StartAttempt(ExamsDbContext db, AttemptEngine engine, ICurrentUser current)
{
    public async Task<(AttemptDto Attempt, bool Created)> HandleAsync(string examId, CancellationToken ct)
    {
        var user = current.PublicId;
        var exam = await db.Exams.AsNoTracking().FirstOrDefaultAsync(e => e.PublicId == examId, ct);
        // Built exams belong to their student; past-paper exams are shared.
        if (exam is null || (exam.CreatedBy is not null && exam.CreatedBy != user)) throw Errors.NotFound("Exam not found.");

        var open = await db.Attempts.Where(a => a.ExamId == exam.Id && a.UserPublicId == user && a.Status == AttemptStatuses.InProgress)
            .Select(a => a.PublicId).FirstOrDefaultAsync(ct);
        if (open is not null)
        {
            var existing = await engine.LoadOwnAsync(open, user, ct);
            if (!AttemptEngine.IsPastGrace(existing, engine.Now)) return (await engine.ToAttemptDtoAsync(existing, ct), false);
            await engine.SubmitAsync(existing, auto: true, ct); // time ran out while away: close it and start fresh
        }

        var now = engine.Now;
        var attempt = new ExamAttempt
        {
            PublicId = PublicId.New("at"), ExamId = exam.Id, UserPublicId = user, StartedAt = now,
            DeadlineAt = exam.DurationMin is { } m ? now.AddMinutes(m) : null,
        };
        db.Attempts.Add(attempt);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // A parallel start won: resume that one.
            db.ChangeTracker.Clear();
            var winner = await db.Attempts.Where(a => a.ExamId == exam.Id && a.UserPublicId == user && a.Status == AttemptStatuses.InProgress)
                .Select(a => a.PublicId).FirstOrDefaultAsync(ct);
            if (winner is null) throw;
            return (await engine.ToAttemptDtoAsync(await engine.LoadOwnAsync(winner, user, ct), ct), false);
        }
        return (await engine.ToAttemptDtoAsync(await engine.LoadOwnAsync(attempt.PublicId, user, ct), ct), true);
    }
}

/// <summary>GET /attempts/{id} — the sitting with saved answers; closes it first if time ran out.</summary>
public sealed class GetAttempt(AttemptEngine engine, ICurrentUser current)
{
    public async Task<AttemptDto> HandleAsync(string attemptId, CancellationToken ct)
    {
        var a = await engine.LoadOwnAsync(attemptId, current.PublicId, ct);
        if (a.Status == AttemptStatuses.InProgress && AttemptEngine.IsPastGrace(a, engine.Now)) await engine.SubmitAsync(a, auto: true, ct);
        return await engine.ToAttemptDtoAsync(a, ct);
    }
}

/// <summary>PUT /attempts/{id}/answers — save answers as the student goes. After the deadline: 409 attempt_closed.</summary>
public sealed class SaveAnswers(ExamsDbContext db, AttemptEngine engine, ICurrentUser current)
{
    public async Task<SaveAnswersResult> HandleAsync(string attemptId, SaveAnswersRequest body, CancellationToken ct)
    {
        var a = await engine.LoadOwnAsync(attemptId, current.PublicId, ct);
        if (a.Status == AttemptStatuses.InProgress && AttemptEngine.IsPastGrace(a, engine.Now)) await engine.SubmitAsync(a, auto: true, ct);
        if (a.Status != AttemptStatuses.InProgress) throw Errors.Conflict(ErrorCodes.AttemptClosed, "This attempt is already closed.");

        engine.ApplyAnswers(a, body.Answers);
        await db.SaveChangesAsync(ct);
        var answered = a.Answers.Count(x => x.SelectedOption != null);
        if (a.Exam!.Kind != ExamKinds.QuickPractice) return new SaveAnswersResult(answered, engine.Now, a.DeadlineAt);

        var views = await engine.ViewsAsync(a.Exam, ct);
        var publicIds = a.Exam.Questions.ToDictionary(q => q.QuestionId, q => q.QuestionPublicId);
        var feedback = a.Answers
            .Where(x => x.SelectedOption != null && views.ContainsKey(x.QuestionId) && publicIds.ContainsKey(x.QuestionId))
            .Select(x =>
            {
                var correct = views[x.QuestionId].Options.Where(o => o.IsCorrect).Select(o => o.Label).ToList();
                return new AnswerFeedbackDto(publicIds[x.QuestionId], x.SelectedOption!, correct.Contains(x.SelectedOption!), correct);
            })
            .ToList();
        return new SaveAnswersResult(answered, engine.Now, a.DeadlineAt, feedback);
    }
}

/// <summary>
/// POST /attempts/{id}/submit — final answers (optional) and scoring. Needs an Idempotency-Key; submitting a closed attempt
/// again returns its result, so a retry after a dropped connection is safe. Answers sent after the deadline are ignored.
/// </summary>
public sealed class SubmitAttempt(AttemptEngine engine, ICurrentUser current)
{
    public async Task<AttemptResultDto> HandleAsync(string attemptId, string? idempotencyKey, SubmitAttemptRequest? body, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey)) throw Errors.Validation("Idempotency-Key", "This header is required.");
        if (idempotencyKey.Length > 64) throw Errors.Validation("Idempotency-Key", "At most 64 characters.");

        var a = await engine.LoadOwnAsync(attemptId, current.PublicId, ct);
        if (a.Status == AttemptStatuses.InProgress)
        {
            var late = AttemptEngine.IsPastGrace(a, engine.Now);
            if (!late) engine.ApplyAnswers(a, body?.Answers);
            a.SubmitKey = idempotencyKey.Trim();
            await engine.SubmitAsync(a, auto: late, ct);
        }
        else await engine.EnsureRecordedAsync(a, ct);
        return await engine.ToResultAsync(a, ct);
    }
}

/// <summary>GET /attempts/{id}/result (EX-06) — marks, accuracy, time, rank (past papers), per-topic results and review.</summary>
public sealed class GetAttemptResult(AttemptEngine engine, ICurrentUser current)
{
    public async Task<AttemptResultDto> HandleAsync(string attemptId, CancellationToken ct)
    {
        var a = await engine.LoadOwnAsync(attemptId, current.PublicId, ct);
        if (a.Status == AttemptStatuses.InProgress)
        {
            if (!AttemptEngine.IsPastGrace(a, engine.Now)) throw Errors.Conflict(ErrorCodes.Conflict, "Submit the attempt first.");
            await engine.SubmitAsync(a, auto: true, ct);
        }
        else await engine.EnsureRecordedAsync(a, ct);
        return await engine.ToResultAsync(a, ct);
    }
}

/// <summary>Job (every minute): closes timed attempts whose deadline and grace have passed, so results and points never wait.</summary>
public sealed class AutoSubmitExpiredAttempts(ExamsDbContext db, AttemptEngine engine)
{
    public const int Batch = 200;

    public async Task<int> RunAsync(CancellationToken ct)
    {
        var cutoff = engine.Now - AttemptEngine.Grace;
        var due = await db.Attempts.AsNoTracking()
            .Where(a => a.Status == AttemptStatuses.InProgress && a.DeadlineAt != null && a.DeadlineAt < cutoff)
            .OrderBy(a => a.DeadlineAt).Take(Batch).Select(a => new { a.PublicId, a.UserPublicId }).ToListAsync(ct);
        foreach (var x in due)
        {
            db.ChangeTracker.Clear();
            var a = await engine.LoadOwnAsync(x.PublicId, x.UserPublicId, ct);
            await engine.SubmitAsync(a, auto: true, ct);
        }
        return due.Count;
    }
}
