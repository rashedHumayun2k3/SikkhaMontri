using System.Text;
using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Security;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Questions.Domain;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Modules.Questions.Application;

// ---------- DTOs (read mode) ----------
// Answers (isCorrect, CQ answers, model answers) are filled only when the caller asks with includeAnswers=true.
// Exam endpoints (M4) build their own DTO from IQuestionContent and never include answers before submit.

public sealed record QuestionDto(
    string Id, string Type, int Version, string Body, StimulusDto? Stimulus, int? StimulusOrder,
    IReadOnlyList<OptionDto> Options, IReadOnlyList<StatementDto> Statements, IReadOnlyList<CqPartDto> CqParts, string? Answer,
    int Difficulty, decimal Marks, NodeRef Subject, NodeRef? Chapter, NodeRef? Topic, IReadOnlyList<string> Standards,
    IReadOnlyList<SourceTagDto> Sources, ExplanationStateDto? Explanation = null, bool? IsBookmarked = null);

public sealed record StimulusDto(string Id, string Body);
public sealed record OptionDto(string Label, string Body, bool? IsCorrect);
public sealed record StatementDto(string Numeral, string Body);
public sealed record CqPartDto(string Part, string Kind, decimal Marks, string Body, string? Answer);
/// <summary>Catalogue node: code (subject, chapter) or public id (topic) plus names.</summary>
public sealed record NodeRef(string Id, string NameBn, string NameEn);
/// <summary>"বুয়েট ২৪-২৫", "ঢাকা বোর্ড ২০২৫" — the paper a question appeared in.</summary>
public sealed record SourceTagDto(string PaperId, string Label);

public sealed record QuestionQuery(
    string? Subject, string? Chapter, string? Topic, string? Standard, string? Type, int? Difficulty, bool? IncludeAnswers,
    int? Limit, string? Cursor);

public sealed record PaperQuery(
    string? Subject, string? Paper, string? Institution, string? Kind, int? Year, string? Filter, int? Limit, string? Cursor);

public sealed record PaperSummaryDto(
    string Id, string Kind, string TitleBn, int Year, string? SessionLabel, string? Filter, InstitutionRef? Institution, NodeRef? Subject,
    int? DurationMin, decimal? TotalMarks, int QuestionCount, bool IsFree);

public sealed record InstitutionRef(string Id, string NameBn, string? ShortName);

public sealed record PaperDetailDto(PaperSummaryDto Paper, IReadOnlyList<PaperQuestionDto> Questions);
public sealed record PaperQuestionDto(int No, decimal? Marks, QuestionDto Question);

// ---------- shared mapping ----------

