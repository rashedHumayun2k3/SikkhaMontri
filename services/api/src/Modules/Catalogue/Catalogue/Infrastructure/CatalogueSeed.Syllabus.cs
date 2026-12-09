using System.Security.Cryptography;
using System.Text;
using SikkhaMontri.Modules.Catalogue.Domain;

namespace SikkhaMontri.Modules.Catalogue.Infrastructure;

/// <summary>
/// SAMPLE syllabus for local runs and tests (T2.1): HSC Science subjects with their papers and chapters, topics for a few
/// chapters, the five question standards, and a sample list of admission institutions. Admins manage the real catalogue
/// later (ADM-02). Ids are generated from list order, so only ever APPEND to these lists — reordering changes ids
/// and makes the next migration rewrite seed rows.
/// </summary>
internal static partial class CatalogueSeed
{
    // ---------- subjects ----------
    private sealed record S(string Code, string Bn, string En, string Glyph, string Colour, bool AdmissionOnly, (string Bn, string En)[][] Papers);

    private static readonly S[] SubjectList =
    [
        new("phys", "পদার্থবিজ্ঞান", "Physics", "প", "indigo", false,
        [
            [("ভৌত জগৎ ও পরিমাপ", "Physical World and Measurement"), ("ভেক্টর", "Vectors"), ("গতিবিদ্যা", "Dynamics"),
             ("নিউটনিয়ান বলবিদ্যা", "Newtonian Mechanics"), ("কাজ, শক্তি ও ক্ষমতা", "Work, Energy and Power"),
             ("মহাকর্ষ ও অভিকর্ষ", "Gravitation and Gravity"), ("পদার্থের গাঠনিক ধর্ম", "Structural Properties of Matter"),
             ("পর্যাবৃত্ত গতি", "Periodic Motion"), ("আদর্শ গ্যাস ও গ্যাসের গতিতত্ত্ব", "Ideal Gas and Kinetic Theory"), ("তরঙ্গ", "Waves")],
            [("তাপগতিবিদ্যা", "Thermodynamics"), ("স্থির তড়িৎ", "Static Electricity"), ("চল তড়িৎ", "Current Electricity"),
             ("তড়িৎ প্রবাহের চৌম্বক ক্রিয়া ও চুম্বকত্ব", "Magnetic Effects of Current and Magnetism"),
             ("তাড়িতচৌম্বকীয় আবেশ ও পরিবর্তী প্রবাহ", "Electromagnetic Induction and Alternating Current"),
             ("জ্যামিতিক আলোকবিজ্ঞান", "Geometrical Optics"), ("ভৌত আলোকবিজ্ঞান", "Physical Optics"),
             ("আধুনিক পদার্থবিজ্ঞানের সূচনা", "Introduction to Modern Physics"),
             ("পরমাণুর মডেল ও নিউক্লিয়ার পদার্থবিজ্ঞান", "Atomic Models and Nuclear Physics"),
             ("সেমিকন্ডাক্টর ও ইলেকট্রনিক্স", "Semiconductors and Electronics"), ("জ্যোতির্বিজ্ঞান", "Astronomy")],
        ]),
        new("chem", "রসায়ন", "Chemistry", "র", "emerald", false,
        [
            [("ল্যাবরেটরির নিরাপদ ব্যবহার", "Safe Use of the Laboratory"), ("গুণগত রসায়ন", "Qualitative Chemistry"),
             ("মৌলের পর্যায়বৃত্ত ধর্ম ও রাসায়নিক বন্ধন", "Periodic Properties and Chemical Bonding"),
             ("রাসায়নিক পরিবর্তন", "Chemical Change"), ("কর্মমুখী রসায়ন", "Vocational Chemistry")],
            [("পরিবেশ রসায়ন", "Environmental Chemistry"), ("জৈব রসায়ন", "Organic Chemistry"), ("পরিমাণগত রসায়ন", "Quantitative Chemistry"),
             ("তড়িৎ রসায়ন", "Electrochemistry"), ("অর্থনৈতিক রসায়ন", "Economic Chemistry")],
        ]),
        new("hmath", "উচ্চতর গণিত", "Higher Mathematics", "∑", "amber", false,
        [
            [("ম্যাট্রিক্স ও নির্ণায়ক", "Matrices and Determinants"), ("ভেক্টর", "Vectors"), ("সরলরেখা", "Straight Lines"), ("বৃত্ত", "Circles"),
             ("বিন্যাস ও সমাবেশ", "Permutations and Combinations"), ("ত্রিকোণমিতিক অনুপাত", "Trigonometric Ratios"),
             ("সংযুক্ত কোণের ত্রিকোণমিতিক অনুপাত", "Trigonometric Ratios of Associated Angles"),
             ("ফাংশন ও ফাংশনের লেখচিত্র", "Functions and Graphs"), ("অন্তরীকরণ", "Differentiation"), ("যোগজীকরণ", "Integration")],
            [("বাস্তব সংখ্যা ও অসমতা", "Real Numbers and Inequalities"), ("যোগাশ্রয়ী প্রোগ্রাম", "Linear Programming"),
             ("জটিল সংখ্যা", "Complex Numbers"), ("বহুপদী ও বহুপদী সমীকরণ", "Polynomials and Polynomial Equations"),
             ("দ্বিপদী বিস্তৃতি", "Binomial Expansion"), ("কণিক", "Conics"),
             ("বিপরীত ত্রিকোণমিতিক ফাংশন ও ত্রিকোণমিতিক সমীকরণ", "Inverse Trigonometric Functions and Equations"),
             ("স্থিতিবিদ্যা", "Statics"), ("সমতলে বস্তুকণার গতি", "Motion of a Particle in a Plane"),
             ("বিস্তার পরিমাপ ও সম্ভাবনা", "Measures of Dispersion and Probability")],
        ]),
        new("bio", "জীববিজ্ঞান", "Biology", "জ", "rose", false,
        [
            [("কোষ ও এর গঠন", "Cell and Its Structure"), ("কোষ বিভাজন", "Cell Division"), ("কোষ রসায়ন", "Cell Chemistry"), ("অণুজীব", "Microorganisms"),
             ("শৈবাল ও ছত্রাক", "Algae and Fungi"), ("ব্রায়োফাইটা ও টেরিডোফাইটা", "Bryophyta and Pteridophyta"),
             ("নগ্নবীজী ও আবৃতবীজী উদ্ভিদ", "Gymnosperms and Angiosperms"), ("টিস্যু ও টিস্যুতন্ত্র", "Tissues and Tissue Systems"),
             ("উদ্ভিদ শারীরতত্ত্ব", "Plant Physiology"), ("উদ্ভিদ প্রজনন", "Plant Reproduction"), ("জীবপ্রযুক্তি", "Biotechnology"),
             ("জীবের পরিবেশ, বিস্তার ও সংরক্ষণ", "Environment, Distribution and Conservation")],
            [("প্রাণীর বিভিন্নতা ও শ্রেণিবিন্যাস", "Animal Diversity and Classification"), ("প্রাণীর পরিচিতি", "Introduction to Animals"),
             ("পরিপাক ও শোষণ", "Digestion and Absorption"), ("রক্ত ও সঞ্চালন", "Blood and Circulation"), ("শ্বসন ও শ্বাসক্রিয়া", "Respiration"),
             ("বর্জ্য ও নিষ্কাশন", "Excretion"), ("চলন ও অঙ্গচালনা", "Locomotion and Movement"), ("সমন্বয় ও নিয়ন্ত্রণ", "Coordination and Control"),
             ("মানব জীবনের ধারাবাহিকতা", "Continuity of Human Life"), ("মানবদেহের প্রতিরক্ষা", "Defence of the Human Body"),
             ("জিনতত্ত্ব ও বিবর্তন", "Genetics and Evolution"), ("প্রাণীর আচরণ", "Animal Behaviour")],
        ]),
        new("bangla", "বাংলা", "Bangla", "অ", "violet", false, [[], []]),
        new("eng", "ইংরেজি", "English", "ই", "sky", false, [[], []]),
        new("ict", "তথ্য ও যোগাযোগ প্রযুক্তি", "ICT", "আ", "teal", false,
        [
            [("তথ্য ও যোগাযোগ প্রযুক্তি: বিশ্ব ও বাংলাদেশ প্রেক্ষিত", "ICT: World and Bangladesh Perspective"),
             ("কমিউনিকেশন সিস্টেমস ও নেটওয়ার্কিং", "Communication Systems and Networking"),
             ("সংখ্যা পদ্ধতি ও ডিজিটাল ডিভাইস", "Number Systems and Digital Devices"),
             ("ওয়েব ডিজাইন পরিচিতি ও এইচটিএমএল", "Introduction to Web Design and HTML"), ("প্রোগ্রামিং ভাষা", "Programming Languages"),
             ("ডেটাবেজ ম্যানেজমেন্ট সিস্টেম", "Database Management Systems")],
        ]),
        new("gk", "সাধারণ জ্ঞান", "General Knowledge", "সা", "slate", true, [[]]),
    ];

