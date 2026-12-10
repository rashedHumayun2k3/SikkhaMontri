using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikkhaMontri.Modules.Admin.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PracticeQuestionCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "admin",
                table: "settings",
                columns: new[] { "id", "created_at", "description", "key", "updated_at", "value" },
                values: new object[] { 32L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Questions in a quick-practice drill", "practice.question_count", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "10" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "admin",
                table: "settings",
                keyColumn: "id",
                keyValue: 32L);
        }
    }
}
