using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Questions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class QuestionBank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "questions");

            migrationBuilder.CreateTable(
                name: "question_stimuli",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    body_md = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_stimuli", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "source_papers",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    kind = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    title_bn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    institution_id = table.Column<long>(type: "bigint", nullable: true),
                    admission_unit_id = table.Column<long>(type: "bigint", nullable: true),
                    subject_id = table.Column<long>(type: "bigint", nullable: true),
                    paper_id = table.Column<long>(type: "bigint", nullable: true),
                    year = table.Column<int>(type: "int", nullable: false),
                    session_label = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    filter = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    duration_min = table.Column<int>(type: "int", nullable: true),
                    total_marks = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: true),
                    is_free = table.Column<bool>(type: "bit", nullable: false),
                    is_published = table.Column<bool>(type: "bit", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_source_papers", x => x.id);
                    table.CheckConstraint("ck_source_papers_filter", "filter IS NULL OR filter IN ('board','madrasa','college')");
                    table.CheckConstraint("ck_source_papers_kind", "kind IN ('board_mcq','board_cq','test_paper','admission_mcq','admission_written','bcs','ntrca')");
                });

            migrationBuilder.CreateTable(
                name: "questions",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    type = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    subject_id = table.Column<long>(type: "bigint", nullable: false),
                    paper_id = table.Column<long>(type: "bigint", nullable: true),
                    chapter_id = table.Column<long>(type: "bigint", nullable: true),
                    topic_id = table.Column<long>(type: "bigint", nullable: true),
                    stimulus_id = table.Column<long>(type: "bigint", nullable: true),
                    stimulus_order = table.Column<int>(type: "int", nullable: true),
                    difficulty = table.Column<byte>(type: "tinyint", nullable: false),
                    marks = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    current_version = table.Column<int>(type: "int", nullable: false),
                    published_version = table.Column<int>(type: "int", nullable: true),
                    author_id = table.Column<long>(type: "bigint", nullable: true),
                    reviewer_id = table.Column<long>(type: "bigint", nullable: true),
                    publish_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    published_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_questions", x => x.id);
                    table.CheckConstraint("ck_questions_difficulty", "difficulty BETWEEN 1 AND 5");
                    table.CheckConstraint("ck_questions_published_version", "status <> 'published' OR published_version IS NOT NULL");
                    table.CheckConstraint("ck_questions_status", "status IN ('draft','in_review','changes_requested','approved','published','archived')");
                    table.CheckConstraint("ck_questions_type", "type IN ('mcq','mcq_statement','cq','written','knowledge','comprehension')");
                    table.ForeignKey(
                        name: "fk_questions_stimuli_stimulus_id",
                        column: x => x.stimulus_id,
                        principalSchema: "questions",
                        principalTable: "question_stimuli",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "question_source_labels",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    teacher_id = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_source_labels", x => x.id);
                    table.ForeignKey(
                        name: "fk_question_source_labels_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "questions",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_standard_tags",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    standard_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_standard_tags", x => x.id);
                    table.ForeignKey(
                        name: "fk_question_standard_tags_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "questions",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_versions",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    version_no = table.Column<int>(type: "int", nullable: false),
                    body_json = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_versions", x => x.id);
                    table.ForeignKey(
                        name: "fk_question_versions_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "questions",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "source_paper_questions",
                schema: "questions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    source_paper_id = table.Column<long>(type: "bigint", nullable: false),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    question_no = table.Column<int>(type: "int", nullable: false),
                    marks = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_source_paper_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_source_paper_questions_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "questions",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_source_paper_questions_source_papers_source_paper_id",
                        column: x => x.source_paper_id,
                        principalSchema: "questions",
                        principalTable: "source_papers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_stimuli",
                columns: new[] { "id", "body_md", "created_at", "public_id", "updated_at" },
                values: new object[] { 1L, "একটি নৌকা স্থির পানিতে $5\\,\\text{m s}^{-1}$ বেগে চলতে পারে। নদীর স্রোতের বেগ $3\\,\\text{m s}^{-1}$ এবং নদীর প্রস্থ $200\\,\\text{m}$।", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "st_mrWin7neK", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "questions",
                columns: new[] { "id", "author_id", "chapter_id", "created_at", "current_version", "deleted_at", "difficulty", "marks", "paper_id", "public_id", "publish_at", "published_at", "published_version", "reviewer_id", "status", "stimulus_id", "stimulus_order", "subject_id", "topic_id", "type", "updated_at" },
                values: new object[,]
                {
                    { 1L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, (byte)1, 1m, 1L, "q_d8JXuKB2jD", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 1L, 1L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_5CvsVnef4M", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 1L, 9L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_f3qRNMCDW4", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 1L, 10L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_SshrcENkbz", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 1L, 2L, "mcq_statement", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 10m, 1L, "q_wcsgiLE8Bn", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 1L, null, "cq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 5m, 1L, "q_vXjQFpH5gM", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 1L, 14L, "written", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 1L, "q_UU6CRtsDaX", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 1L, 1L, "knowledge", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 2m, 1L, "q_7xhUKhsAvM", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 1L, 1L, "comprehension", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 3L, "q_VxauApjy9M", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 2L, 18L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, null, 23L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)1, 1m, 3L, "q_ye2ejMMCZf", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", null, null, 2L, 21L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_kt2MKscvi8", null, null, null, null, "draft", null, null, 1L, 9L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "source_papers",
                columns: new[] { "id", "admission_unit_id", "created_at", "deleted_at", "duration_min", "filter", "institution_id", "is_free", "is_published", "kind", "paper_id", "public_id", "session_label", "subject_id", "title_bn", "total_marks", "updated_at", "year" },
                values: new object[,]
                {
                    { 1L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 25, "board", 21L, true, true, "board_mcq", 1L, "sp_Csg9RRx6f", null, 1L, "ঢাকা বোর্ড ২০২৫ · পদার্থবিজ্ঞান ১ম পত্র", 25m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 },
                    { 2L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 60, null, 1L, true, true, "admission_mcq", null, "sp_G3yzqaKbg", "24-25", null, "বুয়েট ২০২৪-২৫", 60m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 },
                    { 3L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 180, null, 1L, true, true, "admission_written", null, "sp_Jpdjc3hEn", "24-25", null, "বুয়েট ২০২৪-২৫ (লিখিত)", 400m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 },
                    { 4L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 150, "board", 21L, true, true, "board_cq", 1L, "sp_jAubgqjeD", null, 1L, "ঢাকা বোর্ড ২০২৫ · পদার্থবিজ্ঞান ১ম পত্র (সৃজনশীল)", 50m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2025 },
                    { 5L, null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 25, "board", 21L, true, false, "board_mcq", 1L, "sp_424vnaPBX", null, 1L, "খসড়া প্রশ্নপত্র (অপ্রকাশিত)", 25m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2024 }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_standard_tags",
                columns: new[] { "id", "created_at", "question_id", "standard_id", "updated_at" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 3L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 4L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 7L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 8L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 9L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 10L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 11L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 11L, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 12L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 13L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_versions",
                columns: new[] { "id", "body_json", "created_at", "created_by", "question_id", "updated_at", "version_no" },
                values: new object[,]
                {
                    { 1L, "{\"body\":\"\\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8\\u099F\\u09BF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AD\\u09B0\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B8\\u09AE\\u09AF\\u09BC\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09B0\\u09A3\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09A4\\u09BE\\u09AA\\u09AE\\u09BE\\u09A4\\u09CD\\u09B0\\u09BE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2L, "{\"body\":\"$\\\\vec{A} = 2\\\\hat{i} \\u002B 3\\\\hat{j}$ \\u098F\\u09AC\\u0982 $\\\\vec{B} = 4\\\\hat{i} - \\\\hat{j}$ \\u09B9\\u09B2\\u09C7 $\\\\vec{A} \\\\cdot \\\\vec{B}$ \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0995\\u09A4?\",\"options\":[{\"label\":\"ka\",\"body\":\"$5$\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"$11$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$8$\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"$-3$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 3L, "{\"body\":\"\\u09A6\\u09C1\\u099F\\u09BF \\u0985\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u0995\\u09CD\\u09B0\\u09B8 \\u0997\\u09C1\\u09A3\\u09AB\\u09B2 \\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09B9\\u09B2\\u09C7 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0\\u09C7\\u09B0\\u2014\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B2\\u09AE\\u09CD\\u09AC\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B8\\u09AE\\u09BE\\u09A8\\u09CD\\u09A4\\u09B0\\u09BE\\u09B2\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09EA\\u09EB\\u00B0 \\u0995\\u09CB\\u09A3\\u09C7 \\u0986\\u09A8\\u09A4\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09EC\\u09E6\\u00B0 \\u0995\\u09CB\\u09A3\\u09C7 \\u0986\\u09A8\\u09A4\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 4L, "{\"body\":\"\\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09B8\\u09AE\\u09CD\\u09AA\\u09B0\\u09CD\\u0995\\u09C7 \\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u09A4\\u09A5\\u09CD\\u09AF\\u0997\\u09C1\\u09B2\\u09CB \\u09B2\\u0995\\u09CD\\u09B7 \\u0995\\u09B0\\u09CB\\u2014\\n\\n\\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8\\u099F\\u09BF \\u09B8\\u09A0\\u09BF\\u0995?\",\"options\":[{\"label\":\"ka\",\"body\":\"i \\u0993 ii\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"i \\u0993 iii\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"ii \\u0993 iii\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"i, ii \\u0993 iii\",\"isCorrect\":false}],\"statements\":[{\"numeral\":\"i\",\"body\":\"\\u098F\\u0995\\u0995 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u098F\\u0995 \\u098F\\u0995\\u0995\"},{\"numeral\":\"ii\",\"body\":\"\\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u098F\\u0995\\u099F\\u09BF \\u09A8\\u09BF\\u09B0\\u09CD\\u09A6\\u09BF\\u09B7\\u09CD\\u099F \\u09A6\\u09BF\\u0995 \\u0986\\u099B\\u09C7\"},{\"numeral\":\"iii\",\"body\":\"\\u09B8\\u09AE\\u09BE\\u09A8 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u0993 \\u09A6\\u09BF\\u0995 \\u098F\\u0995\\u0987\"}],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 7L, "{\"body\":\"$\\\\vec{P} = 3\\\\hat{i} \\u002B 4\\\\hat{j}$ \\u098F\\u09AC\\u0982 $\\\\vec{Q} = \\\\hat{i} - 2\\\\hat{j} \\u002B 2\\\\hat{k}$ \\u09A6\\u09C1\\u099F\\u09BF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u0964\",\"options\":[],\"statements\":[],\"cqParts\":[{\"part\":\"ka\",\"kind\":\"knowledge\",\"marks\":1,\"body\":\"\\u098F\\u0995\\u0995 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u0995\\u09BE\\u0995\\u09C7 \\u09AC\\u09B2\\u09C7?\",\"answer\":\"\\u09AF\\u09C7 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AE\\u09BE\\u09A8 \\u098F\\u0995 \\u098F\\u0995\\u0995, \\u09A4\\u09BE\\u0995\\u09C7 \\u098F\\u0995\\u0995 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09AC\\u09B2\\u09C7\\u0964\"},{\"part\":\"kha\",\"kind\":\"comprehension\",\"marks\":2,\"body\":\"\\u09A6\\u09C1\\u099F\\u09BF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0\\u09C7\\u09B0 \\u09AF\\u09CB\\u0997\\u09AB\\u09B2 \\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09B9\\u09A4\\u09C7 \\u09AA\\u09BE\\u09B0\\u09C7 \\u0995\\u09BF? \\u09AC\\u09CD\\u09AF\\u09BE\\u0996\\u09CD\\u09AF\\u09BE \\u0995\\u09B0\\u09CB\\u0964\",\"answer\":\"\\u09AA\\u09BE\\u09B0\\u09C7\\u0964 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF\\u09B0 \\u09AE\\u09BE\\u09A8 \\u09B8\\u09AE\\u09BE\\u09A8 \\u098F\\u09AC\\u0982 \\u09A6\\u09BF\\u0995 \\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0 \\u09AC\\u09BF\\u09AA\\u09B0\\u09C0\\u09A4 \\u09B9\\u09B2\\u09C7 \\u09A4\\u09BE\\u09A6\\u09C7\\u09B0 \\u09AF\\u09CB\\u0997\\u09AB\\u09B2 \\u09B6\\u09C2\\u09A8\\u09CD\\u09AF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09B9\\u09AF\\u09BC\\u0964\"},{\"part\":\"ga\",\"kind\":\"application\",\"marks\":3,\"body\":\"$\\\\vec{P}$ \\u098F\\u09B0 \\u09AE\\u09BE\\u09A8 \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09AF\\u09BC \\u0995\\u09B0\\u09CB\\u0964\",\"answer\":\"$|\\\\vec{P}| = \\\\sqrt{3^2 \\u002B 4^2} = \\\\sqrt{25} = 5$ \\u098F\\u0995\\u0995\\u0964\"},{\"part\":\"gha\",\"kind\":\"higher\",\"marks\":4,\"body\":\"$\\\\vec{P}$ \\u0993 $\\\\vec{Q}$ \\u098F\\u09B0 \\u0985\\u09A8\\u09CD\\u09A4\\u09B0\\u09CD\\u09AD\\u09C1\\u0995\\u09CD\\u09A4 \\u0995\\u09CB\\u09A3 \\u09A8\\u09BF\\u09B0\\u09CD\\u09A3\\u09AF\\u09BC \\u0995\\u09B0\\u09C7 \\u09AE\\u09A8\\u09CD\\u09A4\\u09AC\\u09CD\\u09AF \\u0995\\u09B0\\u09CB\\u0964\",\"answer\":\"$\\\\vec{P} \\\\cdot \\\\vec{Q} = 3 - 8 \\u002B 0 = -5$, $|\\\\vec{Q}| = 3$\\u0964 \\u09A4\\u09BE\\u0987 $\\\\cos\\\\theta = \\\\frac{-5}{5 \\\\times 3} = -\\\\frac{1}{3}$, \\u0985\\u09B0\\u09CD\\u09A5\\u09BE\\u09CE $\\\\theta \\\\approx 109.5^\\\\circ$\\u0964 \\u0995\\u09CB\\u09A3\\u099F\\u09BF \\u09B8\\u09CD\\u09A5\\u09C2\\u09B2\\u0995\\u09CB\\u09A3, \\u09A4\\u09BE\\u0987 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09A6\\u09C1\\u099F\\u09BF \\u09AA\\u09B0\\u09B8\\u09CD\\u09AA\\u09B0\\u09C7\\u09B0 \\u09AC\\u09BF\\u09AA\\u09B0\\u09C0\\u09A4\\u09AE\\u09C1\\u0996\\u09C0 \\u0989\\u09AA\\u09BE\\u0982\\u09B6 \\u09A7\\u09BE\\u09B0\\u09A3 \\u0995\\u09B0\\u09C7\\u0964\"}],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 8L, "{\"body\":\"\\u098F\\u0995\\u099F\\u09BF \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u0995\\u09C7 $20\\\\,\\\\text{m s}^{-1}$ \\u09AC\\u09C7\\u0997\\u09C7 \\u0996\\u09BE\\u09A1\\u09BC\\u09BE \\u0989\\u09AA\\u09B0\\u09C7\\u09B0 \\u09A6\\u09BF\\u0995\\u09C7 \\u09A8\\u09BF\\u0995\\u09CD\\u09B7\\u09C7\\u09AA \\u0995\\u09B0\\u09BE \\u09B9\\u09B2\\u09CB\\u0964 \\u09AC\\u09B8\\u09CD\\u09A4\\u09C1\\u099F\\u09BF \\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u0995\\u09A4 \\u0989\\u099A\\u09CD\\u099A\\u09A4\\u09BE\\u09AF\\u09BC \\u0989\\u09A0\\u09AC\\u09C7? ($g = 10\\\\,\\\\text{m s}^{-2}$)\",\"options\":[],\"statements\":[],\"cqParts\":[],\"answer\":\"\\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u0989\\u099A\\u09CD\\u099A\\u09A4\\u09BE\\u09AF\\u09BC \\u09AC\\u09C7\\u0997 \\u09B6\\u09C2\\u09A8\\u09CD\\u09AF\\u0964 $v^2 = u^2 - 2gh$ \\u09A5\\u09C7\\u0995\\u09C7 $h = \\\\frac{u^2}{2g} = \\\\frac{400}{20} = 20\\\\,\\\\text{m}$\\u0964\"}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 8L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 9L, "{\"body\":\"\\u09B8\\u09CD\\u0995\\u09C7\\u09B2\\u09BE\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF \\u0995\\u09BE\\u0995\\u09C7 \\u09AC\\u09B2\\u09C7?\",\"options\":[],\"statements\":[],\"cqParts\":[],\"answer\":\"\\u09AF\\u09C7 \\u09B0\\u09BE\\u09B6\\u09BF\\u0995\\u09C7 \\u09B6\\u09C1\\u09A7\\u09C1 \\u09AE\\u09BE\\u09A8 \\u09A6\\u09BF\\u09AF\\u09BC\\u09C7 \\u09B8\\u09AE\\u09CD\\u09AA\\u09C2\\u09B0\\u09CD\\u09A3\\u09AD\\u09BE\\u09AC\\u09C7 \\u09AA\\u09CD\\u09B0\\u0995\\u09BE\\u09B6 \\u0995\\u09B0\\u09BE \\u09AF\\u09BE\\u09AF\\u09BC, \\u09A6\\u09BF\\u0995\\u09C7\\u09B0 \\u09AA\\u09CD\\u09B0\\u09AF\\u09BC\\u09CB\\u099C\\u09A8 \\u09B9\\u09AF\\u09BC \\u09A8\\u09BE, \\u09A4\\u09BE\\u0995\\u09C7 \\u09B8\\u09CD\\u0995\\u09C7\\u09B2\\u09BE\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF \\u09AC\\u09B2\\u09C7\\u0964\"}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 10L, "{\"body\":\"\\u09B8\\u09B0\\u09A3\\u0995\\u09C7 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF \\u09AC\\u09B2\\u09BE \\u09B9\\u09AF\\u09BC \\u0995\\u09C7\\u09A8? \\u09AC\\u09CD\\u09AF\\u09BE\\u0996\\u09CD\\u09AF\\u09BE \\u0995\\u09B0\\u09CB\\u0964\",\"options\":[],\"statements\":[],\"cqParts\":[],\"answer\":\"\\u09B8\\u09B0\\u09A3 \\u09AA\\u09CD\\u09B0\\u0995\\u09BE\\u09B6 \\u0995\\u09B0\\u09A4\\u09C7 \\u09AE\\u09BE\\u09A8\\u09C7\\u09B0 \\u09B8\\u0999\\u09CD\\u0997\\u09C7 \\u09A6\\u09BF\\u0995\\u0993 \\u09B2\\u09BE\\u0997\\u09C7\\u2014\\u0995\\u09A4 \\u09A6\\u09C2\\u09B0 \\u098F\\u09AC\\u0982 \\u0995\\u09CB\\u09A8 \\u09A6\\u09BF\\u0995\\u09C7 \\u09B8\\u09B0\\u09C7\\u099B\\u09C7\\u0964 \\u09AE\\u09BE\\u09A8 \\u0993 \\u09A6\\u09BF\\u0995 \\u09A6\\u09C1\\u099F\\u09CB\\u0987 \\u09A5\\u09BE\\u0995\\u09BE\\u09AF\\u09BC \\u09B8\\u09B0\\u09A3 \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF\\u0964\"}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 10L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 11L, "{\"body\":\"$n = 3$ \\u09B6\\u0995\\u09CD\\u09A4\\u09BF\\u09B8\\u09CD\\u09A4\\u09B0\\u09C7 \\u09B8\\u09B0\\u09CD\\u09AC\\u09CB\\u099A\\u09CD\\u099A \\u0995\\u09AF\\u09BC\\u099F\\u09BF \\u0987\\u09B2\\u09C7\\u0995\\u099F\\u09CD\\u09B0\\u09A8 \\u09A5\\u09BE\\u0995\\u09A4\\u09C7 \\u09AA\\u09BE\\u09B0\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09EE\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09E7\\u09EE\",\"isCorrect\":true},{\"label\":\"ga\",\"body\":\"\\u09E9\\u09E8\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09EF\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 11L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 12L, "{\"body\":\"\\u09B6\\u09BF\\u0996\\u09BE \\u09AA\\u09B0\\u09C0\\u0995\\u09CD\\u09B7\\u09BE\\u09AF\\u09BC \\u09B8\\u09CB\\u09A1\\u09BF\\u09AF\\u09BC\\u09BE\\u09AE \\u09B2\\u09AC\\u09A3 \\u0995\\u09CB\\u09A8 \\u09AC\\u09B0\\u09CD\\u09A3\\u09C7\\u09B0 \\u09B6\\u09BF\\u0996\\u09BE \\u09A6\\u09C7\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09B8\\u09CB\\u09A8\\u09BE\\u09B2\\u09BF \\u09B9\\u09B2\\u09C1\\u09A6\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09B9\\u09BE\\u09B2\\u0995\\u09BE \\u09AC\\u09C7\\u0997\\u09C1\\u09A8\\u09BF\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09A8\\u09C0\\u09B2\\u09BE\\u09AD \\u09B8\\u09AC\\u09C1\\u099C\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0987\\u099F\\u09C7\\u09B0 \\u09AE\\u09A4\\u09CB \\u09B2\\u09BE\\u09B2\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 12L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 13L, "{\"body\":\"\\u0996\\u09B8\\u09A1\\u09BC\\u09BE \\u09AA\\u09CD\\u09B0\\u09B6\\u09CD\\u09A8: \\u098F\\u099F\\u09BF \\u099B\\u09BE\\u09A4\\u09CD\\u09B0\\u099B\\u09BE\\u09A4\\u09CD\\u09B0\\u09C0\\u09B0\\u09BE \\u09A6\\u09C7\\u0996\\u09AC\\u09C7 \\u09A8\\u09BE\\u0964\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u0995\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u0996\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u0997\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u0998\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 13L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 14L, "{\"body\":\"\\u09B8\\u0982\\u09B6\\u09CB\\u09A7\\u09BF\\u09A4 \\u0996\\u09B8\\u09A1\\u09BC\\u09BE: \\u09A8\\u09BF\\u099A\\u09C7\\u09B0 \\u0995\\u09CB\\u09A8\\u099F\\u09BF \\u09AD\\u09C7\\u0995\\u09CD\\u099F\\u09B0 \\u09B0\\u09BE\\u09B6\\u09BF \\u09A8\\u09AF\\u09BC?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09AD\\u09B0\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"\\u09B8\\u09AE\\u09AF\\u09BC\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09B8\\u09B0\\u09A3\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"\\u09A4\\u09BE\\u09AA\\u09AE\\u09BE\\u09A4\\u09CD\\u09B0\\u09BE\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 2 }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "questions",
                columns: new[] { "id", "author_id", "chapter_id", "created_at", "current_version", "deleted_at", "difficulty", "marks", "paper_id", "public_id", "publish_at", "published_at", "published_version", "reviewer_id", "status", "stimulus_id", "stimulus_order", "subject_id", "topic_id", "type", "updated_at" },
                values: new object[,]
                {
                    { 5L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)2, 1m, 1L, "q_LCQkJppuwQ", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", 1L, 1, 1L, 8L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, null, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, (byte)3, 1m, 1L, "q_zXnpqkzdJX", null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "published", 1L, 2, 1L, 8L, "mcq", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "source_paper_questions",
                columns: new[] { "id", "created_at", "marks", "question_id", "question_no", "source_paper_id", "updated_at" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 1L, 1, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 3L, 2, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 4L, 3, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 2L, 1, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 11L, 2, 2L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 5m, 8L, 1, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 7L, 1, 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 2L, 1, 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_standard_tags",
                columns: new[] { "id", "created_at", "question_id", "standard_id", "updated_at" },
                values: new object[,]
                {
                    { 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 5L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 6L, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 6L, 3L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "question_versions",
                columns: new[] { "id", "body_json", "created_at", "created_by", "question_id", "updated_at", "version_no" },
                values: new object[,]
                {
                    { 5L, "{\"body\":\"\\u09A8\\u09CC\\u0995\\u09BE\\u099F\\u09BF\\u0995\\u09C7 \\u09B8\\u09CD\\u09B0\\u09CB\\u09A4\\u09C7\\u09B0 \\u09B2\\u09AE\\u09CD\\u09AC \\u09AC\\u09B0\\u09BE\\u09AC\\u09B0 \\u099A\\u09BE\\u09B2\\u09BE\\u09B2\\u09C7 \\u09A8\\u09A6\\u09C0 \\u09AA\\u09BE\\u09B0 \\u09B9\\u09A4\\u09C7 \\u0995\\u09A4 \\u09B8\\u09AE\\u09AF\\u09BC \\u09B2\\u09BE\\u0997\\u09AC\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"\\u09EA\\u09E6 \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\",\"isCorrect\":true},{\"label\":\"kha\",\"body\":\"\\u09EB\\u09E6 \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"\\u09E8\\u09EB \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\",\"isCorrect\":false},{\"label\":\"gha\",\"body\":\"\\u09EC\\u09EC.\\u09ED \\u09B8\\u09C7\\u0995\\u09C7\\u09A8\\u09CD\\u09A1\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 6L, "{\"body\":\"\\u09A8\\u09CC\\u0995\\u09BE\\u099F\\u09BF\\u0995\\u09C7 \\u09A0\\u09BF\\u0995 \\u09AC\\u09BF\\u09AA\\u09B0\\u09C0\\u09A4 \\u09A4\\u09C0\\u09B0\\u09C7 \\u09AA\\u09CC\\u0981\\u099B\\u09BE\\u09A4\\u09C7 \\u09B9\\u09B2\\u09C7 \\u09B2\\u09AC\\u09CD\\u09A7\\u09BF \\u09AC\\u09C7\\u0997 \\u0995\\u09A4 \\u09B9\\u09AC\\u09C7?\",\"options\":[{\"label\":\"ka\",\"body\":\"$2\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false},{\"label\":\"kha\",\"body\":\"$3\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false},{\"label\":\"ga\",\"body\":\"$4\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":true},{\"label\":\"gha\",\"body\":\"$8\\\\,\\\\text{m s}^{-1}$\",\"isCorrect\":false}],\"statements\":[],\"cqParts\":[],\"answer\":null}", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, 6L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 }
                });

            migrationBuilder.InsertData(
                schema: "questions",
                table: "source_paper_questions",
                columns: new[] { "id", "created_at", "marks", "question_id", "question_no", "source_paper_id", "updated_at" },
                values: new object[,]
                {
                    { 4L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 5L, 4, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1m, 6L, 5, 1L, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "ix_question_source_labels_question_id",
                schema: "questions",
                table: "question_source_labels",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "ix_question_standard_tags_question_id_standard_id",
                schema: "questions",
                table: "question_standard_tags",
                columns: new[] { "question_id", "standard_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_question_standard_tags_standard_id",
                schema: "questions",
                table: "question_standard_tags",
                column: "standard_id");

            migrationBuilder.CreateIndex(
                name: "ix_question_stimuli_public_id",
                schema: "questions",
                table: "question_stimuli",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_question_versions_question_id_version_no",
                schema: "questions",
                table: "question_versions",
                columns: new[] { "question_id", "version_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_questions_chapter_id_topic_id_status",
                schema: "questions",
                table: "questions",
                columns: new[] { "chapter_id", "topic_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_questions_public_id",
                schema: "questions",
                table: "questions",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_questions_stimulus_id",
                schema: "questions",
                table: "questions",
                column: "stimulus_id");

            migrationBuilder.CreateIndex(
                name: "ix_questions_subject_id_status",
                schema: "questions",
                table: "questions",
                columns: new[] { "subject_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_source_paper_questions_question_id",
                schema: "questions",
                table: "source_paper_questions",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "ix_source_paper_questions_source_paper_id_question_no",
                schema: "questions",
                table: "source_paper_questions",
                columns: new[] { "source_paper_id", "question_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_source_papers_institution_id_year",
                schema: "questions",
                table: "source_papers",
                columns: new[] { "institution_id", "year" });

            migrationBuilder.CreateIndex(
                name: "ix_source_papers_public_id",
                schema: "questions",
                table: "source_papers",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_source_papers_subject_id_kind_year",
                schema: "questions",
                table: "source_papers",
                columns: new[] { "subject_id", "kind", "year" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "question_source_labels",
                schema: "questions");

            migrationBuilder.DropTable(
                name: "question_standard_tags",
                schema: "questions");

            migrationBuilder.DropTable(
                name: "question_versions",
                schema: "questions");

            migrationBuilder.DropTable(
                name: "source_paper_questions",
                schema: "questions");

            migrationBuilder.DropTable(
                name: "questions",
                schema: "questions");

            migrationBuilder.DropTable(
                name: "source_papers",
                schema: "questions");

            migrationBuilder.DropTable(
                name: "question_stimuli",
                schema: "questions");
        }
    }
}