    /// <summary>Sample topics: chapter code → topics (mockup 06 mentions 11 under Vectors).</summary>
    private static readonly (string Chapter, (string Bn, string En)[] Topics)[] TopicList =
    [
        ("phys_1_2",
        [
            ("স্কেলার ও ভেক্টর রাশি", "Scalar and Vector Quantities"), ("ভেক্টরের প্রকারভেদ", "Types of Vectors"),
            ("ভেক্টরের যোগ ও বিয়োগ", "Vector Addition and Subtraction"), ("ভেক্টরের বিভাজন", "Resolution of Vectors"),
            ("আয়ত একক ভেক্টর", "Rectangular Unit Vectors"), ("অবস্থান ও সরণ ভেক্টর", "Position and Displacement Vectors"),
            ("লব্ধি ভেক্টর", "Resultant Vector"), ("নদী-নৌকা সমস্যা", "River–Boat Problems"), ("ডট গুণন", "Dot Product"),
            ("ক্রস গুণন", "Cross Product"), ("ভেক্টর ক্যালকুলাস", "Vector Calculus"),
        ]),
        ("phys_1_3",
        [
            ("সরণ, বেগ ও ত্বরণ", "Displacement, Velocity and Acceleration"), ("গতির সমীকরণ", "Equations of Motion"),
            ("পড়ন্ত বস্তু", "Falling Bodies"), ("প্রক্ষেপক গতি", "Projectile Motion"), ("বৃত্তাকার গতি", "Circular Motion"),
        ]),
        ("chem_1_2",
        [
            ("পরমাণুর মডেল", "Atomic Models"), ("কোয়ান্টাম সংখ্যা ও অরবিটাল", "Quantum Numbers and Orbitals"),
            ("ইলেকট্রন বিন্যাস", "Electron Configuration"), ("দ্রাব্যতা ও দ্রাব্যতা গুণফল", "Solubility and Solubility Product"),
            ("শিখা পরীক্ষা", "Flame Test"),
        ]),
        ("hmath_1_1",
        [
            ("ম্যাট্রিক্সের প্রকারভেদ", "Types of Matrices"), ("ম্যাট্রিক্সের গুণন", "Matrix Multiplication"),
            ("নির্ণায়কের মান", "Value of a Determinant"), ("বিপরীত ম্যাট্রিক্স", "Inverse Matrix"),
        ]),
    ];

