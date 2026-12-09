using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Catalogue.Infrastructure;

namespace SikkhaMontri.Modules.Catalogue.Application;

internal sealed class CatalogueApi(CatalogueDbContext db) : ICatalogueApi
{
    public async Task<AcademicChoice?> ResolveAcademicChoiceAsync(string levelCode, string? groupCode, string batchPublicId,
        CancellationToken ct = default)
    {
        var batch = await db.Batches.AsNoTracking()
            .Where(b => b.PublicId == batchPublicId && b.IsActive && b.Level!.Code == levelCode)
            .Select(b => new { b.Id, b.LevelId })
            .FirstOrDefaultAsync(ct);
        if (batch is null) return null;

        long? groupId = null;
        if (!string.IsNullOrEmpty(groupCode))
        {
            groupId = await db.AcademicGroups.AsNoTracking().Where(g => g.Code == groupCode).Select(g => (long?)g.Id).FirstOrDefaultAsync(ct);
            if (groupId is null) return null;
        }
        return new AcademicChoice(batch.LevelId, groupId, batch.Id);
    }

    public async Task<AcademicDescription> DescribeAsync(long? levelId, long? groupId, long? batchId, CancellationToken ct = default)
    {
        var level = levelId is null ? null : await db.Levels.AsNoTracking().Where(l => l.Id == levelId)
            .Select(l => new LevelRef(l.Code, l.NameBn, l.NameEn)).FirstOrDefaultAsync(ct);
        var group = groupId is null ? null : await db.AcademicGroups.AsNoTracking().Where(g => g.Id == groupId)
            .Select(g => new GroupRef(g.Code, g.NameBn, g.NameEn)).FirstOrDefaultAsync(ct);
        var batch = batchId is null ? null : await db.Batches.IgnoreQueryFilters().AsNoTracking().Where(b => b.Id == batchId)
            .Select(b => new BatchRef(b.PublicId, b.NameBn, b.NameEn, b.ExamYear, b.Kind)).FirstOrDefaultAsync(ct);
        return new AcademicDescription(level, group, batch);
    }

    public async Task<IReadOnlyList<SubjectInfo>?> ResolveOptionalSubjectsAsync(long batchId, long? groupId,
        IReadOnlyCollection<string> codes, CancellationToken ct = default)
    {
        if (codes.Count == 0) return [];
        var found = await db.BatchSubjects.AsNoTracking()
            .Where(x => x.BatchId == batchId && x.IsOptional && (x.GroupId == null || x.GroupId == groupId) && codes.Contains(x.Subject!.Code))
            .Where(x => x.Subject!.IsActive)
            .OrderBy(x => x.SortOrder)
            .Select(x => new SubjectInfo(x.SubjectId, x.Subject!.Code, x.Subject.NameBn, x.Subject.NameEn))
            .ToListAsync(ct);
        var distinct = found.DistinctBy(s => s.Id).ToList();
        return distinct.Count == codes.Distinct().Count() ? distinct : null;
    }

    public async Task<IReadOnlyList<SubjectInfo>> DescribeSubjectsAsync(IReadOnlyCollection<long> subjectIds, CancellationToken ct = default)
    {
        if (subjectIds.Count == 0) return [];
        return await db.Subjects.IgnoreQueryFilters().AsNoTracking()
            .Where(s => subjectIds.Contains(s.Id))
            .OrderBy(s => s.SortOrder)
            .Select(s => new SubjectInfo(s.Id, s.Code, s.NameBn, s.NameEn))
            .ToListAsync(ct);
    }

    public Task<InstitutionInfo?> ResolveInstitutionAsync(string publicId, CancellationToken ct = default) =>
        db.Institutions.AsNoTracking().Where(i => i.PublicId == publicId)
            .Select(i => new InstitutionInfo(i.Id, i.PublicId, i.NameBn, i.NameEn)).FirstOrDefaultAsync(ct);

