using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Questions.Domain;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Modules.Questions.Application;

public sealed record SearchQuery(string? Q, string? Subject, int? Limit, string? Cursor);

public sealed record ReportQuestionRequest(string? Reason, string? Note);

public sealed record QuestionReportDto(string Id, string QuestionId, string Reason, string? Note, string Status, DateTime CreatedAt);

/// <summary>
/// GET /questions/search — text search across published questions (QB-08 text). Every word of the query must appear in the
/// question's normalised text (<see cref="QuestionSearchText"/>). Guests get the first page only, capped like GET /questions.
/// </summary>
public sealed class SearchQuestions(QuestionsDbContext db, ICatalogueApi catalogue, QuestionMapper mapper, ICurrentUser current, ISettings settings)
{
    public async Task<(IReadOnlyList<QuestionDto> Items, string? NextCursor)> HandleAsync(SearchQuery query, CancellationToken ct)
    {
        var limit = query.Limit ?? GetQuestions.DefaultLimit;
        if (limit is < 1 or > GetQuestions.MaxLimit) throw Errors.Validation("limit", $"Must be between 1 and {GetQuestions.MaxLimit}.");
        if ((query.Q?.Length ?? 0) > QuestionSearchText.MaxQueryLength)
            throw Errors.Validation("q", $"At most {QuestionSearchText.MaxQueryLength} characters.");
        var normalized = QuestionSearchText.Normalize(query.Q);
        if (normalized.Length < QuestionSearchText.MinQueryLength)
            throw Errors.Validation("q", $"Type at least {QuestionSearchText.MinQueryLength} characters.");

        var q = GetQuestions.Published(db);
        foreach (var term in QuestionSearchText.Terms(normalized))
            q = q.Where(x => x.SearchText.Contains(term));
        if (query.Subject is not null)
        {
            var s = await catalogue.ResolveSubjectAsync(query.Subject, ct) ?? throw Errors.NotFound("Subject not found.");
            q = q.Where(x => x.SubjectId == s.Id);
        }

        var guest = !current.IsAuthenticated;
        if (guest)
        {
            if (query.Cursor is not null) throw Errors.Unauthenticated("Sign in to see more questions.");
            limit = Math.Min(limit, await settings.GetAsync(SettingKeys.GuestQuestionSample, ct));
        }
        else if (query.Cursor is not null)
        {
            var after = Cursors.Decode(query.Cursor);
            q = q.Where(x => x.Id > after);
        }

        var rows = await q.OrderBy(x => x.Id).Take(limit + 1).ToListAsync(ct);
        var page = rows.Take(limit).ToList();
        var next = !guest && rows.Count > limit ? Cursors.Encode(page[^1].Id) : null;
        return (await mapper.MapAsync(page, includeAnswers: false, ct), next);
    }
}

/// <summary>POST / DELETE /questions/{id}/bookmark — the দাগাও button (QB-09). Both are idempotent and return 204.</summary>
public sealed class SetBookmark(QuestionsDbContext db, ICurrentUser current)
{
    public async Task HandleAsync(string questionId, bool bookmarked, CancellationToken ct)
    {
        var user = current.PublicId;
        if (!bookmarked)
        {
            // Removing works even if the question was unpublished since; nothing to remove is still a success.
            var id = await db.Questions.Where(x => x.PublicId == questionId).Select(x => (long?)x.Id).FirstOrDefaultAsync(ct)
                ?? throw Errors.NotFound("Question not found.");
            await db.Bookmarks.Where(b => b.UserPublicId == user && b.QuestionId == id).ExecuteDeleteAsync(ct);
            return;
        }

        var question = await GetQuestions.Published(db).Select(x => new { x.Id, x.PublicId })
            .FirstOrDefaultAsync(x => x.PublicId == questionId, ct) ?? throw Errors.NotFound("Question not found.");
        if (await db.Bookmarks.AnyAsync(b => b.UserPublicId == user && b.QuestionId == question.Id, ct)) return;
        db.Bookmarks.Add(new QuestionBookmark { UserPublicId = user, QuestionId = question.Id });
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException) { db.ChangeTracker.Clear(); } // a parallel tap saved it first
    }
}

/// <summary>
/// POST /questions/{id}/reports — report a question with a reason (QB-09). One open report per student and question:
/// reporting again returns the open one (200) instead of adding another. When reports.auto_hide_threshold (3) different
/// students have open reports, the question is put on hold: exams (M4) leave it out until staff resolve the reports.
/// </summary>
public sealed class ReportQuestion(QuestionsDbContext db, ICurrentUser current, ISettings settings, IClock clock)
{
    public const int MaxNoteLength = 500;

