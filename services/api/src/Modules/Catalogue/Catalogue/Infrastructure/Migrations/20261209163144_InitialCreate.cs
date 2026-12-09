using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Catalogue.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "catalogue");

            migrationBuilder.CreateTable(
                name: "academic_groups",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_academic_groups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "levels",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_levels", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "batches",
                schema: "catalogue",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    level_id = table.Column<long>(type: "bigint", nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    exam_year = table.Column<int>(type: "int", nullable: false),
                    kind = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: true),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_batches", x => x.id);
                    table.CheckConstraint("ck_batches_kind", "kind IN ('academic','admission','readmission')");
                    table.ForeignKey(
                        name: "fk_batches_levels_level_id",
                        column: x => x.level_id,
                        principalSchema: "catalogue",
                        principalTable: "levels",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "academic_groups",
                columns: new[] { "id", "code", "created_at", "name_bn", "name_en", "updated_at" },
                values: new object[,]
                {
                    { 1L, "science", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "বিজ্ঞান", "Science", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, "humanities", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "মানবিক", "Humanities", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, "commerce", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "বাণিজ্য", "Commerce", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, "english_version", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "ইংলিশ ভার্সন", "English Version", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "levels",
                columns: new[] { "id", "code", "created_at", "name_bn", "name_en", "sort_order", "updated_at" },
                values: new object[,]
                {
                    { 1L, "class_5_8", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "ক্লাস ৫–৮", "Class 5–8", 1, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, "ssc", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "এসএসসি", "SSC", 2, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, "dakhil", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "দাখিল", "Dakhil", 3, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, "hsc_admission", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "এইচএসসি / অ্যাডমিশন", "HSC / Admission", 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, "alim", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "আলিম", "Alim", 5, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                schema: "catalogue",
                table: "batches",
                columns: new[] { "id", "created_at", "deleted_at", "ends_on", "exam_year", "is_active", "kind", "level_id", "name_bn", "name_en", "public_id", "sort_order", "starts_on", "updated_at" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2027, 6, 30), 2027, true, "academic", 4L, "এইচএসসি ২০২৭", "HSC 2027", "b_Hs27qK4m", 1, new DateOnly(2025, 7, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2028, 6, 30), 2028, true, "academic", 4L, "এইচএসসি ২০২৮", "HSC 2028", "b_Hs28Tz8p", 2, new DateOnly(2026, 7, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2027, 3, 31), 2026, true, "admission", 4L, "অ্যাডমিশন ২০২৬", "Admission 2026", "b_Ad26Wn3c", 3, new DateOnly(2026, 6, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2026, 12, 31), 2025, true, "readmission", 4L, "রি-অ্যাডমিশন ২০২৫", "Re-admission 2025", "b_Ra25Ve7d", 4, new DateOnly(2025, 6, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2027, 3, 31), 2027, true, "academic", 2L, "এসএসসি ২০২৭", "SSC 2027", "b_Ss27Jr2f", 1, new DateOnly(2025, 1, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2028, 3, 31), 2028, true, "academic", 2L, "এসএসসি ২০২৮", "SSC 2028", "b_Ss28Lm5g", 2, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2027, 3, 31), 2027, true, "academic", 3L, "দাখিল ২০২৭", "Dakhil 2027", "b_Dk27Np6h", 1, new DateOnly(2025, 1, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2027, 6, 30), 2027, true, "academic", 5L, "আলিম ২০২৭", "Alim 2027", "b_Al27Qs9j", 1, new DateOnly(2025, 7, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateOnly(2027, 12, 31), 2027, true, "academic", 1L, "ক্লাস ৫–৮ ২০২৭", "Class 5–8 2027", "b_Cl27Ru1k", 1, new DateOnly(2027, 1, 1), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "ix_academic_groups_code",
                schema: "catalogue",
                table: "academic_groups",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_batches_level_id_is_active",
                schema: "catalogue",
                table: "batches",
                columns: new[] { "level_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_batches_public_id",
                schema: "catalogue",
                table: "batches",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_levels_code",
                schema: "catalogue",
                table: "levels",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "academic_groups",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "batches",
                schema: "catalogue");

            migrationBuilder.DropTable(
                name: "levels",
                schema: "catalogue");
        }
    }
}