    public Task<SubjectInfo?> ResolveSubjectAsync(string code, CancellationToken ct = default) =>
        db.Subjects.AsNoTracking().Where(s => s.Code == code && s.IsActive)
            .Select(s => new SubjectInfo(s.Id, s.Code, s.NameBn, s.NameEn)).FirstOrDefaultAsync(ct);

    public Task<PaperInfo?> ResolvePaperAsync(string code, CancellationToken ct = default) =>
        db.Papers.AsNoTracking().Where(p => p.Code == code)
            .Select(p => new PaperInfo(p.Id, p.SubjectId, p.Code, p.NameBn)).FirstOrDefaultAsync(ct);

    public Task<ChapterInfo?> ResolveChapterAsync(string code, CancellationToken ct = default) =>
        db.Chapters.AsNoTracking().Where(c => c.Code == code)
            .Select(c => new ChapterInfo(c.Id, c.PaperId, c.Paper!.SubjectId, c.Code, c.NameBn, c.NameEn)).FirstOrDefaultAsync(ct);

    public Task<TopicInfo?> ResolveTopicAsync(string publicId, CancellationToken ct = default) =>
        db.Topics.AsNoTracking().Where(t => t.PublicId == publicId)
            .Select(t => new TopicInfo(t.Id, t.ChapterId, t.PublicId, t.NameBn, t.NameEn)).FirstOrDefaultAsync(ct);

    public Task<StandardInfo?> ResolveStandardAsync(string code, CancellationToken ct = default) =>
        db.QuestionStandards.AsNoTracking().Where(s => s.Code == code)
            .Select(s => new StandardInfo(s.Id, s.Code, s.NameBn)).FirstOrDefaultAsync(ct);

    public async Task<CatalogueNames> DescribeNodesAsync(CatalogueIds ids, CancellationToken ct = default)
    {
        static long[] L(IReadOnlyCollection<long>? x) => x is null ? [] : x.Distinct().ToArray();
        var (s, p, c, t, st, inst, au) = (L(ids.Subjects), L(ids.Papers), L(ids.Chapters), L(ids.Topics), L(ids.Standards),
            L(ids.Institutions), L(ids.AdmissionUnits));

        // Names stay readable for soft-deleted rows that old content still points at.
        var subjects = s.Length == 0 ? [] : await db.Subjects.IgnoreQueryFilters().AsNoTracking().Where(x => s.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new NodeName(x.Code, x.NameBn, x.NameEn), ct);
        var papers = p.Length == 0 ? [] : await db.Papers.IgnoreQueryFilters().AsNoTracking().Where(x => p.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new NodeName(x.Code, x.NameBn, x.NameEn), ct);
        var chapters = c.Length == 0 ? [] : await db.Chapters.IgnoreQueryFilters().AsNoTracking().Where(x => c.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new NodeName(x.Code, x.NameBn, x.NameEn), ct);
        var topics = t.Length == 0 ? [] : await db.Topics.IgnoreQueryFilters().AsNoTracking().Where(x => t.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new NodeName(x.PublicId, x.NameBn, x.NameEn), ct);
        var standards = st.Length == 0 ? [] : await db.QuestionStandards.AsNoTracking().Where(x => st.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new NodeName(x.Code, x.NameBn, x.NameEn), ct);
        var institutions = inst.Length == 0 ? [] : await db.Institutions.IgnoreQueryFilters().AsNoTracking().Where(x => inst.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new InstitutionName(x.PublicId, x.NameBn, x.ShortName), ct);
        var units = au.Length == 0 ? [] : await db.AdmissionUnits.IgnoreQueryFilters().AsNoTracking().Where(x => au.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new NodeName(x.PublicId, x.NameBn, x.NameEn), ct);

        return new CatalogueNames(subjects, papers, chapters, topics, standards, institutions, units);
    }

    public Task<InstitutionInfo?> DescribeInstitutionAsync(long institutionId, CancellationToken ct = default) =>
        db.Institutions.IgnoreQueryFilters().AsNoTracking().Where(i => i.Id == institutionId)
            .Select(i => new InstitutionInfo(i.Id, i.PublicId, i.NameBn, i.NameEn)).FirstOrDefaultAsync(ct);
}
