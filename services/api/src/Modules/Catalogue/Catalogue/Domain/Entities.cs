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

/// <summary>catalogue.subjects — Physics, Chemistry, GK … Identified in URLs by <see cref="Code"/> (e.g. "phys").</summary>
public sealed class Subject : Entity, ISoftDelete
{
    public string Code { get; set; } = "";
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    /// <summary>Short mark shown on the subject tile (mockup 05: প, র, ∑ …).</summary>
    public string Glyph { get; set; } = "";
    /// <summary>Tile colour as a theme palette key (indigo, emerald …), not a hex value.</summary>
    public string Colour { get; set; } = "indigo";
    public string? IconFileId { get; set; }
    public bool IsAdmissionOnly { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? DeletedAt { get; set; }
    public List<Paper> Papers { get; set; } = [];
}

/// <summary>catalogue.batch_subjects — which subjects a batch (and optionally one group) sees.</summary>
public sealed class BatchSubject : Entity
{
    public long BatchId { get; set; }
    public Batch? Batch { get; set; }
    /// <summary>Null = every group of the batch (e.g. Bangla, English).</summary>
    public long? GroupId { get; set; }
    public AcademicGroup? Group { get; set; }
    public long SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public bool IsOptional { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>catalogue.papers — 1st / 2nd paper of a subject.</summary>
public sealed class Paper : Entity, ISoftDelete
{
    public long SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public int PaperNo { get; set; }
    public string Code { get; set; } = "";
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public DateTime? DeletedAt { get; set; }
    public List<Chapter> Chapters { get; set; } = [];
}

/// <summary>catalogue.chapters — identified in URLs by <see cref="Code"/> (e.g. "phys_1_2").</summary>
public sealed class Chapter : Entity, ISoftDelete
{
    public long PaperId { get; set; }
    public Paper? Paper { get; set; }
    public int ChapterNo { get; set; }
    public string Code { get; set; } = "";
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public int SortOrder { get; set; }
    public DateTime? DeletedAt { get; set; }
    public List<Topic> Topics { get; set; } = [];
}

/// <summary>catalogue.topics — sub-topics of a chapter.</summary>
public sealed class Topic : Entity, IHasPublicId, ISoftDelete
{
    public string PublicId { get; set; } = "";
    public long ChapterId { get; set; }
    public Chapter? Chapter { get; set; }
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public int SortOrder { get; set; }
    public DateTime? DeletedAt { get; set; }
}

/// <summary>catalogue.question_standards — academic, main book, engineering, medical, varsity.</summary>
public sealed class QuestionStandard : Entity
{
    public string Code { get; set; } = "";
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public int SortOrder { get; set; }
}

public static class InstitutionTypes
{
    public static readonly string[] All = ["school", "college", "madrasa", "university", "medical", "board", "exam_body"];
}

/// <summary>Admission grid filter on mockup 05 (ইঞ্জিনিয়ারিং, মেডিকেল, বিশ্ববিদ্যালয়, বিজনেস, চাকরি).</summary>
public static class AdmissionCategories
{
    public static readonly string[] All = ["engineering", "medical", "university", "business", "job"];
}

/// <summary>catalogue.institutions — schools for profiles; universities, boards and exam bodies for past papers.</summary>
public sealed class Institution : Entity, IHasPublicId, ISoftDelete
{
    public string PublicId { get; set; } = "";
    public string Type { get; set; } = "";
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public string? ShortName { get; set; }
    public string? District { get; set; }
    public string? LogoFileId { get; set; }
    public bool IsAdmissionTarget { get; set; }
    /// <summary>Only for admission targets: one of <see cref="AdmissionCategories"/>.</summary>
    public string? AdmissionCategory { get; set; }
    public int SortOrder { get; set; }
    public DateTime? DeletedAt { get; set; }
    public List<AdmissionUnit> Units { get; set; } = [];
}

/// <summary>catalogue.admission_units — DU Ka unit, JU A unit, BUP FBS …</summary>
public sealed class AdmissionUnit : Entity, IHasPublicId
{
    public string PublicId { get; set; } = "";
    public long InstitutionId { get; set; }
    public Institution? Institution { get; set; }
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public long? GroupId { get; set; }
    public AcademicGroup? Group { get; set; }
}
