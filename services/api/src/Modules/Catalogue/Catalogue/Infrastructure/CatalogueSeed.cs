using SikkhaMontri.Modules.Catalogue.Domain;

namespace SikkhaMontri.Modules.Catalogue.Infrastructure;

/// <summary>
/// Starting catalogue (levels and groups from the onboarding mockup). Batches are SAMPLE data for
/// local runs and tests; admins manage the real list later (ADM-02).
/// </summary>
internal static partial class CatalogueSeed
{
    private static DateTime At => new(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc); // property: partial-class field init order is undefined

    public static readonly Level[] Levels =
    [
        new() { Id = 1, Code = "class_5_8", NameBn = "ক্লাস ৫–৮", NameEn = "Class 5–8", SortOrder = 1, CreatedAt = At, UpdatedAt = At },
        new() { Id = 2, Code = "ssc", NameBn = "এসএসসি", NameEn = "SSC", SortOrder = 2, CreatedAt = At, UpdatedAt = At },
        new() { Id = 3, Code = "dakhil", NameBn = "দাখিল", NameEn = "Dakhil", SortOrder = 3, CreatedAt = At, UpdatedAt = At },
        new() { Id = 4, Code = "hsc_admission", NameBn = "এইচএসসি / অ্যাডমিশন", NameEn = "HSC / Admission", SortOrder = 4, CreatedAt = At, UpdatedAt = At },
        new() { Id = 5, Code = "alim", NameBn = "আলিম", NameEn = "Alim", SortOrder = 5, CreatedAt = At, UpdatedAt = At },
    ];

    public static readonly AcademicGroup[] Groups =
    [
        new() { Id = 1, Code = "science", NameBn = "বিজ্ঞান", NameEn = "Science", CreatedAt = At, UpdatedAt = At },
        new() { Id = 2, Code = "humanities", NameBn = "মানবিক", NameEn = "Humanities", CreatedAt = At, UpdatedAt = At },
        new() { Id = 3, Code = "commerce", NameBn = "বাণিজ্য", NameEn = "Commerce", CreatedAt = At, UpdatedAt = At },
        new() { Id = 4, Code = "english_version", NameBn = "ইংলিশ ভার্সন", NameEn = "English Version", CreatedAt = At, UpdatedAt = At },
    ];

    public static readonly Batch[] Batches =
    [
        B(1, "b_Hs27qK4m", 4, "এইচএসসি ২০২৭", "HSC 2027", 2027, BatchKinds.Academic, 1, new(2025, 7, 1), new(2027, 6, 30)),
        B(2, "b_Hs28Tz8p", 4, "এইচএসসি ২০২৮", "HSC 2028", 2028, BatchKinds.Academic, 2, new(2026, 7, 1), new(2028, 6, 30)),
        B(3, "b_Ad26Wn3c", 4, "অ্যাডমিশন ২০২৬", "Admission 2026", 2026, BatchKinds.Admission, 3, new(2026, 6, 1), new(2027, 3, 31)),
        B(4, "b_Ra25Ve7d", 4, "রি-অ্যাডমিশন ২০২৫", "Re-admission 2025", 2025, BatchKinds.Readmission, 4, new(2025, 6, 1), new(2026, 12, 31)),
        B(5, "b_Ss27Jr2f", 2, "এসএসসি ২০২৭", "SSC 2027", 2027, BatchKinds.Academic, 1, new(2025, 1, 1), new(2027, 3, 31)),
        B(6, "b_Ss28Lm5g", 2, "এসএসসি ২০২৮", "SSC 2028", 2028, BatchKinds.Academic, 2, new(2026, 1, 1), new(2028, 3, 31)),
        B(7, "b_Dk27Np6h", 3, "দাখিল ২০২৭", "Dakhil 2027", 2027, BatchKinds.Academic, 1, new(2025, 1, 1), new(2027, 3, 31)),
        B(8, "b_Al27Qs9j", 5, "আলিম ২০২৭", "Alim 2027", 2027, BatchKinds.Academic, 1, new(2025, 7, 1), new(2027, 6, 30)),
        B(9, "b_Cl27Ru1k", 1, "ক্লাস ৫–৮ ২০২৭", "Class 5–8 2027", 2027, BatchKinds.Academic, 1, new(2027, 1, 1), new(2027, 12, 31)),
    ];

    private static Batch B(long id, string publicId, long levelId, string bn, string en, int year, string kind, int sort,
        DateOnly starts, DateOnly ends) => new()
    {
        Id = id, PublicId = publicId, LevelId = levelId, NameBn = bn, NameEn = en, ExamYear = year, Kind = kind,
        SortOrder = sort, StartsOn = starts, EndsOn = ends, IsActive = true, CreatedAt = At, UpdatedAt = At,
    };
}