/// <summary>Loads published versions and turns questions into DTOs with catalogue names and source tags.</summary>
public sealed class QuestionMapper(QuestionsDbContext db, ICatalogueApi catalogue, ICurrentUser current, ExplanationQuota quota)
{
    public async Task<List<QuestionDto>> MapAsync(IReadOnlyList<Question> questions, bool includeAnswers, CancellationToken ct)
    {
        if (questions.Count == 0) return [];
        var ids = questions.Select(q => q.Id).ToList();

        var versions = await db.Versions.AsNoTracking()
            .Where(v => ids.Contains(v.QuestionId))
            .Join(db.Questions.IgnoreQueryFilters(), v => v.QuestionId, q => q.Id, (v, q) => new { v, q.PublishedVersion })
            .Where(x => x.v.VersionNo == x.PublishedVersion)
            .Select(x => x.v)
            .ToDictionaryAsync(v => v.QuestionId, ct);

        var stimulusIds = questions.Where(q => q.StimulusId != null).Select(q => q.StimulusId!.Value).Distinct().ToList();
        var stimuli = stimulusIds.Count == 0 ? [] : await db.Stimuli.AsNoTracking().Where(s => stimulusIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, ct);

        var standards = await db.StandardTags.AsNoTracking().Where(t => ids.Contains(t.QuestionId))
            .Select(t => new { t.QuestionId, t.StandardId }).ToListAsync(ct);

        var sources = await db.SourcePaperQuestions.AsNoTracking()
            .Where(x => ids.Contains(x.QuestionId) && x.SourcePaper!.IsPublished)
            .Select(x => new { x.QuestionId, x.SourcePaper!.PublicId, x.SourcePaper.InstitutionId, x.SourcePaper.Year, x.SourcePaper.SessionLabel, x.SourcePaper.Kind })
            .ToListAsync(ct);

        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Subjects: questions.Select(q => q.SubjectId).ToList(),
            Chapters: questions.Where(q => q.ChapterId != null).Select(q => q.ChapterId!.Value).ToList(),
            Topics: questions.Where(q => q.TopicId != null).Select(q => q.TopicId!.Value).ToList(),
            Standards: standards.Select(s => s.StandardId).ToList(),
            Institutions: sources.Where(s => s.InstitutionId != null).Select(s => s.InstitutionId!.Value).ToList()), ct);

        // Explanation state only for signed-in students (guests must sign in to unlock).
        var explanations = current.IsAuthenticated ? await quota.StatesAsync(current.PublicId, ids, ct) : null;
        var bookmarked = current.IsAuthenticated
            ? (await db.Bookmarks.AsNoTracking().Where(b => b.UserPublicId == current.PublicId && ids.Contains(b.QuestionId))
                .Select(b => b.QuestionId).ToListAsync(ct)).ToHashSet()
            : null;

        var list = new List<QuestionDto>(questions.Count);
        foreach (var q in questions)
        {
            if (!versions.TryGetValue(q.Id, out var version)) continue; // not published: never shown
            var c = QuestionContent.FromJson(version.BodyJson);
            var stimulus = q.StimulusId is { } sid && stimuli.TryGetValue(sid, out var st) ? new StimulusDto(st.PublicId, st.BodyMd) : null;
            var subject = names.Subjects.TryGetValue(q.SubjectId, out var sn) ? new NodeRef(sn.Code, sn.NameBn, sn.NameEn) : new NodeRef("", "", "");
            var chapter = q.ChapterId is { } cid && names.Chapters.TryGetValue(cid, out var cn) ? new NodeRef(cn.Code, cn.NameBn, cn.NameEn) : null;
            var topic = q.TopicId is { } tid && names.Topics.TryGetValue(tid, out var tn) ? new NodeRef(tn.Code, tn.NameBn, tn.NameEn) : null;

            list.Add(new QuestionDto(
                q.PublicId, q.Type, version.VersionNo, c.Body, stimulus, q.StimulusOrder,
                c.Options.Select(o => new OptionDto(o.Label, o.Body, includeAnswers ? o.IsCorrect : null)).ToList(),
                c.Statements.Select(s => new StatementDto(s.Numeral, s.Body)).ToList(),
                c.CqParts.Select(p => new CqPartDto(p.Part, p.Kind, p.Marks, p.Body, includeAnswers ? p.Answer : null)).ToList(),
                includeAnswers ? c.Answer : null,
                q.Difficulty, q.Marks, subject, chapter, topic,
                standards.Where(s => s.QuestionId == q.Id).Select(s => names.Standards.TryGetValue(s.StandardId, out var n) ? n.Code : null)
                    .OfType<string>().ToList(),
                sources.Where(s => s.QuestionId == q.Id)
                    .Select(s => new SourceTagDto(s.PublicId, SourceLabel(s.InstitutionId is { } i && names.Institutions.TryGetValue(i, out var inst) ? inst : null,
                        s.Year, s.SessionLabel)))
                    .ToList(),
                explanations?.GetValueOrDefault(q.Id),
                bookmarked?.Contains(q.Id)));
        }
        return list;
    }

    /// <summary>Short source tag: "বুয়েট ২৪-২৫" for admission sessions, "ঢাকা ২০২৫" for boards.</summary>
    internal static string SourceLabel(InstitutionName? institution, int year, string? session)
    {
        var who = institution?.ShortName ?? institution?.NameBn ?? "";
        var when = BnDigits(session ?? year.ToString());
        return string.IsNullOrEmpty(who) ? when : $"{who} {when}";
    }

    internal static string BnDigits(string s) => string.Concat(s.Select(ch => ch is >= '0' and <= '9' ? (char)('০' + (ch - '0')) : ch));
}

