using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikkhaMontri.Modules.Exams.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Attempts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "paper_id",
                schema: "exams",
                table: "exam_questions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "question_public_id",
                schema: "exams",
                table: "exam_questions",
                type: "varchar(12)",
                unicode: false,
                maxLength: 12,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "question_type",
                schema: "exams",
                table: "exam_questions",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "subject_id",
                schema: "exams",
                table: "exam_questions",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "exam_attempts",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    exam_id = table.Column<long>(type: "bigint", nullable: false),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    status = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    started_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    deadline_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    submitted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    auto_submitted = table.Column<bool>(type: "bit", nullable: false),
                    time_taken_sec = table.Column<int>(type: "int", nullable: true),
                    correct_count = table.Column<int>(type: "int", nullable: false),
                    wrong_count = table.Column<int>(type: "int", nullable: false),
                    skipped_count = table.Column<int>(type: "int", nullable: false),
                    score = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                    accuracy_pct = table.Column<int>(type: "int", nullable: false),
                    correct_for_points = table.Column<int>(type: "int", nullable: false),
                    points_awarded = table.Column<int>(type: "int", nullable: true),
                    is_ranked = table.Column<bool>(type: "bit", nullable: false),
                    submit_key = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exam_attempts", x => x.id);
                    table.CheckConstraint("ck_exam_attempts_status", "status IN ('in_progress','submitted')");
                    table.ForeignKey(
                        name: "fk_exam_attempts_exams_exam_id",
                        column: x => x.exam_id,
                        principalSchema: "exams",
                        principalTable: "exams",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_question_stats",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    attempt_count = table.Column<int>(type: "int", nullable: false),
                    last_answer_correct = table.Column<bool>(type: "bit", nullable: false),
                    last_attempted_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    last_correct_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_mistake = table.Column<bool>(type: "bit", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_question_stats", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_subject_stats",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    subject_id = table.Column<long>(type: "bigint", nullable: false),
                    correct = table.Column<int>(type: "int", nullable: false),
                    wrong = table.Column<int>(type: "int", nullable: false),
                    skipped = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_subject_stats", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_topic_progress",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    topic_id = table.Column<long>(type: "bigint", nullable: false),
                    chapter_id = table.Column<long>(type: "bigint", nullable: true),
                    subject_id = table.Column<long>(type: "bigint", nullable: true),
                    attempted = table.Column<int>(type: "int", nullable: false),
                    correct = table.Column<int>(type: "int", nullable: false),
                    last_practiced_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_topic_progress", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "attempt_answers",
                schema: "exams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    attempt_id = table.Column<long>(type: "bigint", nullable: false),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    selected_option = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    is_correct = table.Column<bool>(type: "bit", nullable: true),
                    marks_awarded = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    answered_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attempt_answers", x => x.id);
                    table.CheckConstraint("ck_attempt_answers_option", "selected_option IN ('ka','kha','ga','gha')");
                    table.ForeignKey(
                        name: "fk_attempt_answers_exam_attempts_attempt_id",
                        column: x => x.attempt_id,
                        principalSchema: "exams",
                        principalTable: "exam_attempts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_attempt_answers_attempt_id_question_id",
                schema: "exams",
                table: "attempt_answers",
                columns: new[] { "attempt_id", "question_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exam_attempts_exam_id_is_ranked_score",
                schema: "exams",
                table: "exam_attempts",
                columns: new[] { "exam_id", "is_ranked", "score" });

            migrationBuilder.CreateIndex(
                name: "ix_exam_attempts_public_id",
                schema: "exams",
                table: "exam_attempts",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exam_attempts_status_deadline_at",
                schema: "exams",
                table: "exam_attempts",
                columns: new[] { "status", "deadline_at" });

            migrationBuilder.CreateIndex(
                name: "ix_exam_attempts_user_public_id_exam_id",
                schema: "exams",
                table: "exam_attempts",
                columns: new[] { "user_public_id", "exam_id" },
                unique: true,
                filter: "[status] = 'in_progress'");

            migrationBuilder.CreateIndex(
                name: "ix_exam_attempts_user_public_id_submitted_at",
                schema: "exams",
                table: "exam_attempts",
                columns: new[] { "user_public_id", "submitted_at" });

            migrationBuilder.CreateIndex(
                name: "ix_user_question_stats_user_public_id_is_mistake",
                schema: "exams",
                table: "user_question_stats",
                columns: new[] { "user_public_id", "is_mistake" });

            migrationBuilder.CreateIndex(
                name: "ix_user_question_stats_user_public_id_question_id",
                schema: "exams",
                table: "user_question_stats",
                columns: new[] { "user_public_id", "question_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_subject_stats_user_public_id_subject_id",
                schema: "exams",
                table: "user_subject_stats",
                columns: new[] { "user_public_id", "subject_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_topic_progress_user_public_id_topic_id",
                schema: "exams",
                table: "user_topic_progress",
                columns: new[] { "user_public_id", "topic_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "attempt_answers",
                schema: "exams");

            migrationBuilder.DropTable(
                name: "user_question_stats",
                schema: "exams");

            migrationBuilder.DropTable(
                name: "user_subject_stats",
                schema: "exams");

            migrationBuilder.DropTable(
                name: "user_topic_progress",
                schema: "exams");

            migrationBuilder.DropTable(
                name: "exam_attempts",
                schema: "exams");

            migrationBuilder.DropColumn(
                name: "paper_id",
                schema: "exams",
                table: "exam_questions");

            migrationBuilder.DropColumn(
                name: "question_public_id",
                schema: "exams",
                table: "exam_questions");

            migrationBuilder.DropColumn(
                name: "question_type",
                schema: "exams",
                table: "exam_questions");

            migrationBuilder.DropColumn(
                name: "subject_id",
                schema: "exams",
                table: "exam_questions");
        }
    }
}