    // ---------- batch → subjects (HSC 2027/2028 and Admission 2026; group 1 = science) ----------
    private static readonly (long Batch, long? Group, string Subject, bool Optional)[] BatchSubjectList =
    [
        (1, 1, "phys", false), (1, 1, "chem", false), (1, 1, "hmath", true), (1, 1, "bio", true),
        (1, null, "bangla", false), (1, null, "eng", false), (1, null, "ict", false),
        (2, 1, "phys", false), (2, 1, "chem", false), (2, 1, "hmath", true), (2, 1, "bio", true),
        (2, null, "bangla", false), (2, null, "eng", false), (2, null, "ict", false),
        (3, 1, "phys", false), (3, 1, "chem", false), (3, 1, "hmath", false), (3, 1, "bio", false),
        (3, null, "eng", false), (3, null, "bangla", false), (3, null, "gk", false),
    ];

    public static readonly Subject[] Subjects = SubjectList.Select((s, i) => new Subject
    {
        Id = i + 1, Code = s.Code, NameBn = s.Bn, NameEn = s.En, Glyph = s.Glyph, Colour = s.Colour,
        IsAdmissionOnly = s.AdmissionOnly, SortOrder = i + 1, IsActive = true, CreatedAt = At, UpdatedAt = At,
    }).ToArray();

