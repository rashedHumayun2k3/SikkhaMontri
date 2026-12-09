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

    // ---- lookups for content modules (Questions, Exams, Lessons) ----

    Task<SubjectInfo?> ResolveSubjectAsync(string code, CancellationToken ct = default);
    Task<PaperInfo?> ResolvePaperAsync(string code, CancellationToken ct = default);
    Task<ChapterInfo?> ResolveChapterAsync(string code, CancellationToken ct = default);
    Task<TopicInfo?> ResolveTopicAsync(string publicId, CancellationToken ct = default);
    Task<StandardInfo?> ResolveStandardAsync(string code, CancellationToken ct = default);

    /// <summary>Display names for stored ids, in one call (missing ids are left out).</summary>
    Task<CatalogueNames> DescribeNodesAsync(CatalogueIds ids, CancellationToken ct = default);
}

public sealed record PaperInfo(long Id, long SubjectId, string Code, string NameBn);
public sealed record ChapterInfo(long Id, long PaperId, long SubjectId, string Code, string NameBn, string NameEn);
public sealed record TopicInfo(long Id, long ChapterId, string PublicId, string NameBn, string NameEn);
public sealed record StandardInfo(long Id, string Code, string NameBn);

public sealed record CatalogueIds(
    IReadOnlyCollection<long>? Subjects = null, IReadOnlyCollection<long>? Papers = null, IReadOnlyCollection<long>? Chapters = null,
    IReadOnlyCollection<long>? Topics = null, IReadOnlyCollection<long>? Standards = null, IReadOnlyCollection<long>? Institutions = null,
    IReadOnlyCollection<long>? AdmissionUnits = null);

public sealed record NodeName(string Code, string NameBn, string NameEn);
public sealed record InstitutionName(string Id, string NameBn, string? ShortName);

public sealed record CatalogueNames(
    IReadOnlyDictionary<long, NodeName> Subjects,
    IReadOnlyDictionary<long, NodeName> Papers,
    IReadOnlyDictionary<long, NodeName> Chapters,
    IReadOnlyDictionary<long, NodeName> Topics,
    IReadOnlyDictionary<long, NodeName> Standards,
    IReadOnlyDictionary<long, InstitutionName> Institutions,
    IReadOnlyDictionary<long, NodeName> AdmissionUnits);

public sealed record SubjectInfo(long Id, string Code, string NameBn, string NameEn);
public sealed record InstitutionInfo(long Id, string PublicId, string NameBn, string NameEn);

public sealed record AcademicChoice(long LevelId, long? GroupId, long BatchId);

public sealed record LevelRef(string Code, string NameBn, string NameEn);
public sealed record GroupRef(string Code, string NameBn, string NameEn);
public sealed record BatchRef(string Id, string NameBn, string NameEn, int ExamYear, string Kind);

public sealed record AcademicDescription(LevelRef? Level, GroupRef? Group, BatchRef? Batch);
