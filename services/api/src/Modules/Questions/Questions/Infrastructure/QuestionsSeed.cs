using System.Security.Cryptography;
using System.Text;
using SikkhaMontri.Modules.Questions.Domain;

namespace SikkhaMontri.Modules.Questions.Infrastructure;

/// <summary>
/// SAMPLE questions and papers for local runs and tests (T2.3), written for this project. Catalogue ids below match the
/// T2.1 sample seed; a test resolves each one by code so a drift is caught. Only ever APPEND rows.
/// </summary>
internal static class QuestionsSeed
{
    private static DateTime At => new(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc);

    // catalogue ids (CatalogueSeed order) — checked by QuestionSeedTests
    public const long Phys = 1, Chem = 2;
    public const long PhysPaper1 = 1, ChemPaper1 = 3;
    public const long ChVectors = 2, ChDynamics = 3, ChQualitative = 23; // phys_1_2, phys_1_3, chem_1_2
    public const long TScalarVector = 1, TVectorTypes = 2, TRiverBoat = 8, TDot = 9, TCross = 10, TFalling = 14, TQuantum = 18, TFlame = 21;
    public const long StdAcademic = 1, StdEngineering = 3, StdMedical = 4;
    public const long Buet = 1, DhakaBoard = 21;

    private static OptionContent[] Opts(int correct, params string[] bodies) =>
        bodies.Select((b, i) => new OptionContent(QuestionContentRules.OptionLabels[i], b, i == correct)).ToArray();

