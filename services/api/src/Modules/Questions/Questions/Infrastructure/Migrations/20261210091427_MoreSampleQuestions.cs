using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Questions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MoreSampleQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "questions",
                table: "questions",
                columns: new[] { "id", "author_id", "chapter_id", "created_at", "current_version", "deleted_at", "difficulty", "marks", "paper_id", "public_id", "publish_at", "published_at", "published_version", "report_hold_at", "reviewer_id", "search_text", "status", "stimulus_id", "stimulus_order", "subject_id", "topic_id", "type", "updated_at" },
                values: new object[,]
                {
                    { 14L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_giKnpucP2C", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "স্থির অবস্থা থেকে একটি গাড়ি 2 , text m s -2 সুষম ত্বরণে চলতে শুরু করল। 5 সেকেন্ড পর গাড়িটির বেগ কত হবে? 10 , text m s -1 5 , text m s -1 2.5 , text m s -1 25 , text m s -1", "published", null, null, 1L, 13L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_HncRjqnv7i", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "একই দ্রুতিতে নিক্ষেপ করলে কোন কোণে নিক্ষিপ্ত প্রক্ষেপকের অনুভূমিক পাল্লা সর্বোচ্চ হয়? 30° 45° 60° 90°", "published", null, null, 1L, 15L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_27UCvbPyBZ", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "সুষম বৃত্তাকার গতিতে চলমান বস্তুর কোন রাশিটি ধ্রুব থাকে? বেগ ত্বরণ দ্রুতি ভরবেগ", "published", null, null, 1L, 16L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 10m, 1L, "q_cTmHxns6Pa", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "একটি টাওয়ারের চূড়া থেকে একটি পাথর ছেড়ে দেওয়া হলো। পাথরটি 4 সেকেন্ডে মাটিতে পৌঁছায়। ( g = 9.8 , text m s -2 ) মুক্তভাবে পড়ন্ত বস্তু কাকে বলে? বায়ুশূন্য স্থানে ভারী ও হালকা বস্তু একসাথে পড়ে কেন? ব্যাখ্যা করো। টাওয়ারের উচ্চতা নির্ণয় করো। শেষ সেকেন্ডে পাথরটি যে দূরত্ব অতিক্রম করে, তা প্রথম সেকেন্ডের দূরত্বের কত গুণ? বিশ্লেষণ করো।", "published", null, null, 1L, 14L, "cq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_qCy24wzqJU", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "রাদারফোর্ডের পরমাণু মডেল অনুসারে পরমাণুর প্রায় সম্পূর্ণ ভর কোথায় থাকে? ইলেকট্রনে নিউক্লিয়াসে কক্ষপথে পরমাণুর ফাঁকা স্থানে", "published", null, null, 2L, 17L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 1m, 3L, "q_pMcABsRWH4", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "আয়রনের ( z = 26 ) ভূমি অবস্থার ইলেকট্রন বিন্যাস কোনটি? [ text ar ] ,3d 6 ,4s 2 [ text ar ] ,3d 8 [ text ar ] ,3d 5 ,4s 1 [ text ar ] ,4s 2 ,4p 6", "published", null, null, 2L, 19L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 3L, "q_UXuBhDah3c", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোয়ান্টাম সংখ্যা সম্পর্কে নিচের তথ্যগুলো লক্ষ করো— নিচের কোনটি সঠিক? প্রধান কোয়ান্টাম সংখ্যা শক্তিস্তর নির্দেশ করে l = 1 হলে অরবিটালটি p অরবিটাল একটি অরবিটালে সর্বোচ্চ তিনটি ইলেকট্রন থাকতে পারে i ও ii i ও iii ii ও iii i, ii ও iii", "published", null, null, 2L, 18L, "mcq_statement", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_9u8qjSWwFP", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "দ্রাব্যতা গুণফল কাকে বলে?", "published", null, null, 2L, 20L, "knowledge", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22L, null, 24L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 3L, "q_cMPtF9zbFD", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "পর্যায় সারণির একই পর্যায়ে বাম থেকে ডানে গেলে মৌলের পরমাণুর আকার— বাড়ে কমে অপরিবর্তিত থাকে প্রথমে বাড়ে, পরে কমে", "published", null, null, 2L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_5fbrC2SGa9", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "begin vmatrix 2 & 3 1 & 4 end vmatrix নির্ণায়কের মান কত? 5 11 -5 10", "published", null, null, 3L, 24L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_wh7zfkXHAy", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "যে বর্গ ম্যাট্রিক্সের মুখ্য কর্ণের সব ভুক্তি 1 এবং বাকি সব ভুক্তি 0, তাকে কী বলে? শূন্য ম্যাট্রিক্স একক ম্যাট্রিক্স সারি ম্যাট্রিক্স কলাম ম্যাট্রিক্স", "published", null, null, 3L, 22L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 5L, "q_d9P3UauaQb", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "a একটি 2 times 3 এবং b একটি 3 times 4 ক্রমের ম্যাট্রিক্স হলে ab এর ক্রম কত? 2 times 4 3 times 3 4 times 2 গুণ করা সম্ভব নয়", "published", null, null, 3L, 23L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 26L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 4m, 5L, "q_vUiB3Btjbt", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "a = begin pmatrix 2 & 1 5 & 3 end pmatrix হলে a -1 নির্ণয় করো।", "published", null, null, 3L, 25L, "written", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 27L, null, 34L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_Ec5apYXZni", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "(1, 2) ও (3, 6) বিন্দুগামী সরলরেখার ঢাল কত? 1 2 frac 1 2 4", "published", null, null, 3L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 28L, null, 52L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 7L, "q_k8mLFPt9xQ", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোষের ‘শক্তিঘর’ বলা হয় কোন অঙ্গাণুকে? রাইবোজোম মাইটোকন্ড্রিয়া গলগি বস্তু লাইসোজোম", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 29L, null, 52L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 7L, "q_ceVAG62eqU", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোন অঙ্গাণুটি উদ্ভিদকোষে থাকে কিন্তু প্রাণিকোষে থাকে না? ক্লোরোপ্লাস্ট মাইটোকন্ড্রিয়া রাইবোজোম নিউক্লিয়াস", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 30L, null, 53L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 7L, "q_ghp2kWQx5b", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "মাইটোসিস বিভাজনের কোন ধাপে ক্রোমোসোমগুলো কোষের বিষুবীয় অঞ্চলে সারিবদ্ধ হয়? প্রোফেজ মেটাফেজ অ্যানাফেজ টেলোফেজ", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 31L, null, 53L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 2m, 7L, "q_9AfG7KPHNx", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "মিয়োসিসকে হ্রাসমূলক বিভাজন বলা হয় কেন?", "published", null, null, 4L, null, "comprehension", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 32L, null, 78L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 13L, "q_9Q2uqHUeTT", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "দশমিক সংখ্যা 10 এর বাইনারি রূপ কোনটি? 1010 1100 1001 0110", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 33L, null, 78L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 13L, "q_ci2S5nWDJP", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোন লজিক গেটের আউটপুট তখনই 1 হয়, যখন সবগুলো ইনপুট 1 হয়? অর গেট অ্যান্ড গেট নট গেট নর গেট", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 34L, null, 77L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 13L, "q_vuwS5ztMGt", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোন নেটওয়ার্ক টপোলজিতে সবগুলো কম্পিউটার একটি কেন্দ্রীয় ডিভাইসের সঙ্গে যুক্ত থাকে? বাস রিং স্টার মেশ", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 35L, null, 76L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 13L, "q_NXDjTC8Wg8", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "বিশ্বগ্রাম কী?", "published", null, null, 7L, null, "knowledge", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "source_papers",
                columns: new[] { "id", "admission_unit_id", "created_at", "deleted_at", "duration_min", "filter", "institution_id", "is_free", "is_published", "kind", "paper_id", "public_id", "session_label", "subject_id", "title_bn", "total_marks", "updated_at", "year" },
                values: new object[,]
                {
                    { 6L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 25, "board", 22L, true, true, "board_mcq", 3L, "sp_vm8cmZtuE", null, 2L, "রাজশাহী বোর্ড ২০২৫ · রসায়ন ১ম পত্র", 25m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 },
                    { 7L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 25, "board", 23L, true, true, "board_mcq", 5L, "sp_PWjPceJpd", null, 3L, "চট্টগ্রাম বোর্ড ২০২৬ · উচ্চতর গণিত ১ম পত্র", 25m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2026 },
                    { 8L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 25, "madrasa", 30L, true, true, "board_mcq", 7L, "sp_T2X5UVAmr", null, 4L, "মাদ্রাসা বোর্ড (আলিম) ২০২৫ · জীববিজ্ঞান ১ম পত্র", 25m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 },
                    { 9L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 60, null, 3L, true, true, "admission_mcq", null, "sp_x4kwBwBrK", "24-25", null, "মেডিকেল ভর্তি পরীক্ষা ২০২৪-২৫", 100m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 },
                    { 10L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 45, null, 2L, true, true, "admission_mcq", null, "sp_UhzMed7az", "24-25", null, "ঢাবি ক ইউনিট ২০২৪-২৫", 60m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 },
                    { 11L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 60, null, 5L, true, true, "admission_mcq", null, "sp_Qkae2eVjU", "24-25", null, "চুকুরুয়েট গুচ্ছ ২০২৪-২৫", 100m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "explanations",
                columns: new[] { "id", "ai_model", "author_type", "body_md", "cq_part", "created_at", "question_id", "reviewed_at", "reviewed_by", "status", "updated_at" },
                values: new object[,]
                {
                    { 11L, null, "teacher", "সুষম ত্বরণে $v = u + at = 0 + 2 \\times 5 = 10\\,\\text{m s}^{-1}$। সঠিক উত্তর: **(ক)**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 14L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, null, "teacher", "অনুভূমিক পাল্লা $R = \\frac{u^2 \\sin 2\\theta}{g}$। $\\sin 2\\theta$ এর সর্বোচ্চ মান ১, যখন $2\\theta = 90^\\circ$, অর্থাৎ $\\theta = 45^\\circ$। সঠিক উত্তর: **(খ) ৪৫°**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 15L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, null, "teacher", "সুষম বৃত্তাকার গতিতে দ্রুতির মান একই থাকে, কিন্তু প্রতি মুহূর্তে দিক বদলায়, তাই বেগ, ত্বরণ ও ভরবেগ বদলায়। সঠিক উত্তর: **(গ) দ্রুতি**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 16L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14L, null, "teacher", "স্থির অবস্থা থেকে পড়লে $u = 0$, তাই $h = \\frac{1}{2} g t^2 = 4.9 \\times 16 = 78.4\\,\\text{m}$।", "ga", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 17L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15L, null, "teacher", "$n$-তম সেকেন্ডে অতিক্রান্ত দূরত্ব $s_n = u + \\frac{g}{2}(2n - 1)$। $u = 0$ হলে $s_1 = 4.9\\,\\text{m}$ এবং $s_4 = 4.9 \\times 7 = 34.3\\,\\text{m}$। অনুপাত $s_4 : s_1 = 7 : 1$।", "gha", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 17L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16L, null, "teacher", "রাদারফোর্ডের আলফা কণা বিচ্ছুরণ পরীক্ষায় দেখা যায় পরমাণুর ধনাত্মক চার্জ ও প্রায় সব ভর খুব ছোট একটি কেন্দ্রে, অর্থাৎ নিউক্লিয়াসে থাকে। সঠিক উত্তর: **(খ)**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 18L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17L, null, "teacher", "আউফবাউ নীতি অনুসারে $4s$ অরবিটাল $3d$ এর আগে পূর্ণ হয়: $1s^2\\,2s^2\\,2p^6\\,3s^2\\,3p^6\\,4s^2\\,3d^6$, অর্থাৎ $[\\text{Ar}]\\,3d^6\\,4s^2$। সঠিক উত্তর: **(ক)**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 19L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18L, null, "teacher", "(i) ও (ii) সঠিক। পাউলির বর্জন নীতি অনুসারে একটি অরবিটালে বিপরীত স্পিনের সর্বোচ্চ দুটি ইলেকট্রন থাকে, তাই (iii) ভুল। সঠিক উত্তর: **(ক) i ও ii**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 20L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19L, null, "teacher", "$\\begin{vmatrix} a & b \\\\ c & d \\end{vmatrix} = ad - bc = 2 \\times 4 - 3 \\times 1 = 5$। সঠিক উত্তর: **(ক)**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20L, null, "teacher", "$m \\times n$ ও $n \\times p$ ক্রমের ম্যাট্রিক্সের গুণফলের ক্রম $m \\times p$। তাই $AB$ এর ক্রম $2 \\times 4$।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 25L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21L, null, "teacher", "ঢাল $m = \\frac{y_2 - y_1}{x_2 - x_1} = \\frac{6 - 2}{3 - 1} = 2$। সঠিক উত্তর: **(খ)**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 27L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22L, null, "teacher", "মাইটোকন্ড্রিয়ায় কোষীয় শ্বসনের মাধ্যমে এটিপি তৈরি হয়, যা কোষের কাজের শক্তি জোগায়। তাই একে কোষের শক্তিঘর বলে।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 28L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23L, null, "teacher", "মেটাফেজ ধাপে স্পিন্ডল তন্তুর সঙ্গে যুক্ত হয়ে ক্রোমোসোমগুলো বিষুবীয় অঞ্চলে সারিবদ্ধ হয়, এ সময় ক্রোমোসোম সবচেয়ে স্পষ্ট দেখা যায়।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 30L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24L, null, "teacher", "১০ কে বারবার ২ দিয়ে ভাগ করে ভাগশেষগুলো নিচ থেকে উপরে লিখলে পাওয়া যায় $1010$। যাচাই: $8 + 0 + 2 + 0 = 10$।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25L, null, "teacher", "স্টার টপোলজিতে প্রতিটি কম্পিউটার একটি হাব বা সুইচের সঙ্গে আলাদাভাবে যুক্ত থাকে। একটি সংযোগ নষ্ট হলে বাকিগুলো চালু থাকে।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 34L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_standard_tags",
                columns: new[] { "id", "created_at", "question_id", "standard_id", "updated_at" },
                values: new object[,]
                {
                    { 17L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 14L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 14L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 15L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 15L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 15L, 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 16L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 16L, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 17L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 18L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 26L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 18L, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 27L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 19L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 28L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 19L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 29L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 20L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 30L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 21L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 31L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 22L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 22L, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 33L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 23L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 34L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 23L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 35L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 24L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 36L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 25L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 37L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 25L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 38L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 25L, 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 39L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 26L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 40L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 27L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 41L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 27L, 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 42L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 28L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 43L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 28L, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 44L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 29L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 45L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 29L, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 46L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 30L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 47L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 30L, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 48L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 31L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 49L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 32L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 50L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 32L, 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 51L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 33L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 52L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 34L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 53L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 35L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_versions",
                columns: new[] { "id", "body_json", "created_at", "created_by", "question_id", "updated_at", "version_no" },
                values: new object[,]
                {
                    { 15L, "{\"body\":\"\\u09B8\\u09CD\\u09A5\\u09BF\\u09B0 \\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE \\u09A5\\u09C7\\u0995\\u09C7 \\u098F\\u0995\\u099F\\u09BF \\u0997\\u09BE\\u09A1\\u09BC\\u09BF $2\\\\,\\\\text{m s}^{-2}$ \\u09B8\\u09C1\\u09B7\\u09AE \\u09A4\\u09CD\\u09AC\\u09B0\\u09A3\\u09C7 \\u099A\\u09B2\\u09A4\\u09C7 \\u09B6\\u09C1\\u09B0\\u09C1 \\u0995\\u09B0\\u09B2\\u0964 \\u09EB \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1 \\u09AA\\u09B0 \\u0997\\u09BE\\u09A1\\u09BC\\u09BF\\u099F\\u09BF\\u09B0 \\u09AC\\u09C7\\u0997 \\u0995\\u09A4 \\u09B9\\u09AC\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"$10\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$5\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$2.5\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$25\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 14L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 16L, "{\"body\":\"\\u098F\\u0995\\u0987 \\u09A6\\u09CD\\u09B0\\u09C1\\u09A4\\u09BF\\u09A4\\u09C7 \\u09A8\\u09BF\\u0995\\u09CD\\u09B7\\u09C7\\u09AA \\u0995\\u09B0\\u09B2\\u09C7 \\u0995\\u09CB\\u09A8 \\u0995\\u09CB\\u09A3\\u09C7 \\u09A8\\u09BF\\u0995\\u09CD\\u09B7\\u09BF\\u09AA\\u09CD\\u09A4 \\u09AA\\u09CD\\u09B0\\u0995\\u09CD\\u09B7\\u09C7\\u09AA\\u0995\\u09C7\\u09B0 \\u0985\\u09A8\\u09C1\\u09AD\\u09C2\\u09AE\\u09BF\\u0995 \\u09AA\\u09BE\\u09B2\\u09CD\\u09B2\\u09BE \\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09E9\\u09E6\\u00B0\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09EA\\u09EB\\u00B0\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09EC\\u09E6\\u00B0\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09EF\\u09E6\\u00B0\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 15L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 17L, "{\"body\":\"\\u09B8\\u09C1\\u09B7\\u09AE \\u09AC\\u09C3\\u09A4\\u09CD\\u09A4\\u09BE\\u0995\\u09BE\\u09B0 \\u0997\\u09A4\\u09BF\\u09A4\\u09C7 \\u099A\\u09B2\\u09AE\\u09BE\\u09A8 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u0995\\u09CB\\u09A8 \\u09B0\\u09BE\\u09B6\\u09BF\\u099F\\u09BF \\u09A7\\u09CD\\u09B0\\u09C1\\u09AC \\u09A5\\u09BE\\u0995\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AC\\u09C7\\u0997\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09A4\\u09CD\\u09AC\\u09B0\\u09A3\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09A6\\u09CD\\u09B0\\u09C1\\u09A4\\u09BF\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09AD\\u09B0\\u09AC\\u09C7\\u0997\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 16L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 18L, "{\"body\":\"\\u098F\\u0995\\u099F\\u09BF \\u099F\\u09BE\\u0993\\u09AF\\u09BC\\u09BE\\u09B0\\u09C7\\u09B0 \\u099A\\u09C2\\u09A1\\u09BC\\u09BE \\u09A5\\u09C7\\u0995\\u09C7 \\u098F\\u0995\\u099F\\u09BF \\u09AA\\u09BE\\u09A5\\u09B0 \\u099B\\u09C7\\u09A1\\u09BC\\u09C7 \\u09A6\\u09C7\\u0993\\u09AF\\u09BC\\u09BE \\u09B9\\u09B2\\u09CB\\u0964 \\u09AA\\u09BE\\u09A5\\u09B0\\u099F\\u09BF \\u09EA \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\\u09C7 \\u09AE\\u09BE\\u099F\\u09BF\\u09A4\\u09C7 \\u09AA\\u09CC\\u0981\\u099B\\u09BE\\u09AF\\u09BC\\u0964 ($g = 9.8\\\\,\\\\text{m s}^{-2}$)\",\"options\":[],\"statements\":[],\"cqParts\":[{\"part\":\"ka\",\"kind\":\"knowledge\",\"marks\":1,\"body\":\"\\u09AE\\u09C1\\u0995\\u09CD\\u09A4\\u09AD\\u09BE\\u09AC\\u09C7 \\u09AA\\u09A1\\u09BC\\u09A8\\u09CD\\u09A4 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1 \\u0995\\u09BE\\u0995\\u09C7 \\u09AC\\u09B2\\u09C7?\",\"answer\":\"\\u09AC\\u09BE\\u09A7\\u09BE\\u09B9\\u09C0\\u09A8\\u09AD\\u09BE\\u09AC\\u09C7 \\u09B6\\u09C1\\u09A7\\u09C1 \\u0985\\u09AD\\u09BF\\u0995\\u09B0\\u09CD\\u09B7\\u09C7\\u09B0 \\u099F\\u09BE\\u09A8\\u09C7 \\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u09A6\\u09BF\\u0995\\u09C7 \\u09AA\\u09A1\\u09BC\\u09BE \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u0995\\u09C7 \\u09AE\\u09C1\\u0995\\u09CD\\u09A4\\u09AD\\u09BE\\u09AC\\u09C7 \\u09AA\\u09A1\\u09BC\\u09A8\\u09CD\\u09A4 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1 \\u09AC\\u09B2\\u09C7\\u0964\"},{\"part\":\"kha\",\"kind\":\"comprehension\",\"marks\":2,\"body\":\"\\u09AC\\u09BE\\u09AF\\u09BC\\u09C1\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09B8\\u09CD\\u09A5\\u09BE\\u09A8\\u09C7 \\u09AD\\u09BE\\u09B0\\u09C0 \\u0993 \\u09B9\\u09BE\\u09B2\\u0995\\u09BE \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1 \\u098F\\u0995\\u09B8\\u09BE\\u09A5\\u09C7 \\u09AA\\u09A1\\u09BC\\u09C7 \\u0995\\u09C7\\u09A8? \\u09AC\\u09CD\\u09AF\\u09BE\\u0996\\u09CD\\u09AF\\u09BE \\u0995\\u09B0\\u09CB\\u0964\",\"answer\":\"\\u09AA\\u09A1\\u09BC\\u09A8\\u09CD\\u09A4 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u09A4\\u09CD\\u09AC\\u09B0\\u09A3 $g$ \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u09AD\\u09B0\\u09C7\\u09B0 \\u0989\\u09AA\\u09B0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09AD\\u09B0 \\u0995\\u09B0\\u09C7 \\u09A8\\u09BE\\u0964 \\u09AC\\u09BE\\u09AF\\u09BC\\u09C1\\u09B0 \\u09AC\\u09BE\\u09A7\\u09BE \\u09A8\\u09BE \\u09A5\\u09BE\\u0995\\u09B2\\u09C7 \\u09B8\\u09AC \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u09A4\\u09CD\\u09AC\\u09B0\\u09A3 \\u09B8\\u09AE\\u09BE\\u09A8, \\u09A4\\u09BE\\u0987 \\u098F\\u0995\\u0987 \\u0989\\u099A\\u09CD\\u099A\\u09A4\\u09BE \\u09A5\\u09C7\\u0995\\u09C7 \\u099B\\u09BE\\u09A1\\u09BC\\u09B2\\u09C7 \\u098F\\u0995\\u09B8\\u09BE\\u09A5\\u09C7 \\u09AE\\u09BE\\u099F\\u09BF\\u09A4\\u09C7 \\u09AA\\u09A1\\u09BC\\u09C7\\u0964\"},{\"part\":\"ga\",\"kind\":\"application\",\"marks\":3,\"body\":\"\\u099F\\u09BE\\u0993\\u09AF\\u09BC\\u09BE\\u09B0\\u09C7\\u09B0 \\u0989\\u099A\\u09CD\\u099A\\u09A4\\u09BE \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09AF\\u09BC \\u0995\\u09B0\\u09CB\\u0964\",\"answer\":\"$h = \\\\frac{1}{2} g t^2 = \\\\frac{1}{2} \\\\times 9.8 \\\\times 4^2 = 78.4\\\\,\\\\text{m}$\\u0964\"},{\"part\":\"gha\",\"kind\":\"higher\",\"marks\":4,\"body\":\"\\u09B6\\u09C7\\u09B7 \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\\u09C7 \\u09AA\\u09BE\\u09A5\\u09B0\\u099F\\u09BF \\u09AF\\u09C7 \\u09A6\\u09C2\\u09B0\\u09A4\\u09CD\\u09AC \\u0985\\u09A4\\u09BF\\u0995\\u09CD\\u09B0\\u09AE \\u0995\\u09B0\\u09C7, \\u09A4\\u09BE \\u09AA\\u09CD\\u09B0\\u09A5\\u09AE \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\\u09C7\\u09B0 \\u09A6\\u09C2\\u09B0\\u09A4\\u09CD\\u09AC\\u09C7\\u09B0 \\u0995\\u09A4 \\u0997\\u09C1\\u09A3? \\u09AC\\u09BF\\u09B6\\u09CD\\u09B2\\u09C7\\u09B7\\u09A3 \\u0995\\u09B0\\u09CB\\u0964\",\"answer\":\"$n$-\\u09A4\\u09AE \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\\u09C7 \\u09A6\\u09C2\\u09B0\\u09A4\\u09CD\\u09AC $s_n = \\\\frac{g}{2}(2n - 1)$\\u0964 \\u09AA\\u09CD\\u09B0\\u09A5\\u09AE \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\\u09C7 $s_1 = 4.9\\\\,\\\\text{m}$, \\u099A\\u09A4\\u09C1\\u09B0\\u09CD\\u09A5 \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\\u09C7 $s_4 = 4.9 \\\\times 7 = 34.3\\\\,\\\\text{m}$\\u0964 \\u09A4\\u09BE\\u0987 \\u09B6\\u09C7\\u09B7 \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\\u09C7\\u09B0 \\u09A6\\u09C2\\u09B0\\u09A4\\u09CD\\u09AC \\u09AA\\u09CD\\u09B0\\u09A5\\u09AE \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\\u09C7\\u09B0 \\u09ED \\u0997\\u09C1\\u09A3\\u0964\"}],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 17L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 19L, "{\"body\":\"\\u09B0\\u09BE\\u09A6\\u09BE\\u09B0\\u09AB\\u09CB\\u09B0\\u09CD\\u09A1\\u09C7\\u09B0 \\u09AA\\u09B0\\u09AE\\u09BE\\u09A3\\u09C1 \\u09AE\\u09A1\\u09C7\\u09B2 \\u0985\\u09A8\\u09C1\\u09B8\\u09BE\\u09B0\\u09C7 \\u09AA\\u09B0\\u09AE\\u09BE\\u09A3\\u09C1\\u09B0 \\u09AA\\u09CD\\u09B0\\u09BE\\u09AF\\u09BC \\u09B8\\u09AE\\u09CD\\u09AA\\u09C2\\u09B0\\u09CD\\u09A3 \\u09AD\\u09B0 \\u0995\\u09CB\\u09A5\\u09BE\\u09AF\\u09BC \\u09A5\\u09BE\\u0995\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u0987\\u09B2\\u09C7\\u0995\\u099F\\u09CD\\u09B0\\u09A8\\u09C7\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09A8\\u09BF\\u0989\\u0995\\u09CD\\u09B2\\u09BF\\u09AF\\u09BC\\u09BE\\u09B8\\u09C7\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0995\\u0995\\u09CD\\u09B7\\u09AA\\u09A5\\u09C7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AA\\u09B0\\u09AE\\u09BE\\u09A3\\u09C1\\u09B0 \\u09AB\\u09BE\\u0981\\u0995\\u09BE \\u09B8\\u09CD\\u09A5\\u09BE\\u09A8\\u09C7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 18L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 20L, "{\"body\":\"\\u0986\\u09AF\\u09BC\\u09B0\\u09A8\\u09C7\\u09B0 ($Z = 26$) \\u09AD\\u09C2\\u09AE\\u09BF \\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE\\u09B0 \\u0987\\u09B2\\u09C7\\u0995\\u099F\\u09CD\\u09B0\\u09A8 \\u09AC\\u09BF\\u09A8\\u09CD\\u09AF\\u09BE\\u09B8 \\u0995\\u09CB\\u09A8\\u099F\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"$[\\\\text{Ar}]\\\\,3d^6\\\\,4s^2$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$[\\\\text{Ar}]\\\\,3d^8$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$[\\\\text{Ar}]\\\\,3d^5\\\\,4s^1$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$[\\\\text{Ar}]\\\\,4s^2\\\\,4p^6$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 19L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 21L, "{\"body\":\"\\u0995\\u09CB\\u09AF\\u09BC\\u09BE\\u09A8\\u09CD\\u099F\\u09BE\\u09AE \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE \\u09B8\\u09AE\\u09CD\\u09AA\\u09B0\\u09CD\\u0995\\u09C7 \\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u09A4\\u09A5\\u09CD\\u09AF\\u0997\\u09C1\\u09B2\\u09CB \\u09B2\\u0995\\u09CD\\u09B7 \\u0995\\u09B0\\u09CB\\u2014\\n\\n\\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8\\u099F\\u09BF \\u09B8\\u09A0\\u09BF\\u0995?\",\"options\":[{\"label\":\"ka\",\"body\":\"i \\u0993 ii\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"i \\u0993 iii\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"ii \\u0993 iii\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"i, ii \\u0993 iii\",\"isCorrect\":false}],\"statements\":[{\"numeral\":\"i\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09A7\\u09BE\\u09A8 \\u0995\\u09CB\\u09AF\\u09BC\\u09BE\\u09A8\\u09CD\\u099F\\u09BE\\u09AE \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE \\u09B6\\u0995\\u09CD\\u09A4\\u09BF\\u09B8\\u09CD\\u09A4\\u09B0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09A6\\u09C7\\u09B6 \\u0995\\u09B0\\u09C7\"},{\"numeral\":\"ii\",\"body\":\"$l = 1$ \\u09B9\\u09B2\\u09C7 \\u0985\\u09B0\\u09AC\\u09BF\\u099F\\u09BE\\u09B2\\u099F\\u09BF $p$ \\u0985\\u09B0\\u09AC\\u09BF\\u099F\\u09BE\\u09B2\"},{\"numeral\":\"iii\",\"body\":\"\\u098F\\u0995\\u099F\\u09BF \\u0985\\u09B0\\u09AC\\u09BF\\u099F\\u09BE\\u09B2\\u09C7 \\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u09A4\\u09BF\\u09A8\\u099F\\u09BF \\u0987\\u09B2\\u09C7\\u0995\\u099F\\u09CD\\u09B0\\u09A8 \\u09A5\\u09BE\\u0995\\u09A4\\u09C7 \\u09AA\\u09BE\\u09B0\\u09C7\"}],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 20L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 22L, "{\"body\":\"\\u09A6\\u09CD\\u09B0\\u09BE\\u09AC\\u09CD\\u09AF\\u09A4\\u09BE \\u0997\\u09C1\\u09A3\\u09AB\\u09B2 \\u0995\\u09BE\\u0995\\u09C7 \\u09AC\\u09B2\\u09C7?\",\"options\":[],\"statements\":[],\"cqParts\":[],\"answer\":\"\\u09A8\\u09BF\\u09B0\\u09CD\\u09A6\\u09BF\\u09B7\\u09CD\\u099F \\u09A4\\u09BE\\u09AA\\u09AE\\u09BE\\u09A4\\u09CD\\u09B0\\u09BE\\u09AF\\u09BC \\u0995\\u09CB\\u09A8\\u09CB \\u09B8\\u09CD\\u09AC\\u09B2\\u09CD\\u09AA \\u09A6\\u09CD\\u09B0\\u09AC\\u09A3\\u09C0\\u09AF\\u09BC \\u09B2\\u09AC\\u09A3\\u09C7\\u09B0 \\u09B8\\u09AE\\u09CD\\u09AA\\u09C3\\u0995\\u09CD\\u09A4 \\u09A6\\u09CD\\u09B0\\u09AC\\u09A3\\u09C7 \\u09A4\\u09BE\\u09B0 \\u0986\\u09AF\\u09BC\\u09A8\\u0997\\u09C1\\u09B2\\u09CB\\u09B0 \\u0998\\u09A8\\u09AE\\u09BE\\u09A4\\u09CD\\u09B0\\u09BE\\u09B0 \\u0997\\u09C1\\u09A3\\u09AB\\u09B2\\u0995\\u09C7 (\\u09AF\\u09A5\\u09BE\\u09AF\\u09A5 \\u0998\\u09BE\\u09A4\\u09B8\\u09B9) \\u0990 \\u09B2\\u09AC\\u09A3\\u09C7\\u09B0 \\u09A6\\u09CD\\u09B0\\u09BE\\u09AC\\u09CD\\u09AF\\u09A4\\u09BE \\u0997\\u09C1\\u09A3\\u09AB\\u09B2 \\u09AC\\u09B2\\u09C7\\u0964\"}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 21L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 23L, "{\"body\":\"\\u09AA\\u09B0\\u09CD\\u09AF\\u09BE\\u09AF\\u09BC \\u09B8\\u09BE\\u09B0\\u09A3\\u09BF\\u09B0 \\u098F\\u0995\\u0987 \\u09AA\\u09B0\\u09CD\\u09AF\\u09BE\\u09AF\\u09BC\\u09C7 \\u09AC\\u09BE\\u09AE \\u09A5\\u09C7\\u0995\\u09C7 \\u09A1\\u09BE\\u09A8\\u09C7 \\u0997\\u09C7\\u09B2\\u09C7 \\u09AE\\u09CC\\u09B2\\u09C7\\u09B0 \\u09AA\\u09B0\\u09AE\\u09BE\\u09A3\\u09C1\\u09B0 \\u0986\\u0995\\u09BE\\u09B0\\u2014\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AC\\u09BE\\u09A1\\u09BC\\u09C7\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u0995\\u09AE\\u09C7\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0985\\u09AA\\u09B0\\u09BF\\u09AC\\u09B0\\u09CD\\u09A4\\u09BF\\u09A4 \\u09A5\\u09BE\\u0995\\u09C7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09A5\\u09AE\\u09C7 \\u09AC\\u09BE\\u09A1\\u09BC\\u09C7, \\u09AA\\u09B0\\u09C7 \\u0995\\u09AE\\u09C7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 22L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 24L, "{\"body\":\"$\\\\begin{vmatrix} 2 \\u0026 3 \\\\\\\\ 1 \\u0026 4 \\\\end{vmatrix}$ \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09BE\\u09AF\\u09BC\\u0995\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$5$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$11$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$-5$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$10$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 25L, "{\"body\":\"\\u09AF\\u09C7 \\u09AC\\u09B0\\u09CD\\u0997 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\\u09C7\\u09B0 \\u09AE\\u09C1\\u0996\\u09CD\\u09AF \\u0995\\u09B0\\u09CD\\u09A3\\u09C7\\u09B0 \\u09B8\\u09AC \\u09AD\\u09C1\\u0995\\u09CD\\u09A4\\u09BF \\u09E7 \\u098F\\u09AC\\u0982 \\u09AC\\u09BE\\u0995\\u09BF \\u09B8\\u09AC \\u09AD\\u09C1\\u0995\\u09CD\\u09A4\\u09BF \\u09E6, \\u09A4\\u09BE\\u0995\\u09C7 \\u0995\\u09C0 \\u09AC\\u09B2\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u098F\\u0995\\u0995 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09BE\\u09B0\\u09BF \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0995\\u09B2\\u09BE\\u09AE \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 24L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 26L, "{\"body\":\"$A$ \\u098F\\u0995\\u099F\\u09BF $2 \\\\times 3$ \\u098F\\u09AC\\u0982 $B$ \\u098F\\u0995\\u099F\\u09BF $3 \\\\times 4$ \\u0995\\u09CD\\u09B0\\u09AE\\u09C7\\u09B0 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8 \\u09B9\\u09B2\\u09C7 $AB$ \\u098F\\u09B0 \\u0995\\u09CD\\u09B0\\u09AE \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$2 \\\\times 4$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$3 \\\\times 3$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$4 \\\\times 2$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0997\\u09C1\\u09A3 \\u0995\\u09B0\\u09BE \\u09B8\\u09AE\\u09CD\\u09AD\\u09AC \\u09A8\\u09AF\\u09BC\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 25L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 27L, "{\"body\":\"$A = \\\\begin{pmatrix} 2 \\u0026 1 \\\\\\\\ 5 \\u0026 3 \\\\end{pmatrix}$ \\u09B9\\u09B2\\u09C7 $A^{-1}$ \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09AF\\u09BC \\u0995\\u09B0\\u09CB\\u0964\",\"options\":[],\"statements\":[],\"cqParts\":[],\"answer\":\"$|A| = 2 \\\\times 3 - 1 \\\\times 5 = 1 \\\\neq 0$, \\u09A4\\u09BE\\u0987 $A^{-1}$ \\u0986\\u099B\\u09C7\\u0964 $A^{-1} = \\\\frac{1}{|A|}\\\\begin{pmatrix} 3 \\u0026 -1 \\\\\\\\ -5 \\u0026 2 \\\\end{pmatrix} = \\\\begin{pmatrix} 3 \\u0026 -1 \\\\\\\\ -5 \\u0026 2 \\\\end{pmatrix}$\\u0964\"}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 26L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 28L, "{\"body\":\"$(1, 2)$ \\u0993 $(3, 6)$ \\u09AC\\u09BF\\u09A8\\u09CD\\u09A6\\u09C1\\u0997\\u09BE\\u09AE\\u09C0 \\u09B8\\u09B0\\u09B2\\u09B0\\u09C7\\u0996\\u09BE\\u09B0 \\u09A2\\u09BE\\u09B2 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$1$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$2$\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$\\\\frac{1}{2}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$4$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 27L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 29L, "{\"body\":\"\\u0995\\u09CB\\u09B7\\u09C7\\u09B0 \\u2018\\u09B6\\u0995\\u09CD\\u09A4\\u09BF\\u0998\\u09B0\\u2019 \\u09AC\\u09B2\\u09BE \\u09B9\\u09AF\\u09BC \\u0995\\u09CB\\u09A8 \\u0985\\u0999\\u09CD\\u0997\\u09BE\\u09A3\\u09C1\\u0995\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B0\\u09BE\\u0987\\u09AC\\u09CB\\u099C\\u09CB\\u09AE\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09AE\\u09BE\\u0987\\u099F\\u09CB\\u0995\\u09A8\\u09CD\\u09A1\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC\\u09BE\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0997\\u09B2\\u0997\\u09BF \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09B2\\u09BE\\u0987\\u09B8\\u09CB\\u099C\\u09CB\\u09AE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 28L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 30L, "{\"body\":\"\\u0995\\u09CB\\u09A8 \\u0985\\u0999\\u09CD\\u0997\\u09BE\\u09A3\\u09C1\\u099F\\u09BF \\u0989\\u09A6\\u09CD\\u09AD\\u09BF\\u09A6\\u0995\\u09CB\\u09B7\\u09C7 \\u09A5\\u09BE\\u0995\\u09C7 \\u0995\\u09BF\\u09A8\\u09CD\\u09A4\\u09C1 \\u09AA\\u09CD\\u09B0\\u09BE\\u09A3\\u09BF\\u0995\\u09CB\\u09B7\\u09C7 \\u09A5\\u09BE\\u0995\\u09C7 \\u09A8\\u09BE?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u0995\\u09CD\\u09B2\\u09CB\\u09B0\\u09CB\\u09AA\\u09CD\\u09B2\\u09BE\\u09B8\\u09CD\\u099F\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09AE\\u09BE\\u0987\\u099F\\u09CB\\u0995\\u09A8\\u09CD\\u09A1\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC\\u09BE\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B0\\u09BE\\u0987\\u09AC\\u09CB\\u099C\\u09CB\\u09AE\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09A8\\u09BF\\u0989\\u0995\\u09CD\\u09B2\\u09BF\\u09AF\\u09BC\\u09BE\\u09B8\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 29L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 31L, "{\"body\":\"\\u09AE\\u09BE\\u0987\\u099F\\u09CB\\u09B8\\u09BF\\u09B8 \\u09AC\\u09BF\\u09AD\\u09BE\\u099C\\u09A8\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8 \\u09A7\\u09BE\\u09AA\\u09C7 \\u0995\\u09CD\\u09B0\\u09CB\\u09AE\\u09CB\\u09B8\\u09CB\\u09AE\\u0997\\u09C1\\u09B2\\u09CB \\u0995\\u09CB\\u09B7\\u09C7\\u09B0 \\u09AC\\u09BF\\u09B7\\u09C1\\u09AC\\u09C0\\u09AF\\u09BC \\u0985\\u099E\\u09CD\\u099A\\u09B2\\u09C7 \\u09B8\\u09BE\\u09B0\\u09BF\\u09AC\\u09A6\\u09CD\\u09A7 \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09CB\\u09AB\\u09C7\\u099C\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09AE\\u09C7\\u099F\\u09BE\\u09AB\\u09C7\\u099C\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0985\\u09CD\\u09AF\\u09BE\\u09A8\\u09BE\\u09AB\\u09C7\\u099C\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u099F\\u09C7\\u09B2\\u09CB\\u09AB\\u09C7\\u099C\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 30L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 32L, "{\"body\":\"\\u09AE\\u09BF\\u09AF\\u09BC\\u09CB\\u09B8\\u09BF\\u09B8\\u0995\\u09C7 \\u09B9\\u09CD\\u09B0\\u09BE\\u09B8\\u09AE\\u09C2\\u09B2\\u0995 \\u09AC\\u09BF\\u09AD\\u09BE\\u099C\\u09A8 \\u09AC\\u09B2\\u09BE \\u09B9\\u09AF\\u09BC \\u0995\\u09C7\\u09A8?\",\"options\":[],\"statements\":[],\"cqParts\":[],\"answer\":\"\\u09AE\\u09BF\\u09AF\\u09BC\\u09CB\\u09B8\\u09BF\\u09B8\\u09C7 \\u098F\\u0995\\u099F\\u09BF \\u09AE\\u09BE\\u09A4\\u09C3\\u0995\\u09CB\\u09B7 \\u09A5\\u09C7\\u0995\\u09C7 \\u099A\\u09BE\\u09B0\\u099F\\u09BF \\u0985\\u09AA\\u09A4\\u09CD\\u09AF \\u0995\\u09CB\\u09B7 \\u09B9\\u09AF\\u09BC \\u098F\\u09AC\\u0982 \\u09AA\\u09CD\\u09B0\\u09A4\\u09BF\\u099F\\u09BF \\u0985\\u09AA\\u09A4\\u09CD\\u09AF \\u0995\\u09CB\\u09B7\\u09C7 \\u0995\\u09CD\\u09B0\\u09CB\\u09AE\\u09CB\\u09B8\\u09CB\\u09AE \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE \\u09AE\\u09BE\\u09A4\\u09C3\\u0995\\u09CB\\u09B7\\u09C7\\u09B0 \\u0985\\u09B0\\u09CD\\u09A7\\u09C7\\u0995 \\u09B9\\u09AF\\u09BC\\u09C7 \\u09AF\\u09BE\\u09AF\\u09BC\\u0964 \\u0995\\u09CD\\u09B0\\u09CB\\u09AE\\u09CB\\u09B8\\u09CB\\u09AE \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE \\u0995\\u09AE\\u09C7 \\u09AF\\u09BE\\u09AF\\u09BC \\u09AC\\u09B2\\u09C7 \\u098F\\u0995\\u09C7 \\u09B9\\u09CD\\u09B0\\u09BE\\u09B8\\u09AE\\u09C2\\u09B2\\u0995 \\u09AC\\u09BF\\u09AD\\u09BE\\u099C\\u09A8 \\u09AC\\u09B2\\u09C7\\u0964\"}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 31L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 33L, "{\"body\":\"\\u09A6\\u09B6\\u09AE\\u09BF\\u0995 \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE \\u09E7\\u09E6 \\u098F\\u09B0 \\u09AC\\u09BE\\u0987\\u09A8\\u09BE\\u09B0\\u09BF \\u09B0\\u09C2\\u09AA \\u0995\\u09CB\\u09A8\\u099F\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"$1010$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$1100$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$1001$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$0110$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 34L, "{\"body\":\"\\u0995\\u09CB\\u09A8 \\u09B2\\u099C\\u09BF\\u0995 \\u0997\\u09C7\\u099F\\u09C7\\u09B0 \\u0986\\u0989\\u099F\\u09AA\\u09C1\\u099F \\u09A4\\u0996\\u09A8\\u0987 \\u09E7 \\u09B9\\u09AF\\u09BC, \\u09AF\\u0996\\u09A8 \\u09B8\\u09AC\\u0997\\u09C1\\u09B2\\u09CB \\u0987\\u09A8\\u09AA\\u09C1\\u099F \\u09E7 \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u0985\\u09B0 \\u0997\\u09C7\\u099F\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u0985\\u09CD\\u09AF\\u09BE\\u09A8\\u09CD\\u09A1 \\u0997\\u09C7\\u099F\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09A8\\u099F \\u0997\\u09C7\\u099F\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09A8\\u09B0 \\u0997\\u09C7\\u099F\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 33L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 35L, "{\"body\":\"\\u0995\\u09CB\\u09A8 \\u09A8\\u09C7\\u099F\\u0993\\u09AF\\u09BC\\u09BE\\u09B0\\u09CD\\u0995 \\u099F\\u09AA\\u09CB\\u09B2\\u099C\\u09BF\\u09A4\\u09C7 \\u09B8\\u09AC\\u0997\\u09C1\\u09B2\\u09CB \\u0995\\u09AE\\u09CD\\u09AA\\u09BF\\u0989\\u099F\\u09BE\\u09B0 \\u098F\\u0995\\u099F\\u09BF \\u0995\\u09C7\\u09A8\\u09CD\\u09A6\\u09CD\\u09B0\\u09C0\\u09AF\\u09BC \\u09A1\\u09BF\\u09AD\\u09BE\\u0987\\u09B8\\u09C7\\u09B0 \\u09B8\\u0999\\u09CD\\u0997\\u09C7 \\u09AF\\u09C1\\u0995\\u09CD\\u09A4 \\u09A5\\u09BE\\u0995\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AC\\u09BE\\u09B8\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B0\\u09BF\\u0982\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09CD\\u099F\\u09BE\\u09B0\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09AE\\u09C7\\u09B6\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 34L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 36L, "{\"body\":\"\\u09AC\\u09BF\\u09B6\\u09CD\\u09AC\\u0997\\u09CD\\u09B0\\u09BE\\u09AE \\u0995\\u09C0?\",\"options\":[],\"statements\":[],\"cqParts\":[],\"answer\":\"\\u09A4\\u09A5\\u09CD\\u09AF \\u0993 \\u09AF\\u09CB\\u0997\\u09BE\\u09AF\\u09CB\\u0997 \\u09AA\\u09CD\\u09B0\\u09AF\\u09C1\\u0995\\u09CD\\u09A4\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A7\\u09CD\\u09AF\\u09AE\\u09C7 \\u09AA\\u09C3\\u09A5\\u09BF\\u09AC\\u09C0\\u09B0 \\u09AC\\u09BF\\u09AD\\u09BF\\u09A8\\u09CD\\u09A8 \\u09AA\\u09CD\\u09B0\\u09BE\\u09A8\\u09CD\\u09A4\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8\\u09C1\\u09B7 \\u09AF\\u0996\\u09A8 \\u098F\\u0995\\u099F\\u09BF \\u0997\\u09CD\\u09B0\\u09BE\\u09AE\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8\\u09C1\\u09B7\\u09C7\\u09B0 \\u09AE\\u09A4\\u09CB \\u09B8\\u09B9\\u099C\\u09C7 \\u09AF\\u09CB\\u0997\\u09BE\\u09AF\\u09CB\\u0997 \\u0993 \\u09A4\\u09A5\\u09CD\\u09AF \\u0986\\u09A6\\u09BE\\u09A8-\\u09AA\\u09CD\\u09B0\\u09A6\\u09BE\\u09A8 \\u0995\\u09B0\\u09A4\\u09C7 \\u09AA\\u09BE\\u09B0\\u09C7, \\u09B8\\u09C7\\u0987 \\u09A7\\u09BE\\u09B0\\u09A3\\u09BE\\u0995\\u09C7 \\u09AC\\u09BF\\u09B6\\u09CD\\u09AC\\u0997\\u09CD\\u09B0\\u09BE\\u09AE \\u09AC\\u09B2\\u09C7\\u0964\"}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 35L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "source_paper_questions",
                columns: new[] { "id", "created_at", "marks", "question_id", "question_no", "source_paper_id", "updated_at" },
                values: new object[,]
                {
                    { 11L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 11L, 1, 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 12L, 2, 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 18L, 3, 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 19L, 4, 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 20L, 5, 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 22L, 6, 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 23L, 1, 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 24L, 2, 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 25L, 3, 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 27L, 4, 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 28L, 1, 8L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 29L, 2, 8L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 30L, 3, 8L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 28L, 1, 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 29L, 2, 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 26L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 30L, 3, 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 27L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 18L, 4, 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 28L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 16L, 5, 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 29L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 22L, 6, 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 30L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 15L, 1, 10L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 31L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 25L, 2, 10L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 27L, 3, 10L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 33L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 32L, 4, 10L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 34L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 14L, 1, 11L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 35L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 15L, 2, 11L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 36L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 19L, 3, 11L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 37L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 23L, 4, 11L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "explanations",
                keyColumn: "id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 30L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 31L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 32L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 33L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 34L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 35L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 38L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 42L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 43L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 44L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 45L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 46L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 47L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 48L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 49L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 50L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 51L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 52L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 53L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 30L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 31L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 32L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 33L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 34L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 35L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 30L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 31L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 32L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 33L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 34L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 35L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_paper_questions",
                keyColumn: "id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 30L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 31L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 32L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 33L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 34L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 35L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_papers",
                keyColumn: "id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_papers",
                keyColumn: "id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_papers",
                keyColumn: "id",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_papers",
                keyColumn: "id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_papers",
                keyColumn: "id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "source_papers",
                keyColumn: "id",
                keyValue: 11L);
        }
    }
}