    public static readonly Paper[] Papers = BuildPapers();
    public static readonly Chapter[] Chapters = BuildChapters();
    public static readonly Topic[] Topics = BuildTopics();

    public static readonly BatchSubject[] BatchSubjects = BatchSubjectList.Select((x, i) => new BatchSubject
    {
        Id = i + 1, BatchId = x.Batch, GroupId = x.Group, SubjectId = Subjects.Single(s => s.Code == x.Subject).Id,
        IsOptional = x.Optional, SortOrder = Subjects.Single(s => s.Code == x.Subject).SortOrder, CreatedAt = At, UpdatedAt = At,
    }).ToArray();

    private static Paper[] BuildPapers()
    {
        var list = new List<Paper>();
        foreach (var (s, si) in SubjectList.Select((s, i) => (s, i)))
        {
            for (var p = 0; p < s.Papers.Length; p++)
            {
                var single = s.Papers.Length == 1;
                list.Add(new Paper
                {
                    Id = list.Count + 1, SubjectId = si + 1, PaperNo = p + 1, Code = $"{s.Code}_{p + 1}",
                    NameBn = single ? s.Bn : $"{s.Bn} {(p == 0 ? "১ম" : "২য়")} পত্র",
                    NameEn = single ? s.En : $"{s.En} {(p == 0 ? "1st" : "2nd")} Paper",
                    CreatedAt = At, UpdatedAt = At,
                });
            }
        }
        return [.. list];
    }

    private static Chapter[] BuildChapters()
    {
        var list = new List<Chapter>();
        foreach (var (s, si) in SubjectList.Select((s, i) => (s, i)))
        {
            for (var p = 0; p < s.Papers.Length; p++)
            {
                var paperId = Papers.Single(x => x.Code == $"{s.Code}_{p + 1}").Id;
                for (var c = 0; c < s.Papers[p].Length; c++)
                {
                    list.Add(new Chapter
                    {
                        Id = list.Count + 1, PaperId = paperId, ChapterNo = c + 1, Code = $"{s.Code}_{p + 1}_{c + 1}",
                        NameBn = s.Papers[p][c].Bn, NameEn = s.Papers[p][c].En, SortOrder = c + 1, CreatedAt = At, UpdatedAt = At,
                    });
                }
            }
        }
        return [.. list];
    }

    private static Topic[] BuildTopics()
    {
        var list = new List<Topic>();
        foreach (var (chapterCode, topics) in TopicList)
        {
            var chapterId = Chapters.Single(c => c.Code == chapterCode).Id;
            for (var t = 0; t < topics.Length; t++)
            {
                list.Add(new Topic
                {
                    Id = list.Count + 1, PublicId = StableId("t_", $"{chapterCode}:{t + 1}"), ChapterId = chapterId,
                    NameBn = topics[t].Bn, NameEn = topics[t].En, SortOrder = t + 1, CreatedAt = At, UpdatedAt = At,
                });
            }
        }
        return [.. list];
    }