// ---------- use cases ----------

/// <summary>GET /questions — published questions by subject, chapter, topic, standard, type, difficulty (QB-01, QB-03, QB-05).</summary>
public sealed class GetQuestions(QuestionsDbContext db, ICatalogueApi catalogue, QuestionMapper mapper, ICurrentUser current, ISettings settings)
{
    public const int DefaultLimit = 20;
    public const int MaxLimit = 50;

    public async Task<(IReadOnlyList<QuestionDto> Items, string? NextCursor)> HandleAsync(QuestionQuery query, CancellationToken ct)
    {
        var limit = query.Limit ?? DefaultLimit;
        if (limit is < 1 or > MaxLimit) throw Errors.Validation("limit", $"Must be between 1 and {MaxLimit}.");
        if (query.Subject is null && query.Chapter is null && query.Topic is null)
            throw Errors.Validation("chapter", "Give a subject, chapter or topic.");
        if (query.Type is not null && !QuestionTypes.All.Contains(query.Type)) throw Errors.Validation("type", "Unknown question type.");
        if (query.Difficulty is < 1 or > 5) throw Errors.Validation("difficulty", "Must be between 1 and 5.");

        var q = Published(db);
        if (query.Subject is not null)
        {
            var s = await catalogue.ResolveSubjectAsync(query.Subject, ct) ?? throw Errors.NotFound("Subject not found.");
            q = q.Where(x => x.SubjectId == s.Id);
        }
        if (query.Chapter is not null)
        {
            var c = await catalogue.ResolveChapterAsync(query.Chapter, ct) ?? throw Errors.NotFound("Chapter not found.");
            q = q.Where(x => x.ChapterId == c.Id);
        }
        if (query.Topic is not null)
        {
            var t = await catalogue.ResolveTopicAsync(query.Topic, ct) ?? throw Errors.NotFound("Topic not found.");
            q = q.Where(x => x.TopicId == t.Id);
        }
        if (query.Standard is not null)
        {
            var st = await catalogue.ResolveStandardAsync(query.Standard, ct) ?? throw Errors.Validation("standard", "Unknown standard.");
            q = q.Where(x => db.StandardTags.Any(t => t.QuestionId == x.Id && t.StandardId == st.Id));
        }
        if (query.Type is not null) q = q.Where(x => x.Type == query.Type);
        if (query.Difficulty is not null) q = q.Where(x => x.Difficulty == query.Difficulty);

        // Guests see a sample: the first page only, capped by the guest.question_sample setting.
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
        return (await mapper.MapAsync(page, query.IncludeAnswers == true, ct), next);
    }

    internal static IQueryable<Question> Published(QuestionsDbContext db) =>
        db.Questions.AsNoTracking().Where(x => x.Status == QuestionStatuses.Published && x.PublishedVersion != null);
}

/// <summary>GET /questions/{id} — one published question (read mode).</summary>
public sealed class GetQuestion(QuestionsDbContext db, QuestionMapper mapper)
{
    public async Task<QuestionDto> HandleAsync(string id, bool includeAnswers, CancellationToken ct)
    {
        var question = await GetQuestions.Published(db).FirstOrDefaultAsync(x => x.PublicId == id, ct)
            ?? throw Errors.NotFound("Question not found.");
        return (await mapper.MapAsync([question], includeAnswers, ct)).Single();
    }
}

