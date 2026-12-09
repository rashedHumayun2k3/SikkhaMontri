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

    public Task<InstitutionInfo?> DescribeInstitutionAsync(long institutionId, CancellationToken ct = default) =>
        db.Institutions.IgnoreQueryFilters().AsNoTracking().Where(i => i.Id == institutionId)
            .Select(i => new InstitutionInfo(i.Id, i.PublicId, i.NameBn, i.NameEn)).FirstOrDefaultAsync(ct);
}