    // ---------- standards ----------
    public static readonly QuestionStandard[] Standards =
    [
        new() { Id = 1, Code = "academic", NameBn = "একাডেমিক", NameEn = "Academic", SortOrder = 1, CreatedAt = At, UpdatedAt = At },
        new() { Id = 2, Code = "main_book", NameBn = "মূলবই", NameEn = "Main book", SortOrder = 2, CreatedAt = At, UpdatedAt = At },
        new() { Id = 3, Code = "engineering", NameBn = "ইঞ্জিনিয়ারিং", NameEn = "Engineering", SortOrder = 3, CreatedAt = At, UpdatedAt = At },
        new() { Id = 4, Code = "medical", NameBn = "মেডিকেল", NameEn = "Medical", SortOrder = 4, CreatedAt = At, UpdatedAt = At },
        new() { Id = 5, Code = "varsity", NameBn = "ভার্সিটি", NameEn = "Varsity", SortOrder = 5, CreatedAt = At, UpdatedAt = At },
    ];

    // ---------- institutions (sample; mockup 05 admission grid + boards for past papers) ----------
    private static readonly (string Type, string Bn, string En, string? Short, string? District, string? Category)[] InstitutionList =
    [
        ("university", "বাংলাদেশ প্রকৌশল বিশ্ববিদ্যালয়", "Bangladesh University of Engineering and Technology", "বুয়েট", "ঢাকা", "engineering"),
        ("university", "ঢাকা বিশ্ববিদ্যালয়", "University of Dhaka", "ঢাবি", "ঢাকা", "university"),
        ("medical", "মেডিকেল ভর্তি পরীক্ষা", "Medical Admission Test", "মেডিকেল", null, "medical"),
        ("medical", "ডেন্টাল ভর্তি পরীক্ষা", "Dental Admission Test", "ডেন্টাল", null, "medical"),
        ("university", "চুয়েট, কুয়েট ও রুয়েট গুচ্ছ", "CKRUET Cluster", "চুকুরুয়েট", null, "engineering"),
        ("university", "ইসলামিক ইউনিভার্সিটি অব টেকনোলজি", "Islamic University of Technology", "আইইউটি", "গাজীপুর", "engineering"),
        ("university", "মিলিটারি ইনস্টিটিউট অব সায়েন্স অ্যান্ড টেকনোলজি", "Military Institute of Science and Technology", "এমআইএসটি", "ঢাকা", "engineering"),
        ("university", "বাংলাদেশ টেক্সটাইল বিশ্ববিদ্যালয়", "Bangladesh University of Textiles", "বুটেক্স", "ঢাকা", "engineering"),
        ("university", "জাহাঙ্গীরনগর বিশ্ববিদ্যালয়", "Jahangirnagar University", "জাবি", "ঢাকা", "university"),
        ("university", "রাজশাহী বিশ্ববিদ্যালয়", "University of Rajshahi", "রাবি", "রাজশাহী", "university"),
        ("university", "চট্টগ্রাম বিশ্ববিদ্যালয়", "University of Chittagong", "চবি", "চট্টগ্রাম", "university"),
        ("university", "জগন্নাথ বিশ্ববিদ্যালয়", "Jagannath University", "জবি", "ঢাকা", "university"),
        ("exam_body", "জিএসটি গুচ্ছ ভর্তি পরীক্ষা", "GST Cluster Admission", "জিএসটি", null, "university"),
        ("exam_body", "কৃষি গুচ্ছ ভর্তি পরীক্ষা", "Agriculture Cluster Admission", "কৃষি গুচ্ছ", null, "university"),
        ("university", "ঢাকা বিশ্ববিদ্যালয় আইবিএ", "IBA, University of Dhaka", "আইবিএ", "ঢাকা", "business"),
        ("medical", "আর্মড ফোর্সেস মেডিকেল কলেজ", "Armed Forces Medical College", "এএফএমসি", "ঢাকা", "medical"),
        ("medical", "নার্সিং ভর্তি পরীক্ষা", "Nursing Admission Test", "নার্সিং", null, "medical"),
        ("university", "বাংলাদেশ ইউনিভার্সিটি অব প্রফেশনালস", "Bangladesh University of Professionals", "বিইউপি", "ঢাকা", "university"),
        ("exam_body", "বিসিএস প্রিলিমিনারি", "BCS Preliminary", "বিসিএস", null, "job"),
        ("exam_body", "শিক্ষক নিবন্ধন পরীক্ষা", "NTRCA Teacher Registration", "শিক্ষক নিবন্ধন", null, "job"),
        ("board", "ঢাকা বোর্ড", "Dhaka Board", "ঢাকা", "ঢাকা", null),
        ("board", "রাজশাহী বোর্ড", "Rajshahi Board", "রাজশাহী", "রাজশাহী", null),
        ("board", "চট্টগ্রাম বোর্ড", "Chattogram Board", "চট্টগ্রাম", "চট্টগ্রাম", null),
        ("board", "যশোর বোর্ড", "Jashore Board", "যশোর", "যশোর", null),
        ("board", "কুমিল্লা বোর্ড", "Cumilla Board", "কুমিল্লা", "কুমিল্লা", null),
        ("board", "সিলেট বোর্ড", "Sylhet Board", "সিলেট", "সিলেট", null),
        ("board", "বরিশাল বোর্ড", "Barishal Board", "বরিশাল", "বরিশাল", null),
        ("board", "দিনাজপুর বোর্ড", "Dinajpur Board", "দিনাজপুর", "দিনাজপুর", null),
        ("board", "ময়মনসিংহ বোর্ড", "Mymensingh Board", "ময়মনসিংহ", "ময়মনসিংহ", null),
        ("board", "মাদ্রাসা বোর্ড", "Madrasah Board", "মাদ্রাসা", "ঢাকা", null),
        ("college", "নমুনা সরকারি কলেজ", "Sample Government College", null, "ঢাকা", null),
        ("school", "নমুনা উচ্চ বিদ্যালয়", "Sample High School", null, "ঢাকা", null),
    ];

