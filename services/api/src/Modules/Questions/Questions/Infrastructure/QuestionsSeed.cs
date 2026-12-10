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
    public const long StdVarsity = 5;
    private const long FirstAddedQuestion = 14;
    public const long Hmath = 3, Bio = 4, Ict = 7;
    public const long TVecAdd = 3, TResolution = 4, TUnitVectors = 5, TPosition = 6, TResultant = 7, TVecCalculus = 11, TKinematics = 12;
    public const long HmathPaper1 = 5, BioPaper1 = 7, IctPaper1 = 13;
    public const long ChPeriodic = 24, ChMatrix = 32, ChStraightLine = 34, ChCell = 52, ChCellDivision = 53, ChIctWorld = 76, ChNetwork = 77, ChNumber = 78;
    public const long TMotionEq = 13, TProjectile = 15, TCircular = 16, TAtomModel = 17, TElectronConfig = 19, TSolubility = 20;
    public const long TMatrixTypes = 22, TMatrixMul = 23, TDeterminant = 24, TInverse = 25;
    public const long Du = 2, MedicalAdmission = 3, Ckruet = 5, RajshahiBoard = 22, ChattogramBoard = 23, MadrasaBoard = 30;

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
        // ---------- more SAMPLE questions (original) so every science subject has something to read ----------
        (14, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TMotionEq, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"স্থির অবস্থা থেকে একটি গাড়ি $2\,\text{m s}^{-2}$ সুষম ত্বরণে চলতে শুরু করল। ৫ সেকেন্ড পর গাড়িটির বেগ কত হবে?",
                Options = Opts(0, @"$10\,\text{m s}^{-1}$", @"$5\,\text{m s}^{-1}$", @"$2.5\,\text{m s}^{-1}$", @"$25\,\text{m s}^{-1}$") }, [StdAcademic, StdEngineering]),
        (15, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TProjectile, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = "একই দ্রুতিতে নিক্ষেপ করলে কোন কোণে নিক্ষিপ্ত প্রক্ষেপকের অনুভূমিক পাল্লা সর্বোচ্চ হয়?", Options = Opts(1, "৩০°", "৪৫°", "৬০°", "৯০°") },
            [StdAcademic, StdEngineering, StdVarsity]),
        (16, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TCircular, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = "সুষম বৃত্তাকার গতিতে চলমান বস্তুর কোন রাশিটি ধ্রুব থাকে?", Options = Opts(2, "বেগ", "ত্বরণ", "দ্রুতি", "ভরবেগ") }, [StdAcademic, StdMedical]),
        (17, QuestionTypes.Cq, Phys, PhysPaper1, ChDynamics, TFalling, null, null, 3, 10, QuestionStatuses.Published,
            new()
            {
                Body = @"একটি টাওয়ারের চূড়া থেকে একটি পাথর ছেড়ে দেওয়া হলো। পাথরটি ৪ সেকেন্ডে মাটিতে পৌঁছায়। ($g = 9.8\,\text{m s}^{-2}$)",
                CqParts =
                [
                    new("ka", "knowledge", 1, "মুক্তভাবে পড়ন্ত বস্তু কাকে বলে?", "বাধাহীনভাবে শুধু অভিকর্ষের টানে নিচের দিকে পড়া বস্তুকে মুক্তভাবে পড়ন্ত বস্তু বলে।"),
                    new("kha", "comprehension", 2, "বায়ুশূন্য স্থানে ভারী ও হালকা বস্তু একসাথে পড়ে কেন? ব্যাখ্যা করো।",
                        "পড়ন্ত বস্তুর ত্বরণ $g$ বস্তুর ভরের উপর নির্ভর করে না। বায়ুর বাধা না থাকলে সব বস্তুর ত্বরণ সমান, তাই একই উচ্চতা থেকে ছাড়লে একসাথে মাটিতে পড়ে।"),
                    new("ga", "application", 3, "টাওয়ারের উচ্চতা নির্ণয় করো।", @"$h = \frac{1}{2} g t^2 = \frac{1}{2} \times 9.8 \times 4^2 = 78.4\,\text{m}$।"),
                    new("gha", "higher", 4, "শেষ সেকেন্ডে পাথরটি যে দূরত্ব অতিক্রম করে, তা প্রথম সেকেন্ডের দূরত্বের কত গুণ? বিশ্লেষণ করো।",
                        @"$n$-তম সেকেন্ডে দূরত্ব $s_n = \frac{g}{2}(2n - 1)$। প্রথম সেকেন্ডে $s_1 = 4.9\,\text{m}$, চতুর্থ সেকেন্ডে $s_4 = 4.9 \times 7 = 34.3\,\text{m}$। তাই শেষ সেকেন্ডের দূরত্ব প্রথম সেকেন্ডের ৭ গুণ।"),
                ],
            }, [StdAcademic]),
        (18, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TAtomModel, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "রাদারফোর্ডের পরমাণু মডেল অনুসারে পরমাণুর প্রায় সম্পূর্ণ ভর কোথায় থাকে?", Options = Opts(1, "ইলেকট্রনে", "নিউক্লিয়াসে", "কক্ষপথে", "পরমাণুর ফাঁকা স্থানে") },
            [StdAcademic, StdMedical]),
        (19, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TElectronConfig, null, null, 3, 1, QuestionStatuses.Published,
            new() { Body = @"আয়রনের ($Z = 26$) ভূমি অবস্থার ইলেকট্রন বিন্যাস কোনটি?",
                Options = Opts(0, @"$[\text{Ar}]\,3d^6\,4s^2$", @"$[\text{Ar}]\,3d^8$", @"$[\text{Ar}]\,3d^5\,4s^1$", @"$[\text{Ar}]\,4s^2\,4p^6$") }, [StdAcademic, StdEngineering]),
        (20, QuestionTypes.McqStatement, Chem, ChemPaper1, ChQualitative, TQuantum, null, null, 2, 1, QuestionStatuses.Published,
            new()
            {
                Body = "কোয়ান্টাম সংখ্যা সম্পর্কে নিচের তথ্যগুলো লক্ষ করো—\n\nনিচের কোনটি সঠিক?",
                Statements = [new("i", "প্রধান কোয়ান্টাম সংখ্যা শক্তিস্তর নির্দেশ করে"), new("ii", "$l = 1$ হলে অরবিটালটি $p$ অরবিটাল"), new("iii", "একটি অরবিটালে সর্বোচ্চ তিনটি ইলেকট্রন থাকতে পারে")],
                Options = Opts(0, "i ও ii", "i ও iii", "ii ও iii", "i, ii ও iii"),
            }, [StdAcademic]),
        (21, QuestionTypes.Knowledge, Chem, ChemPaper1, ChQualitative, TSolubility, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "দ্রাব্যতা গুণফল কাকে বলে?", Answer = "নির্দিষ্ট তাপমাত্রায় কোনো স্বল্প দ্রবণীয় লবণের সম্পৃক্ত দ্রবণে তার আয়নগুলোর ঘনমাত্রার গুণফলকে (যথাযথ ঘাতসহ) ঐ লবণের দ্রাব্যতা গুণফল বলে।" },
            [StdAcademic]),
        (22, QuestionTypes.Mcq, Chem, ChemPaper1, ChPeriodic, null, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = "পর্যায় সারণির একই পর্যায়ে বাম থেকে ডানে গেলে মৌলের পরমাণুর আকার—", Options = Opts(1, "বাড়ে", "কমে", "অপরিবর্তিত থাকে", "প্রথমে বাড়ে, পরে কমে") },
            [StdAcademic, StdMedical]),
        (23, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TDeterminant, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$\begin{vmatrix} 2 & 3 \\ 1 & 4 \end{vmatrix}$ নির্ণায়কের মান কত?", Options = Opts(0, "$5$", "$11$", "$-5$", "$10$") }, [StdAcademic, StdEngineering]),
        (24, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TMatrixTypes, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "যে বর্গ ম্যাট্রিক্সের মুখ্য কর্ণের সব ভুক্তি ১ এবং বাকি সব ভুক্তি ০, তাকে কী বলে?", Options = Opts(1, "শূন্য ম্যাট্রিক্স", "একক ম্যাট্রিক্স", "সারি ম্যাট্রিক্স", "কলাম ম্যাট্রিক্স") },
            [StdAcademic]),
        (25, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TMatrixMul, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$A$ একটি $2 \times 3$ এবং $B$ একটি $3 \times 4$ ক্রমের ম্যাট্রিক্স হলে $AB$ এর ক্রম কত?",
                Options = Opts(0, @"$2 \times 4$", @"$3 \times 3$", @"$4 \times 2$", "গুণ করা সম্ভব নয়") }, [StdAcademic, StdEngineering, StdVarsity]),
        (26, QuestionTypes.Written, Hmath, HmathPaper1, ChMatrix, TInverse, null, null, 3, 4, QuestionStatuses.Published,
            new() { Body = @"$A = \begin{pmatrix} 2 & 1 \\ 5 & 3 \end{pmatrix}$ হলে $A^{-1}$ নির্ণয় করো।",
                Answer = @"$|A| = 2 \times 3 - 1 \times 5 = 1 \neq 0$, তাই $A^{-1}$ আছে। $A^{-1} = \frac{1}{|A|}\begin{pmatrix} 3 & -1 \\ -5 & 2 \end{pmatrix} = \begin{pmatrix} 3 & -1 \\ -5 & 2 \end{pmatrix}$।" },
            [StdEngineering]),
        (27, QuestionTypes.Mcq, Hmath, HmathPaper1, ChStraightLine, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "$(1, 2)$ ও $(3, 6)$ বিন্দুগামী সরলরেখার ঢাল কত?", Options = Opts(1, "$1$", "$2$", @"$\frac{1}{2}$", "$4$") }, [StdAcademic, StdVarsity]),
        (28, QuestionTypes.Mcq, Bio, BioPaper1, ChCell, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "কোষের ‘শক্তিঘর’ বলা হয় কোন অঙ্গাণুকে?", Options = Opts(1, "রাইবোজোম", "মাইটোকন্ড্রিয়া", "গলগি বস্তু", "লাইসোজোম") }, [StdAcademic, StdMedical]),
        (29, QuestionTypes.Mcq, Bio, BioPaper1, ChCell, null, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = "কোন অঙ্গাণুটি উদ্ভিদকোষে থাকে কিন্তু প্রাণিকোষে থাকে না?", Options = Opts(0, "ক্লোরোপ্লাস্ট", "মাইটোকন্ড্রিয়া", "রাইবোজোম", "নিউক্লিয়াস") },
            [StdAcademic, StdMedical]),
        (30, QuestionTypes.Mcq, Bio, BioPaper1, ChCellDivision, null, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = "মাইটোসিস বিভাজনের কোন ধাপে ক্রোমোসোমগুলো কোষের বিষুবীয় অঞ্চলে সারিবদ্ধ হয়?", Options = Opts(1, "প্রোফেজ", "মেটাফেজ", "অ্যানাফেজ", "টেলোফেজ") },
            [StdAcademic, StdMedical]),
        (31, QuestionTypes.Comprehension, Bio, BioPaper1, ChCellDivision, null, null, null, 2, 2, QuestionStatuses.Published,
            new() { Body = "মিয়োসিসকে হ্রাসমূলক বিভাজন বলা হয় কেন?", Answer = "মিয়োসিসে একটি মাতৃকোষ থেকে চারটি অপত্য কোষ হয় এবং প্রতিটি অপত্য কোষে ক্রোমোসোম সংখ্যা মাতৃকোষের অর্ধেক হয়ে যায়। ক্রোমোসোম সংখ্যা কমে যায় বলে একে হ্রাসমূলক বিভাজন বলে।" },
            [StdAcademic]),
        (32, QuestionTypes.Mcq, Ict, IctPaper1, ChNumber, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "দশমিক সংখ্যা ১০ এর বাইনারি রূপ কোনটি?", Options = Opts(0, "$1010$", "$1100$", "$1001$", "$0110$") }, [StdAcademic, StdVarsity]),
        (33, QuestionTypes.Mcq, Ict, IctPaper1, ChNumber, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "কোন লজিক গেটের আউটপুট তখনই ১ হয়, যখন সবগুলো ইনপুট ১ হয়?", Options = Opts(1, "অর গেট", "অ্যান্ড গেট", "নট গেট", "নর গেট") }, [StdAcademic]),
        (34, QuestionTypes.Mcq, Ict, IctPaper1, ChNetwork, null, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = "কোন নেটওয়ার্ক টপোলজিতে সবগুলো কম্পিউটার একটি কেন্দ্রীয় ডিভাইসের সঙ্গে যুক্ত থাকে?", Options = Opts(2, "বাস", "রিং", "স্টার", "মেশ") }, [StdAcademic]),
        (35, QuestionTypes.Knowledge, Ict, IctPaper1, ChIctWorld, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = "বিশ্বগ্রাম কী?", Answer = "তথ্য ও যোগাযোগ প্রযুক্তির মাধ্যমে পৃথিবীর বিভিন্ন প্রান্তের মানুষ যখন একটি গ্রামের মানুষের মতো সহজে যোগাযোগ ও তথ্য আদান-প্রদান করতে পারে, সেই ধারণাকে বিশ্বগ্রাম বলে।" },
            [StdAcademic]),
        // ---- 36–82: more original MCQs so practice drills, mocks and the demo student's history have enough questions ----
        (36, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TScalarVector, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"নিচের কোনটি স্কেলার রাশি?", Options = Opts(2, @"বল", @"সরণ", @"কাজ", @"বেগ") }, [StdAcademic]),
        (37, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TScalarVector, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"নিচের রাশিগুলোর মধ্যে কোনটির মান ও দিক দুই-ই আছে?", Options = Opts(2, @"ভর", @"তাপমাত্রা", @"ত্বরণ", @"শক্তি") }, [StdAcademic]),
        (38, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVectorTypes, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"যে ভেক্টরের মান শূন্য, তাকে কী বলে?", Options = Opts(1, @"একক ভেক্টর", @"শূন্য ভেক্টর", @"সমরেখ ভেক্টর", @"বিপরীত ভেক্টর") }, [StdAcademic]),
        (39, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVectorTypes, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"একক ভেক্টরের মান কত?", Options = Opts(1, @"$0$", @"$1$", @"$2$", @"অসীম") }, [StdAcademic]),
        (40, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TDot, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$\vec{A}\cdot\vec{B} = 0$ হলে ভেক্টর দুটির মধ্যবর্তী কোণ কত? (ভেক্টর দুটি অশূন্য)", Options = Opts(2, @"০°", @"৪৫°", @"৯০°", @"১৮০°") }, [StdAcademic]),
        (41, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TDot, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$\hat{i}\cdot\hat{i}$ এর মান কত?", Options = Opts(1, @"$0$", @"$1$", @"$\hat{k}$", @"$-1$") }, [StdAcademic]),
        (42, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TCross, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$\hat{i}\times\hat{j}$ এর মান কোনটি?", Options = Opts(0, @"$\hat{k}$", @"$-\hat{k}$", @"$0$", @"$1$") }, [StdAcademic]),
        (43, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TCross, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"দুটি সমান্তরাল ভেক্টরের ভেক্টর গুণফলের মান কত?", Options = Opts(1, @"সর্বোচ্চ", @"শূন্য", @"এক", @"ভেক্টর দুটির মানের গুণফল") }, [StdAcademic]),
        (44, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, null, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$3\,\text{N}$ ও $4\,\text{N}$ মানের দুটি বল পরস্পর লম্বভাবে ক্রিয়া করলে লব্ধির মান কত?", Options = Opts(1, @"$1\,\text{N}$", @"$5\,\text{N}$", @"$7\,\text{N}$", @"$12\,\text{N}$") }, [StdAcademic]),
        (45, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TMotionEq, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"স্থির অবস্থা থেকে $2\,\text{m s}^{-2}$ সুষম ত্বরণে চলা একটি গাড়ির ৫ সেকেন্ড পর বেগ কত?", Options = Opts(2, @"$2.5\,\text{m s}^{-1}$", @"$7\,\text{m s}^{-1}$", @"$10\,\text{m s}^{-1}$", @"$25\,\text{m s}^{-1}$") }, [StdAcademic]),
        (46, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TMotionEq, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"স্থির অবস্থা থেকে সুষম ত্বরণে চলমান বস্তুর বেগ-সময় লেখচিত্র কেমন হয়?", Options = Opts(1, @"সময় অক্ষের সমান্তরাল সরলরেখা", @"মূলবিন্দুগামী হেলানো সরলরেখা", @"পরাবৃত্ত", @"বৃত্ত") }, [StdAcademic]),
        (47, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TFalling, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"মুক্তভাবে পড়ন্ত বস্তুর ত্বরণ কোনটির উপর নির্ভর করে না?", Options = Opts(0, @"বস্তুর ভর", @"ভূপৃষ্ঠ থেকে উচ্চতা", @"স্থানের অক্ষাংশ", @"পৃথিবীর ব্যাসার্ধ") }, [StdAcademic]),
        (48, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TProjectile, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"প্রক্ষেপকের সর্বোচ্চ উচ্চতায় এর উল্লম্ব বেগ কত?", Options = Opts(1, @"সর্বোচ্চ", @"শূন্য", @"আদিবেগের সমান", @"$g$ এর সমান") }, [StdAcademic]),
        (49, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TCircular, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$r$ ব্যাসার্ধের বৃত্তপথে $v$ দ্রুতিতে ঘূর্ণায়মান $m$ ভরের বস্তুর কেন্দ্রমুখী বল কোনটি?", Options = Opts(0, @"$\frac{mv^2}{r}$", @"$mvr$", @"$\frac{mv}{r^2}$", @"$\frac{mr}{v^2}$") }, [StdAcademic]),
        (50, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"নিউটনের গতির প্রথম সূত্র থেকে কোন ধারণা পাওয়া যায়?", Options = Opts(1, @"বলের পরিমাপ", @"জড়তা", @"ক্রিয়া-প্রতিক্রিয়া", @"মহাকর্ষ") }, [StdAcademic]),
        (51, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TAtomModel, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"বোর পরমাণু মডেল অনুসারে ইলেকট্রন কখন শক্তি বিকিরণ করে?", Options = Opts(1, @"স্থির কক্ষপথে ঘোরার সময়", @"উচ্চ থেকে নিম্ন শক্তিস্তরে গেলে", @"নিম্ন থেকে উচ্চ শক্তিস্তরে গেলে", @"নিউক্লিয়াসের কাছে স্থির থাকলে") }, [StdAcademic]),
        (52, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TQuantum, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$n = 2$ শক্তিস্তরে সর্বোচ্চ কয়টি ইলেকট্রন থাকতে পারে?", Options = Opts(1, @"২", @"৮", @"১৮", @"৩২") }, [StdAcademic]),
        (53, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TQuantum, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$d$ উপস্তরের জন্য সহকারী কোয়ান্টাম সংখ্যা $l$ এর মান কত?", Options = Opts(2, @"$0$", @"$1$", @"$2$", @"$3$") }, [StdAcademic]),
        (54, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TElectronConfig, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"আউফবাও নীতি অনুসারে নিচের কোন অরবিটালটি আগে পূর্ণ হয়?", Options = Opts(0, @"$4s$", @"$3d$", @"$4p$", @"$5s$") }, [StdAcademic]),
        (55, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TElectronConfig, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"পটাশিয়ামের ($Z = 19$) ভূমি অবস্থার ইলেকট্রন বিন্যাস কোনটি?", Options = Opts(0, @"$1s^2\,2s^2\,2p^6\,3s^2\,3p^6\,4s^1$", @"$1s^2\,2s^2\,2p^6\,3s^2\,3p^6\,3d^1$", @"$1s^2\,2s^2\,2p^6\,3s^2\,3p^5\,4s^2$", @"$1s^2\,2s^2\,2p^6\,3s^2\,3p^7$") }, [StdAcademic]),
        (56, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TFlame, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"শিখা পরীক্ষায় পটাশিয়াম লবণ শিখাকে কোন রং দেয়?", Options = Opts(1, @"সোনালি হলুদ", @"হালকা বেগুনি", @"ইটের মতো লাল", @"আপেল সবুজ") }, [StdAcademic]),
        (57, QuestionTypes.Mcq, Chem, ChemPaper1, ChQualitative, TSolubility, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"কোনো লবণের দ্রবণে আয়নিক গুণফল দ্রাব্যতা গুণফলের চেয়ে বেশি হলে কী ঘটে?", Options = Opts(0, @"অধঃক্ষেপ পড়ে", @"লবণ আরও দ্রবীভূত হয়", @"দ্রবণ অসম্পৃক্ত থাকে", @"কোনো পরিবর্তন হয় না") }, [StdAcademic]),
        (58, QuestionTypes.Mcq, Chem, ChemPaper1, ChPeriodic, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"পর্যায় সারণির একই পর্যায়ে বাম থেকে ডানে গেলে পরমাণুর আকার সাধারণত কী হয়?", Options = Opts(1, @"বাড়ে", @"কমে", @"অপরিবর্তিত থাকে", @"প্রথমে বাড়ে পরে কমে") }, [StdAcademic]),
        (59, QuestionTypes.Mcq, Chem, ChemPaper1, ChPeriodic, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"নিচের কোন মৌলের তড়িৎ ঋণাত্মকতা সবচেয়ে বেশি?", Options = Opts(0, @"ফ্লোরিন", @"অক্সিজেন", @"ক্লোরিন", @"নাইট্রোজেন") }, [StdAcademic]),
        (60, QuestionTypes.Mcq, Chem, ChemPaper1, ChPeriodic, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"আধুনিক পর্যায় সারণিতে মৌলগুলো কিসের ক্রমানুসারে সাজানো?", Options = Opts(1, @"পারমাণবিক ভর", @"পারমাণবিক সংখ্যা", @"নিউট্রন সংখ্যা", @"যোজনী") }, [StdAcademic]),
        (61, QuestionTypes.Mcq, Chem, ChemPaper1, ChPeriodic, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"নিষ্ক্রিয় গ্যাসগুলো পর্যায় সারণির কোন গ্রুপে থাকে?", Options = Opts(3, @"গ্রুপ ১", @"গ্রুপ ২", @"গ্রুপ ১৭", @"গ্রুপ ১৮") }, [StdAcademic]),
        (62, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TMatrixTypes, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"যে বর্গ ম্যাট্রিক্সের মুখ্য কর্ণের সব ভুক্তি ১ এবং বাকি সব ভুক্তি ০, তাকে কী বলে?", Options = Opts(1, @"শূন্য ম্যাট্রিক্স", @"একক ম্যাট্রিক্স", @"প্রতিসম ম্যাট্রিক্স", @"ত্রিভুজাকার ম্যাট্রিক্স") }, [StdAcademic]),
        (63, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TMatrixTypes, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$2 \times 3$ ক্রমের ম্যাট্রিক্সে কয়টি ভুক্তি থাকে?", Options = Opts(1, @"৫", @"৬", @"৮", @"৯") }, [StdAcademic]),
        (64, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TMatrixMul, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$A$ একটি $2\times3$ এবং $B$ একটি $3\times4$ ম্যাট্রিক্স হলে $AB$ এর ক্রম কত?", Options = Opts(0, @"$2\times4$", @"$3\times3$", @"$4\times2$", @"$2\times3$") }, [StdAcademic]),
        (65, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TDeterminant, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$\begin{vmatrix} 2 & 3 \\ 1 & 4 \end{vmatrix}$ এর মান কত?", Options = Opts(0, @"$5$", @"$11$", @"$8$", @"$-5$") }, [StdAcademic]),
        (66, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TDeterminant, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"কোনো নির্ণায়কের দুটি সারি অভিন্ন হলে এর মান কত?", Options = Opts(1, @"১", @"শূন্য", @"−১", @"সারি দুটির যোগফল") }, [StdAcademic]),
        (67, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TInverse, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"কোন শর্তে একটি বর্গ ম্যাট্রিক্স $A$ এর বিপরীত ম্যাট্রিক্স থাকে?", Options = Opts(1, @"$|A| = 0$", @"$|A| \neq 0$", @"$A$ প্রতিসম হলে", @"$A$ কর্ণ ম্যাট্রিক্স হলে") }, [StdAcademic]),
        (68, QuestionTypes.Mcq, Hmath, HmathPaper1, ChStraightLine, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$y = 2x + 3$ রেখার ঢাল কত?", Options = Opts(0, @"$2$", @"$3$", @"$\frac{1}{2}$", @"$-2$") }, [StdAcademic]),
        (69, QuestionTypes.Mcq, Hmath, HmathPaper1, ChStraightLine, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$(1, 2)$ ও $(4, 6)$ বিন্দু দুটির মধ্যবর্তী দূরত্ব কত?", Options = Opts(2, @"$3$", @"$4$", @"$5$", @"$7$") }, [StdAcademic]),
        (70, QuestionTypes.Mcq, Hmath, HmathPaper1, ChStraightLine, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"পরস্পর লম্ব দুটি সরলরেখার ঢালের গুণফল কত? (কোনো রেখাই অক্ষের সমান্তরাল নয়)", Options = Opts(2, @"$0$", @"$1$", @"$-1$", @"$2$") }, [StdAcademic]),
        (71, QuestionTypes.Mcq, Bio, BioPaper1, ChCell, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"কোষের শক্তিঘর বলা হয় কোনটিকে?", Options = Opts(1, @"রাইবোজোম", @"মাইটোকন্ড্রিয়া", @"গলজি বস্তু", @"লাইসোজোম") }, [StdAcademic]),
        (72, QuestionTypes.Mcq, Bio, BioPaper1, ChCell, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"প্রোটিন সংশ্লেষণ হয় কোন অঙ্গাণুতে?", Options = Opts(0, @"রাইবোজোম", @"লাইসোজোম", @"সেন্ট্রোসোম", @"কোষগহ্বর") }, [StdAcademic]),
        (73, QuestionTypes.Mcq, Bio, BioPaper1, ChCell, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"কোন অঙ্গাণুকে আত্মঘাতী থলি বলা হয়?", Options = Opts(0, @"লাইসোজোম", @"প্লাস্টিড", @"নিউক্লিওলাস", @"এন্ডোপ্লাজমিক জালিকা") }, [StdAcademic]),
        (74, QuestionTypes.Mcq, Bio, BioPaper1, ChCell, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"উদ্ভিদকোষের কোষপ্রাচীর প্রধানত কী দিয়ে তৈরি?", Options = Opts(0, @"সেলুলোজ", @"কাইটিন", @"প্রোটিন", @"লিপিড") }, [StdAcademic]),
        (75, QuestionTypes.Mcq, Bio, BioPaper1, ChCellDivision, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"মিয়োসিস বিভাজনে একটি মাতৃকোষ থেকে কয়টি অপত্য কোষ সৃষ্টি হয়?", Options = Opts(1, @"২", @"৪", @"৬", @"৮") }, [StdAcademic]),
        (76, QuestionTypes.Mcq, Bio, BioPaper1, ChCellDivision, null, null, null, 3, 1, QuestionStatuses.Published,
            new() { Body = @"মিয়োসিস-১ এর প্রোফেজের কোন উপধাপে ক্রসিং ওভার ঘটে?", Options = Opts(2, @"লেপ্টোটিন", @"জাইগোটিন", @"প্যাকাইটিন", @"ডিপ্লোটিন") }, [StdAcademic]),
        (77, QuestionTypes.Mcq, Ict, IctPaper1, ChNumber, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"হেক্সাডেসিমেল সংখ্যা পদ্ধতির ভিত্তি কত?", Options = Opts(3, @"২", @"৮", @"১০", @"১৬") }, [StdAcademic]),
        (78, QuestionTypes.Mcq, Ict, IctPaper1, ChNumber, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"বাইনারি $1101$ এর দশমিক মান কত?", Options = Opts(2, @"$11$", @"$12$", @"$13$", @"$14$") }, [StdAcademic]),
        (79, QuestionTypes.Mcq, Ict, IctPaper1, ChNumber, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"অক্টাল সংখ্যা পদ্ধতিতে কোন অঙ্কটি নেই?", Options = Opts(2, @"$0$", @"$7$", @"$8$", @"$5$") }, [StdAcademic]),
        (80, QuestionTypes.Mcq, Ict, IctPaper1, ChNumber, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"নট গেটের ইনপুট ১ হলে আউটপুট কত?", Options = Opts(0, @"০", @"১", @"২", @"অনির্ধারিত") }, [StdAcademic]),
        (81, QuestionTypes.Mcq, Ict, IctPaper1, ChNetwork, null, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"ডেটা ট্রান্সমিশন স্পিড বা ব্যান্ডউইডথ সাধারণত কোন এককে মাপা হয়?", Options = Opts(0, @"বিট পার সেকেন্ড", @"বাইট", @"হার্জ মিটার", @"ওয়াট") }, [StdAcademic]),
        (82, QuestionTypes.Mcq, Ict, IctPaper1, ChNetwork, null, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"কোন ট্রান্সমিশন মাধ্যমে আলোর পূর্ণ অভ্যন্তরীণ প্রতিফলন কাজে লাগানো হয়?", Options = Opts(2, @"টুইস্টেড পেয়ার ক্যাবল", @"কো-এক্সিয়াল ক্যাবল", @"অপটিক্যাল ফাইবার", @"রেডিও ওয়েভ") }, [StdAcademic]),

        // 83–112: more original sample MCQs so every vector topic and the kinematics topic has a drill (development data).
        (83, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVecAdd, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"দুটি পরস্পর লম্ব ভেক্টরের মান $3$ একক ও $4$ একক হলে তাদের লব্ধির মান কত?", Options = Opts(1, @"$1$ একক", @"$5$ একক", @"$7$ একক", @"$12$ একক") }, [StdAcademic]),
        (84, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVecAdd, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"ভেক্টর যোগের ক্ষেত্রে কোন সম্পর্কটি সবসময় সত্য?", Options = Opts(0, @"$\vec{A} + \vec{B} = \vec{B} + \vec{A}$", @"$\vec{A} - \vec{B} = \vec{B} - \vec{A}$", @"$|\vec{A} + \vec{B}| = |\vec{A}| + |\vec{B}|$", @"$\vec{A} + \vec{B} = \vec{A} \times \vec{B}$") }, [StdAcademic, StdEngineering]),
        (85, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVecAdd, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$\vec{A} - \vec{A}$ কোন ধরনের ভেক্টর?", Options = Opts(0, @"শূন্য ভেক্টর", @"একক ভেক্টর", @"সমরেখ ভেক্টর", @"অবস্থান ভেক্টর") }, [StdAcademic]),
        (86, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVecAdd, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"সমান মানের দুটি ভেক্টর পরস্পর বিপরীত দিকে ক্রিয়া করলে লব্ধির মান—", Options = Opts(0, @"শূন্য", @"প্রতিটির দ্বিগুণ", @"প্রতিটির সমান", @"প্রতিটির অর্ধেক") }, [StdAcademic]),
        (87, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TResolution, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$\vec{A}$ ভেক্টরটি অনুভূমিকের সাথে $\theta$ কোণে আনত হলে এর অনুভূমিক উপাংশ কত?", Options = Opts(0, @"$A\cos\theta$", @"$A\sin\theta$", @"$A\tan\theta$", @"$A/\cos\theta$") }, [StdAcademic]),
        (88, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TResolution, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$10\,\text{N}$ মানের একটি বল অনুভূমিকের সাথে $30^\circ$ কোণে ক্রিয়া করে। বলটির উল্লম্ব উপাংশ কত?", Options = Opts(0, @"$5\,\text{N}$", @"$5\sqrt{3}\,\text{N}$", @"$10\,\text{N}$", @"$0\,\text{N}$") }, [StdAcademic, StdEngineering]),
        (89, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TResolution, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"ত্রিমাত্রিক স্থানে একটি ভেক্টরকে সর্বোচ্চ কয়টি পরস্পর লম্ব উপাংশে বিভাজন করা যায়?", Options = Opts(1, @"২টি", @"৩টি", @"৪টি", @"অসংখ্য") }, [StdAcademic]),
        (90, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TResolution, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"একটি ভেক্টরের দুটি পরস্পর লম্ব উপাংশের মান $6$ ও $8$ একক হলে ভেক্টরটির মান কত?", Options = Opts(1, @"$14$ একক", @"$10$ একক", @"$2$ একক", @"$48$ একক") }, [StdAcademic]),
        (91, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TUnitVectors, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$\hat{i} \cdot \hat{i}$ এর মান কত?", Options = Opts(1, @"$0$", @"$1$", @"$\hat{k}$", @"$-1$") }, [StdAcademic]),
        (92, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TUnitVectors, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$\hat{i} \times \hat{j}$ এর মান কত?", Options = Opts(0, @"$\hat{k}$", @"$-\hat{k}$", @"$0$", @"$1$") }, [StdAcademic, StdEngineering]),
        (93, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TUnitVectors, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$\vec{A} = 3\hat{i} + 4\hat{k}$ হলে $|\vec{A}|$ কত?", Options = Opts(1, @"$7$", @"$5$", @"$25$", @"$1$") }, [StdAcademic]),
        (94, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TUnitVectors, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"যেকোনো একক ভেক্টরের মান কত?", Options = Opts(1, @"শূন্য", @"এক", @"দুই", @"দিকের উপর নির্ভর করে") }, [StdAcademic]),
        (95, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TPosition, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"একটি কণা $(1, 2)\,\text{m}$ বিন্দু থেকে $(4, 6)\,\text{m}$ বিন্দুতে গেলে সরণের মান কত?", Options = Opts(0, @"$5\,\text{m}$", @"$7\,\text{m}$", @"$25\,\text{m}$", @"$3\,\text{m}$") }, [StdAcademic]),
        (96, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TPosition, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"একটি বস্তু বৃত্তাকার পথে একবার পূর্ণ ঘুরে আগের অবস্থানে ফিরে এলে এর সরণ কত?", Options = Opts(0, @"শূন্য", @"পরিধির সমান", @"ব্যাসের সমান", @"ব্যাসার্ধের সমান") }, [StdAcademic]),
        (97, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TPosition, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"অবস্থান ভেক্টর $\vec{r} = 2\hat{i} - \hat{j} + 2\hat{k}\,\text{m}$ হলে মূলবিন্দু থেকে কণাটির দূরত্ব কত?", Options = Opts(0, @"$3\,\text{m}$", @"$5\,\text{m}$", @"$9\,\text{m}$", @"$1\,\text{m}$") }, [StdAcademic]),
        (98, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TPosition, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"সরণ ভেক্টর কিসের উপর নির্ভর করে?", Options = Opts(1, @"শুধু অতিক্রান্ত পথের দৈর্ঘ্যের উপর", @"আদি ও শেষ অবস্থানের উপর", @"শুধু সময়ের উপর", @"বস্তুর ভরের উপর") }, [StdAcademic]),
        (99, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TResultant, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$P$ মানের দুটি সমান ভেক্টরের মধ্যবর্তী কোণ $60^\circ$ হলে লব্ধির মান কত?", Options = Opts(2, @"$P$", @"$\sqrt{2}P$", @"$\sqrt{3}P$", @"$2P$") }, [StdAcademic, StdEngineering]),
        (100, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TResultant, null, null, 3, 1, QuestionStatuses.Published,
            new() { Body = @"$P$ মানের দুটি সমান ভেক্টরের মধ্যবর্তী কোণ $120^\circ$ হলে লব্ধির মান কত?", Options = Opts(0, @"$P$", @"$2P$", @"$0$", @"$\sqrt{3}P$") }, [StdAcademic, StdEngineering]),
        (101, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TResultant, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"$5$ একক ও $3$ একক মানের দুটি ভেক্টরের লব্ধির সর্বোচ্চ মান কত?", Options = Opts(1, @"$2$ একক", @"$8$ একক", @"$15$ একক", @"$\sqrt{34}$ একক") }, [StdAcademic]),
        (102, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TResultant, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"দুটি বলের মধ্যবর্তী কোণ কত হলে তাদের লব্ধি সবচেয়ে কম হয়?", Options = Opts(2, @"$0^\circ$", @"$90^\circ$", @"$180^\circ$", @"$45^\circ$") }, [StdAcademic]),
        (103, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVecCalculus, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"ডেল অপারেটর $\vec{\nabla}$ কোন রাশির উপর প্রয়োগ করলে গ্রেডিয়েন্ট পাওয়া যায়?", Options = Opts(0, @"স্কেলার রাশি", @"ভেক্টর রাশি", @"একক ভেক্টর", @"শূন্য ভেক্টর") }, [StdAcademic]),
        (104, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVecCalculus, null, null, 3, 1, QuestionStatuses.Published,
            new() { Body = @"কোনো ভেক্টর ক্ষেত্রের ডাইভারজেন্স শূন্য হলে ক্ষেত্রটিকে কী বলে?", Options = Opts(0, @"সলিনয়ডাল", @"অঘূর্ণনশীল", @"সুষম", @"অসংরক্ষণশীল") }, [StdAcademic, StdEngineering]),
        (105, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVecCalculus, null, null, 3, 1, QuestionStatuses.Published,
            new() { Body = @"কোনো ভেক্টর ক্ষেত্রের কার্ল শূন্য হলে ক্ষেত্রটিকে কী বলে?", Options = Opts(1, @"সলিনয়ডাল", @"অঘূর্ণনশীল", @"ঘূর্ণনশীল", @"অসম") }, [StdAcademic, StdEngineering]),
        (106, QuestionTypes.Mcq, Phys, PhysPaper1, ChVectors, TVecCalculus, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$\phi = x^2 + y^2$ হলে $\vec{\nabla}\phi$ কত?", Options = Opts(0, @"$2x\hat{i} + 2y\hat{j}$", @"$x\hat{i} + y\hat{j}$", @"$2x + 2y$", @"$x^2\hat{i} + y^2\hat{j}$") }, [StdAcademic]),
        (107, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TKinematics, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"বেগ-সময় লেখচিত্রের ঢাল কী নির্দেশ করে?", Options = Opts(1, @"সরণ", @"ত্বরণ", @"দ্রুতি", @"বল") }, [StdAcademic]),
        (108, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TKinematics, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"বেগ-সময় লেখচিত্র ও সময় অক্ষের মধ্যবর্তী ক্ষেত্রফল কী নির্দেশ করে?", Options = Opts(0, @"সরণ", @"ত্বরণ", @"বল", @"ভরবেগ") }, [StdAcademic]),
        (109, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TKinematics, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"সুষম বেগে সরলরেখায় চলমান বস্তুর ত্বরণ কত?", Options = Opts(0, @"শূন্য", @"ধ্রুব কিন্তু অশূন্য", @"ক্রমশ বাড়ে", @"ক্রমশ কমে") }, [StdAcademic]),
        (110, QuestionTypes.Mcq, Phys, PhysPaper1, ChDynamics, TKinematics, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"একটি কণার অবস্থান $x = 3t^2 + 2t\,\text{m}$ হলে $t = 2\,\text{s}$ সময়ে এর বেগ কত?", Options = Opts(0, @"$14\,\text{m s}^{-1}$", @"$16\,\text{m s}^{-1}$", @"$12\,\text{m s}^{-1}$", @"$8\,\text{m s}^{-1}$") }, [StdAcademic, StdEngineering]),
        (111, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TInverse, null, null, 2, 1, QuestionStatuses.Published,
            new() { Body = @"$A = \begin{pmatrix} 2 & 0 \\ 0 & 4 \end{pmatrix}$ হলে $A^{-1}$ কত?", Options = Opts(0, @"$\begin{pmatrix} \frac{1}{2} & 0 \\ 0 & \frac{1}{4} \end{pmatrix}$", @"$\begin{pmatrix} 2 & 0 \\ 0 & 4 \end{pmatrix}$", @"$\begin{pmatrix} 4 & 0 \\ 0 & 2 \end{pmatrix}$", @"$\begin{pmatrix} -2 & 0 \\ 0 & -4 \end{pmatrix}$") }, [StdAcademic]),
        (112, QuestionTypes.Mcq, Hmath, HmathPaper1, ChMatrix, TInverse, null, null, 1, 1, QuestionStatuses.Published,
            new() { Body = @"কোন বর্গ ম্যাট্রিক্সের বিপরীত ম্যাট্রিক্স থাকে না?", Options = Opts(0, @"যার নির্ণায়কের মান শূন্য", @"একক ম্যাট্রিক্স", @"যার নির্ণায়কের মান ১", @"যার নির্ণায়কের মান ঋণাত্মক") }, [StdAcademic]),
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
        SearchText = r.Status == QuestionStatuses.Published
            ? QuestionSearchText.Of(r.Content, Stimuli.FirstOrDefault(st => st.Id == r.Stimulus)?.BodyMd) : "",
        CreatedAt = At, UpdatedAt = At,
    }).ToArray();

    public static readonly QuestionVersion[] Versions =
    [
        // Version ids stay stable as rows are added: 1–13 for the first questions, 14 for question 1's draft, then question id + 1.
        .. Rows.Select(r => new QuestionVersion { Id = r.Id < FirstAddedQuestion ? r.Id : r.Id + 1, QuestionId = r.Id, VersionNo = 1, BodyJson = r.Content.ToJson(), CreatedAt = At, UpdatedAt = At }),
        new QuestionVersion
        {
            Id = FirstAddedQuestion, QuestionId = 1, VersionNo = 2, CreatedAt = At, UpdatedAt = At,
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
        (6, "board_mcq", "রাজশাহী বোর্ড ২০২৫ · রসায়ন ১ম পত্র", RajshahiBoard, Chem, ChemPaper1, 2025, null, "board", 25, 25, true,
            [(11, 1), (12, 1), (18, 1), (19, 1), (20, 1), (22, 1)]),
        (7, "board_mcq", "চট্টগ্রাম বোর্ড ২০২৬ · উচ্চতর গণিত ১ম পত্র", ChattogramBoard, Hmath, HmathPaper1, 2026, null, "board", 25, 25, true,
            [(23, 1), (24, 1), (25, 1), (27, 1)]),
        (8, "board_mcq", "মাদ্রাসা বোর্ড (আলিম) ২০২৫ · জীববিজ্ঞান ১ম পত্র", MadrasaBoard, Bio, BioPaper1, 2025, null, "madrasa", 25, 25, true,
            [(28, 1), (29, 1), (30, 1)]),
        (9, "admission_mcq", "মেডিকেল ভর্তি পরীক্ষা ২০২৪-২৫", MedicalAdmission, null, null, 2025, "24-25", null, 60, 100, true,
            [(28, 1), (29, 1), (30, 1), (18, 1), (16, 1), (22, 1)]),
        (10, "admission_mcq", "ঢাবি ক ইউনিট ২০২৪-২৫", Du, null, null, 2025, "24-25", null, 45, 60, true, [(15, 1), (25, 1), (27, 1), (32, 1)]),
        (11, "admission_mcq", "চুকুরুয়েট গুচ্ছ ২০২৪-২৫", Ckruet, null, null, 2025, "24-25", null, 60, 100, true, [(14, 1), (15, 1), (19, 1), (23, 1)]),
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
        Ex(11, 14, null, @"সুষম ত্বরণে $v = u + at = 0 + 2 \times 5 = 10\,\text{m s}^{-1}$। সঠিক উত্তর: **(ক)**।"),
        Ex(12, 15, null, @"অনুভূমিক পাল্লা $R = \frac{u^2 \sin 2\theta}{g}$। $\sin 2\theta$ এর সর্বোচ্চ মান ১, যখন $2\theta = 90^\circ$, অর্থাৎ $\theta = 45^\circ$। সঠিক উত্তর: **(খ) ৪৫°**।"),
        Ex(13, 16, null, "সুষম বৃত্তাকার গতিতে দ্রুতির মান একই থাকে, কিন্তু প্রতি মুহূর্তে দিক বদলায়, তাই বেগ, ত্বরণ ও ভরবেগ বদলায়। সঠিক উত্তর: **(গ) দ্রুতি**।"),
        Ex(14, 17, "ga", @"স্থির অবস্থা থেকে পড়লে $u = 0$, তাই $h = \frac{1}{2} g t^2 = 4.9 \times 16 = 78.4\,\text{m}$।"),
        Ex(15, 17, "gha", @"$n$-তম সেকেন্ডে অতিক্রান্ত দূরত্ব $s_n = u + \frac{g}{2}(2n - 1)$। $u = 0$ হলে $s_1 = 4.9\,\text{m}$ এবং $s_4 = 4.9 \times 7 = 34.3\,\text{m}$। অনুপাত $s_4 : s_1 = 7 : 1$।"),
        Ex(16, 18, null, "রাদারফোর্ডের আলফা কণা বিচ্ছুরণ পরীক্ষায় দেখা যায় পরমাণুর ধনাত্মক চার্জ ও প্রায় সব ভর খুব ছোট একটি কেন্দ্রে, অর্থাৎ নিউক্লিয়াসে থাকে। সঠিক উত্তর: **(খ)**।"),
        Ex(17, 19, null, @"আউফবাউ নীতি অনুসারে $4s$ অরবিটাল $3d$ এর আগে পূর্ণ হয়: $1s^2\,2s^2\,2p^6\,3s^2\,3p^6\,4s^2\,3d^6$, অর্থাৎ $[\text{Ar}]\,3d^6\,4s^2$। সঠিক উত্তর: **(ক)**।"),
        Ex(18, 20, null, "(i) ও (ii) সঠিক। পাউলির বর্জন নীতি অনুসারে একটি অরবিটালে বিপরীত স্পিনের সর্বোচ্চ দুটি ইলেকট্রন থাকে, তাই (iii) ভুল। সঠিক উত্তর: **(ক) i ও ii**।"),
        Ex(19, 23, null, @"$\begin{vmatrix} a & b \\ c & d \end{vmatrix} = ad - bc = 2 \times 4 - 3 \times 1 = 5$। সঠিক উত্তর: **(ক)**।"),
        Ex(20, 25, null, @"$m \times n$ ও $n \times p$ ক্রমের ম্যাট্রিক্সের গুণফলের ক্রম $m \times p$। তাই $AB$ এর ক্রম $2 \times 4$।"),
        Ex(21, 27, null, @"ঢাল $m = \frac{y_2 - y_1}{x_2 - x_1} = \frac{6 - 2}{3 - 1} = 2$। সঠিক উত্তর: **(খ)**।"),
        Ex(22, 28, null, "মাইটোকন্ড্রিয়ায় কোষীয় শ্বসনের মাধ্যমে এটিপি তৈরি হয়, যা কোষের কাজের শক্তি জোগায়। তাই একে কোষের শক্তিঘর বলে।"),
        Ex(23, 30, null, "মেটাফেজ ধাপে স্পিন্ডল তন্তুর সঙ্গে যুক্ত হয়ে ক্রোমোসোমগুলো বিষুবীয় অঞ্চলে সারিবদ্ধ হয়, এ সময় ক্রোমোসোম সবচেয়ে স্পষ্ট দেখা যায়।"),
        Ex(24, 32, null, "১০ কে বারবার ২ দিয়ে ভাগ করে ভাগশেষগুলো নিচ থেকে উপরে লিখলে পাওয়া যায় $1010$। যাচাই: $8 + 0 + 2 + 0 = 10$।"),
        Ex(25, 34, null, "স্টার টপোলজিতে প্রতিটি কম্পিউটার একটি হাব বা সুইচের সঙ্গে আলাদাভাবে যুক্ত থাকে। একটি সংযোগ নষ্ট হলে বাকিগুলো চালু থাকে।"),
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
