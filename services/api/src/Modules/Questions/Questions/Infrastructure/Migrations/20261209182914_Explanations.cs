using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Questions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Explanations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "explanation_unlocks",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    cq_part = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: false),
                    unlocked_on = table.Column<DateOnly>(type: "date", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_explanation_unlocks", x => x.id);
                    table.ForeignKey(
                        name: "fk_explanation_unlocks_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "questions",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "explanations",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    cq_part = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    body_md = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    author_type = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    ai_model = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: true),
                    status = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    reviewed_by = table.Column<long>(type: "bigint", nullable: true),
                    reviewed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_explanations", x => x.id);
                    table.CheckConstraint("ck_explanations_author_type", "author_type IN ('ai','teacher')");
                    table.CheckConstraint("ck_explanations_cq_part", "cq_part IS NULL OR cq_part IN ('ka','kha','ga','gha')");
                    table.CheckConstraint("ck_explanations_status", "status IN ('draft','approved')");
                    table.ForeignKey(
                        name: "fk_explanations_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "questions",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "explanations",
                columns: new[] { "id", "ai_model", "author_type", "body_md", "cq_part", "created_at", "question_id", "reviewed_at", "reviewed_by", "status", "updated_at" },
                values: new object[,]
                {
                    { 1L, null, "teacher", "ভর, সময় ও তাপমাত্রা প্রকাশ করতে শুধু মান লাগে, তাই এরা স্কেলার রাশি। সরণ প্রকাশে মানের সঙ্গে দিকও লাগে, তাই সরণ ভেক্টর রাশি। সঠিক উত্তর: **(গ) সরণ**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, null, "teacher", "ডট গুণফল: $\\vec{A} \\cdot \\vec{B} = A_x B_x + A_y B_y = (2)(4) + (3)(-1) = 8 - 3 = 5$। সঠিক উত্তর: **(ক) $5$**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, null, "teacher", "ধাপ ১: $\\vec{P} \\cdot \\vec{Q} = (3)(1) + (4)(-2) + (0)(2) = -5$।\n\nধাপ ২: $|\\vec{P}| = 5$, $|\\vec{Q}| = \\sqrt{1 + 4 + 4} = 3$।\n\nধাপ ৩: $\\cos\\theta = \\frac{-5}{15} = -\\frac{1}{3}$, তাই $\\theta = \\cos^{-1}(-\\tfrac{1}{3}) \\approx 109.5^\\circ$।", "gha", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, null, "teacher", "খসড়া ব্যাখ্যা: এখনো অনুমোদন হয়নি, তাই ছাত্রছাত্রীরা দেখবে না।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 3L, null, null, "draft", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, null, "teacher", "প্রতিটি তথ্য আলাদা করে যাচাই করো: যে তথ্যগুলো সংজ্ঞার সঙ্গে মেলে সেগুলো সঠিক। একক ভেক্টরের মান সবসময় এক একক, তাই (i) সঠিক। সঠিক উত্তর: **(খ) i ও iii**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, null, "teacher", "স্রোতের লম্ব বরাবর চালালে নদী পার হওয়ার সময় শুধু নৌকার নিজস্ব বেগের উপর নির্ভর করে: $t = \\frac{d}{v}$। স্রোত শুধু নৌকাকে ভাটির দিকে সরিয়ে দেয়, সময় বাড়ায় না।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, null, "teacher", "ঠিক বিপরীত তীরে পৌঁছাতে লব্ধি বেগ তীরের লম্ব বরাবর হতে হবে। তখন $v_{\\text{লব্ধি}} = \\sqrt{v^2 - u^2}$, যেখানে $v$ নৌকার বেগ ও $u$ স্রোতের বেগ।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, null, "teacher", "কোনো শক্তিস্তরে সর্বোচ্চ ইলেকট্রন সংখ্যা $2n^2$। $n = 3$ হলে $2 \\times 3^2 = 18$।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 11L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, null, "teacher", "সোডিয়াম লবণ শিখায় উজ্জ্বল সোনালি হলুদ বর্ণ দেয়। সঠিক উত্তর: **(ক)**।", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 12L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, null, "teacher", "ভেক্টরের মান $|\\vec{P}| = \\sqrt{P_x^2 + P_y^2 + P_z^2} = \\sqrt{3^2 + 4^2 + 0^2} = \\sqrt{25} = 5$ একক।", "ga", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "approved", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "ix_explanation_unlocks_question_id",
                schema: "questions",
                table: "explanation_unlocks",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "ix_explanation_unlocks_user_public_id_question_id_cq_part_unlocked_on",
                schema: "questions",
                table: "explanation_unlocks",
                columns: new[] { "user_public_id", "question_id", "cq_part", "unlocked_on" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_explanation_unlocks_user_public_id_unlocked_on",
                schema: "questions",
                table: "explanation_unlocks",
                columns: new[] { "user_public_id", "unlocked_on" });

            migrationBuilder.CreateIndex(
                name: "ix_explanations_question_id_cq_part_status",
                schema: "questions",
                table: "explanations",
                columns: new[] { "question_id", "cq_part", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "explanation_unlocks",
                schema: "questions");

            migrationBuilder.DropTable(
                name: "explanations",
                schema: "questions");
        }
    }
}
