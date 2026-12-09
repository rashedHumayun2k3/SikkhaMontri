namespace SikkhaMontri.Modules.Catalogue.Contracts;

/// <summary>Catalogue lookups for other modules (e.g. Identity validates a student's level, group and batch).</summary>
public interface ICatalogueApi
{
    /// <summary>Resolves the codes and batch public id to internal ids, or returns null with the reason in <paramref name="error"/>.</summary>
    Task<AcademicChoice?> ResolveAcademicChoiceAsync(string levelCode, string? groupCode, string batchPublicId, CancellationToken ct = default);

    /// <summary>Display data for stored ids (any may be null).</summary>
    Task<AcademicDescription> DescribeAsync(long? levelId, long? groupId, long? batchId, CancellationToken ct = default);
}

public sealed record AcademicChoice(long LevelId, long? GroupId, long BatchId);

public sealed record LevelRef(string Code, string NameBn, string NameEn);
public sealed record GroupRef(string Code, string NameBn, string NameEn);
public sealed record BatchRef(string Id, string NameBn, string NameEn, int ExamYear, string Kind);

public sealed record AcademicDescription(LevelRef? Level, GroupRef? Group, BatchRef? Batch);