    private static readonly (long Id, string Type, long Subject, long Paper, long Chapter, long? Topic, long? Stimulus, int? StimulusOrder,
        byte Difficulty, decimal Marks, string Status, QuestionContent Content, long[] Standards)[] Rows =
    [
        (1, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TScalarVector, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "নিচের কোনটি ভেক্টর রাশি?", Options = Opts(2, "ভর", "সময়", "সরণ", "তাপমাত্রা") }, [StdAcademic]),
        (2, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TDot, null, null, 2, 1, QuestionStatuses.Published,
            new()
            {
                Body = @"$\vec{A} = 2\hat{i} + 3\hat{j}$ এবং $\vec{B} = 4\hat{i} - \hat{j}$ হলে $\vec{A} \cdot \vec{B}$ এর মান কত?",
                Options = Opts(0, "$5$", "$11$", "$8$", "$-3$"),
            }, [StdAcademic, StdEngineering]),
        (3, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TCross, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = "দুটি অশূন্য ভেক্টরের ক্রস গুণফল শূন্য হলে ভেক্টর দুটি পরস্পরের—", Options = Opts(1, "লম্ব", "সমান্তরাল", "৪৫° কোণে আনত", "৬০° কোণে আনত") },
            [StdAcademic]),
        (4, QuestionTypes.McqStatement, Phys, PhysPaper1, ChVectors, TVectorTypes, null, null, 2, 1, QuestionStatuses.Published,
            new()
            {
                Body = "ভেক্টর সম্পর্কে নিচের তথ্যগুলো লক্ষ করো—\n\nনিচের কোনটি সঠিক?",
                Statements = [new("i", "একক ভেক্টরের মান এক একক"), new("ii", "শূন্য ভেক্টরের একটি নির্দিষ্ট দিক আছে"), new("iii", "সমান ভেক্টরের মান ও দিক একই")],
                Options = Opts(1, "i ও ii", "i ও iii", "ii ও iii", "i, ii ও iii"),
            }, [StdAcademic]),
        (5, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TRiverBoat, 1, 1, 2, 1, QuestionStatuses.Published,
            new() { Body = "নৌকাটিকে স্রোতের লম্ব বরাবর চালালে নদী পার হতে কত সময় লাগবে?", Options = Opts(0, "৪০ সেকেন্ড", "৫০ সেকেন্ড", "২৫ সেকেন্ড", "৬৬.৭ সেকেন্ড") },
            [StdAcademic]),
        (6, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TRiverBoat, 1, 2, 3, 1, QuestionStatuses.Published,
            new() { Body = "নৌকাটিকে ঠিক বিপরীত তীরে পৌঁছাতে হলে লব্ধি বেগ কত হবে?", Options = Opts(2, @"$2\,\text{m s}^{-1}$", @"$3\,\text{m s}^{-1}$", @"$4\,\text{m s}^{-1}$", @"$8\,\text{m s}^{-1}$") },
            [StdAcademic, StdEngineering]),
        (7, QuestionTypes.Cq, Phys, PhysPaper1, ChVectors, null, null, null, 3, 10, QuestionStatuses.Published,
            new()
            {
                Body = @"$\vec{P} = 3\hat{i} + 4\hat{j}$ এবং $\vec{Q} = \hat{i} - 2\hat{j} + 2\hat{k}$ দুটি ভেক্টর।",
                CqParts =
                [
                    new("ka", "knowledge", 1, "একক ভেক্টর কাকে বলে?", "যে ভেক্টরের মান এক একক, তাকে একক ভেক্টর বলে।"),
                    new("kha", "comprehension", 2, "দুটি ভেক্টরের যোগফল শূন্য হতে পারে কি? ব্যাখ্যা করো।",
                        "পারে। ভেক্টর দুটির মান সমান এবং দিক পরস্পর বিপরীত হলে তাদের যোগফল শূন্য ভেক্টর হয়।"),
                    new("ga", "application", 3, @"$\vec{P}$ এর মান নির্ণয় করো।", @"$|\vec{P}| = \sqrt{3^2 + 4^2} = \sqrt{25} = 5$ একক।"),
                    new("gha", "higher", 4, @"$\vec{P}$ ও $\vec{Q}$ এর অন্তর্ভুক্ত কোণ নির্ণয় করে মন্তব্য করো।",
                        @"$\vec{P} \cdot \vec{Q} = 3 - 8 + 0 = -5$, $|\vec{Q}| = 3$। তাই $\cos\theta = \frac{-5}{5 \times 3} = -\frac{1}{3}$, অর্থাৎ $\theta \approx 109.5^\circ$। কোণটি স্থূলকোণ, তাই ভেক্টর দুটি পরস্পরের বিপরীতমুখী উপাংশ ধারণ করে।"),
                ],
            }, [StdAcademic]),
        (8, QuestionTypes.Written, Phys, PhysPaper1, ChDynamics, TFalling, null, null, 3, 5, QuestionStatuses.Published,
            new()
            {
                Body = @"একটি বস্তুকে $20\,\text{m s}^{-1}$ বেগে খাড়া উপরের দিকে নিক্ষেপ করা হলো। বস্তুটি সর্বোচ্চ কত উচ্চতায় উঠবে? ($g = 10\,\text{m s}^{-2}$)",
                Answer = @"সর্বোচ্চ উচ্চতায় বেগ শূন্য। $v^2 = u^2 - 2gh$ থেকে $h = \frac{u^2}{2g} = \frac{400}{20} = 20\,\text{m}$।",
            }, [StdEngineering]),
        (9, QuestionTypes.Knowledge, Phys, PhysPaper1, ChVectors, TScalarVector, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "স্কেলার রাশি কাকে বলে?", Answer = "যে রাশিকে শুধু মান দিয়ে সম্পূর্ণভাবে প্রকাশ করা যায়, দিকের প্রয়োজন হয় না, তাকে স্কেলার রাশি বলে।" }, [StdAcademic]),
        (10, QuestionTypes.Comprehension, Phys, PhysPaper1, ChVectors, TScalarVector, null, null, 2, 2, QuestionStatuses.Published,
            new() { Body = "সরণকে ভেক্টর রাশি বলা হয় কেন? ব্যাখ্যা করো।", Answer = "সরণ প্রকাশ করতে মানের সঙ্গে দিকও লাগে—কত দূর এবং কোন দিকে সরেছে। মান ও দিক দুটোই থাকায় সরণ ভেক্টর রাশি।" },
            [StdAcademic]),
        (11, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TQuantum, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = "$n = 3$ শক্তিস্তরে সর্বোচ্চ কয়টি ইলেকট্রন থাকতে পারে?", Options = Opts(1, "৮", "১৮", "৩২", "৯") }, [StdAcademic, StdMedical]),
        (12, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TFlame, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "শিখা পরীক্ষায় সোডিয়াম লবণ কোন বর্ণের শিখা দেয়?", Options = Opts(0, "সোনালি হলুদ", "হালকা বেগুনি", "নীলাভ সবুজ", "ইটের মতো লাল") }, [StdAcademic]),
        (13, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TDot, null, null, 2, 1, QuestionStatuses.Draft,
            new() { Body = "খসড়া প্রশ্ন: এটি ছাত্রছাত্রীরা দেখবে না।", Options = Opts(0, "ক", "খ", "গ", "ঘ") }, [StdAcademic]),
    ];

    public static readonly QuestionStimulus[] Stimuli =
    [
        new()
        {
            Id = 1, PublicId = StableId("st_", "stimulus:1"), CreatedAt = At, UpdatedAt = At,
            BodyMd = @"একটি নৌকা স্থির পানিতে $5\,\text{m s}^{-1}$ বেগে চলতে পারে। নদীর স্রোতের বেগ $3\,\text{m s}^{-1}$ এবং নদীর প্রস্থ $200\,\text{m}$।",
        },
    ];

    public static readonly Question[] Questions = Rows.Select(r => new Question
    {
        Id = r.Id, PublicId = StableId("q_", $"question:{r.Id}"), Type = r.Type, SubjectId = r.Subject, PaperId = r.Paper, ChapterId = r.Chapter,
        TopicId = r.Topic, StimulusId = r.Stimulus, StimulusOrder = r.StimulusOrder, Difficulty = r.Difficulty, Marks = r.Marks, Status = r.Status,
        // Question 1 has a newer draft (version 2): students must keep seeing version 1.
        CurrentVersion = r.Id == 1 ? 2 : 1,
        PublishedVersion = r.Status == QuestionStatuses.Published ? 1 : null,
        PublishedAt = r.Status == QuestionStatuses.Published ? At : null,
        CreatedAt = At, UpdatedAt = At,
    }).ToArray();

    public static readonly QuestionVersion[] Versions =
    [
        .. Rows.Select(r => new QuestionVersion { Id = r.Id, QuestionId = r.Id, VersionNo = 1, BodyJson = r.Content.ToJson(), CreatedAt = At, UpdatedAt = At }),
        new QuestionVersion
        {
            Id = Rows.Length + 1, QuestionId = 1, VersionNo = 2, CreatedAt = At, UpdatedAt = At,
            BodyJson = (Rows[0].Content with { Body = "সংশোধিত খসড়া: নিচের কোনটি ভেক্টর রাশি নয়?" }).ToJson(),
        },
    ];

    public static readonly QuestionStandardTag[] StandardTags = Rows
        .SelectMany(r => r.Standards.Select(s => (Question: r.Id, Standard: s)))
        .Select((x, i) => new QuestionStandardTag { Id = i + 1, QuestionId = x.Question, StandardId = x.Standard, CreatedAt = At, UpdatedAt = At })
        .ToArray();

    private static readonly (long Id, string Kind, string Title, long Institution, long? Subject, long? Paper, int Year, string? Session, string? Filter,
        int? Duration, decimal? Total, bool Published, (long Question, decimal Marks)[] Items)[] PaperRows =
    [
        (1, "board_mcq", "ঢাকা বোর্ড ২০২৫ · পদার্থবিজ্ঞান ১ম পত্র", DhakaBoard, Phys, PhysPaper1, 2025, null, "board", 25, 25, true,
            [(1, 1), (3, 1), (4, 1), (5, 1), (6, 1)]),
        (2, "admission_mcq", "বুয়েট ২০২৪-২৫", Buet, null, null, 2025, "24-25", null, 60, 60, true, [(2, 1), (11, 1)]),
        (3, "admission_written", "বুয়েট ২০২৪-২৫ (লিখিত)", Buet, null, null, 2025, "24-25", null, 180, 400, true, [(8, 5)]),
        (4, "board_cq", "ঢাকা বোর্ড ২০২৫ · পদার্থবিজ্ঞান ১ম পত্র (সৃজনশীল)", DhakaBoard, Phys, PhysPaper1, 2025, null, "board", 150, 50, true, [(7, 10)]),
        (5, "board_mcq", "খসড়া প্রশ্নপত্র (অপ্রকাশিত)", DhakaBoard, Phys, PhysPaper1, 2024, null, "board", 25, 25, false, [(2, 1)]),
    ];

    public static readonly SourcePaper[] SourcePapers = PaperRows.Select(p => new SourcePaper
    {
        Id = p.Id, PublicId = StableId("sp_", $"paper:{p.Id}"), Kind = p.Kind, TitleBn = p.Title, InstitutionId = p.Institution, SubjectId = p.Subject,
        PaperId = p.Paper, Year = p.Year, SessionLabel = p.Session, Filter = p.Filter, DurationMin = p.Duration, TotalMarks = p.Total, IsFree = true,
        IsPublished = p.Published, CreatedAt = At, UpdatedAt = At,
    }).ToArray();

    public static readonly SourcePaperQuestion[] PaperQuestions = PaperRows
        .SelectMany(p => p.Items.Select((q, i) => (Paper: p.Id, q.Question, No: i + 1, q.Marks)))
        .Select((x, i) => new SourcePaperQuestion
        {
            Id = i + 1, SourcePaperId = x.Paper, QuestionId = x.Question, QuestionNo = x.No, Marks = x.Marks, CreatedAt = At, UpdatedAt = At,
        })
        .ToArray();

    public static readonly Explanation[] Explanations =
    [
        Ex(1, 1, null, "ভর, সময় ও তাপমাত্রা প্রকাশ করতে শুধু মান লাগে, তাই এরা স্কেলার রাশি। সরণ প্রকাশে মানের সঙ্গে দিকও লাগে, তাই সরণ ভেক্টর রাশি। সঠিক উত্তর: **(গ) সরণ**।"),
        Ex(2, 2, null, @"ডট গুণফল: $\vec{A} \cdot \vec{B} = A_x B_x + A_y B_y = (2)(4) + (3)(-1) = 8 - 3 = 5$। সঠিক উত্তর: **(ক) $5$**।"),
        Ex(3, 7, "gha", @"ধাপ ১: $\vec{P} \cdot \vec{Q} = (3)(1) + (4)(-2) + (0)(2) = -5$।" + "\n\n" + @"ধাপ ২: $|\vec{P}| = 5$, $|\vec{Q}| = \sqrt{1 + 4 + 4} = 3$।" + "\n\n" + @"ধাপ ৩: $\cos\theta = \frac{-5}{15} = -\frac{1}{3}$, তাই $\theta = \cos^{-1}(-\tfrac{1}{3}) \approx 109.5^\circ$।"),
        Ex(4, 3, null, "খসড়া ব্যাখ্যা: এখনো অনুমোদন হয়নি, তাই ছাত্রছাত্রীরা দেখবে না।", ExplanationStatuses.Draft),
        Ex(5, 4, null, "প্রতিটি তথ্য আলাদা করে যাচাই করো: যে তথ্যগুলো সংজ্ঞার সঙ্গে মেলে সেগুলো সঠিক। একক ভেক্টরের মান সবসময় এক একক, তাই (i) সঠিক। সঠিক উত্তর: **(খ) i ও iii**।"),
        Ex(6, 5, null, @"স্রোতের লম্ব বরাবর চালালে নদী পার হওয়ার সময় শুধু নৌকার নিজস্ব বেগের উপর নির্ভর করে: $t = \frac{d}{v}$। স্রোত শুধু নৌকাকে ভাটির দিকে সরিয়ে দেয়, সময় বাড়ায় না।"),
        Ex(7, 6, null, @"ঠিক বিপরীত তীরে পৌঁছাতে লব্ধি বেগ তীরের লম্ব বরাবর হতে হবে। তখন $v_{\text{লব্ধি}} = \sqrt{v^2 - u^2}$, যেখানে $v$ নৌকার বেগ ও $u$ স্রোতের বেগ।"),
        Ex(8, 11, null, @"কোনো শক্তিস্তরে সর্বোচ্চ ইলেকট্রন সংখ্যা $2n^2$। $n = 3$ হলে $2 \times 3^2 = 18$।"),
        Ex(9, 12, null, "সোডিয়াম লবণ শিখায় উজ্জ্বল সোনালি হলুদ বর্ণ দেয়। সঠিক উত্তর: **(ক)**।"),
        Ex(10, 7, "ga", @"ভেক্টরের মান $|\vec{P}| = \sqrt{P_x^2 + P_y^2 + P_z^2} = \sqrt{3^2 + 4^2 + 0^2} = \sqrt{25} = 5$ একক।"),
    ];

    private static Explanation Ex(long id, long question, string? part, string body, string status = ExplanationStatuses.Approved) => new()
    {
        Id = id, QuestionId = question, CqPart = part, BodyMd = body, AuthorType = ExplanationAuthors.Teacher, Status = status,
        ReviewedAt = status == ExplanationStatuses.Approved ? At : null, CreatedAt = At, UpdatedAt = At,
    };

    /// <summary>Same input → same public id on every build.</summary>
    internal static string StableId(string prefix, string key)
    {
        const string alphabet = "23456789abcdefghijkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(key));
        var sb = new StringBuilder(prefix);
        for (var i = 0; sb.Length < 12; i++) sb.Append(alphabet[hash[i] % alphabet.Length]);
        return sb.ToString();
    }
}
