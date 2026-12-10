using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Questions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MoreSampleMcqs : Migration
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
                    { 36L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_yqrSNn7dXj", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "নিচের কোনটি স্কেলার রাশি? বল সরণ কাজ বেগ", "published", null, null, 1L, 1L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 37L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_tr7Mcjrjea", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "নিচের রাশিগুলোর মধ্যে কোনটির মান ও দিক দুই-ই আছে? ভর তাপমাত্রা ত্বরণ শক্তি", "published", null, null, 1L, 1L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 38L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_uhYyk5RRGw", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "যে ভেক্টরের মান শূন্য, তাকে কী বলে? একক ভেক্টর শূন্য ভেক্টর সমরেখ ভেক্টর বিপরীত ভেক্টর", "published", null, null, 1L, 2L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 39L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_2zsJ4cEfFU", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "একক ভেক্টরের মান কত? 0 1 2 অসীম", "published", null, null, 1L, 2L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 40L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_iPwtuZYzdf", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "vec a cdot vec b = 0 হলে ভেক্টর দুটির মধ্যবর্তী কোণ কত? (ভেক্টর দুটি অশূন্য) 0° 45° 90° 180°", "published", null, null, 1L, 9L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 41L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_kZLab9tCYr", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "hat i cdot hat i এর মান কত? 0 1 hat k -1", "published", null, null, 1L, 9L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 42L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_45cRMPAFqj", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "hat i times hat j এর মান কোনটি? hat k - hat k 0 1", "published", null, null, 1L, 10L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 43L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_G3kFGCmJeA", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "দুটি সমান্তরাল ভেক্টরের ভেক্টর গুণফলের মান কত? সর্বোচ্চ শূন্য এক ভেক্টর দুটির মানের গুণফল", "published", null, null, 1L, 10L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 44L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_RarAk5Gwnc", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "3 , text n ও 4 , text n মানের দুটি বল পরস্পর লম্বভাবে ক্রিয়া করলে লব্ধির মান কত? 1 , text n 5 , text n 7 , text n 12 , text n", "published", null, null, 1L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 45L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_5BpCweWyFj", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "স্থির অবস্থা থেকে 2 , text m s -2 সুষম ত্বরণে চলা একটি গাড়ির 5 সেকেন্ড পর বেগ কত? 2.5 , text m s -1 7 , text m s -1 10 , text m s -1 25 , text m s -1", "published", null, null, 1L, 13L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 46L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_rJe6bgB63j", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "স্থির অবস্থা থেকে সুষম ত্বরণে চলমান বস্তুর বেগ-সময় লেখচিত্র কেমন হয়? সময় অক্ষের সমান্তরাল সরলরেখা মূলবিন্দুগামী হেলানো সরলরেখা পরাবৃত্ত বৃত্ত", "published", null, null, 1L, 13L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 47L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_szi75AB8hR", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "মুক্তভাবে পড়ন্ত বস্তুর ত্বরণ কোনটির উপর নির্ভর করে না? বস্তুর ভর ভূপৃষ্ঠ থেকে উচ্চতা স্থানের অক্ষাংশ পৃথিবীর ব্যাসার্ধ", "published", null, null, 1L, 14L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 48L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_j47mVisSd4", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "প্রক্ষেপকের সর্বোচ্চ উচ্চতায় এর উল্লম্ব বেগ কত? সর্বোচ্চ শূন্য আদিবেগের সমান g এর সমান", "published", null, null, 1L, 15L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 49L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_tCY3QVjgMM", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "r ব্যাসার্ধের বৃত্তপথে v দ্রুতিতে ঘূর্ণায়মান m ভরের বস্তুর কেন্দ্রমুখী বল কোনটি? frac mv 2 r mvr frac mv r 2 frac mr v 2", "published", null, null, 1L, 16L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 50L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_7n6A9mZBzV", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "নিউটনের গতির প্রথম সূত্র থেকে কোন ধারণা পাওয়া যায়? বলের পরিমাপ জড়তা ক্রিয়া-প্রতিক্রিয়া মহাকর্ষ", "published", null, null, 1L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 51L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 3L, "q_Vv8gagYrvk", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "বোর পরমাণু মডেল অনুসারে ইলেকট্রন কখন শক্তি বিকিরণ করে? স্থির কক্ষপথে ঘোরার সময় উচ্চ থেকে নিম্ন শক্তিস্তরে গেলে নিম্ন থেকে উচ্চ শক্তিস্তরে গেলে নিউক্লিয়াসের কাছে স্থির থাকলে", "published", null, null, 2L, 17L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 52L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_CczKwumh4L", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "n = 2 শক্তিস্তরে সর্বোচ্চ কয়টি ইলেকট্রন থাকতে পারে? 2 8 18 32", "published", null, null, 2L, 18L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 53L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 3L, "q_ecwjwysxy6", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "d উপস্তরের জন্য সহকারী কোয়ান্টাম সংখ্যা l এর মান কত? 0 1 2 3", "published", null, null, 2L, 18L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 54L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 3L, "q_qKk348uUR3", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "আউফবাও নীতি অনুসারে নিচের কোন অরবিটালটি আগে পূর্ণ হয়? 4s 3d 4p 5s", "published", null, null, 2L, 19L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 55L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 3L, "q_gRwK66tzEn", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "পটাশিয়ামের ( z = 19 ) ভূমি অবস্থার ইলেকট্রন বিন্যাস কোনটি? 1s 2 ,2s 2 ,2p 6 ,3s 2 ,3p 6 ,4s 1 1s 2 ,2s 2 ,2p 6 ,3s 2 ,3p 6 ,3d 1 1s 2 ,2s 2 ,2p 6 ,3s 2 ,3p 5 ,4s 2 1s 2 ,2s 2 ,2p 6 ,3s 2 ,3p 7", "published", null, null, 2L, 19L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 56L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_389Cq7FqY4", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "শিখা পরীক্ষায় পটাশিয়াম লবণ শিখাকে কোন রং দেয়? সোনালি হলুদ হালকা বেগুনি ইটের মতো লাল আপেল সবুজ", "published", null, null, 2L, 21L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 57L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 3L, "q_zuB46XQxsU", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোনো লবণের দ্রবণে আয়নিক গুণফল দ্রাব্যতা গুণফলের চেয়ে বেশি হলে কী ঘটে? অধঃক্ষেপ পড়ে লবণ আরও দ্রবীভূত হয় দ্রবণ অসম্পৃক্ত থাকে কোনো পরিবর্তন হয় না", "published", null, null, 2L, 20L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 58L, null, 24L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_xmbkda5vPW", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "পর্যায় সারণির একই পর্যায়ে বাম থেকে ডানে গেলে পরমাণুর আকার সাধারণত কী হয়? বাড়ে কমে অপরিবর্তিত থাকে প্রথমে বাড়ে পরে কমে", "published", null, null, 2L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 59L, null, 24L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_AEiDzuirum", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "নিচের কোন মৌলের তড়িৎ ঋণাত্মকতা সবচেয়ে বেশি? ফ্লোরিন অক্সিজেন ক্লোরিন নাইট্রোজেন", "published", null, null, 2L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 60L, null, 24L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_FqBrgwwEsV", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "আধুনিক পর্যায় সারণিতে মৌলগুলো কিসের ক্রমানুসারে সাজানো? পারমাণবিক ভর পারমাণবিক সংখ্যা নিউট্রন সংখ্যা যোজনী", "published", null, null, 2L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 61L, null, 24L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_mwj9cn6zM2", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "নিষ্ক্রিয় গ্যাসগুলো পর্যায় সারণির কোন গ্রুপে থাকে? গ্রুপ 1 গ্রুপ 2 গ্রুপ 17 গ্রুপ 18", "published", null, null, 2L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 62L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_gyXWBfnte4", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "যে বর্গ ম্যাট্রিক্সের মুখ্য কর্ণের সব ভুক্তি 1 এবং বাকি সব ভুক্তি 0, তাকে কী বলে? শূন্য ম্যাট্রিক্স একক ম্যাট্রিক্স প্রতিসম ম্যাট্রিক্স ত্রিভুজাকার ম্যাট্রিক্স", "published", null, null, 3L, 22L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 63L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_uwRkmBmJNK", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "2 times 3 ক্রমের ম্যাট্রিক্সে কয়টি ভুক্তি থাকে? 5 6 8 9", "published", null, null, 3L, 22L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 64L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 5L, "q_bNi4Zz9rbd", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "a একটি 2 times3 এবং b একটি 3 times4 ম্যাট্রিক্স হলে ab এর ক্রম কত? 2 times4 3 times3 4 times2 2 times3", "published", null, null, 3L, 23L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 65L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_ebHvH9pcKi", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "begin vmatrix 2 & 3 1 & 4 end vmatrix এর মান কত? 5 11 8 -5", "published", null, null, 3L, 24L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 66L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_zExzJfuG3F", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোনো নির্ণায়কের দুটি সারি অভিন্ন হলে এর মান কত? 1 শূন্য −1 সারি দুটির যোগফল", "published", null, null, 3L, 24L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 67L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 5L, "q_nSNiYGjLbL", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোন শর্তে একটি বর্গ ম্যাট্রিক্স a এর বিপরীত ম্যাট্রিক্স থাকে? a = 0 a neq 0 a প্রতিসম হলে a কর্ণ ম্যাট্রিক্স হলে", "published", null, null, 3L, 25L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 68L, null, 34L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_C9PbmFiBpF", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "y = 2x + 3 রেখার ঢাল কত? 2 3 frac 1 2 -2", "published", null, null, 3L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 69L, null, 34L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_ggcxCw5ejZ", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "(1, 2) ও (4, 6) বিন্দু দুটির মধ্যবর্তী দূরত্ব কত? 3 4 5 7", "published", null, null, 3L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 70L, null, 34L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_kC9KrtwRyi", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "পরস্পর লম্ব দুটি সরলরেখার ঢালের গুণফল কত? (কোনো রেখাই অক্ষের সমান্তরাল নয়) 0 1 -1 2", "published", null, null, 3L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 71L, null, 52L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 7L, "q_37iTxxqgKR", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোষের শক্তিঘর বলা হয় কোনটিকে? রাইবোজোম মাইটোকন্ড্রিয়া গলজি বস্তু লাইসোজোম", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 72L, null, 52L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 7L, "q_TTPbCFyvTa", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "প্রোটিন সংশ্লেষণ হয় কোন অঙ্গাণুতে? রাইবোজোম লাইসোজোম সেন্ট্রোসোম কোষগহ্বর", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 73L, null, 52L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 7L, "q_cKxVPkKu9M", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোন অঙ্গাণুকে আত্মঘাতী থলি বলা হয়? লাইসোজোম প্লাস্টিড নিউক্লিওলাস এন্ডোপ্লাজমিক জালিকা", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 74L, null, 52L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 7L, "q_PpGqW3Vh7y", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "উদ্ভিদকোষের কোষপ্রাচীর প্রধানত কী দিয়ে তৈরি? সেলুলোজ কাইটিন প্রোটিন লিপিড", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 75L, null, 53L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 7L, "q_e4FaW9DYBF", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "মিয়োসিস বিভাজনে একটি মাতৃকোষ থেকে কয়টি অপত্য কোষ সৃষ্টি হয়? 2 4 6 8", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 76L, null, 53L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 1m, 7L, "q_3htvmsb3E7", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "মিয়োসিস-1 এর প্রোফেজের কোন উপধাপে ক্রসিং ওভার ঘটে? লেপ্টোটিন জাইগোটিন প্যাকাইটিন ডিপ্লোটিন", "published", null, null, 4L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 77L, null, 78L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 13L, "q_kPzzGQwS9s", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "হেক্সাডেসিমেল সংখ্যা পদ্ধতির ভিত্তি কত? 2 8 10 16", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 78L, null, 78L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 13L, "q_5HvT7uQp7N", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "বাইনারি 1101 এর দশমিক মান কত? 11 12 13 14", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 79L, null, 78L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 13L, "q_qGPgTitmYz", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "অক্টাল সংখ্যা পদ্ধতিতে কোন অঙ্কটি নেই? 0 7 8 5", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 80L, null, 78L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 13L, "q_gB98RqW9qa", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "নট গেটের ইনপুট 1 হলে আউটপুট কত? 0 1 2 অনির্ধারিত", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 81L, null, 77L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 13L, "q_Cj9vu6CShr", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "ডেটা ট্রান্সমিশন স্পিড বা ব্যান্ডউইডথ সাধারণত কোন এককে মাপা হয়? বিট পার সেকেন্ড বাইট হার্জ মিটার ওয়াট", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 82L, null, 77L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 13L, "q_jUi3zC6e2V", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোন ট্রান্সমিশন মাধ্যমে আলোর পূর্ণ অভ্যন্তরীণ প্রতিফলন কাজে লাগানো হয়? টুইস্টেড পেয়ার ক্যাবল কো-এক্সিয়াল ক্যাবল অপটিক্যাল ফাইবার রেডিও ওয়েভ", "published", null, null, 7L, null, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_standard_tags",
                columns: new[] { "id", "created_at", "question_id", "standard_id", "updated_at" },
                values: new object[,]
                {
                    { 54L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 36L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 55L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 37L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 56L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 38L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 57L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 39L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 58L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 40L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 59L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 41L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 60L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 42L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 61L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 43L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 62L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 44L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 63L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 45L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 64L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 46L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 65L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 47L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 66L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 48L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 67L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 49L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 68L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 50L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 69L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 51L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 70L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 52L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 71L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 53L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 72L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 54L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 73L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 55L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 74L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 56L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 75L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 57L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 76L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 58L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 77L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 59L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 78L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 60L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 79L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 61L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 80L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 62L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 81L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 63L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 82L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 64L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 83L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 65L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 84L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 66L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 85L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 67L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 86L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 68L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 87L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 69L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 88L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 70L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 89L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 71L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 90L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 72L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 91L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 73L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 92L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 74L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 93L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 75L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 94L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 76L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 95L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 77L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 96L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 78L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 97L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 79L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 98L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 80L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 99L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 81L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 100L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 82L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_versions",
                columns: new[] { "id", "body_json", "created_at", "created_by", "question_id", "updated_at", "version_no" },
                values: new object[,]
                {
                    { 37L, "{\"body\":\"\\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8\\u099F\\u09BF \\u09B8\\u09CD\\u0995\\u09C7\\u09B2\\u09BE\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AC\\u09B2\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B8\\u09B0\\u09A3\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u0995\\u09BE\\u099C\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09AC\\u09C7\\u0997\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 36L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 38L, "{\"body\":\"\\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF\\u0997\\u09C1\\u09B2\\u09CB\\u09B0 \\u09AE\\u09A7\\u09CD\\u09AF\\u09C7 \\u0995\\u09CB\\u09A8\\u099F\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0993 \\u09A6\\u09BF\\u0995 \\u09A6\\u09C1\\u0987-\\u0987 \\u0986\\u099B\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AD\\u09B0\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09A4\\u09BE\\u09AA\\u09AE\\u09BE\\u09A4\\u09CD\\u09B0\\u09BE\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09A4\\u09CD\\u09AC\\u09B0\\u09A3\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09B6\\u0995\\u09CD\\u09A4\\u09BF\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 37L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 39L, "{\"body\":\"\\u09AF\\u09C7 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u09B6\\u09C2\\u09A8\\u09CD\\u09AF, \\u09A4\\u09BE\\u0995\\u09C7 \\u0995\\u09C0 \\u09AC\\u09B2\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u098F\\u0995\\u0995 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09AE\\u09B0\\u09C7\\u0996 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AC\\u09BF\\u09AA\\u09B0\\u09C0\\u09A4 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 38L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 40L, "{\"body\":\"\\u098F\\u0995\\u0995 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$1$\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$2$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0985\\u09B8\\u09C0\\u09AE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 39L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 41L, "{\"body\":\"$\\\\vec{A}\\\\cdot\\\\vec{B} = 0$ \\u09B9\\u09B2\\u09C7 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF\\u09B0 \\u09AE\\u09A7\\u09CD\\u09AF\\u09AC\\u09B0\\u09CD\\u09A4\\u09C0 \\u0995\\u09CB\\u09A3 \\u0995\\u09A4? (\\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u0985\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF)\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09E6\\u00B0\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09EA\\u09EB\\u00B0\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09EF\\u09E6\\u00B0\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09E7\\u09EE\\u09E6\\u00B0\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 40L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 42L, "{\"body\":\"$\\\\hat{i}\\\\cdot\\\\hat{i}$ \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$1$\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$\\\\hat{k}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$-1$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 41L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 43L, "{\"body\":\"$\\\\hat{i}\\\\times\\\\hat{j}$ \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09CB\\u09A8\\u099F\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"$\\\\hat{k}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$-\\\\hat{k}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$1$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 42L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 44L, "{\"body\":\"\\u09A6\\u09C1\\u099F\\u09BF \\u09B8\\u09AE\\u09BE\\u09A8\\u09CD\\u09A4\\u09B0\\u09BE\\u09B2 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u0997\\u09C1\\u09A3\\u09AB\\u09B2\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u098F\\u0995\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8\\u09C7\\u09B0 \\u0997\\u09C1\\u09A3\\u09AB\\u09B2\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 43L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 45L, "{\"body\":\"$3\\\\,\\\\text{N}$ \\u0993 $4\\\\,\\\\text{N}$ \\u09AE\\u09BE\\u09A8\\u09C7\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09AC\\u09B2 \\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0 \\u09B2\\u09AE\\u09CD\\u09AC\\u09AD\\u09BE\\u09AC\\u09C7 \\u0995\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC\\u09BE \\u0995\\u09B0\\u09B2\\u09C7 \\u09B2\\u09AC\\u09CD\\u09A7\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$1\\\\,\\\\text{N}$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$5\\\\,\\\\text{N}$\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$7\\\\,\\\\text{N}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$12\\\\,\\\\text{N}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 44L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 46L, "{\"body\":\"\\u09B8\\u09CD\\u09A5\\u09BF\\u09B0 \\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE \\u09A5\\u09C7\\u0995\\u09C7 $2\\\\,\\\\text{m s}^{-2}$ \\u09B8\\u09C1\\u09B7\\u09AE \\u09A4\\u09CD\\u09AC\\u09B0\\u09A3\\u09C7 \\u099A\\u09B2\\u09BE \\u098F\\u0995\\u099F\\u09BF \\u0997\\u09BE\\u09A1\\u09BC\\u09BF\\u09B0 \\u09EB \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1 \\u09AA\\u09B0 \\u09AC\\u09C7\\u0997 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$2.5\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$7\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$10\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$25\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 45L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 47L, "{\"body\":\"\\u09B8\\u09CD\\u09A5\\u09BF\\u09B0 \\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE \\u09A5\\u09C7\\u0995\\u09C7 \\u09B8\\u09C1\\u09B7\\u09AE \\u09A4\\u09CD\\u09AC\\u09B0\\u09A3\\u09C7 \\u099A\\u09B2\\u09AE\\u09BE\\u09A8 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u09AC\\u09C7\\u0997-\\u09B8\\u09AE\\u09AF\\u09BC \\u09B2\\u09C7\\u0996\\u099A\\u09BF\\u09A4\\u09CD\\u09B0 \\u0995\\u09C7\\u09AE\\u09A8 \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09AE\\u09AF\\u09BC \\u0985\\u0995\\u09CD\\u09B7\\u09C7\\u09B0 \\u09B8\\u09AE\\u09BE\\u09A8\\u09CD\\u09A4\\u09B0\\u09BE\\u09B2 \\u09B8\\u09B0\\u09B2\\u09B0\\u09C7\\u0996\\u09BE\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09AE\\u09C2\\u09B2\\u09AC\\u09BF\\u09A8\\u09CD\\u09A6\\u09C1\\u0997\\u09BE\\u09AE\\u09C0 \\u09B9\\u09C7\\u09B2\\u09BE\\u09A8\\u09CB \\u09B8\\u09B0\\u09B2\\u09B0\\u09C7\\u0996\\u09BE\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09AA\\u09B0\\u09BE\\u09AC\\u09C3\\u09A4\\u09CD\\u09A4\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AC\\u09C3\\u09A4\\u09CD\\u09A4\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 46L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 48L, "{\"body\":\"\\u09AE\\u09C1\\u0995\\u09CD\\u09A4\\u09AD\\u09BE\\u09AC\\u09C7 \\u09AA\\u09A1\\u09BC\\u09A8\\u09CD\\u09A4 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u09A4\\u09CD\\u09AC\\u09B0\\u09A3 \\u0995\\u09CB\\u09A8\\u099F\\u09BF\\u09B0 \\u0989\\u09AA\\u09B0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09AD\\u09B0 \\u0995\\u09B0\\u09C7 \\u09A8\\u09BE?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u09AD\\u09B0\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09AD\\u09C2\\u09AA\\u09C3\\u09B7\\u09CD\\u09A0 \\u09A5\\u09C7\\u0995\\u09C7 \\u0989\\u099A\\u09CD\\u099A\\u09A4\\u09BE\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09CD\\u09A5\\u09BE\\u09A8\\u09C7\\u09B0 \\u0985\\u0995\\u09CD\\u09B7\\u09BE\\u0982\\u09B6\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AA\\u09C3\\u09A5\\u09BF\\u09AC\\u09C0\\u09B0 \\u09AC\\u09CD\\u09AF\\u09BE\\u09B8\\u09BE\\u09B0\\u09CD\\u09A7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 47L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 49L, "{\"body\":\"\\u09AA\\u09CD\\u09B0\\u0995\\u09CD\\u09B7\\u09C7\\u09AA\\u0995\\u09C7\\u09B0 \\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u0989\\u099A\\u09CD\\u099A\\u09A4\\u09BE\\u09AF\\u09BC \\u098F\\u09B0 \\u0989\\u09B2\\u09CD\\u09B2\\u09AE\\u09CD\\u09AC \\u09AC\\u09C7\\u0997 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0986\\u09A6\\u09BF\\u09AC\\u09C7\\u0997\\u09C7\\u09B0 \\u09B8\\u09AE\\u09BE\\u09A8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$g$ \\u098F\\u09B0 \\u09B8\\u09AE\\u09BE\\u09A8\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 48L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 50L, "{\"body\":\"$r$ \\u09AC\\u09CD\\u09AF\\u09BE\\u09B8\\u09BE\\u09B0\\u09CD\\u09A7\\u09C7\\u09B0 \\u09AC\\u09C3\\u09A4\\u09CD\\u09A4\\u09AA\\u09A5\\u09C7 $v$ \\u09A6\\u09CD\\u09B0\\u09C1\\u09A4\\u09BF\\u09A4\\u09C7 \\u0998\\u09C2\\u09B0\\u09CD\\u09A3\\u09BE\\u09AF\\u09BC\\u09AE\\u09BE\\u09A8 $m$ \\u09AD\\u09B0\\u09C7\\u09B0 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u0995\\u09C7\\u09A8\\u09CD\\u09A6\\u09CD\\u09B0\\u09AE\\u09C1\\u0996\\u09C0 \\u09AC\\u09B2 \\u0995\\u09CB\\u09A8\\u099F\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"$\\\\frac{mv^2}{r}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$mvr$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$\\\\frac{mv}{r^2}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$\\\\frac{mr}{v^2}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 49L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 51L, "{\"body\":\"\\u09A8\\u09BF\\u0989\\u099F\\u09A8\\u09C7\\u09B0 \\u0997\\u09A4\\u09BF\\u09B0 \\u09AA\\u09CD\\u09B0\\u09A5\\u09AE \\u09B8\\u09C2\\u09A4\\u09CD\\u09B0 \\u09A5\\u09C7\\u0995\\u09C7 \\u0995\\u09CB\\u09A8 \\u09A7\\u09BE\\u09B0\\u09A3\\u09BE \\u09AA\\u09BE\\u0993\\u09AF\\u09BC\\u09BE \\u09AF\\u09BE\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AC\\u09B2\\u09C7\\u09B0 \\u09AA\\u09B0\\u09BF\\u09AE\\u09BE\\u09AA\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u099C\\u09A1\\u09BC\\u09A4\\u09BE\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0995\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC\\u09BE-\\u09AA\\u09CD\\u09B0\\u09A4\\u09BF\\u0995\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC\\u09BE\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AE\\u09B9\\u09BE\\u0995\\u09B0\\u09CD\\u09B7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 50L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 52L, "{\"body\":\"\\u09AC\\u09CB\\u09B0 \\u09AA\\u09B0\\u09AE\\u09BE\\u09A3\\u09C1 \\u09AE\\u09A1\\u09C7\\u09B2 \\u0985\\u09A8\\u09C1\\u09B8\\u09BE\\u09B0\\u09C7 \\u0987\\u09B2\\u09C7\\u0995\\u099F\\u09CD\\u09B0\\u09A8 \\u0995\\u0996\\u09A8 \\u09B6\\u0995\\u09CD\\u09A4\\u09BF \\u09AC\\u09BF\\u0995\\u09BF\\u09B0\\u09A3 \\u0995\\u09B0\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09CD\\u09A5\\u09BF\\u09B0 \\u0995\\u0995\\u09CD\\u09B7\\u09AA\\u09A5\\u09C7 \\u0998\\u09CB\\u09B0\\u09BE\\u09B0 \\u09B8\\u09AE\\u09AF\\u09BC\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u0989\\u099A\\u09CD\\u099A \\u09A5\\u09C7\\u0995\\u09C7 \\u09A8\\u09BF\\u09AE\\u09CD\\u09A8 \\u09B6\\u0995\\u09CD\\u09A4\\u09BF\\u09B8\\u09CD\\u09A4\\u09B0\\u09C7 \\u0997\\u09C7\\u09B2\\u09C7\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09A8\\u09BF\\u09AE\\u09CD\\u09A8 \\u09A5\\u09C7\\u0995\\u09C7 \\u0989\\u099A\\u09CD\\u099A \\u09B6\\u0995\\u09CD\\u09A4\\u09BF\\u09B8\\u09CD\\u09A4\\u09B0\\u09C7 \\u0997\\u09C7\\u09B2\\u09C7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09A8\\u09BF\\u0989\\u0995\\u09CD\\u09B2\\u09BF\\u09AF\\u09BC\\u09BE\\u09B8\\u09C7\\u09B0 \\u0995\\u09BE\\u099B\\u09C7 \\u09B8\\u09CD\\u09A5\\u09BF\\u09B0 \\u09A5\\u09BE\\u0995\\u09B2\\u09C7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 51L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 53L, "{\"body\":\"$n = 2$ \\u09B6\\u0995\\u09CD\\u09A4\\u09BF\\u09B8\\u09CD\\u09A4\\u09B0\\u09C7 \\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u0995\\u09AF\\u09BC\\u099F\\u09BF \\u0987\\u09B2\\u09C7\\u0995\\u099F\\u09CD\\u09B0\\u09A8 \\u09A5\\u09BE\\u0995\\u09A4\\u09C7 \\u09AA\\u09BE\\u09B0\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09E8\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09EE\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09E7\\u09EE\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09E9\\u09E8\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 52L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 54L, "{\"body\":\"$d$ \\u0989\\u09AA\\u09B8\\u09CD\\u09A4\\u09B0\\u09C7\\u09B0 \\u099C\\u09A8\\u09CD\\u09AF \\u09B8\\u09B9\\u0995\\u09BE\\u09B0\\u09C0 \\u0995\\u09CB\\u09AF\\u09BC\\u09BE\\u09A8\\u09CD\\u099F\\u09BE\\u09AE \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE $l$ \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$1$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$2$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$3$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 53L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 55L, "{\"body\":\"\\u0986\\u0989\\u09AB\\u09AC\\u09BE\\u0993 \\u09A8\\u09C0\\u09A4\\u09BF \\u0985\\u09A8\\u09C1\\u09B8\\u09BE\\u09B0\\u09C7 \\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8 \\u0985\\u09B0\\u09AC\\u09BF\\u099F\\u09BE\\u09B2\\u099F\\u09BF \\u0986\\u0997\\u09C7 \\u09AA\\u09C2\\u09B0\\u09CD\\u09A3 \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"$4s$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$3d$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$4p$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$5s$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 54L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 56L, "{\"body\":\"\\u09AA\\u099F\\u09BE\\u09B6\\u09BF\\u09AF\\u09BC\\u09BE\\u09AE\\u09C7\\u09B0 ($Z = 19$) \\u09AD\\u09C2\\u09AE\\u09BF \\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE\\u09B0 \\u0987\\u09B2\\u09C7\\u0995\\u099F\\u09CD\\u09B0\\u09A8 \\u09AC\\u09BF\\u09A8\\u09CD\\u09AF\\u09BE\\u09B8 \\u0995\\u09CB\\u09A8\\u099F\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"$1s^2\\\\,2s^2\\\\,2p^6\\\\,3s^2\\\\,3p^6\\\\,4s^1$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$1s^2\\\\,2s^2\\\\,2p^6\\\\,3s^2\\\\,3p^6\\\\,3d^1$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$1s^2\\\\,2s^2\\\\,2p^6\\\\,3s^2\\\\,3p^5\\\\,4s^2$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$1s^2\\\\,2s^2\\\\,2p^6\\\\,3s^2\\\\,3p^7$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 55L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 57L, "{\"body\":\"\\u09B6\\u09BF\\u0996\\u09BE \\u09AA\\u09B0\\u09C0\\u0995\\u09CD\\u09B7\\u09BE\\u09AF\\u09BC \\u09AA\\u099F\\u09BE\\u09B6\\u09BF\\u09AF\\u09BC\\u09BE\\u09AE \\u09B2\\u09AC\\u09A3 \\u09B6\\u09BF\\u0996\\u09BE\\u0995\\u09C7 \\u0995\\u09CB\\u09A8 \\u09B0\\u0982 \\u09A6\\u09C7\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09CB\\u09A8\\u09BE\\u09B2\\u09BF \\u09B9\\u09B2\\u09C1\\u09A6\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B9\\u09BE\\u09B2\\u0995\\u09BE \\u09AC\\u09C7\\u0997\\u09C1\\u09A8\\u09BF\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0987\\u099F\\u09C7\\u09B0 \\u09AE\\u09A4\\u09CB \\u09B2\\u09BE\\u09B2\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0986\\u09AA\\u09C7\\u09B2 \\u09B8\\u09AC\\u09C1\\u099C\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 56L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 58L, "{\"body\":\"\\u0995\\u09CB\\u09A8\\u09CB \\u09B2\\u09AC\\u09A3\\u09C7\\u09B0 \\u09A6\\u09CD\\u09B0\\u09AC\\u09A3\\u09C7 \\u0986\\u09AF\\u09BC\\u09A8\\u09BF\\u0995 \\u0997\\u09C1\\u09A3\\u09AB\\u09B2 \\u09A6\\u09CD\\u09B0\\u09BE\\u09AC\\u09CD\\u09AF\\u09A4\\u09BE \\u0997\\u09C1\\u09A3\\u09AB\\u09B2\\u09C7\\u09B0 \\u099A\\u09C7\\u09AF\\u09BC\\u09C7 \\u09AC\\u09C7\\u09B6\\u09BF \\u09B9\\u09B2\\u09C7 \\u0995\\u09C0 \\u0998\\u099F\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u0985\\u09A7\\u0983\\u0995\\u09CD\\u09B7\\u09C7\\u09AA \\u09AA\\u09A1\\u09BC\\u09C7\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09B2\\u09AC\\u09A3 \\u0986\\u09B0\\u0993 \\u09A6\\u09CD\\u09B0\\u09AC\\u09C0\\u09AD\\u09C2\\u09A4 \\u09B9\\u09AF\\u09BC\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09A6\\u09CD\\u09B0\\u09AC\\u09A3 \\u0985\\u09B8\\u09AE\\u09CD\\u09AA\\u09C3\\u0995\\u09CD\\u09A4 \\u09A5\\u09BE\\u0995\\u09C7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0995\\u09CB\\u09A8\\u09CB \\u09AA\\u09B0\\u09BF\\u09AC\\u09B0\\u09CD\\u09A4\\u09A8 \\u09B9\\u09AF\\u09BC \\u09A8\\u09BE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 57L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 59L, "{\"body\":\"\\u09AA\\u09B0\\u09CD\\u09AF\\u09BE\\u09AF\\u09BC \\u09B8\\u09BE\\u09B0\\u09A3\\u09BF\\u09B0 \\u098F\\u0995\\u0987 \\u09AA\\u09B0\\u09CD\\u09AF\\u09BE\\u09AF\\u09BC\\u09C7 \\u09AC\\u09BE\\u09AE \\u09A5\\u09C7\\u0995\\u09C7 \\u09A1\\u09BE\\u09A8\\u09C7 \\u0997\\u09C7\\u09B2\\u09C7 \\u09AA\\u09B0\\u09AE\\u09BE\\u09A3\\u09C1\\u09B0 \\u0986\\u0995\\u09BE\\u09B0 \\u09B8\\u09BE\\u09A7\\u09BE\\u09B0\\u09A3\\u09A4 \\u0995\\u09C0 \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AC\\u09BE\\u09A1\\u09BC\\u09C7\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u0995\\u09AE\\u09C7\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0985\\u09AA\\u09B0\\u09BF\\u09AC\\u09B0\\u09CD\\u09A4\\u09BF\\u09A4 \\u09A5\\u09BE\\u0995\\u09C7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09A5\\u09AE\\u09C7 \\u09AC\\u09BE\\u09A1\\u09BC\\u09C7 \\u09AA\\u09B0\\u09C7 \\u0995\\u09AE\\u09C7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 58L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 60L, "{\"body\":\"\\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8 \\u09AE\\u09CC\\u09B2\\u09C7\\u09B0 \\u09A4\\u09A1\\u09BC\\u09BF\\u09CE \\u098B\\u09A3\\u09BE\\u09A4\\u09CD\\u09AE\\u0995\\u09A4\\u09BE \\u09B8\\u09AC\\u099A\\u09C7\\u09AF\\u09BC\\u09C7 \\u09AC\\u09C7\\u09B6\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AB\\u09CD\\u09B2\\u09CB\\u09B0\\u09BF\\u09A8\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u0985\\u0995\\u09CD\\u09B8\\u09BF\\u099C\\u09C7\\u09A8\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u0995\\u09CD\\u09B2\\u09CB\\u09B0\\u09BF\\u09A8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09A8\\u09BE\\u0987\\u099F\\u09CD\\u09B0\\u09CB\\u099C\\u09C7\\u09A8\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 59L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 61L, "{\"body\":\"\\u0986\\u09A7\\u09C1\\u09A8\\u09BF\\u0995 \\u09AA\\u09B0\\u09CD\\u09AF\\u09BE\\u09AF\\u09BC \\u09B8\\u09BE\\u09B0\\u09A3\\u09BF\\u09A4\\u09C7 \\u09AE\\u09CC\\u09B2\\u0997\\u09C1\\u09B2\\u09CB \\u0995\\u09BF\\u09B8\\u09C7\\u09B0 \\u0995\\u09CD\\u09B0\\u09AE\\u09BE\\u09A8\\u09C1\\u09B8\\u09BE\\u09B0\\u09C7 \\u09B8\\u09BE\\u099C\\u09BE\\u09A8\\u09CB?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AA\\u09BE\\u09B0\\u09AE\\u09BE\\u09A3\\u09AC\\u09BF\\u0995 \\u09AD\\u09B0\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09AA\\u09BE\\u09B0\\u09AE\\u09BE\\u09A3\\u09AC\\u09BF\\u0995 \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09A8\\u09BF\\u0989\\u099F\\u09CD\\u09B0\\u09A8 \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AF\\u09CB\\u099C\\u09A8\\u09C0\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 60L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 62L, "{\"body\":\"\\u09A8\\u09BF\\u09B7\\u09CD\\u0995\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC \\u0997\\u09CD\\u09AF\\u09BE\\u09B8\\u0997\\u09C1\\u09B2\\u09CB \\u09AA\\u09B0\\u09CD\\u09AF\\u09BE\\u09AF\\u09BC \\u09B8\\u09BE\\u09B0\\u09A3\\u09BF\\u09B0 \\u0995\\u09CB\\u09A8 \\u0997\\u09CD\\u09B0\\u09C1\\u09AA\\u09C7 \\u09A5\\u09BE\\u0995\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u0997\\u09CD\\u09B0\\u09C1\\u09AA \\u09E7\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u0997\\u09CD\\u09B0\\u09C1\\u09AA \\u09E8\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u0997\\u09CD\\u09B0\\u09C1\\u09AA \\u09E7\\u09ED\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0997\\u09CD\\u09B0\\u09C1\\u09AA \\u09E7\\u09EE\",\"isCorrect\":true}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 61L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 63L, "{\"body\":\"\\u09AF\\u09C7 \\u09AC\\u09B0\\u09CD\\u0997 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\\u09C7\\u09B0 \\u09AE\\u09C1\\u0996\\u09CD\\u09AF \\u0995\\u09B0\\u09CD\\u09A3\\u09C7\\u09B0 \\u09B8\\u09AC \\u09AD\\u09C1\\u0995\\u09CD\\u09A4\\u09BF \\u09E7 \\u098F\\u09AC\\u0982 \\u09AC\\u09BE\\u0995\\u09BF \\u09B8\\u09AC \\u09AD\\u09C1\\u0995\\u09CD\\u09A4\\u09BF \\u09E6, \\u09A4\\u09BE\\u0995\\u09C7 \\u0995\\u09C0 \\u09AC\\u09B2\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u098F\\u0995\\u0995 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09A4\\u09BF\\u09B8\\u09AE \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09A4\\u09CD\\u09B0\\u09BF\\u09AD\\u09C1\\u099C\\u09BE\\u0995\\u09BE\\u09B0 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 62L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 64L, "{\"body\":\"$2 \\\\times 3$ \\u0995\\u09CD\\u09B0\\u09AE\\u09C7\\u09B0 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\\u09C7 \\u0995\\u09AF\\u09BC\\u099F\\u09BF \\u09AD\\u09C1\\u0995\\u09CD\\u09A4\\u09BF \\u09A5\\u09BE\\u0995\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09EB\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09EC\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09EE\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09EF\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 63L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 65L, "{\"body\":\"$A$ \\u098F\\u0995\\u099F\\u09BF $2\\\\times3$ \\u098F\\u09AC\\u0982 $B$ \\u098F\\u0995\\u099F\\u09BF $3\\\\times4$ \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8 \\u09B9\\u09B2\\u09C7 $AB$ \\u098F\\u09B0 \\u0995\\u09CD\\u09B0\\u09AE \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$2\\\\times4$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$3\\\\times3$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$4\\\\times2$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$2\\\\times3$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 64L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 66L, "{\"body\":\"$\\\\begin{vmatrix} 2 \\u0026 3 \\\\\\\\ 1 \\u0026 4 \\\\end{vmatrix}$ \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$5$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$11$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$8$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$-5$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 65L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 67L, "{\"body\":\"\\u0995\\u09CB\\u09A8\\u09CB \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09BE\\u09AF\\u09BC\\u0995\\u09C7\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09B8\\u09BE\\u09B0\\u09BF \\u0985\\u09AD\\u09BF\\u09A8\\u09CD\\u09A8 \\u09B9\\u09B2\\u09C7 \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09E7\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u2212\\u09E7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09B8\\u09BE\\u09B0\\u09BF \\u09A6\\u09C1\\u099F\\u09BF\\u09B0 \\u09AF\\u09CB\\u0997\\u09AB\\u09B2\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 66L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 68L, "{\"body\":\"\\u0995\\u09CB\\u09A8 \\u09B6\\u09B0\\u09CD\\u09A4\\u09C7 \\u098F\\u0995\\u099F\\u09BF \\u09AC\\u09B0\\u09CD\\u0997 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8 $A$ \\u098F\\u09B0 \\u09AC\\u09BF\\u09AA\\u09B0\\u09C0\\u09A4 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8 \\u09A5\\u09BE\\u0995\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"$|A| = 0$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$|A| \\\\neq 0$\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$A$ \\u09AA\\u09CD\\u09B0\\u09A4\\u09BF\\u09B8\\u09AE \\u09B9\\u09B2\\u09C7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$A$ \\u0995\\u09B0\\u09CD\\u09A3 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8 \\u09B9\\u09B2\\u09C7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 67L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 69L, "{\"body\":\"$y = 2x \\u002B 3$ \\u09B0\\u09C7\\u0996\\u09BE\\u09B0 \\u09A2\\u09BE\\u09B2 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$2$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$3$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$\\\\frac{1}{2}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$-2$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 68L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 70L, "{\"body\":\"$(1, 2)$ \\u0993 $(4, 6)$ \\u09AC\\u09BF\\u09A8\\u09CD\\u09A6\\u09C1 \\u09A6\\u09C1\\u099F\\u09BF\\u09B0 \\u09AE\\u09A7\\u09CD\\u09AF\\u09AC\\u09B0\\u09CD\\u09A4\\u09C0 \\u09A6\\u09C2\\u09B0\\u09A4\\u09CD\\u09AC \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$3$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$4$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$5$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$7$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 69L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 71L, "{\"body\":\"\\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0 \\u09B2\\u09AE\\u09CD\\u09AC \\u09A6\\u09C1\\u099F\\u09BF \\u09B8\\u09B0\\u09B2\\u09B0\\u09C7\\u0996\\u09BE\\u09B0 \\u09A2\\u09BE\\u09B2\\u09C7\\u09B0 \\u0997\\u09C1\\u09A3\\u09AB\\u09B2 \\u0995\\u09A4? (\\u0995\\u09CB\\u09A8\\u09CB \\u09B0\\u09C7\\u0996\\u09BE\\u0987 \\u0985\\u0995\\u09CD\\u09B7\\u09C7\\u09B0 \\u09B8\\u09AE\\u09BE\\u09A8\\u09CD\\u09A4\\u09B0\\u09BE\\u09B2 \\u09A8\\u09AF\\u09BC)\",\"options\":[{\"label\":\"ka\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$1$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$-1$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$2$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 70L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 72L, "{\"body\":\"\\u0995\\u09CB\\u09B7\\u09C7\\u09B0 \\u09B6\\u0995\\u09CD\\u09A4\\u09BF\\u0998\\u09B0 \\u09AC\\u09B2\\u09BE \\u09B9\\u09AF\\u09BC \\u0995\\u09CB\\u09A8\\u099F\\u09BF\\u0995\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B0\\u09BE\\u0987\\u09AC\\u09CB\\u099C\\u09CB\\u09AE\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09AE\\u09BE\\u0987\\u099F\\u09CB\\u0995\\u09A8\\u09CD\\u09A1\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC\\u09BE\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0997\\u09B2\\u099C\\u09BF \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09B2\\u09BE\\u0987\\u09B8\\u09CB\\u099C\\u09CB\\u09AE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 71L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 73L, "{\"body\":\"\\u09AA\\u09CD\\u09B0\\u09CB\\u099F\\u09BF\\u09A8 \\u09B8\\u0982\\u09B6\\u09CD\\u09B2\\u09C7\\u09B7\\u09A3 \\u09B9\\u09AF\\u09BC \\u0995\\u09CB\\u09A8 \\u0985\\u0999\\u09CD\\u0997\\u09BE\\u09A3\\u09C1\\u09A4\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B0\\u09BE\\u0987\\u09AC\\u09CB\\u099C\\u09CB\\u09AE\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09B2\\u09BE\\u0987\\u09B8\\u09CB\\u099C\\u09CB\\u09AE\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09C7\\u09A8\\u09CD\\u099F\\u09CD\\u09B0\\u09CB\\u09B8\\u09CB\\u09AE\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0995\\u09CB\\u09B7\\u0997\\u09B9\\u09CD\\u09AC\\u09B0\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 72L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 74L, "{\"body\":\"\\u0995\\u09CB\\u09A8 \\u0985\\u0999\\u09CD\\u0997\\u09BE\\u09A3\\u09C1\\u0995\\u09C7 \\u0986\\u09A4\\u09CD\\u09AE\\u0998\\u09BE\\u09A4\\u09C0 \\u09A5\\u09B2\\u09BF \\u09AC\\u09B2\\u09BE \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B2\\u09BE\\u0987\\u09B8\\u09CB\\u099C\\u09CB\\u09AE\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09AA\\u09CD\\u09B2\\u09BE\\u09B8\\u09CD\\u099F\\u09BF\\u09A1\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09A8\\u09BF\\u0989\\u0995\\u09CD\\u09B2\\u09BF\\u0993\\u09B2\\u09BE\\u09B8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u098F\\u09A8\\u09CD\\u09A1\\u09CB\\u09AA\\u09CD\\u09B2\\u09BE\\u099C\\u09AE\\u09BF\\u0995 \\u099C\\u09BE\\u09B2\\u09BF\\u0995\\u09BE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 73L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 75L, "{\"body\":\"\\u0989\\u09A6\\u09CD\\u09AD\\u09BF\\u09A6\\u0995\\u09CB\\u09B7\\u09C7\\u09B0 \\u0995\\u09CB\\u09B7\\u09AA\\u09CD\\u09B0\\u09BE\\u099A\\u09C0\\u09B0 \\u09AA\\u09CD\\u09B0\\u09A7\\u09BE\\u09A8\\u09A4 \\u0995\\u09C0 \\u09A6\\u09BF\\u09AF\\u09BC\\u09C7 \\u09A4\\u09C8\\u09B0\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09C7\\u09B2\\u09C1\\u09B2\\u09CB\\u099C\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u0995\\u09BE\\u0987\\u099F\\u09BF\\u09A8\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09CB\\u099F\\u09BF\\u09A8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09B2\\u09BF\\u09AA\\u09BF\\u09A1\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 74L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 76L, "{\"body\":\"\\u09AE\\u09BF\\u09AF\\u09BC\\u09CB\\u09B8\\u09BF\\u09B8 \\u09AC\\u09BF\\u09AD\\u09BE\\u099C\\u09A8\\u09C7 \\u098F\\u0995\\u099F\\u09BF \\u09AE\\u09BE\\u09A4\\u09C3\\u0995\\u09CB\\u09B7 \\u09A5\\u09C7\\u0995\\u09C7 \\u0995\\u09AF\\u09BC\\u099F\\u09BF \\u0985\\u09AA\\u09A4\\u09CD\\u09AF \\u0995\\u09CB\\u09B7 \\u09B8\\u09C3\\u09B7\\u09CD\\u099F\\u09BF \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09E8\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09EA\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09EC\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09EE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 75L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 77L, "{\"body\":\"\\u09AE\\u09BF\\u09AF\\u09BC\\u09CB\\u09B8\\u09BF\\u09B8-\\u09E7 \\u098F\\u09B0 \\u09AA\\u09CD\\u09B0\\u09CB\\u09AB\\u09C7\\u099C\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8 \\u0989\\u09AA\\u09A7\\u09BE\\u09AA\\u09C7 \\u0995\\u09CD\\u09B0\\u09B8\\u09BF\\u0982 \\u0993\\u09AD\\u09BE\\u09B0 \\u0998\\u099F\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B2\\u09C7\\u09AA\\u09CD\\u099F\\u09CB\\u099F\\u09BF\\u09A8\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u099C\\u09BE\\u0987\\u0997\\u09CB\\u099F\\u09BF\\u09A8\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09AA\\u09CD\\u09AF\\u09BE\\u0995\\u09BE\\u0987\\u099F\\u09BF\\u09A8\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09A1\\u09BF\\u09AA\\u09CD\\u09B2\\u09CB\\u099F\\u09BF\\u09A8\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 76L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 78L, "{\"body\":\"\\u09B9\\u09C7\\u0995\\u09CD\\u09B8\\u09BE\\u09A1\\u09C7\\u09B8\\u09BF\\u09AE\\u09C7\\u09B2 \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE \\u09AA\\u09A6\\u09CD\\u09A7\\u09A4\\u09BF\\u09B0 \\u09AD\\u09BF\\u09A4\\u09CD\\u09A4\\u09BF \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09E8\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09EE\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09E7\\u09E6\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09E7\\u09EC\",\"isCorrect\":true}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 77L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 79L, "{\"body\":\"\\u09AC\\u09BE\\u0987\\u09A8\\u09BE\\u09B0\\u09BF $1101$ \\u098F\\u09B0 \\u09A6\\u09B6\\u09AE\\u09BF\\u0995 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$11$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$12$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$13$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$14$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 78L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 80L, "{\"body\":\"\\u0985\\u0995\\u09CD\\u099F\\u09BE\\u09B2 \\u09B8\\u0982\\u0996\\u09CD\\u09AF\\u09BE \\u09AA\\u09A6\\u09CD\\u09A7\\u09A4\\u09BF\\u09A4\\u09C7 \\u0995\\u09CB\\u09A8 \\u0985\\u0999\\u09CD\\u0995\\u099F\\u09BF \\u09A8\\u09C7\\u0987?\",\"options\":[{\"label\":\"ka\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$7$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$8$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$5$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 79L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 81L, "{\"body\":\"\\u09A8\\u099F \\u0997\\u09C7\\u099F\\u09C7\\u09B0 \\u0987\\u09A8\\u09AA\\u09C1\\u099F \\u09E7 \\u09B9\\u09B2\\u09C7 \\u0986\\u0989\\u099F\\u09AA\\u09C1\\u099F \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09E6\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09E7\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09E8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0985\\u09A8\\u09BF\\u09B0\\u09CD\\u09A7\\u09BE\\u09B0\\u09BF\\u09A4\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 80L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 82L, "{\"body\":\"\\u09A1\\u09C7\\u099F\\u09BE \\u099F\\u09CD\\u09B0\\u09BE\\u09A8\\u09CD\\u09B8\\u09AE\\u09BF\\u09B6\\u09A8 \\u09B8\\u09CD\\u09AA\\u09BF\\u09A1 \\u09AC\\u09BE \\u09AC\\u09CD\\u09AF\\u09BE\\u09A8\\u09CD\\u09A1\\u0989\\u0987\\u09A1\\u09A5 \\u09B8\\u09BE\\u09A7\\u09BE\\u09B0\\u09A3\\u09A4 \\u0995\\u09CB\\u09A8 \\u098F\\u0995\\u0995\\u09C7 \\u09AE\\u09BE\\u09AA\\u09BE \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AC\\u09BF\\u099F \\u09AA\\u09BE\\u09B0 \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09AC\\u09BE\\u0987\\u099F\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B9\\u09BE\\u09B0\\u09CD\\u099C \\u09AE\\u09BF\\u099F\\u09BE\\u09B0\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0993\\u09AF\\u09BC\\u09BE\\u099F\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 81L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 83L, "{\"body\":\"\\u0995\\u09CB\\u09A8 \\u099F\\u09CD\\u09B0\\u09BE\\u09A8\\u09CD\\u09B8\\u09AE\\u09BF\\u09B6\\u09A8 \\u09AE\\u09BE\\u09A7\\u09CD\\u09AF\\u09AE\\u09C7 \\u0986\\u09B2\\u09CB\\u09B0 \\u09AA\\u09C2\\u09B0\\u09CD\\u09A3 \\u0985\\u09AD\\u09CD\\u09AF\\u09A8\\u09CD\\u09A4\\u09B0\\u09C0\\u09A3 \\u09AA\\u09CD\\u09B0\\u09A4\\u09BF\\u09AB\\u09B2\\u09A8 \\u0995\\u09BE\\u099C\\u09C7 \\u09B2\\u09BE\\u0997\\u09BE\\u09A8\\u09CB \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u099F\\u09C1\\u0987\\u09B8\\u09CD\\u099F\\u09C7\\u09A1 \\u09AA\\u09C7\\u09AF\\u09BC\\u09BE\\u09B0 \\u0995\\u09CD\\u09AF\\u09BE\\u09AC\\u09B2\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u0995\\u09CB-\\u098F\\u0995\\u09CD\\u09B8\\u09BF\\u09AF\\u09BC\\u09BE\\u09B2 \\u0995\\u09CD\\u09AF\\u09BE\\u09AC\\u09B2\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u0985\\u09AA\\u099F\\u09BF\\u0995\\u09CD\\u09AF\\u09BE\\u09B2 \\u09AB\\u09BE\\u0987\\u09AC\\u09BE\\u09B0\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09B0\\u09C7\\u09A1\\u09BF\\u0993 \\u0993\\u09AF\\u09BC\\u09C7\\u09AD\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 82L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 54L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 55L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 56L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 57L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 58L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 59L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 60L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 61L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 62L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 63L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 64L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 65L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 66L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 67L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 68L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 69L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 70L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 71L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 72L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 73L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 74L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 75L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 76L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 77L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 78L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 79L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 80L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 81L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 82L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 83L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 84L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 85L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 86L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 87L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 88L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 89L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 90L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 91L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 92L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 93L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 94L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 95L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 96L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 97L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 98L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 99L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 100L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 38L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 42L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 43L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 44L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 45L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 46L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 47L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 48L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 49L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 50L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 51L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 52L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 53L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 54L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 55L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 56L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 57L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 58L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 59L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 60L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 61L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 62L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 63L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 64L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 65L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 66L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 67L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 68L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 69L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 70L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 71L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 72L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 73L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 74L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 75L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 76L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 77L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 78L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 79L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 80L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 81L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 82L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 83L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 38L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 42L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 43L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 44L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 45L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 46L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 47L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 48L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 49L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 50L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 51L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 52L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 53L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 54L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 55L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 56L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 57L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 58L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 59L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 60L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 61L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 62L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 63L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 64L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 65L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 66L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 67L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 68L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 69L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 70L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 71L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 72L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 73L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 74L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 75L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 76L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 77L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 78L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 79L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 80L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 81L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 82L);
        }
    }
}
