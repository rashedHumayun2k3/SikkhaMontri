using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikkhaMontri.Modules.Questions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SearchBookmarksReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "report_hold_at",
                schema: "questions",
                table: "questions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "search_text",
                schema: "questions",
                table: "questions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                collation: "Latin1_General_100_BIN2");

            migrationBuilder.CreateTable(
                name: "question_bookmarks",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_bookmarks", x => x.id);
                    table.ForeignKey(
                        name: "fk_question_bookmarks_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "questions",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_reports",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    reason = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    status = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    resolved_by = table.Column<long>(type: "bigint", nullable: true),
                    resolved_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    resolution_note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_reports", x => x.id);
                    table.CheckConstraint("ck_question_reports_reason", "reason IN ('wrong_answer','wrong_question','typo','explanation','other')");
                    table.CheckConstraint("ck_question_reports_status", "status IN ('open','fixed','rejected')");
                    table.ForeignKey(
                        name: "fk_question_reports_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "questions",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 1L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "নিচের কোনটি ভেক্টর রাশি? ভর সময় সরণ তাপমাত্রা" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 2L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "vec a = 2 hat i + 3 hat j এবং vec b = 4 hat i - hat j হলে vec a cdot vec b এর মান কত? 5 11 8 -3" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 3L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "দুটি অশূন্য ভেক্টরের ক্রস গুণফল শূন্য হলে ভেক্টর দুটি পরস্পরের— লম্ব সমান্তরাল 45° কোণে আনত 60° কোণে আনত" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 4L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "ভেক্টর সম্পর্কে নিচের তথ্যগুলো লক্ষ করো— নিচের কোনটি সঠিক? একক ভেক্টরের মান এক একক শূন্য ভেক্টরের একটি নির্দিষ্ট দিক আছে সমান ভেক্টরের মান ও দিক একই i ও ii i ও iii ii ও iii i, ii ও iii" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 5L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "একটি নৌকা স্থির পানিতে 5 , text m s -1 বেগে চলতে পারে। নদীর স্রোতের বেগ 3 , text m s -1 এবং নদীর প্রস্থ 200 , text m । নৌকাটিকে স্রোতের লম্ব বরাবর চালালে নদী পার হতে কত সময় লাগবে? 40 সেকেন্ড 50 সেকেন্ড 25 সেকেন্ড 66.7 সেকেন্ড" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 6L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "একটি নৌকা স্থির পানিতে 5 , text m s -1 বেগে চলতে পারে। নদীর স্রোতের বেগ 3 , text m s -1 এবং নদীর প্রস্থ 200 , text m । নৌকাটিকে ঠিক বিপরীত তীরে পৌঁছাতে হলে লব্ধি বেগ কত হবে? 2 , text m s -1 3 , text m s -1 4 , text m s -1 8 , text m s -1" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 7L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "vec p = 3 hat i + 4 hat j এবং vec q = hat i - 2 hat j + 2 hat k দুটি ভেক্টর। একক ভেক্টর কাকে বলে? দুটি ভেক্টরের যোগফল শূন্য হতে পারে কি? ব্যাখ্যা করো। vec p এর মান নির্ণয় করো। vec p ও vec q এর অন্তর্ভুক্ত কোণ নির্ণয় করে মন্তব্য করো।" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 8L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "একটি বস্তুকে 20 , text m s -1 বেগে খাড়া উপরের দিকে নিক্ষেপ করা হলো। বস্তুটি সর্বোচ্চ কত উচ্চতায় উঠবে? ( g = 10 , text m s -2 )" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 9L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "স্কেলার রাশি কাকে বলে?" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 10L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "সরণকে ভেক্টর রাশি বলা হয় কেন? ব্যাখ্যা করো।" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 11L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "n = 3 শক্তিস্তরে সর্বোচ্চ কয়টি ইলেকট্রন থাকতে পারে? 8 18 32 9" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 12L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "শিখা পরীক্ষায় সোডিয়াম লবণ কোন বর্ণের শিখা দেয়? সোনালি হলুদ হালকা বেগুনি নীলাভ সবুজ ইটের মতো লাল" });

            migrationBuilder.UpdateData(
                schema: "questions",
                table: "questions",
                keyColumn: "id",
                keyValue: 13L,
                columns: new[] { "report_hold_at", "search_text" },
                values: new object[] { null, "" });

            migrationBuilder.CreateIndex(
                name: "ix_question_bookmarks_question_id",
                schema: "questions",
                table: "question_bookmarks",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "ix_question_bookmarks_user_public_id_question_id",
                schema: "questions",
                table: "question_bookmarks",
                columns: new[] { "user_public_id", "question_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_question_reports_public_id",
                schema: "questions",
                table: "question_reports",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_question_reports_question_id_status",
                schema: "questions",
                table: "question_reports",
                columns: new[] { "question_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_question_reports_user_public_id_created_at",
                schema: "questions",
                table: "question_reports",
                columns: new[] { "user_public_id", "created_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "question_bookmarks",
                schema: "questions");

            migrationBuilder.DropTable(
                name: "question_reports",
                schema: "questions");

            migrationBuilder.DropColumn(
                name: "report_hold_at",
                schema: "questions",
                table: "questions");

            migrationBuilder.DropColumn(
                name: "search_text",
                schema: "questions",
                table: "questions");
        }
    }
}
