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
}