/// <summary>GET /papers — published past papers (QB-02), filtered by subject, paper, institution, kind, year, board filter.</summary>
public sealed class GetPapers(QuestionsDbContext db, ICatalogueApi catalogue)
{
    public const int DefaultLimit = 30;
    public const int MaxLimit = 100;

    public async Task<(IReadOnlyList<PaperSummaryDto> Items, string? NextCursor)> HandleAsync(PaperQuery query, CancellationToken ct)
    {
        var limit = query.Limit ?? DefaultLimit;
        if (limit is < 1 or > MaxLimit) throw Errors.Validation("limit", $"Must be between 1 and {MaxLimit}.");
        if (query.Kind is not null && !SourcePaperKinds.All.Contains(query.Kind)) throw Errors.Validation("kind", "Unknown paper kind.");
        if (query.Filter is not null && !SourcePaperFilters.All.Contains(query.Filter)) throw Errors.Validation("filter", "Unknown filter.");

        var q = db.SourcePapers.AsNoTracking().Where(p => p.IsPublished);
        if (query.Subject is not null)
        {
            var s = await catalogue.ResolveSubjectAsync(query.Subject, ct) ?? throw Errors.NotFound("Subject not found.");
            q = q.Where(p => p.SubjectId == s.Id);
        }
        if (query.Paper is not null)
        {
            var p0 = await catalogue.ResolvePaperAsync(query.Paper, ct) ?? throw Errors.NotFound("Paper not found.");
            q = q.Where(p => p.PaperId == p0.Id);
        }
        if (query.Institution is not null)
        {
            var i = await catalogue.ResolveInstitutionAsync(query.Institution, ct) ?? throw Errors.NotFound("Institution not found.");
            q = q.Where(p => p.InstitutionId == i.Id);
        }
        if (query.Kind is not null) q = q.Where(p => p.Kind == query.Kind);
        if (query.Year is not null) q = q.Where(p => p.Year == query.Year);
        if (query.Filter is not null) q = q.Where(p => p.Filter == query.Filter);

        // Newest first: (year desc, id desc); the cursor carries both.
        if (query.Cursor is not null)
        {
            var (year, id) = Cursors.DecodePair(query.Cursor);
            q = q.Where(p => p.Year < year || (p.Year == year && p.Id < id));
        }

        var rows = await q.OrderByDescending(p => p.Year).ThenByDescending(p => p.Id).Take(limit + 1)
            .Select(p => new { Paper = p, Count = p.Questions.Count(x => x.Question!.Status == QuestionStatuses.Published) })
            .ToListAsync(ct);
        var page = rows.Take(limit).ToList();
        var next = rows.Count > limit ? Cursors.EncodePair(page[^1].Paper.Year, page[^1].Paper.Id) : null;

        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Subjects: page.Where(x => x.Paper.SubjectId != null).Select(x => x.Paper.SubjectId!.Value).ToList(),
            Institutions: page.Where(x => x.Paper.InstitutionId != null).Select(x => x.Paper.InstitutionId!.Value).ToList()), ct);
        return (page.Select(x => ToSummary(x.Paper, x.Count, names)).ToList(), next);
    }

    internal static PaperSummaryDto ToSummary(SourcePaper p, int count, CatalogueNames names) => new(
        p.PublicId, p.Kind, p.TitleBn, p.Year, p.SessionLabel, p.Filter,
        p.InstitutionId is { } i && names.Institutions.TryGetValue(i, out var inst) ? new InstitutionRef(inst.Id, inst.NameBn, inst.ShortName) : null,
        p.SubjectId is { } s && names.Subjects.TryGetValue(s, out var sn) ? new NodeRef(sn.Code, sn.NameBn, sn.NameEn) : null,
        p.DurationMin, p.TotalMarks, count, p.IsFree);
}

