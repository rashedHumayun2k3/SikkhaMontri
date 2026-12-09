using SikkhaMontri.BuildingBlocks.Persistence;

namespace SikkhaMontri.Modules.Catalogue.Domain;

/// <summary>catalogue.levels — Class 5–8, SSC, Dakhil, HSC / Admission, Alim.</summary>
public sealed class Level : Entity
{
    public string Code { get; set; } = "";
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public int SortOrder { get; set; }
    public List<Batch> Batches { get; set; } = [];
}

/// <summary>catalogue.academic_groups — Science, Humanities, Commerce, English Version.</summary>
public sealed class AcademicGroup : Entity
{
    public string Code { get; set; } = "";
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
}

public static class BatchKinds
{
    public const string Academic = "academic";
    public const string Admission = "admission";
    public const string Readmission = "readmission";
    public static readonly string[] All = [Academic, Admission, Readmission];
}

/// <summary>catalogue.batches — the exam a student prepares for; it decides all content shown.</summary>
public sealed class Batch : Entity, IHasPublicId, ISoftDelete
{
    public string PublicId { get; set; } = "";
    public long LevelId { get; set; }
    public Level? Level { get; set; }
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public int ExamYear { get; set; }
    public string Kind { get; set; } = BatchKinds.Academic;
    public DateOnly? StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime? DeletedAt { get; set; }
}
