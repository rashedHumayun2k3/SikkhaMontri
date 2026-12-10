using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Questions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EvenMoreSampleMcqs : Migration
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
                    { 83L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_y2UAvjRkrJ", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "দুটি পরস্পর লম্ব ভেক্টরের মান 3 একক ও 4 একক হলে তাদের লব্ধির মান কত? 1 একক 5 একক 7 একক 12 একক", "published", null, null, 1L, 3L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 84L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_Czz2sGgNgy", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "ভেক্টর যোগের ক্ষেত্রে কোন সম্পর্কটি সবসময় সত্য? vec a + vec b = vec b + vec a vec a - vec b = vec b - vec a vec a + vec b = vec a + vec b vec a + vec b = vec a times vec b", "published", null, null, 1L, 3L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 85L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_qKcAkrBFuN", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "vec a - vec a কোন ধরনের ভেক্টর? শূন্য ভেক্টর একক ভেক্টর সমরেখ ভেক্টর অবস্থান ভেক্টর", "published", null, null, 1L, 3L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 86L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_rsHeQfrzpB", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "সমান মানের দুটি ভেক্টর পরস্পর বিপরীত দিকে ক্রিয়া করলে লব্ধির মান— শূন্য প্রতিটির দ্বিগুণ প্রতিটির সমান প্রতিটির অর্ধেক", "published", null, null, 1L, 3L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 87L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_Ybi2M4KEqc", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "vec a ভেক্টরটি অনুভূমিকের সাথে theta কোণে আনত হলে এর অনুভূমিক উপাংশ কত? a cos theta a sin theta a tan theta a/ cos theta", "published", null, null, 1L, 4L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 88L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_B7L74gNnZa", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "10 , text n মানের একটি বল অনুভূমিকের সাথে 30 circ কোণে ক্রিয়া করে। বলটির উল্লম্ব উপাংশ কত? 5 , text n 5 sqrt 3 , text n 10 , text n 0 , text n", "published", null, null, 1L, 4L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 89L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_Xy36mF4KgJ", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "ত্রিমাত্রিক স্থানে একটি ভেক্টরকে সর্বোচ্চ কয়টি পরস্পর লম্ব উপাংশে বিভাজন করা যায়? 2টি 3টি 4টি অসংখ্য", "published", null, null, 1L, 4L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 90L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_4d5redk6fG", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "একটি ভেক্টরের দুটি পরস্পর লম্ব উপাংশের মান 6 ও 8 একক হলে ভেক্টরটির মান কত? 14 একক 10 একক 2 একক 48 একক", "published", null, null, 1L, 4L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 91L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_36adXreLj2", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "hat i cdot hat i এর মান কত? 0 1 hat k -1", "published", null, null, 1L, 5L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 92L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_K8mNDxdKDi", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "hat i times hat j এর মান কত? hat k - hat k 0 1", "published", null, null, 1L, 5L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 93L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_LLc7nc54p7", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "vec a = 3 hat i + 4 hat k হলে vec a কত? 7 5 25 1", "published", null, null, 1L, 5L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 94L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_GzdBQkSfrM", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "যেকোনো একক ভেক্টরের মান কত? শূন্য এক দুই দিকের উপর নির্ভর করে", "published", null, null, 1L, 5L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 95L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_RqdMx4Z3Mr", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "একটি কণা (1, 2) , text m বিন্দু থেকে (4, 6) , text m বিন্দুতে গেলে সরণের মান কত? 5 , text m 7 , text m 25 , text m 3 , text m", "published", null, null, 1L, 6L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 96L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_fxvmZt6N3C", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "একটি বস্তু বৃত্তাকার পথে একবার পূর্ণ ঘুরে আগের অবস্থানে ফিরে এলে এর সরণ কত? শূন্য পরিধির সমান ব্যাসের সমান ব্যাসার্ধের সমান", "published", null, null, 1L, 6L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 97L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_L3TLgGvCcu", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "অবস্থান ভেক্টর vec r = 2 hat i - hat j + 2 hat k , text m হলে মূলবিন্দু থেকে কণাটির দূরত্ব কত? 3 , text m 5 , text m 9 , text m 1 , text m", "published", null, null, 1L, 6L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 98L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_RcukgwR9Bq", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "সরণ ভেক্টর কিসের উপর নির্ভর করে? শুধু অতিক্রান্ত পথের দৈর্ঘ্যের উপর আদি ও শেষ অবস্থানের উপর শুধু সময়ের উপর বস্তুর ভরের উপর", "published", null, null, 1L, 6L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 99L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_JRrVARmAFd", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "p মানের দুটি সমান ভেক্টরের মধ্যবর্তী কোণ 60 circ হলে লব্ধির মান কত? p sqrt 2 p sqrt 3 p 2p", "published", null, null, 1L, 7L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 100L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 1m, 1L, "q_VWmE46gDwY", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "p মানের দুটি সমান ভেক্টরের মধ্যবর্তী কোণ 120 circ হলে লব্ধির মান কত? p 2p 0 sqrt 3 p", "published", null, null, 1L, 7L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 101L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_NPqP9TPs69", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "5 একক ও 3 একক মানের দুটি ভেক্টরের লব্ধির সর্বোচ্চ মান কত? 2 একক 8 একক 15 একক sqrt 34 একক", "published", null, null, 1L, 7L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 102L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_VhwHuPxCdw", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "দুটি বলের মধ্যবর্তী কোণ কত হলে তাদের লব্ধি সবচেয়ে কম হয়? 0 circ 90 circ 180 circ 45 circ", "published", null, null, 1L, 7L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 103L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_qPEc7KT5uc", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "ডেল অপারেটর vec nabla কোন রাশির উপর প্রয়োগ করলে গ্রেডিয়েন্ট পাওয়া যায়? স্কেলার রাশি ভেক্টর রাশি একক ভেক্টর শূন্য ভেক্টর", "published", null, null, 1L, 11L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 104L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 1m, 1L, "q_pt5eSzLH7w", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোনো ভেক্টর ক্ষেত্রের ডাইভারজেন্স শূন্য হলে ক্ষেত্রটিকে কী বলে? সলিনয়ডাল অঘূর্ণনশীল সুষম অসংরক্ষণশীল", "published", null, null, 1L, 11L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 105L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 1m, 1L, "q_r4iuAvFWeT", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোনো ভেক্টর ক্ষেত্রের কার্ল শূন্য হলে ক্ষেত্রটিকে কী বলে? সলিনয়ডাল অঘূর্ণনশীল ঘূর্ণনশীল অসম", "published", null, null, 1L, 11L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 106L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_eeqa4q7LiD", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "phi = x 2 + y 2 হলে vec nabla phi কত? 2x hat i + 2y hat j x hat i + y hat j 2x + 2y x 2 hat i + y 2 hat j", "published", null, null, 1L, 11L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 107L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_Fp9aiwtUmA", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "বেগ-সময় লেখচিত্রের ঢাল কী নির্দেশ করে? সরণ ত্বরণ দ্রুতি বল", "published", null, null, 1L, 12L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 108L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_erZ32zv9ek", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "বেগ-সময় লেখচিত্র ও সময় অক্ষের মধ্যবর্তী ক্ষেত্রফল কী নির্দেশ করে? সরণ ত্বরণ বল ভরবেগ", "published", null, null, 1L, 12L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 109L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_xxvJVh8zid", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "সুষম বেগে সরলরেখায় চলমান বস্তুর ত্বরণ কত? শূন্য ধ্রুব কিন্তু অশূন্য ক্রমশ বাড়ে ক্রমশ কমে", "published", null, null, 1L, 12L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 110L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_dg3WuUnEFU", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "একটি কণার অবস্থান x = 3t 2 + 2t , text m হলে t = 2 , text s সময়ে এর বেগ কত? 14 , text m s -1 16 , text m s -1 12 , text m s -1 8 , text m s -1", "published", null, null, 1L, 12L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 111L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 5L, "q_fUwsb7DEsC", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "a = begin pmatrix 2 & 0 0 & 4 end pmatrix হলে a -1 কত? begin pmatrix frac 1 2 & 0 0 & frac 1 4 end pmatrix begin pmatrix 2 & 0 0 & 4 end pmatrix begin pmatrix 4 & 0 0 & 2 end pmatrix begin pmatrix -2 & 0 0 & -4 end pmatrix", "published", null, null, 3L, 25L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 112L, null, 32L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 5L, "q_tR73R5ydTw", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "কোন বর্গ ম্যাট্রিক্সের বিপরীত ম্যাট্রিক্স থাকে না? যার নির্ণায়কের মান শূন্য একক ম্যাট্রিক্স যার নির্ণায়কের মান 1 যার নির্ণায়কের মান ঋণাত্মক", "published", null, null, 3L, 25L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_standard_tags",
                columns: new[] { "id", "created_at", "question_id", "standard_id", "updated_at" },
                values: new object[,]
                {
                    { 101L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 83L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 102L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 84L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 103L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 84L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 104L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 85L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 105L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 86L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 106L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 87L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 107L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 88L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 108L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 88L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 109L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 89L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 110L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 90L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 111L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 91L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 112L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 92L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 113L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 92L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 114L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 93L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 115L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 94L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 116L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 95L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 117L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 96L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 118L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 97L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 119L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 98L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 120L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 99L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 121L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 99L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 122L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 100L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 123L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 100L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 124L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 101L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 125L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 102L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 126L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 103L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 127L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 104L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 128L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 104L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 129L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 105L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 130L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 105L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 131L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 106L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 132L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 107L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 133L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 108L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 134L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 109L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 135L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 110L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 136L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 110L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 137L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 111L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 138L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 112L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_versions",
                columns: new[] { "id", "body_json", "created_at", "created_by", "question_id", "updated_at", "version_no" },
                values: new object[,]
                {
                    { 84L, "{\"body\":\"\\u09A6\\u09C1\\u099F\\u09BF \\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0 \\u09B2\\u09AE\\u09CD\\u09AC \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 $3$ \\u098F\\u0995\\u0995 \\u0993 $4$ \\u098F\\u0995\\u0995 \\u09B9\\u09B2\\u09C7 \\u09A4\\u09BE\\u09A6\\u09C7\\u09B0 \\u09B2\\u09AC\\u09CD\\u09A7\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$1$ \\u098F\\u0995\\u0995\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$5$ \\u098F\\u0995\\u0995\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$7$ \\u098F\\u0995\\u0995\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$12$ \\u098F\\u0995\\u0995\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 83L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 85L, "{\"body\":\"\\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09AF\\u09CB\\u0997\\u09C7\\u09B0 \\u0995\\u09CD\\u09B7\\u09C7\\u09A4\\u09CD\\u09B0\\u09C7 \\u0995\\u09CB\\u09A8 \\u09B8\\u09AE\\u09CD\\u09AA\\u09B0\\u09CD\\u0995\\u099F\\u09BF \\u09B8\\u09AC\\u09B8\\u09AE\\u09AF\\u09BC \\u09B8\\u09A4\\u09CD\\u09AF?\",\"options\":[{\"label\":\"ka\",\"body\":\"$\\\\vec{A} \\u002B \\\\vec{B} = \\\\vec{B} \\u002B \\\\vec{A}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$\\\\vec{A} - \\\\vec{B} = \\\\vec{B} - \\\\vec{A}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$|\\\\vec{A} \\u002B \\\\vec{B}| = |\\\\vec{A}| \\u002B |\\\\vec{B}|$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$\\\\vec{A} \\u002B \\\\vec{B} = \\\\vec{A} \\\\times \\\\vec{B}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 84L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 86L, "{\"body\":\"$\\\\vec{A} - \\\\vec{A}$ \\u0995\\u09CB\\u09A8 \\u09A7\\u09B0\\u09A8\\u09C7\\u09B0 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u098F\\u0995\\u0995 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09AE\\u09B0\\u09C7\\u0996 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE\\u09A8 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 85L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 87L, "{\"body\":\"\\u09B8\\u09AE\\u09BE\\u09A8 \\u09AE\\u09BE\\u09A8\\u09C7\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0 \\u09AC\\u09BF\\u09AA\\u09B0\\u09C0\\u09A4 \\u09A6\\u09BF\\u0995\\u09C7 \\u0995\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC\\u09BE \\u0995\\u09B0\\u09B2\\u09C7 \\u09B2\\u09AC\\u09CD\\u09A7\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8\\u2014\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09A4\\u09BF\\u099F\\u09BF\\u09B0 \\u09A6\\u09CD\\u09AC\\u09BF\\u0997\\u09C1\\u09A3\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09A4\\u09BF\\u099F\\u09BF\\u09B0 \\u09B8\\u09AE\\u09BE\\u09A8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AA\\u09CD\\u09B0\\u09A4\\u09BF\\u099F\\u09BF\\u09B0 \\u0985\\u09B0\\u09CD\\u09A7\\u09C7\\u0995\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 86L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 88L, "{\"body\":\"$\\\\vec{A}$ \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u099F\\u09BF \\u0985\\u09A8\\u09C1\\u09AD\\u09C2\\u09AE\\u09BF\\u0995\\u09C7\\u09B0 \\u09B8\\u09BE\\u09A5\\u09C7 $\\\\theta$ \\u0995\\u09CB\\u09A3\\u09C7 \\u0986\\u09A8\\u09A4 \\u09B9\\u09B2\\u09C7 \\u098F\\u09B0 \\u0985\\u09A8\\u09C1\\u09AD\\u09C2\\u09AE\\u09BF\\u0995 \\u0989\\u09AA\\u09BE\\u0982\\u09B6 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$A\\\\cos\\\\theta$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$A\\\\sin\\\\theta$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$A\\\\tan\\\\theta$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$A/\\\\cos\\\\theta$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 87L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 89L, "{\"body\":\"$10\\\\,\\\\text{N}$ \\u09AE\\u09BE\\u09A8\\u09C7\\u09B0 \\u098F\\u0995\\u099F\\u09BF \\u09AC\\u09B2 \\u0985\\u09A8\\u09C1\\u09AD\\u09C2\\u09AE\\u09BF\\u0995\\u09C7\\u09B0 \\u09B8\\u09BE\\u09A5\\u09C7 $30^\\\\circ$ \\u0995\\u09CB\\u09A3\\u09C7 \\u0995\\u09CD\\u09B0\\u09BF\\u09AF\\u09BC\\u09BE \\u0995\\u09B0\\u09C7\\u0964 \\u09AC\\u09B2\\u099F\\u09BF\\u09B0 \\u0989\\u09B2\\u09CD\\u09B2\\u09AE\\u09CD\\u09AC \\u0989\\u09AA\\u09BE\\u0982\\u09B6 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$5\\\\,\\\\text{N}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$5\\\\sqrt{3}\\\\,\\\\text{N}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$10\\\\,\\\\text{N}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$0\\\\,\\\\text{N}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 88L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 90L, "{\"body\":\"\\u09A4\\u09CD\\u09B0\\u09BF\\u09AE\\u09BE\\u09A4\\u09CD\\u09B0\\u09BF\\u0995 \\u09B8\\u09CD\\u09A5\\u09BE\\u09A8\\u09C7 \\u098F\\u0995\\u099F\\u09BF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u0995\\u09C7 \\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u0995\\u09AF\\u09BC\\u099F\\u09BF \\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0 \\u09B2\\u09AE\\u09CD\\u09AC \\u0989\\u09AA\\u09BE\\u0982\\u09B6\\u09C7 \\u09AC\\u09BF\\u09AD\\u09BE\\u099C\\u09A8 \\u0995\\u09B0\\u09BE \\u09AF\\u09BE\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09E8\\u099F\\u09BF\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09E9\\u099F\\u09BF\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09EA\\u099F\\u09BF\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0985\\u09B8\\u0982\\u0996\\u09CD\\u09AF\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 89L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 91L, "{\"body\":\"\\u098F\\u0995\\u099F\\u09BF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0 \\u09B2\\u09AE\\u09CD\\u09AC \\u0989\\u09AA\\u09BE\\u0982\\u09B6\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 $6$ \\u0993 $8$ \\u098F\\u0995\\u0995 \\u09B9\\u09B2\\u09C7 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u099F\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$14$ \\u098F\\u0995\\u0995\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$10$ \\u098F\\u0995\\u0995\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$2$ \\u098F\\u0995\\u0995\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$48$ \\u098F\\u0995\\u0995\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 90L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 92L, "{\"body\":\"$\\\\hat{i} \\\\cdot \\\\hat{i}$ \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$1$\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$\\\\hat{k}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$-1$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 91L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 93L, "{\"body\":\"$\\\\hat{i} \\\\times \\\\hat{j}$ \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$\\\\hat{k}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$-\\\\hat{k}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$1$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 92L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 94L, "{\"body\":\"$\\\\vec{A} = 3\\\\hat{i} \\u002B 4\\\\hat{k}$ \\u09B9\\u09B2\\u09C7 $|\\\\vec{A}|$ \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$7$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$5$\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$25$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$1$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 93L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 95L, "{\"body\":\"\\u09AF\\u09C7\\u0995\\u09CB\\u09A8\\u09CB \\u098F\\u0995\\u0995 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u098F\\u0995\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09A6\\u09C1\\u0987\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09A6\\u09BF\\u0995\\u09C7\\u09B0 \\u0989\\u09AA\\u09B0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09AD\\u09B0 \\u0995\\u09B0\\u09C7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 94L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 96L, "{\"body\":\"\\u098F\\u0995\\u099F\\u09BF \\u0995\\u09A3\\u09BE $(1, 2)\\\\,\\\\text{m}$ \\u09AC\\u09BF\\u09A8\\u09CD\\u09A6\\u09C1 \\u09A5\\u09C7\\u0995\\u09C7 $(4, 6)\\\\,\\\\text{m}$ \\u09AC\\u09BF\\u09A8\\u09CD\\u09A6\\u09C1\\u09A4\\u09C7 \\u0997\\u09C7\\u09B2\\u09C7 \\u09B8\\u09B0\\u09A3\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$5\\\\,\\\\text{m}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$7\\\\,\\\\text{m}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$25\\\\,\\\\text{m}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$3\\\\,\\\\text{m}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 95L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 97L, "{\"body\":\"\\u098F\\u0995\\u099F\\u09BF \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1 \\u09AC\\u09C3\\u09A4\\u09CD\\u09A4\\u09BE\\u0995\\u09BE\\u09B0 \\u09AA\\u09A5\\u09C7 \\u098F\\u0995\\u09AC\\u09BE\\u09B0 \\u09AA\\u09C2\\u09B0\\u09CD\\u09A3 \\u0998\\u09C1\\u09B0\\u09C7 \\u0986\\u0997\\u09C7\\u09B0 \\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE\\u09A8\\u09C7 \\u09AB\\u09BF\\u09B0\\u09C7 \\u098F\\u09B2\\u09C7 \\u098F\\u09B0 \\u09B8\\u09B0\\u09A3 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09AA\\u09B0\\u09BF\\u09A7\\u09BF\\u09B0 \\u09B8\\u09AE\\u09BE\\u09A8\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09AC\\u09CD\\u09AF\\u09BE\\u09B8\\u09C7\\u09B0 \\u09B8\\u09AE\\u09BE\\u09A8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AC\\u09CD\\u09AF\\u09BE\\u09B8\\u09BE\\u09B0\\u09CD\\u09A7\\u09C7\\u09B0 \\u09B8\\u09AE\\u09BE\\u09A8\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 96L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 98L, "{\"body\":\"\\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE\\u09A8 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 $\\\\vec{r} = 2\\\\hat{i} - \\\\hat{j} \\u002B 2\\\\hat{k}\\\\,\\\\text{m}$ \\u09B9\\u09B2\\u09C7 \\u09AE\\u09C2\\u09B2\\u09AC\\u09BF\\u09A8\\u09CD\\u09A6\\u09C1 \\u09A5\\u09C7\\u0995\\u09C7 \\u0995\\u09A3\\u09BE\\u099F\\u09BF\\u09B0 \\u09A6\\u09C2\\u09B0\\u09A4\\u09CD\\u09AC \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$3\\\\,\\\\text{m}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$5\\\\,\\\\text{m}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$9\\\\,\\\\text{m}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$1\\\\,\\\\text{m}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 97L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 99L, "{\"body\":\"\\u09B8\\u09B0\\u09A3 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u0995\\u09BF\\u09B8\\u09C7\\u09B0 \\u0989\\u09AA\\u09B0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09AD\\u09B0 \\u0995\\u09B0\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B6\\u09C1\\u09A7\\u09C1 \\u0985\\u09A4\\u09BF\\u0995\\u09CD\\u09B0\\u09BE\\u09A8\\u09CD\\u09A4 \\u09AA\\u09A5\\u09C7\\u09B0 \\u09A6\\u09C8\\u09B0\\u09CD\\u0998\\u09CD\\u09AF\\u09C7\\u09B0 \\u0989\\u09AA\\u09B0\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u0986\\u09A6\\u09BF \\u0993 \\u09B6\\u09C7\\u09B7 \\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE\\u09A8\\u09C7\\u09B0 \\u0989\\u09AA\\u09B0\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09B6\\u09C1\\u09A7\\u09C1 \\u09B8\\u09AE\\u09AF\\u09BC\\u09C7\\u09B0 \\u0989\\u09AA\\u09B0\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u09AD\\u09B0\\u09C7\\u09B0 \\u0989\\u09AA\\u09B0\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 98L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 100L, "{\"body\":\"$P$ \\u09AE\\u09BE\\u09A8\\u09C7\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09B8\\u09AE\\u09BE\\u09A8 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09A7\\u09CD\\u09AF\\u09AC\\u09B0\\u09CD\\u09A4\\u09C0 \\u0995\\u09CB\\u09A3 $60^\\\\circ$ \\u09B9\\u09B2\\u09C7 \\u09B2\\u09AC\\u09CD\\u09A7\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$P$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$\\\\sqrt{2}P$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$\\\\sqrt{3}P$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$2P$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 99L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 101L, "{\"body\":\"$P$ \\u09AE\\u09BE\\u09A8\\u09C7\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09B8\\u09AE\\u09BE\\u09A8 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09A7\\u09CD\\u09AF\\u09AC\\u09B0\\u09CD\\u09A4\\u09C0 \\u0995\\u09CB\\u09A3 $120^\\\\circ$ \\u09B9\\u09B2\\u09C7 \\u09B2\\u09AC\\u09CD\\u09A7\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$P$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$2P$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$0$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$\\\\sqrt{3}P$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 100L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 102L, "{\"body\":\"$5$ \\u098F\\u0995\\u0995 \\u0993 $3$ \\u098F\\u0995\\u0995 \\u09AE\\u09BE\\u09A8\\u09C7\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09B2\\u09AC\\u09CD\\u09A7\\u09BF\\u09B0 \\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$2$ \\u098F\\u0995\\u0995\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$8$ \\u098F\\u0995\\u0995\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"$15$ \\u098F\\u0995\\u0995\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$\\\\sqrt{34}$ \\u098F\\u0995\\u0995\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 101L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 103L, "{\"body\":\"\\u09A6\\u09C1\\u099F\\u09BF \\u09AC\\u09B2\\u09C7\\u09B0 \\u09AE\\u09A7\\u09CD\\u09AF\\u09AC\\u09B0\\u09CD\\u09A4\\u09C0 \\u0995\\u09CB\\u09A3 \\u0995\\u09A4 \\u09B9\\u09B2\\u09C7 \\u09A4\\u09BE\\u09A6\\u09C7\\u09B0 \\u09B2\\u09AC\\u09CD\\u09A7\\u09BF \\u09B8\\u09AC\\u099A\\u09C7\\u09AF\\u09BC\\u09C7 \\u0995\\u09AE \\u09B9\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"$0^\\\\circ$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$90^\\\\circ$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$180^\\\\circ$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$45^\\\\circ$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 102L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 104L, "{\"body\":\"\\u09A1\\u09C7\\u09B2 \\u0985\\u09AA\\u09BE\\u09B0\\u09C7\\u099F\\u09B0 $\\\\vec{\\\\nabla}$ \\u0995\\u09CB\\u09A8 \\u09B0\\u09BE\\u09B6\\u09BF\\u09B0 \\u0989\\u09AA\\u09B0 \\u09AA\\u09CD\\u09B0\\u09AF\\u09BC\\u09CB\\u0997 \\u0995\\u09B0\\u09B2\\u09C7 \\u0997\\u09CD\\u09B0\\u09C7\\u09A1\\u09BF\\u09AF\\u09BC\\u09C7\\u09A8\\u09CD\\u099F \\u09AA\\u09BE\\u0993\\u09AF\\u09BC\\u09BE \\u09AF\\u09BE\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09CD\\u0995\\u09C7\\u09B2\\u09BE\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u098F\\u0995\\u0995 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 103L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 105L, "{\"body\":\"\\u0995\\u09CB\\u09A8\\u09CB \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u0995\\u09CD\\u09B7\\u09C7\\u09A4\\u09CD\\u09B0\\u09C7\\u09B0 \\u09A1\\u09BE\\u0987\\u09AD\\u09BE\\u09B0\\u099C\\u09C7\\u09A8\\u09CD\\u09B8 \\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09B9\\u09B2\\u09C7 \\u0995\\u09CD\\u09B7\\u09C7\\u09A4\\u09CD\\u09B0\\u099F\\u09BF\\u0995\\u09C7 \\u0995\\u09C0 \\u09AC\\u09B2\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09B2\\u09BF\\u09A8\\u09AF\\u09BC\\u09A1\\u09BE\\u09B2\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u0985\\u0998\\u09C2\\u09B0\\u09CD\\u09A3\\u09A8\\u09B6\\u09C0\\u09B2\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09C1\\u09B7\\u09AE\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0985\\u09B8\\u0982\\u09B0\\u0995\\u09CD\\u09B7\\u09A3\\u09B6\\u09C0\\u09B2\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 104L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 106L, "{\"body\":\"\\u0995\\u09CB\\u09A8\\u09CB \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u0995\\u09CD\\u09B7\\u09C7\\u09A4\\u09CD\\u09B0\\u09C7\\u09B0 \\u0995\\u09BE\\u09B0\\u09CD\\u09B2 \\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09B9\\u09B2\\u09C7 \\u0995\\u09CD\\u09B7\\u09C7\\u09A4\\u09CD\\u09B0\\u099F\\u09BF\\u0995\\u09C7 \\u0995\\u09C0 \\u09AC\\u09B2\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09B2\\u09BF\\u09A8\\u09AF\\u09BC\\u09A1\\u09BE\\u09B2\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u0985\\u0998\\u09C2\\u09B0\\u09CD\\u09A3\\u09A8\\u09B6\\u09C0\\u09B2\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u0998\\u09C2\\u09B0\\u09CD\\u09A3\\u09A8\\u09B6\\u09C0\\u09B2\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0985\\u09B8\\u09AE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 105L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 107L, "{\"body\":\"$\\\\phi = x^2 \\u002B y^2$ \\u09B9\\u09B2\\u09C7 $\\\\vec{\\\\nabla}\\\\phi$ \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$2x\\\\hat{i} \\u002B 2y\\\\hat{j}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$x\\\\hat{i} \\u002B y\\\\hat{j}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$2x \\u002B 2y$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$x^2\\\\hat{i} \\u002B y^2\\\\hat{j}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 106L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 108L, "{\"body\":\"\\u09AC\\u09C7\\u0997-\\u09B8\\u09AE\\u09AF\\u09BC \\u09B2\\u09C7\\u0996\\u099A\\u09BF\\u09A4\\u09CD\\u09B0\\u09C7\\u09B0 \\u09A2\\u09BE\\u09B2 \\u0995\\u09C0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09A6\\u09C7\\u09B6 \\u0995\\u09B0\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09B0\\u09A3\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09A4\\u09CD\\u09AC\\u09B0\\u09A3\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09A6\\u09CD\\u09B0\\u09C1\\u09A4\\u09BF\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AC\\u09B2\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 107L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 109L, "{\"body\":\"\\u09AC\\u09C7\\u0997-\\u09B8\\u09AE\\u09AF\\u09BC \\u09B2\\u09C7\\u0996\\u099A\\u09BF\\u09A4\\u09CD\\u09B0 \\u0993 \\u09B8\\u09AE\\u09AF\\u09BC \\u0985\\u0995\\u09CD\\u09B7\\u09C7\\u09B0 \\u09AE\\u09A7\\u09CD\\u09AF\\u09AC\\u09B0\\u09CD\\u09A4\\u09C0 \\u0995\\u09CD\\u09B7\\u09C7\\u09A4\\u09CD\\u09B0\\u09AB\\u09B2 \\u0995\\u09C0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09A6\\u09C7\\u09B6 \\u0995\\u09B0\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09B0\\u09A3\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09A4\\u09CD\\u09AC\\u09B0\\u09A3\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09AC\\u09B2\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AD\\u09B0\\u09AC\\u09C7\\u0997\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 108L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 110L, "{\"body\":\"\\u09B8\\u09C1\\u09B7\\u09AE \\u09AC\\u09C7\\u0997\\u09C7 \\u09B8\\u09B0\\u09B2\\u09B0\\u09C7\\u0996\\u09BE\\u09AF\\u09BC \\u099A\\u09B2\\u09AE\\u09BE\\u09A8 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u09B0 \\u09A4\\u09CD\\u09AC\\u09B0\\u09A3 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09A7\\u09CD\\u09B0\\u09C1\\u09AC \\u0995\\u09BF\\u09A8\\u09CD\\u09A4\\u09C1 \\u0985\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u0995\\u09CD\\u09B0\\u09AE\\u09B6 \\u09AC\\u09BE\\u09A1\\u09BC\\u09C7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0995\\u09CD\\u09B0\\u09AE\\u09B6 \\u0995\\u09AE\\u09C7\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 109L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 111L, "{\"body\":\"\\u098F\\u0995\\u099F\\u09BF \\u0995\\u09A3\\u09BE\\u09B0 \\u0985\\u09AC\\u09B8\\u09CD\\u09A5\\u09BE\\u09A8 $x = 3t^2 \\u002B 2t\\\\,\\\\text{m}$ \\u09B9\\u09B2\\u09C7 $t = 2\\\\,\\\\text{s}$ \\u09B8\\u09AE\\u09AF\\u09BC\\u09C7 \\u098F\\u09B0 \\u09AC\\u09C7\\u0997 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$14\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$16\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$12\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$8\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 110L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 112L, "{\"body\":\"$A = \\\\begin{pmatrix} 2 \\u0026 0 \\\\\\\\ 0 \\u0026 4 \\\\end{pmatrix}$ \\u09B9\\u09B2\\u09C7 $A^{-1}$ \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$\\\\begin{pmatrix} \\\\frac{1}{2} \\u0026 0 \\\\\\\\ 0 \\u0026 \\\\frac{1}{4} \\\\end{pmatrix}$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$\\\\begin{pmatrix} 2 \\u0026 0 \\\\\\\\ 0 \\u0026 4 \\\\end{pmatrix}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$\\\\begin{pmatrix} 4 \\u0026 0 \\\\\\\\ 0 \\u0026 2 \\\\end{pmatrix}$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$\\\\begin{pmatrix} -2 \\u0026 0 \\\\\\\\ 0 \\u0026 -4 \\\\end{pmatrix}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 111L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 113L, "{\"body\":\"\\u0995\\u09CB\\u09A8 \\u09AC\\u09B0\\u09CD\\u0997 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\\u09C7\\u09B0 \\u09AC\\u09BF\\u09AA\\u09B0\\u09C0\\u09A4 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8 \\u09A5\\u09BE\\u0995\\u09C7 \\u09A8\\u09BE?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AF\\u09BE\\u09B0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09BE\\u09AF\\u09BC\\u0995\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u098F\\u0995\\u0995 \\u09AE\\u09CD\\u09AF\\u09BE\\u099F\\u09CD\\u09B0\\u09BF\\u0995\\u09CD\\u09B8\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09AF\\u09BE\\u09B0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09BE\\u09AF\\u09BC\\u0995\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u09E7\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09AF\\u09BE\\u09B0 \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09BE\\u09AF\\u09BC\\u0995\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u098B\\u09A3\\u09BE\\u09A4\\u09CD\\u09AE\\u0995\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 112L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 101L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 102L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 103L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 104L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 105L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 106L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 107L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 108L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 109L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 110L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 111L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 112L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 113L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 114L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 115L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 116L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 117L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 118L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 119L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 120L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 121L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 122L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 123L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 124L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 125L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 126L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 127L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 128L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 129L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 130L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 131L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 132L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 133L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 134L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 135L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 136L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 137L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_standard_tags",
                keyColumn: "id",
                keyValue: 138L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 84L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 85L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 86L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 87L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 88L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 89L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 90L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 91L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 92L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 93L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 94L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 95L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 96L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 97L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 98L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 99L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 100L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 101L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 102L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 103L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 104L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 105L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 106L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 107L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 108L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 109L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 110L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 111L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 112L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "question_versions",
                keyColumn: "id",
                keyValue: 113L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 83L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 84L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 85L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 86L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 87L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 88L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 89L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 90L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 91L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 92L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 93L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 94L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 95L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 96L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 97L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 98L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 99L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 100L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 101L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 102L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 103L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 104L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 105L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 106L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 107L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 108L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 109L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 110L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 111L);

            migrationBuilder.DeleteData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 112L);
        }
    }
}
