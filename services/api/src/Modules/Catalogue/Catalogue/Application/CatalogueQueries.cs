using System.Text;
using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.Modules.Catalogue.Domain;
using SikkhaMontri.Modules.Catalogue.Infrastructure;
using SikkhaMontri.Modules.Questions.Contracts;

namespace SikkhaMontri.Modules.Catalogue.Application;

// ---------- DTOs ----------
// questionCount = published questions (from the Questions module). solvedCount stays 0 until per-student stats (M6).

public sealed record SubjectsResponse(BatchDto Batch, string? GroupCode, IReadOnlyList<SubjectDto> Subjects);
public sealed record SubjectDto(string Code, string NameBn, string NameEn, string Glyph, string Colour, bool IsOptional,
    bool IsAdmissionOnly, int PaperCount, int ChapterCount, int QuestionCount, int SolvedCount);

public sealed record SubjectTreeResponse(SubjectRef Subject, IReadOnlyList<PaperNode> Papers);
public sealed record SubjectRef(string Code, string NameBn, string NameEn, string Glyph, string Colour);
public sealed record PaperNode(string Code, int PaperNo, string NameBn, string NameEn, IReadOnlyList<ChapterNode> Chapters);
public sealed record ChapterNode(string Code, int ChapterNo, string NameBn, string NameEn, int QuestionCount, int SolvedCount,
    IReadOnlyList<TopicNode> Topics);
public sealed record TopicNode(string Id, string NameBn, string NameEn, int QuestionCount, int SolvedCount);

public sealed record StandardsResponse(IReadOnlyList<StandardDto> Standards);
public sealed record StandardDto(string Code, string NameBn, string NameEn);

public sealed record InstitutionDto(string Id, string Type, string NameBn, string NameEn, string? ShortName, string? District,
    bool IsAdmissionTarget, string? AdmissionCategory, IReadOnlyList<AdmissionUnitDto> Units);
public sealed record AdmissionUnitDto(string Id, string NameBn, string NameEn, string? GroupCode);

public sealed record InstitutionQuery(string? Type, string? Category, bool? AdmissionTarget, string? Q, int? Limit, string? Cursor);

// ---------- use cases ----------

/// <summary>GET /catalog/subjects?batchId=&amp;group= — the subjects a batch (and group) sees. No group = every group's subjects.</summary>
public sealed class GetSubjects(CatalogueDbContext db, IQuestionStats stats)
{
    public async Task<SubjectsResponse> HandleAsync(string batchId, string? groupCode, CancellationToken ct)
    {
        var batch = await db.Batches.AsNoTracking().FirstOrDefaultAsync(b => b.PublicId == batchId && b.IsActive, ct)
            ?? throw Errors.NotFound("Batch not found.");

        long? groupId = null;
        if (!string.IsNullOrEmpty(groupCode))
        {
            groupId = await db.AcademicGroups.Where(g => g.Code == groupCode).Select(g => (long?)g.Id).FirstOrDefaultAsync(ct)
                ?? throw Errors.Validation("group", "Unknown group.");
        }

        var rows = await db.BatchSubjects.AsNoTracking()
            .Where(x => x.BatchId == batch.Id && (groupId == null || x.GroupId == null || x.GroupId == groupId))
            .Where(x => x.Subject!.IsActive && x.Subject.DeletedAt == null)
            .Select(x => new
            {
                x.SortOrder, x.IsOptional, x.SubjectId, x.Subject!.Code, x.Subject.NameBn, x.Subject.NameEn, x.Subject.Glyph, x.Subject.Colour,
                x.Subject.IsAdmissionOnly,
                PaperCount = x.Subject.Papers.Count(p => p.DeletedAt == null),
                ChapterCount = x.Subject.Papers.Where(p => p.DeletedAt == null).SelectMany(p => p.Chapters).Count(c => c.DeletedAt == null),
            })
            .ToListAsync(ct);

        var counts = await stats.CountPublishedAsync(ct);
        // A subject listed for several groups appears once; it is optional only if every listing says so.
        var subjects = rows.GroupBy(r => r.Code)
            .Select(g => (First: g.OrderBy(r => r.SortOrder).First(), Optional: g.All(r => r.IsOptional)))
            .OrderBy(x => x.First.SortOrder)
            .Select(x => new SubjectDto(x.First.Code, x.First.NameBn, x.First.NameEn, x.First.Glyph, x.First.Colour, x.Optional,
                x.First.IsAdmissionOnly, x.First.PaperCount, x.First.ChapterCount,
                counts.BySubject.GetValueOrDefault(x.First.SubjectId), 0))
            .ToList();

        return new SubjectsResponse(new BatchDto(batch.PublicId, batch.NameBn, batch.NameEn, batch.ExamYear, batch.Kind),
            string.IsNullOrEmpty(groupCode) ? null : groupCode, subjects);
    }
}

