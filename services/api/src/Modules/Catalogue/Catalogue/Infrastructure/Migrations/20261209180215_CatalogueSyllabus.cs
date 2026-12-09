using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Catalogue.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CatalogueSyllabus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "institutions",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    type = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    short_name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    district = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    logo_file_id = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    is_admission_target = table.Column<bool>(type: "bit", nullable: false),
                    admission_category = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_institutions", x => x.id);
                    table.CheckConstraint("ck_institutions_admission_category", "admission_category IS NULL OR admission_category IN ('engineering','medical','university','business','job')");
                    table.CheckConstraint("ck_institutions_type", "type IN ('school','college','madrasa','university','medical','board','exam_body')");
                });

            migrationBuilder.CreateTable(
                name: "question_standards",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_standards", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "subjects",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    glyph = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    colour = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    icon_file_id = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    is_admission_only = table.Column<bool>(type: "bit", nullable: false),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_subjects", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "admission_units",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    institution_id = table.Column<long>(type: "bigint", nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    group_id = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_admission_units", x => x.id);
                    table.ForeignKey(
                        name: "fk_admission_units_academic_groups_group_id",
                        column: x => x.group_id,
                        principalSchema: "catalogue",
                        principalTable: "academic_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_admission_units_institutions_institution_id",
                        column: x => x.institution_id,
                        principalSchema: "catalogue",
                        principalTable: "institutions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "batch_subjects",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    batch_id = table.Column<long>(type: "bigint", nullable: false),
                    group_id = table.Column<long>(type: "bigint", nullable: true),
                    subject_id = table.Column<long>(type: "bigint", nullable: false),
                    is_optional = table.Column<bool>(type: "bit", nullable: false),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_batch_subjects", x => x.id);
                    table.ForeignKey(
                        name: "fk_batch_subjects_academic_groups_group_id",
                        column: x => x.group_id,
                        principalSchema: "catalogue",
                        principalTable: "academic_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_batch_subjects_batches_batch_id",
                        column: x => x.batch_id,
                        principalSchema: "catalogue",
                        principalTable: "batches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_batch_subjects_subjects_subject_id",
                        column: x => x.subject_id,
                        principalSchema: "catalogue",
                        principalTable: "subjects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "papers",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    subject_id = table.Column<long>(type: "bigint", nullable: false),
                    paper_no = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_papers", x => x.id);
                    table.ForeignKey(
                        name: "fk_papers_subjects_subject_id",
                        column: x => x.subject_id,
                        principalSchema: "catalogue",
                        principalTable: "subjects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "chapters",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    paper_id = table.Column<long>(type: "bigint", nullable: false),
                    chapter_no = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_chapters", x => x.id);
                    table.ForeignKey(
                        name: "fk_chapters_papers_paper_id",
                        column: x => x.paper_id,
                        principalSchema: "catalogue",
                        principalTable: "papers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "topics",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    chapter_id = table.Column<long>(type: "bigint", nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_topics", x => x.id);
                    table.ForeignKey(
                        name: "fk_topics_chapters_chapter_id",
                        column: x => x.chapter_id,
                        principalSchema: "catalogue",
                        principalTable: "chapters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "institutions",
                columns: new[] { "id", "admission_category", "created_at", "deleted_at", "district", "is_admission_target", "logo_file_id", "name_bn", "name_en", "public_id", "short_name", "sort_order", "type", "updated_at" },
                values: new object[,]
                {
                    { 1L, "engineering", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "বাংলাদেশ প্রকৌশল বিশ্ববিদ্যালয়", "Bangladesh University of Engineering and Technology", "in_xmyezRxPH", "বুয়েট", 1, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "ঢাকা বিশ্ববিদ্যালয়", "University of Dhaka", "in_y8msVviFK", "ঢাবি", 2, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, null, "মেডিকেল ভর্তি পরীক্ষা", "Medical Admission Test", "in_T6LpSYvWc", "মেডিকেল", 3, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, null, "ডেন্টাল ভর্তি পরীক্ষা", "Dental Admission Test", "in_r83zf8cSB", "ডেন্টাল", 4, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, "engineering", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, null, "চুয়েট, কুয়েট ও রুয়েট গুচ্ছ", "CKRUET Cluster", "in_eTtkLDYMH", "চুকুরুয়েট", 5, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, "engineering", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "গাজীপুর", true, null, "ইসলামিক ইউনিভার্সিটি অব টেকনোলজি", "Islamic University of Technology", "in_utS7Wh5Pe", "আইইউটি", 6, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, "engineering", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "মিলিটারি ইনস্টিটিউট অব সায়েন্স অ্যান্ড টেকনোলজি", "Military Institute of Science and Technology", "in_NAtHk8SHa", "এমআইএসটি", 7, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, "engineering", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "বাংলাদেশ টেক্সটাইল বিশ্ববিদ্যালয়", "Bangladesh University of Textiles", "in_VY3qRLG57", "বুটেক্স", 8, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "জাহাঙ্গীরনগর বিশ্ববিদ্যালয়", "Jahangirnagar University", "in_NwgbxzxYn", "জাবি", 9, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "রাজশাহী", true, null, "রাজশাহী বিশ্ববিদ্যালয়", "University of Rajshahi", "in_Ya5dMpNtn", "রাবি", 10, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11L, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "চট্টগ্রাম", true, null, "চট্টগ্রাম বিশ্ববিদ্যালয়", "University of Chittagong", "in_BvvDj6NLb", "চবি", 11, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "জগন্নাথ বিশ্ববিদ্যালয়", "Jagannath University", "in_M7nz4fPbU", "জবি", 12, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, null, "জিএসটি গুচ্ছ ভর্তি পরীক্ষা", "GST Cluster Admission", "in_V7U4rnQqx", "জিএসটি", 13, "exam_body", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14L, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, null, "কৃষি গুচ্ছ ভর্তি পরীক্ষা", "Agriculture Cluster Admission", "in_WkLgCmgid", "কৃষি গুচ্ছ", 14, "exam_body", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15L, "business", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "ঢাকা বিশ্ববিদ্যালয় আইবিএ", "IBA, University of Dhaka", "in_rYYvPbUH6", "আইবিএ", 15, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16L, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "আর্মড ফোর্সেস মেডিকেল কলেজ", "Armed Forces Medical College", "in_gqyYMRBrS", "এএফএমসি", 16, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17L, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, null, "নার্সিং ভর্তি পরীক্ষা", "Nursing Admission Test", "in_WvkmkG3hM", "নার্সিং", 17, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18L, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", true, null, "বাংলাদেশ ইউনিভার্সিটি অব প্রফেশনালস", "Bangladesh University of Professionals", "in_zeCqQDUjA", "বিইউপি", 18, "university", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19L, "job", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, null, "বিসিএস প্রিলিমিনারি", "BCS Preliminary", "in_d7tHGmfcj", "বিসিএস", 19, "exam_body", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20L, "job", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, null, "শিক্ষক নিবন্ধন পরীক্ষা", "NTRCA Teacher Registration", "in_yqaFT7weY", "শিক্ষক নিবন্ধন", 20, "exam_body", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", false, null, "ঢাকা বোর্ড", "Dhaka Board", "in_9MD9qY6pm", "ঢাকা", 21, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "রাজশাহী", false, null, "রাজশাহী বোর্ড", "Rajshahi Board", "in_9jva7rwZa", "রাজশাহী", 22, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "চট্টগ্রাম", false, null, "চট্টগ্রাম বোর্ড", "Chattogram Board", "in_DDLh5W9Rp", "চট্টগ্রাম", 23, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "যশোর", false, null, "যশোর বোর্ড", "Jashore Board", "in_LT5w2fpWj", "যশোর", 24, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কুমিল্লা", false, null, "কুমিল্লা বোর্ড", "Cumilla Board", "in_dw8rntact", "কুমিল্লা", 25, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 26L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সিলেট", false, null, "সিলেট বোর্ড", "Sylhet Board", "in_XSPvAkMpi", "সিলেট", 26, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 27L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বরিশাল", false, null, "বরিশাল বোর্ড", "Barishal Board", "in_CVz5w3kGv", "বরিশাল", 27, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 28L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "দিনাজপুর", false, null, "দিনাজপুর বোর্ড", "Dinajpur Board", "in_pX9D2WXJy", "দিনাজপুর", 28, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 29L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ময়মনসিংহ", false, null, "ময়মনসিংহ বোর্ড", "Mymensingh Board", "in_geiqM7Epk", "ময়মনসিংহ", 29, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 30L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", false, null, "মাদ্রাসা বোর্ড", "Madrasah Board", "in_Jm79Ubfpy", "মাদ্রাসা", 30, "board", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 31L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", false, null, "নমুনা সরকারি কলেজ", "Sample Government College", "in_BqCdc49uA", null, 31, "college", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 32L, null, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ঢাকা", false, null, "নমুনা উচ্চ বিদ্যালয়", "Sample High School", "in_gtg8d68Ze", null, 32, "school", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "question_standards",
                columns: new[] { "id", "code", "created_at", "name_bn", "name_en", "sort_order", "updated_at" },
                values: new object[,]
                {
                    { 1L, "academic", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "একাডেমিক", "Academic", 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, "main_book", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "মূলবই", "Main book", 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, "engineering", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "ইঞ্জিনিয়ারিং", "Engineering", 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, "medical", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "মেডিকেল", "Medical", 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, "varsity", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "ভার্সিটি", "Varsity", 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "subjects",
                columns: new[] { "id", "code", "colour", "created_at", "deleted_at", "glyph", "icon_file_id", "is_active", "is_admission_only", "name_bn", "name_en", "sort_order", "updated_at" },
                values: new object[,]
                {
                    { 1L, "phys", "indigo", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "প", null, true, false, "পদার্থবিজ্ঞান", "Physics", 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, "chem", "emerald", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "র", null, true, false, "রসায়ন", "Chemistry", 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, "hmath", "amber", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "∑", null, true, false, "উচ্চতর গণিত", "Higher Mathematics", 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, "bio", "rose", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জ", null, true, false, "জীববিজ্ঞান", "Biology", 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, "bangla", "violet", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "অ", null, true, false, "বাংলা", "Bangla", 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, "eng", "sky", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ই", null, true, false, "ইংরেজি", "English", 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, "ict", "teal", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "আ", null, true, false, "তথ্য ও যোগাযোগ প্রযুক্তি", "ICT", 7, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, "gk", "slate", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সা", null, true, true, "সাধারণ জ্ঞান", "General Knowledge", 8, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "admission_units",
                columns: new[] { "id", "created_at", "group_id", "institution_id", "name_bn", "name_en", "public_id", "updated_at" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, 2L, "ক ইউনিট", "Ka Unit", "au_UfxPYNYUp", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 2L, 2L, "খ ইউনিট", "Kha Unit", "au_Dw6f2T4u4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 3L, 2L, "গ ইউনিট", "Ga Unit", "au_86Dyv6SM7", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, 9L, "এ ইউনিট", "A Unit", "au_qYn2vCfgD", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, 10L, "সি ইউনিট", "C Unit", "au_uEczrAynD", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, 18L, "এফবিএস", "FBS", "au_BbhbYRkHS", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "batch_subjects",
                columns: new[] { "id", "batch_id", "created_at", "group_id", "is_optional", "sort_order", "subject_id", "updated_at" },
                values: new object[,]
                {
                    { 1L, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, false, 1, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, false, 2, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, true, 3, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, true, 4, 4L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 5, 5L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 6, 6L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 7, 7L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, false, 1, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, false, 2, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, true, 3, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, true, 4, 4L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 5, 5L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 6, 6L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 7, 7L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, false, 1, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, false, 2, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, false, 3, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1L, false, 4, 4L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 6, 6L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 5, 5L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, false, 8, 8L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "papers",
                columns: new[] { "id", "code", "created_at", "deleted_at", "name_bn", "name_en", "paper_no", "subject_id", "updated_at" },
                values: new object[,]
                {
                    { 1L, "phys_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পদার্থবিজ্ঞান ১ম পত্র", "Physics 1st Paper", 1, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, "phys_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পদার্থবিজ্ঞান ২য় পত্র", "Physics 2nd Paper", 2, 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, "chem_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "রসায়ন ১ম পত্র", "Chemistry 1st Paper", 1, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, "chem_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "রসায়ন ২য় পত্র", "Chemistry 2nd Paper", 2, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, "hmath_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "উচ্চতর গণিত ১ম পত্র", "Higher Mathematics 1st Paper", 1, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, "hmath_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "উচ্চতর গণিত ২য় পত্র", "Higher Mathematics 2nd Paper", 2, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, "bio_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জীববিজ্ঞান ১ম পত্র", "Biology 1st Paper", 1, 4L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, "bio_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জীববিজ্ঞান ২য় পত্র", "Biology 2nd Paper", 2, 4L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, "bangla_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বাংলা ১ম পত্র", "Bangla 1st Paper", 1, 5L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, "bangla_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বাংলা ২য় পত্র", "Bangla 2nd Paper", 2, 5L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11L, "eng_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ইংরেজি ১ম পত্র", "English 1st Paper", 1, 6L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, "eng_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ইংরেজি ২য় পত্র", "English 2nd Paper", 2, 6L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, "ict_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "তথ্য ও যোগাযোগ প্রযুক্তি", "ICT", 1, 7L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14L, "gk_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সাধারণ জ্ঞান", "General Knowledge", 1, 8L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "chapters",
                columns: new[] { "id", "chapter_no", "code", "created_at", "deleted_at", "name_bn", "name_en", "paper_id", "sort_order", "updated_at" },
                values: new object[,]
                {
                    { 1L, 1, "phys_1_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ভৌত জগৎ ও পরিমাপ", "Physical World and Measurement", 1L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, 2, "phys_1_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ভেক্টর", "Vectors", 1L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, 3, "phys_1_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "গতিবিদ্যা", "Dynamics", 1L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, 4, "phys_1_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "নিউটনিয়ান বলবিদ্যা", "Newtonian Mechanics", 1L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, 5, "phys_1_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কাজ, শক্তি ও ক্ষমতা", "Work, Energy and Power", 1L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, 6, "phys_1_6", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "মহাকর্ষ ও অভিকর্ষ", "Gravitation and Gravity", 1L, 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, 7, "phys_1_7", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পদার্থের গাঠনিক ধর্ম", "Structural Properties of Matter", 1L, 7, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, 8, "phys_1_8", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পর্যাবৃত্ত গতি", "Periodic Motion", 1L, 8, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, 9, "phys_1_9", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "আদর্শ গ্যাস ও গ্যাসের গতিতত্ত্ব", "Ideal Gas and Kinetic Theory", 1L, 9, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, 10, "phys_1_10", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "তরঙ্গ", "Waves", 1L, 10, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11L, 1, "phys_2_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "তাপগতিবিদ্যা", "Thermodynamics", 2L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, 2, "phys_2_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "স্থির তড়িৎ", "Static Electricity", 2L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, 3, "phys_2_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "চল তড়িৎ", "Current Electricity", 2L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14L, 4, "phys_2_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "তড়িৎ প্রবাহের চৌম্বক ক্রিয়া ও চুম্বকত্ব", "Magnetic Effects of Current and Magnetism", 2L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15L, 5, "phys_2_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "তাড়িতচৌম্বকীয় আবেশ ও পরিবর্তী প্রবাহ", "Electromagnetic Induction and Alternating Current", 2L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16L, 6, "phys_2_6", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জ্যামিতিক আলোকবিজ্ঞান", "Geometrical Optics", 2L, 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17L, 7, "phys_2_7", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ভৌত আলোকবিজ্ঞান", "Physical Optics", 2L, 7, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18L, 8, "phys_2_8", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "আধুনিক পদার্থবিজ্ঞানের সূচনা", "Introduction to Modern Physics", 2L, 8, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19L, 9, "phys_2_9", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পরমাণুর মডেল ও নিউক্লিয়ার পদার্থবিজ্ঞান", "Atomic Models and Nuclear Physics", 2L, 9, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20L, 10, "phys_2_10", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সেমিকন্ডাক্টর ও ইলেকট্রনিক্স", "Semiconductors and Electronics", 2L, 10, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21L, 11, "phys_2_11", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জ্যোতির্বিজ্ঞান", "Astronomy", 2L, 11, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22L, 1, "chem_1_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ল্যাবরেটরির নিরাপদ ব্যবহার", "Safe Use of the Laboratory", 3L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23L, 2, "chem_1_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "গুণগত রসায়ন", "Qualitative Chemistry", 3L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24L, 3, "chem_1_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "মৌলের পর্যায়বৃত্ত ধর্ম ও রাসায়নিক বন্ধন", "Periodic Properties and Chemical Bonding", 3L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25L, 4, "chem_1_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "রাসায়নিক পরিবর্তন", "Chemical Change", 3L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 26L, 5, "chem_1_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কর্মমুখী রসায়ন", "Vocational Chemistry", 3L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 27L, 1, "chem_2_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পরিবেশ রসায়ন", "Environmental Chemistry", 4L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 28L, 2, "chem_2_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জৈব রসায়ন", "Organic Chemistry", 4L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 29L, 3, "chem_2_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পরিমাণগত রসায়ন", "Quantitative Chemistry", 4L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 30L, 4, "chem_2_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "তড়িৎ রসায়ন", "Electrochemistry", 4L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 31L, 5, "chem_2_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "অর্থনৈতিক রসায়ন", "Economic Chemistry", 4L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 32L, 1, "hmath_1_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ম্যাট্রিক্স ও নির্ণায়ক", "Matrices and Determinants", 5L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 33L, 2, "hmath_1_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ভেক্টর", "Vectors", 5L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 34L, 3, "hmath_1_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সরলরেখা", "Straight Lines", 5L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 35L, 4, "hmath_1_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বৃত্ত", "Circles", 5L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 36L, 5, "hmath_1_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বিন্যাস ও সমাবেশ", "Permutations and Combinations", 5L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 37L, 6, "hmath_1_6", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ত্রিকোণমিতিক অনুপাত", "Trigonometric Ratios", 5L, 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 38L, 7, "hmath_1_7", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সংযুক্ত কোণের ত্রিকোণমিতিক অনুপাত", "Trigonometric Ratios of Associated Angles", 5L, 7, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 39L, 8, "hmath_1_8", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ফাংশন ও ফাংশনের লেখচিত্র", "Functions and Graphs", 5L, 8, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 40L, 9, "hmath_1_9", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "অন্তরীকরণ", "Differentiation", 5L, 9, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 41L, 10, "hmath_1_10", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "যোগজীকরণ", "Integration", 5L, 10, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 42L, 1, "hmath_2_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বাস্তব সংখ্যা ও অসমতা", "Real Numbers and Inequalities", 6L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 43L, 2, "hmath_2_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "যোগাশ্রয়ী প্রোগ্রাম", "Linear Programming", 6L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 44L, 3, "hmath_2_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জটিল সংখ্যা", "Complex Numbers", 6L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 45L, 4, "hmath_2_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বহুপদী ও বহুপদী সমীকরণ", "Polynomials and Polynomial Equations", 6L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 46L, 5, "hmath_2_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "দ্বিপদী বিস্তৃতি", "Binomial Expansion", 6L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 47L, 6, "hmath_2_6", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কণিক", "Conics", 6L, 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 48L, 7, "hmath_2_7", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বিপরীত ত্রিকোণমিতিক ফাংশন ও ত্রিকোণমিতিক সমীকরণ", "Inverse Trigonometric Functions and Equations", 6L, 7, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 49L, 8, "hmath_2_8", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "স্থিতিবিদ্যা", "Statics", 6L, 8, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 50L, 9, "hmath_2_9", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সমতলে বস্তুকণার গতি", "Motion of a Particle in a Plane", 6L, 9, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 51L, 10, "hmath_2_10", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বিস্তার পরিমাপ ও সম্ভাবনা", "Measures of Dispersion and Probability", 6L, 10, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 52L, 1, "bio_1_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কোষ ও এর গঠন", "Cell and Its Structure", 7L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 53L, 2, "bio_1_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কোষ বিভাজন", "Cell Division", 7L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 54L, 3, "bio_1_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কোষ রসায়ন", "Cell Chemistry", 7L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 55L, 4, "bio_1_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "অণুজীব", "Microorganisms", 7L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 56L, 5, "bio_1_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "শৈবাল ও ছত্রাক", "Algae and Fungi", 7L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 57L, 6, "bio_1_6", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ব্রায়োফাইটা ও টেরিডোফাইটা", "Bryophyta and Pteridophyta", 7L, 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 58L, 7, "bio_1_7", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "নগ্নবীজী ও আবৃতবীজী উদ্ভিদ", "Gymnosperms and Angiosperms", 7L, 7, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 59L, 8, "bio_1_8", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "টিস্যু ও টিস্যুতন্ত্র", "Tissues and Tissue Systems", 7L, 8, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 60L, 9, "bio_1_9", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "উদ্ভিদ শারীরতত্ত্ব", "Plant Physiology", 7L, 9, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 61L, 10, "bio_1_10", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "উদ্ভিদ প্রজনন", "Plant Reproduction", 7L, 10, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 62L, 11, "bio_1_11", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জীবপ্রযুক্তি", "Biotechnology", 7L, 11, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 63L, 12, "bio_1_12", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জীবের পরিবেশ, বিস্তার ও সংরক্ষণ", "Environment, Distribution and Conservation", 7L, 12, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 64L, 1, "bio_2_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "প্রাণীর বিভিন্নতা ও শ্রেণিবিন্যাস", "Animal Diversity and Classification", 8L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 65L, 2, "bio_2_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "প্রাণীর পরিচিতি", "Introduction to Animals", 8L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 66L, 3, "bio_2_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পরিপাক ও শোষণ", "Digestion and Absorption", 8L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 67L, 4, "bio_2_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "রক্ত ও সঞ্চালন", "Blood and Circulation", 8L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 68L, 5, "bio_2_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "শ্বসন ও শ্বাসক্রিয়া", "Respiration", 8L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 69L, 6, "bio_2_6", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বর্জ্য ও নিষ্কাশন", "Excretion", 8L, 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 70L, 7, "bio_2_7", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "চলন ও অঙ্গচালনা", "Locomotion and Movement", 8L, 7, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 71L, 8, "bio_2_8", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সমন্বয় ও নিয়ন্ত্রণ", "Coordination and Control", 8L, 8, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 72L, 9, "bio_2_9", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "মানব জীবনের ধারাবাহিকতা", "Continuity of Human Life", 8L, 9, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 73L, 10, "bio_2_10", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "মানবদেহের প্রতিরক্ষা", "Defence of the Human Body", 8L, 10, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 74L, 11, "bio_2_11", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "জিনতত্ত্ব ও বিবর্তন", "Genetics and Evolution", 8L, 11, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 75L, 12, "bio_2_12", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "প্রাণীর আচরণ", "Animal Behaviour", 8L, 12, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 76L, 1, "ict_1_1", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "তথ্য ও যোগাযোগ প্রযুক্তি: বিশ্ব ও বাংলাদেশ প্রেক্ষিত", "ICT: World and Bangladesh Perspective", 13L, 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 77L, 2, "ict_1_2", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কমিউনিকেশন সিস্টেমস ও নেটওয়ার্কিং", "Communication Systems and Networking", 13L, 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 78L, 3, "ict_1_3", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সংখ্যা পদ্ধতি ও ডিজিটাল ডিভাইস", "Number Systems and Digital Devices", 13L, 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 79L, 4, "ict_1_4", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ওয়েব ডিজাইন পরিচিতি ও এইচটিএমএল", "Introduction to Web Design and HTML", 13L, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 80L, 5, "ict_1_5", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "প্রোগ্রামিং ভাষা", "Programming Languages", 13L, 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 81L, 6, "ict_1_6", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ডেটাবেজ ম্যানেজমেন্ট সিস্টেম", "Database Management Systems", 13L, 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "topics",
                columns: new[] { "id", "chapter_id", "created_at", "deleted_at", "name_bn", "name_en", "public_id", "sort_order", "updated_at" },
                values: new object[,]
                {
                    { 1L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "স্কেলার ও ভেক্টর রাশি", "Scalar and Vector Quantities", "t_VbBxEh7kKk", 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ভেক্টরের প্রকারভেদ", "Types of Vectors", "t_uL6qb2aLmx", 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ভেক্টরের যোগ ও বিয়োগ", "Vector Addition and Subtraction", "t_6hRiDij4pu", 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ভেক্টরের বিভাজন", "Resolution of Vectors", "t_tVfZNb6f3G", 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "আয়ত একক ভেক্টর", "Rectangular Unit Vectors", "t_pHpHNnA8y4", 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "অবস্থান ও সরণ ভেক্টর", "Position and Displacement Vectors", "t_2Cbfaa5mKG", 6, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "লব্ধি ভেক্টর", "Resultant Vector", "t_MjeZp8g9DP", 7, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "নদী-নৌকা সমস্যা", "River–Boat Problems", "t_iwKfVJPZ57", 8, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ডট গুণন", "Dot Product", "t_qsAnJD32ZJ", 9, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ক্রস গুণন", "Cross Product", "t_4H7xismtrz", 10, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11L, 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ভেক্টর ক্যালকুলাস", "Vector Calculus", "t_wS55xjFzjX", 11, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "সরণ, বেগ ও ত্বরণ", "Displacement, Velocity and Acceleration", "t_F9gVG7ajy5", 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "গতির সমীকরণ", "Equations of Motion", "t_83uxwxjjcz", 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পড়ন্ত বস্তু", "Falling Bodies", "t_n6aJbb6Fhq", 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "প্রক্ষেপক গতি", "Projectile Motion", "t_H36A7JCJ4s", 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16L, 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বৃত্তাকার গতি", "Circular Motion", "t_zu2GYfLakD", 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17L, 23L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "পরমাণুর মডেল", "Atomic Models", "t_8KNc8fwPY3", 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18L, 23L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "কোয়ান্টাম সংখ্যা ও অরবিটাল", "Quantum Numbers and Orbitals", "t_kUPNvaVNxU", 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19L, 23L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ইলেকট্রন বিন্যাস", "Electron Configuration", "t_My2v7ZfArH", 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20L, 23L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "দ্রাব্যতা ও দ্রাব্যতা গুণফল", "Solubility and Solubility Product", "t_dVivwJENEh", 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21L, 23L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "শিখা পরীক্ষা", "Flame Test", "t_nuDmm5qjp3", 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22L, 32L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ম্যাট্রিক্সের প্রকারভেদ", "Types of Matrices", "t_CjyfPGfy9Y", 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23L, 32L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "ম্যাট্রিক্সের গুণন", "Matrix Multiplication", "t_UALRhggNbY", 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24L, 32L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "নির্ণায়কের মান", "Value of a Determinant", "t_TkA2LAL5x5", 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25L, 32L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, "বিপরীত ম্যাট্রিক্স", "Inverse Matrix", "t_u893ctwU6K", 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "ix_admission_units_group_id",
                schema: "catalogue",
                table: "admission_units",
                column: "group_id");

            migrationBuilder.CreateIndex(
                name: "ix_admission_units_institution_id",
                schema: "catalogue",
                table: "admission_units",
                column: "institution_id");

            migrationBuilder.CreateIndex(
                name: "ix_admission_units_public_id",
                schema: "catalogue",
                table: "admission_units",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_batch_subjects_batch_id_group_id_subject_id",
                schema: "catalogue",
                table: "batch_subjects",
                columns: new[] { "batch_id", "group_id", "subject_id" },
                unique: true,
                filter: "[group_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_batch_subjects_group_id",
                schema: "catalogue",
                table: "batch_subjects",
                column: "group_id");

            migrationBuilder.CreateIndex(
                name: "ix_batch_subjects_subject_id",
                schema: "catalogue",
                table: "batch_subjects",
                column: "subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_chapters_code",
                schema: "catalogue",
                table: "chapters",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_chapters_paper_id_sort_order",
                schema: "catalogue",
                table: "chapters",
                columns: new[] { "paper_id", "sort_order" });

            migrationBuilder.CreateIndex(
                name: "ix_institutions_is_admission_target_admission_category_sort_order",
                schema: "catalogue",
                table: "institutions",
                columns: new[] { "is_admission_target", "admission_category", "sort_order" });

            migrationBuilder.CreateIndex(
                name: "ix_institutions_public_id",
                schema: "catalogue",
                table: "institutions",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_institutions_type_sort_order",
                schema: "catalogue",
                table: "institutions",
                columns: new[] { "type", "sort_order" });

            migrationBuilder.CreateIndex(
                name: "ix_papers_code",
                schema: "catalogue",
                table: "papers",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_papers_subject_id_paper_no",
                schema: "catalogue",
                table: "papers",
                columns: new[] { "subject_id", "paper_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_question_standards_code",
                schema: "catalogue",
                table: "question_standards",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_subjects_code",
                schema: "catalogue",
                table: "subjects",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_topics_chapter_id_sort_order",
                schema: "catalogue",
                table: "topics",
                columns: new[] { "chapter_id", "sort_order" });

            migrationBuilder.CreateIndex(
                name: "ix_topics_public_id",
                schema: "catalogue",
                table: "topics",
                column: "public_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admission_units",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "batch_subjects",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "question_standards",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "topics",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "institutions",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "chapters",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "papers",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "subjects",
                schema: "catalogue");
        }
    }
}
