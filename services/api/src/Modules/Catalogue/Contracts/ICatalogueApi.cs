namespace SikkhaMontri.Modules.Catalogue.Contracts;

/// <summary>Catalogue lookups for other modules (e.g. Identity validates a student's level, group and batch).</summary>
public interface ICatalogueApi
{
    /// <summary>Resolves the codes and batch public id to internal ids, or returns null with the reason in <paramref name="error"/>.</summary>
    Task<AcademicChoice?> ResolveAcademicChoiceAsync(string levelCode, string? groupCode, string batchPublicId, CancellationToken ct = default);

    /// <summary>Display data for stored ids (any may be null).</summary>
    Task<AcademicDescription> DescribeAsync(long? levelId, long? groupId, long? batchId, CancellationToken ct = default);

    /// <summary>
    /// Resolves subject codes that must all be optional (4th) subjects of the batch for that group; null if any is not.
    /// </summary>
    Task<IReadOnlyList<SubjectInfo>?> ResolveOptionalSubjectsAsync(long batchId, long? groupId, IReadOnlyCollection<string> codes,
        CancellationToken ct = default);

    /// <summary>Display data for stored subject ids, in catalogue order.</summary>
    Task<IReadOnlyList<SubjectInfo>> DescribeSubjectsAsync(IReadOnlyCollection<long> subjectIds, CancellationToken ct = default);

    /// <summary>An institution by public id (in_…), or null.</summary>
    Task<InstitutionInfo?> ResolveInstitutionAsync(string publicId, CancellationToken ct = default);

    /// <summary>Display data for a stored institution id (also soft-deleted ones), or null.</summary>
    Task<InstitutionInfo?> DescribeInstitutionAsync(long institutionId, CancellationToken ct = default);
}

public sealed record SubjectInfo(long Id, string Code, string NameBn, string NameEn);
public sealed record InstitutionInfo(long Id, string PublicId, string NameBn, string NameEn);

public sealed record AcademicChoice(long LevelId, long? GroupId, long BatchId);

public sealed record LevelRef(string Code, string NameBn, string NameEn);
public sealed record GroupRef(string Code, string NameBn, string NameEn);
public sealed record BatchRef(string Id, string NameBn, string NameEn, int ExamYear, string Kind);

public sealed record AcademicDescription(LevelRef? Level, GroupRef? Group, BatchRef? Batch);
