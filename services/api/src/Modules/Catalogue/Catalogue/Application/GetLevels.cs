using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Modules.Catalogue.Infrastructure;

namespace SikkhaMontri.Modules.Catalogue.Application;

public sealed record LevelsResponse(IReadOnlyList<LevelDto> Levels, IReadOnlyList<GroupDto> Groups);
public sealed record LevelDto(string Code, string NameBn, string NameEn, IReadOnlyList<BatchDto> Batches);
public sealed record GroupDto(string Code, string NameBn, string NameEn);
public sealed record BatchDto(string Id, string NameBn, string NameEn, int ExamYear, string Kind);

/// <summary>GET /catalog/levels — levels with their active batches, and the groups, for onboarding.</summary>
public sealed class GetLevels(CatalogueDbContext db)
{
    public async Task<LevelsResponse> HandleAsync(CancellationToken ct)
    {
        var levels = await db.Levels.AsNoTracking()
            .OrderBy(l => l.SortOrder)
            .Select(l => new LevelDto(l.Code, l.NameBn, l.NameEn,
                l.Batches.Where(b => b.IsActive && b.DeletedAt == null)
                    .OrderBy(b => b.SortOrder).ThenBy(b => b.ExamYear)
                    .Select(b => new BatchDto(b.PublicId, b.NameBn, b.NameEn, b.ExamYear, b.Kind))
                    .ToList()))
            .ToListAsync(ct);

        var groups = await db.AcademicGroups.AsNoTracking()
            .OrderBy(g => g.Id)
            .Select(g => new GroupDto(g.Code, g.NameBn, g.NameEn))
            .ToListAsync(ct);

        return new LevelsResponse(levels, groups);
    }
}