    public static readonly Institution[] Institutions = InstitutionList.Select((x, i) => new Institution
    {
        Id = i + 1, PublicId = StableId("in_", x.En), Type = x.Type, NameBn = x.Bn, NameEn = x.En, ShortName = x.Short, District = x.District,
        IsAdmissionTarget = x.Category is not null, AdmissionCategory = x.Category, SortOrder = i + 1, CreatedAt = At, UpdatedAt = At,
    }).ToArray();

    private static readonly (string Institution, string Bn, string En, long? Group)[] UnitList =
    [
        ("University of Dhaka", "ক ইউনিট", "Ka Unit", 1), ("University of Dhaka", "খ ইউনিট", "Kha Unit", 2), ("University of Dhaka", "গ ইউনিট", "Ga Unit", 3),
        ("Jahangirnagar University", "এ ইউনিট", "A Unit", 1),
        ("University of Rajshahi", "সি ইউনিট", "C Unit", 1),
        ("Bangladesh University of Professionals", "এফবিএস", "FBS", null),
    ];

    public static readonly AdmissionUnit[] AdmissionUnits = UnitList.Select((x, i) => new AdmissionUnit
    {
        Id = i + 1, PublicId = StableId("au_", $"{x.Institution}:{x.En}"), InstitutionId = Institutions.Single(n => n.NameEn == x.Institution).Id,
        NameBn = x.Bn, NameEn = x.En, GroupId = x.Group, CreatedAt = At, UpdatedAt = At,
    }).ToArray();

    /// <summary>Same input → same public id on every build, so seed rows never change between migrations.</summary>
    private static string StableId(string prefix, string key)
    {
        const string alphabet = "23456789abcdefghijkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(key));
        var sb = new StringBuilder(prefix);
        for (var i = 0; sb.Length < 12; i++) sb.Append(alphabet[hash[i] % alphabet.Length]);
        return sb.ToString();
    }
}