/// <summary>GET /catalog/subjects/{code}/tree — papers &gt; chapters &gt; topics.</summary>
public sealed class GetSubjectTree(CatalogueDbContext db, IQuestionStats stats)
{
    public async Task<SubjectTreeResponse> HandleAsync(string code, CancellationToken ct)
    {
        var subject = await db.Subjects.AsNoTracking()
            .Where(s => s.Code == code && s.IsActive)
            .Select(s => new
            {
                Ref = new SubjectRef(s.Code, s.NameBn, s.NameEn, s.Glyph, s.Colour),
                Papers = s.Papers.OrderBy(p => p.PaperNo).Select(p => new
                {
                    p.Code, p.PaperNo, p.NameBn, p.NameEn,
                    Chapters = p.Chapters.OrderBy(c => c.SortOrder).Select(c => new
                    {
                        c.Id, c.Code, c.ChapterNo, c.NameBn, c.NameEn,
                        Topics = c.Topics.OrderBy(t => t.SortOrder).Select(t => new { t.Id, t.PublicId, t.NameBn, t.NameEn }).ToList(),
                    }).ToList(),
                }).ToList(),
            })
            .AsSplitQuery()
            .FirstOrDefaultAsync(ct) ?? throw Errors.NotFound("Subject not found.");

        var counts = await stats.CountPublishedAsync(ct);
        return new SubjectTreeResponse(subject.Ref, subject.Papers
            .Select(p => new PaperNode(p.Code, p.PaperNo, p.NameBn, p.NameEn, p.Chapters
                .Select(c => new ChapterNode(c.Code, c.ChapterNo, c.NameBn, c.NameEn, counts.ByChapter.GetValueOrDefault(c.Id), 0,
                    c.Topics.Select(t => new TopicNode(t.PublicId, t.NameBn, t.NameEn, counts.ByTopic.GetValueOrDefault(t.Id), 0)).ToList()))
                .ToList()))
            .ToList());
    }
}

/// <summary>GET /catalog/standards.</summary>
public sealed class GetStandards(CatalogueDbContext db)
{
    public async Task<StandardsResponse> HandleAsync(CancellationToken ct) =>
        new(await db.QuestionStandards.AsNoTracking().OrderBy(s => s.SortOrder)
            .Select(s => new StandardDto(s.Code, s.NameBn, s.NameEn)).ToListAsync(ct));
}

/// <summary>GET /institutions — filter by type, admission category, admission target or text; cursor paged.</summary>
public sealed class GetInstitutions(CatalogueDbContext db)
{
    public const int DefaultLimit = 50;
    public const int MaxLimit = 100;

    public async Task<(IReadOnlyList<InstitutionDto> Items, string? NextCursor)> HandleAsync(InstitutionQuery query, CancellationToken ct)
    {
        var limit = query.Limit ?? DefaultLimit;
        if (limit is < 1 or > MaxLimit) throw Errors.Validation("limit", $"Must be between 1 and {MaxLimit}.");
        if (query.Type is not null && !InstitutionTypes.All.Contains(query.Type)) throw Errors.Validation("type", "Unknown institution type.");
        if (query.Category is not null && !AdmissionCategories.All.Contains(query.Category)) throw Errors.Validation("category", "Unknown category.");

        var q = db.Institutions.AsNoTracking().AsQueryable();
        if (query.Type is not null) q = q.Where(i => i.Type == query.Type);
        if (query.Category is not null) q = q.Where(i => i.AdmissionCategory == query.Category);
        if (query.AdmissionTarget is not null) q = q.Where(i => i.IsAdmissionTarget == query.AdmissionTarget);
        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var text = query.Q.Trim();
            q = q.Where(i => i.NameBn.Contains(text) || i.NameEn.Contains(text) || (i.ShortName != null && i.ShortName.Contains(text)));
        }

        if (query.Cursor is not null)
        {
            var (sort, id) = DecodeCursor(query.Cursor);
            q = q.Where(i => i.SortOrder > sort || (i.SortOrder == sort && i.Id > id));
        }

        var rows = await q.OrderBy(i => i.SortOrder).ThenBy(i => i.Id).Take(limit + 1)
            .Select(i => new
            {
                i.Id, i.SortOrder,
                Dto = new InstitutionDto(i.PublicId, i.Type, i.NameBn, i.NameEn, i.ShortName, i.District, i.IsAdmissionTarget, i.AdmissionCategory,
                    i.Units.OrderBy(u => u.Id).Select(u => new AdmissionUnitDto(u.PublicId, u.NameBn, u.NameEn, u.Group != null ? u.Group.Code : null)).ToList()),
            })
            .ToListAsync(ct);

        var page = rows.Take(limit).ToList();
        var next = rows.Count > limit ? EncodeCursor(page[^1].SortOrder, page[^1].Id) : null;
        return (page.Select(r => r.Dto).ToList(), next);
    }

    private static string EncodeCursor(int sort, long id) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes($"{sort}:{id}")).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static (int Sort, long Id) DecodeCursor(string cursor)
    {
        try
        {
            var s = cursor.Replace('-', '+').Replace('_', '/');
            s = s.PadRight(s.Length + (4 - s.Length % 4) % 4, '=');
            var parts = Encoding.UTF8.GetString(Convert.FromBase64String(s)).Split(':');
            return (int.Parse(parts[0]), long.Parse(parts[1]));
        }
        catch (Exception e) when (e is FormatException or IndexOutOfRangeException or OverflowException)
        {
            throw Errors.Validation("cursor", "Invalid cursor.");
        }
    }
}