    public async Task<(QuestionReportDto Report, bool Created)> HandleAsync(string questionId, ReportQuestionRequest body, CancellationToken ct)
    {
        var user = current.PublicId;
        var reason = body.Reason?.Trim();
        var note = string.IsNullOrWhiteSpace(body.Note) ? null : body.Note.Trim();
        if (reason is null || !ReportReasons.All.Contains(reason)) throw Errors.Validation("reason", "Choose a reason.");
        if (note is { Length: > MaxNoteLength }) throw Errors.Validation("note", $"At most {MaxNoteLength} characters.");
        if (reason == ReportReasons.Other && note is null) throw Errors.Validation("note", "Tell us what is wrong.");

        var question = await db.Questions.FirstOrDefaultAsync(
            x => x.PublicId == questionId && x.Status == QuestionStatuses.Published && x.PublishedVersion != null, ct)
            ?? throw Errors.NotFound("Question not found.");

        var open = await db.Reports.AsNoTracking()
            .FirstOrDefaultAsync(r => r.UserPublicId == user && r.QuestionId == question.Id && r.Status == ReportStatuses.Open, ct);
        if (open is not null) return (ToDto(open, question.PublicId), false);

        var report = new QuestionReport
        {
            PublicId = PublicId.New("rp"), UserPublicId = user, QuestionId = question.Id, Reason = reason, Note = note,
        };
        db.Reports.Add(report);
        await db.SaveChangesAsync(ct);

        if (question.ReportHoldAt is null)
        {
            var threshold = await settings.GetAsync(SettingKeys.ReportAutoHide, ct);
            var reporters = await db.Reports.Where(r => r.QuestionId == question.Id && r.Status == ReportStatuses.Open)
                .Select(r => r.UserPublicId).Distinct().CountAsync(ct);
            if (threshold > 0 && reporters >= threshold)
            {
                question.ReportHoldAt = clock.UtcNow;
                try { await db.SaveChangesAsync(ct); }
                catch (DbUpdateConcurrencyException) { db.ChangeTracker.Clear(); } // another report put it on hold at the same moment
            }
        }
        return (ToDto(report, question.PublicId), true);
    }

    private static QuestionReportDto ToDto(QuestionReport r, string questionId) =>
        new(r.PublicId, questionId, r.Reason, r.Note, r.Status, r.CreatedAt);
}

public sealed record BookmarkSubjectDto(string Code, string NameBn, string NameEn, int Count);
public sealed record BookmarkItemDto(DateTime SavedAt, QuestionDto Question);
public sealed record BookmarksDto(int Total, IReadOnlyList<BookmarkSubjectDto> Subjects, IReadOnlyList<BookmarkItemDto> Items);

/// <summary>GET /me/bookmarks (GM-07): the student's bookmarked published questions, newest first, with answers, and subject counts for the chips.</summary>
public sealed class GetBookmarks(QuestionsDbContext db, ICatalogueApi catalogue, QuestionMapper mapper, ICurrentUser current)
{
    public async Task<(BookmarksDto Data, string? NextCursor)> HandleAsync(string? subject, string? cursor, int? limit, CancellationToken ct)
    {
        var user = current.PublicId;
        var take = limit ?? 20;
        if (take is < 1 or > 50) throw Errors.Validation("limit", "Must be between 1 and 50.");

        var mine = db.Bookmarks.AsNoTracking().Where(b => b.UserPublicId == user)
            .Join(GetQuestions.Published(db), b => b.QuestionId, q => q.Id, (b, q) => new { Bookmark = b, q.SubjectId });
        var counts = await mine.GroupBy(x => x.SubjectId).Select(g => new { SubjectId = g.Key, Count = g.Count() }).ToListAsync(ct);
        var names = counts.Count == 0 ? null : await catalogue.DescribeNodesAsync(new CatalogueIds(Subjects: counts.Select(c => c.SubjectId).ToList()), ct);
        var chips = counts.Where(c => names!.Subjects.ContainsKey(c.SubjectId))
            .Select(c => new BookmarkSubjectDto(names!.Subjects[c.SubjectId].Code, names.Subjects[c.SubjectId].NameBn, names.Subjects[c.SubjectId].NameEn, c.Count))
            .OrderByDescending(c => c.Count).ToList();

        if (!string.IsNullOrWhiteSpace(subject))
        {
            var s = await catalogue.ResolveSubjectAsync(subject, ct) ?? throw Errors.NotFound("Subject not found.");
            mine = mine.Where(x => x.SubjectId == s.Id);
        }
        var total = await mine.CountAsync(ct);
        if (cursor is not null)
        {
            var after = Cursors.Decode(cursor);
            mine = mine.Where(x => x.Bookmark.Id < after);
        }
        var rows = await mine.OrderByDescending(x => x.Bookmark.Id).Take(take + 1).Select(x => x.Bookmark).ToListAsync(ct);
        var page = rows.Take(take).ToList();
        var ids = page.Select(b => b.QuestionId).ToList();
        var questions = await GetQuestions.Published(db).Where(q => ids.Contains(q.Id)).ToListAsync(ct);
        var dtos = (await mapper.MapAsync(questions, includeAnswers: true, ct)).ToDictionary(d => d.Id);
        var byId = questions.ToDictionary(q => q.Id, q => q.PublicId);
        var items = page.Where(b => byId.ContainsKey(b.QuestionId) && dtos.ContainsKey(byId[b.QuestionId]))
            .Select(b => new BookmarkItemDto(b.CreatedAt, dtos[byId[b.QuestionId]])).ToList();
        return (new BookmarksDto(total, chips, items), rows.Count > take ? Cursors.Encode(page[^1].Id) : null);
    }
}
