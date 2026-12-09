using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Files.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "file_events",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    file_id = table.Column<long>(type: "bigint", nullable: false),
                    @event = table.Column<string>(name: "event", type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    actor = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_file_events", x => x.id);
                    table.CheckConstraint("ck_file_events_event", "event IN ('requested','uploaded','scanned','rejected','attached','detached','downloaded','deleted')");
                });

            migrationBuilder.CreateTable(
                name: "files",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: false),
                    owner_user_id = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    purpose = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    status = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    visibility = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: false),
                    bucket = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    object_key = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: false),
                    original_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    content_type = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    sha256 = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true),
                    width = table.Column<int>(type: "int", nullable: true),
                    height = table.Column<int>(type: "int", nullable: true),
                    duration_sec = table.Column<int>(type: "int", nullable: true),
                    scan_result = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ref_type = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    ref_id = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    attached_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    expires_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_files", x => x.id);
                    table.CheckConstraint("ck_files_status", "status IN ('pending','processing','ready','rejected','deleted')");
                    table.CheckConstraint("ck_files_visibility", "visibility IN ('public','private')");
                });

            migrationBuilder.CreateTable(
                name: "upload_purposes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    purpose = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    allowed_types = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: false),
                    max_bytes = table.Column<long>(type: "bigint", nullable: false),
                    visibility = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: false),
                    allowed_roles = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false),
                    retention_days = table.Column<int>(type: "int", nullable: true),
                    daily_quota_mb = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_upload_purposes", x => x.id);
                    table.CheckConstraint("ck_upload_purposes_visibility", "visibility IN ('public','private')");
                });

            migrationBuilder.CreateTable(
                name: "file_variants",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    file_id = table.Column<long>(type: "bigint", nullable: false),
                    variant = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    object_key = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: false),
                    width = table.Column<int>(type: "int", nullable: false),
                    height = table.Column<int>(type: "int", nullable: false),
                    size_bytes = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_file_variants", x => x.id);
                    table.CheckConstraint("ck_file_variants_variant", "variant IN ('thumb_200','md_800')");
                    table.ForeignKey(
                        name: "fk_file_variants_files_file_id",
                        column: x => x.file_id,
                        principalTable: "files",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "upload_purposes",
                columns: new[] { "id", "allowed_roles", "allowed_types", "daily_quota_mb", "max_bytes", "purpose", "retention_days", "visibility" },
                values: new object[,]
                {
                    { 1L, "student", "image/jpeg,image/png,image/webp", 200, 2097152L, "avatar", null, "public" },
                    { 2L, "student", "image/jpeg,image/png,image/webp", 200, 5242880L, "ai_input", 90, "private" },
                    { 3L, "student", "image/jpeg,image/png,image/webp", 200, 10485760L, "support_image", 365, "private" },
                    { 4L, "student", "video/mp4,video/quicktime", 200, 104857600L, "support_video", 365, "private" },
                    { 5L, "content_editor,teacher", "image/jpeg,image/png,image/webp", 500, 5242880L, "question_image", null, "public" },
                    { 6L, "content_editor", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,text/csv,application/vnd.openxmlformats-officedocument.wordprocessingml.document", 500, 20971520L, "question_import", 30, "private" },
                    { 7L, "admin", "image/jpeg,image/png,image/webp", 500, 5242880L, "blog_image", null, "public" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_file_events_file_id",
                table: "file_events",
                column: "file_id");

            migrationBuilder.CreateIndex(
                name: "ix_file_variants_file_id_variant",
                table: "file_variants",
                columns: new[] { "file_id", "variant" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_files_owner_user_id_created_at",
                table: "files",
                columns: new[] { "owner_user_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_files_public_id",
                table: "files",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_files_status_attached_at_created_at",
                table: "files",
                columns: new[] { "status", "attached_at", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_upload_purposes_purpose",
                table: "upload_purposes",
                column: "purpose",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "file_events");

            migrationBuilder.DropTable(
                name: "file_variants");

            migrationBuilder.DropTable(
                name: "upload_purposes");

            migrationBuilder.DropTable(
                name: "files");
        }
    }
}
