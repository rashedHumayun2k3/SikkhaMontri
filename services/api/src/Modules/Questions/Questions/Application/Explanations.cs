using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Questions.Domain;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Modules.Questions.Application;

/// <summary>
/// Explanation state on a question for a signed-in student. <c>Parts</c> lists the CQ parts that have an explanation
/// ("" = the whole question); <c>Unlocked</c> the ones already opened today (they reopen free for the rest of the day).
/// </summary>
public sealed record ExplanationStateDto(bool Available, IReadOnlyList<string> Parts, IReadOnlyList<string> Unlocked, int RemainingToday);

public sealed record UnlockExplanationRequest(string? Part = null);

public sealed record ExplanationDto(
    string QuestionId, string? Part, string Body, string AuthorType, IReadOnlyList<string> CorrectOptions, string? Answer, int RemainingToday,
    DateTimeOffset ResetAt);

/// <summary>Daily free explanation quota (QB-06): counts today's (Dhaka day) unlocks against free.explanations_per_day.</summary>
public sealed class ExplanationQuota(QuestionsDbContext db, ISettings settings, IClock clock)
{
    public DateOnly Today => DhakaTime.Today(clock.UtcNow);
    public DateTimeOffset ResetAt => new(DhakaTime.NextDayStartUtc(clock.UtcNow), TimeSpan.Zero);

    public async Task<int> RemainingAsync(string userPublicId, CancellationToken ct)
    {
        // Premium (M8) will skip the limit here.
        var limit = await settings.GetAsync(SettingKeys.FreeExplanationsPerDay, ct);
        var today = Today;
        var used = await db.ExplanationUnlocks.CountAsync(u => u.UserPublicId == userPublicId && u.UnlockedOn == today, ct);
        return Math.Max(0, limit - used);
    }

    /// <summary>Explanation state per question id, for the read-mode DTOs.</summary>
    public async Task<Dictionary<long, ExplanationStateDto>> StatesAsync(string userPublicId, IReadOnlyCollection<long> questionIds, CancellationToken ct)
    {
        var parts = await db.Explanations.AsNoTracking()
            .Where(e => questionIds.Contains(e.QuestionId) && e.Status == ExplanationStatuses.Approved)
            .Select(e => new { e.QuestionId, e.CqPart }).ToListAsync(ct);
        var today = Today;
        var unlocked = await db.ExplanationUnlocks.AsNoTracking()
            .Where(u => u.UserPublicId == userPublicId && u.UnlockedOn == today && questionIds.Contains(u.QuestionId))
            .Select(u => new { u.QuestionId, u.CqPart }).ToListAsync(ct);
        var remaining = await RemainingAsync(userPublicId, ct);

        return questionIds.ToDictionary(id => id, id =>
        {
            var p = parts.Where(x => x.QuestionId == id).Select(x => x.CqPart ?? "").Distinct().ToList();
            return new ExplanationStateDto(p.Count > 0, p, unlocked.Where(x => x.QuestionId == id).Select(x => x.CqPart).ToList(), remaining);
        });
    }
}

/// <summary>
/// POST /questions/{id}/explanation — unlock and return the explanation (QB-06).
/// No approved explanation → 404 and nothing counted. Already unlocked today → free. Otherwise one unit of the daily
/// free limit; at the limit → 429 limit_reached with resetAt (next Dhaka midnight).
/// </summary>
public sealed class UnlockExplanation(QuestionsDbContext db, ExplanationQuota quota, ICurrentUser current)
{
    public async Task<ExplanationDto> HandleAsync(string questionId, UnlockExplanationRequest body, CancellationToken ct)
    {
        var user = current.PublicId;
        var question = await GetQuestions.Published(db).FirstOrDefaultAsync(x => x.PublicId == questionId, ct)
            ?? throw Errors.NotFound("Question not found.");

        var part = string.IsNullOrWhiteSpace(body.Part) ? null : body.Part.Trim();
        if (part is not null && !QuestionContentRules.OptionLabels.Contains(part)) throw Errors.Validation("part", "Unknown CQ part.");
        if (part is not null && question.Type != QuestionTypes.Cq) throw Errors.Validation("part", "Only creative questions have parts.");

        var explanation = await db.Explanations.AsNoTracking()
            .Where(e => e.QuestionId == question.Id && e.CqPart == part && e.Status == ExplanationStatuses.Approved)
            .OrderByDescending(e => e.ReviewedAt).ThenByDescending(e => e.Id)
            .FirstOrDefaultAsync(ct) ?? throw Errors.NotFound("No explanation yet.");

        var key = part ?? "";
        var today = quota.Today;
        var already = await db.ExplanationUnlocks.AnyAsync(
            u => u.UserPublicId == user && u.QuestionId == question.Id && u.CqPart == key && u.UnlockedOn == today, ct);
        if (!already)
        {
            if (await quota.RemainingAsync(user, ct) <= 0)
                throw Errors.LimitReached("explanations", quota.ResetAt, "Today's free explanations are used.");
            db.ExplanationUnlocks.Add(new ExplanationUnlock { UserPublicId = user, QuestionId = question.Id, CqPart = key, UnlockedOn = today });
            try { await db.SaveChangesAsync(ct); }
            catch (DbUpdateException) { db.ChangeTracker.Clear(); } // the same unlock from a parallel tap: already counted
        }

        var version = await db.Versions.AsNoTracking()
            .FirstAsync(v => v.QuestionId == question.Id && v.VersionNo == question.PublishedVersion, ct);
        var content = QuestionContent.FromJson(version.BodyJson);
        var answer = part is null ? content.Answer : content.CqParts.FirstOrDefault(p => p.Part == part)?.Answer;

        return new ExplanationDto(question.PublicId, part, explanation.BodyMd, explanation.AuthorType,
            content.Options.Where(o => o.IsCorrect).Select(o => o.Label).ToList(), answer,
            await quota.RemainingAsync(user, ct), quota.ResetAt);
    }
}