/// <summary>GET /papers/{id} — a paper with its published questions in order (read mode).</summary>
public sealed class GetPaper(QuestionsDbContext db, ICatalogueApi catalogue, QuestionMapper mapper)
{
    public async Task<PaperDetailDto> HandleAsync(string id, bool includeAnswers, CancellationToken ct)
    {
        var paper = await db.SourcePapers.AsNoTracking().FirstOrDefaultAsync(p => p.PublicId == id && p.IsPublished, ct)
            ?? throw Errors.NotFound("Paper not found.");
        var items = await db.SourcePaperQuestions.AsNoTracking()
            .Where(x => x.SourcePaperId == paper.Id && x.Question!.Status == QuestionStatuses.Published && x.Question.PublishedVersion != null)
            .OrderBy(x => x.QuestionNo)
            .Select(x => new { x.QuestionNo, x.Marks, x.Question })
            .ToListAsync(ct);

        var dtos = (await mapper.MapAsync(items.Select(x => x.Question!).ToList(), includeAnswers, ct)).ToDictionary(d => d.Id);
        var names = await catalogue.DescribeNodesAsync(new CatalogueIds(
            Subjects: paper.SubjectId is { } s ? [s] : null, Institutions: paper.InstitutionId is { } i ? [i] : null), ct);

        return new PaperDetailDto(GetPapers.ToSummary(paper, items.Count, names),
            items.Where(x => dtos.ContainsKey(x.Question!.PublicId))
                .Select(x => new PaperQuestionDto(x.QuestionNo, x.Marks, dtos[x.Question!.PublicId])).ToList());
    }
}

/// <summary>Opaque, URL-safe cursors.</summary>
internal static class Cursors
{
    public static string Encode(long id) => B64(id.ToString());
    public static string EncodePair(long a, long b) => B64($"{a}:{b}");

    public static long Decode(string cursor) =>
        long.TryParse(Unb64(cursor), out var id) ? id : throw Errors.Validation("cursor", "Invalid cursor.");

    public static (long A, long B) DecodePair(string cursor)
    {
        var parts = Unb64(cursor).Split(':');
        return parts.Length == 2 && long.TryParse(parts[0], out var a) && long.TryParse(parts[1], out var b)
            ? (a, b) : throw Errors.Validation("cursor", "Invalid cursor.");
    }

    private static string B64(string s) => Convert.ToBase64String(Encoding.UTF8.GetBytes(s)).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static string Unb64(string s)
    {
        try
        {
            s = s.Replace('-', '+').Replace('_', '/');
            return Encoding.UTF8.GetString(Convert.FromBase64String(s.PadRight(s.Length + (4 - s.Length % 4) % 4, '=')));
        }
        catch (FormatException)
        {
            throw Errors.Validation("cursor", "Invalid cursor.");
        }
    }
}

/// <summary><see cref="Contracts.IQuestionStats"/> for the catalogue.</summary>
internal sealed class QuestionStats(QuestionsDbContext db) : Contracts.IQuestionStats
{
    public async Task<Contracts.QuestionCounts> CountPublishedAsync(CancellationToken ct = default)
    {
        var rows = await GetQuestions.Published(db)
            .GroupBy(q => new { q.SubjectId, q.ChapterId, q.TopicId })
            .Select(g => new { g.Key.SubjectId, g.Key.ChapterId, g.Key.TopicId, Count = g.Count() })
            .ToListAsync(ct);
        return new Contracts.QuestionCounts(
            rows.GroupBy(r => r.SubjectId).ToDictionary(g => g.Key, g => g.Sum(r => r.Count)),
            rows.Where(r => r.ChapterId != null).GroupBy(r => r.ChapterId!.Value).ToDictionary(g => g.Key, g => g.Sum(r => r.Count)),
            rows.Where(r => r.TopicId != null).GroupBy(r => r.TopicId!.Value).ToDictionary(g => g.Key, g => g.Sum(r => r.Count)));
    }
}
