using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikkhaMontri.Modules.Exams.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialExams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "exams");

            migrationBuilder.CreateTable(
                name: "exams",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    kind = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    source_paper_id = table.Column<long>(type: "bigint", nullable: true),
                    created_by = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: true),
                    question_type = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    syllabus = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    question_count = table.Column<int>(type: "int", nullable: false),
                    duration_min = table.Column<int>(type: "int", nullable: true),
                    total_marks = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                    negative_marking = table.Column<bool>(type: "bit", nullable: false),
                    negative_mark_value = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    include_past_mistakes = table.Column<bool>(type: "bit", nullable: false),
                    idempotency_key = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true),
                    request_hash = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exams", x => x.id);
                    table.CheckConstraint("ck_exams_kind", "kind IN ('mock','source_paper','quick_practice','live','weekly','ai_generated')");
                    table.CheckConstraint("ck_exams_question_type", "question_type IN ('mcq','cq','written')");
                    table.CheckConstraint("ck_exams_syllabus", "syllabus IN ('full','short')");
                });

            migrationBuilder.CreateTable(
                name: "exam_questions",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    exam_id = table.Column<long>(type: "bigint", nullable: false),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    question_version = table.Column<int>(type: "int", nullable: false),
                    position = table.Column<int>(type: "int", nullable: false),
                    marks = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    chapter_id = table.Column<long>(type: "bigint", nullable: true),
                    topic_id = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exam_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_exam_questions_exams_exam_id",
                        column: x => x.exam_id,
                        principalSchema: "exams",
                        principalTable: "exams",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exam_scopes",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    exam_id = table.Column<long>(type: "bigint", nullable: false),
                    subject_id = table.Column<long>(type: "bigint", nullable: false),
                    paper_id = table.Column<long>(type: "bigint", nullable: true),
                    chapter_id = table.Column<long>(type: "bigint", nullable: false),
                    topic_id = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exam_scopes", x => x.id);
                    table.ForeignKey(
                        name: "fk_exam_scopes_exams_exam_id",
                        column: x => x.exam_id,
                        principalSchema: "exams",
                        principalTable: "exams",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exam_standards",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    exam_id = table.Column<long>(type: "bigint", nullable: false),
                    standard_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exam_standards", x => x.id);
                    table.ForeignKey(
                        name: "fk_exam_standards_exams_exam_id",
                        column: x => x.exam_id,
                        principalSchema: "exams",
                        principalTable: "exams",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_exam_questions_exam_id_position",
                schema: "exams",
                table: "exam_questions",
                columns: new[] { "exam_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exam_questions_question_id",
                schema: "exams",
                table: "exam_questions",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "ix_exam_scopes_exam_id",
                schema: "exams",
                table: "exam_scopes",
                column: "exam_id");

            migrationBuilder.CreateIndex(
                name: "ix_exam_standards_exam_id_standard_id",
                schema: "exams",
                table: "exam_standards",
                columns: new[] { "exam_id", "standard_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exams_created_by_idempotency_key",
                schema: "exams",
                table: "exams",
                columns: new[] { "created_by", "idempotency_key" },
                unique: true,
                filter: "[idempotency_key] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_exams_created_by_kind_created_at",
                schema: "exams",
                table: "exams",
                columns: new[] { "created_by", "kind", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_exams_public_id",
                schema: "exams",
                table: "exams",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exams_source_paper_id",
                schema: "exams",
                table: "exams",
                column: "source_paper_id",
                unique: true,
                filter: "[kind] = 'source_paper'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "exam_questions",
                schema: "exams");

            migrationBuilder.DropTable(
                name: "exam_scopes",
                schema: "exams");

            migrationBuilder.DropTable(
                name: "exam_standards",
                schema: "exams");

            migrationBuilder.DropTable(
                name: "exams",
                schema: "exams");
        }
    }
}
