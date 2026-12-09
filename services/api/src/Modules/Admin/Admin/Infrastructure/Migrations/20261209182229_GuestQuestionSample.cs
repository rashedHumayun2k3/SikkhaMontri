using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikkhaMontri.Modules.Admin.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GuestQuestionSample : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "admin",
                table: "settings",
                columns: new[] { "id", "created_at", "description", "key", "updated_at", "value" },
                values: new object[] { 31L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Questions a guest sees per list without signing in", "guest.question_sample", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "10" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "admin",
                table: "settings",
                keyColumn: "id",
                keyValue: 31L);
        }
    }
}
