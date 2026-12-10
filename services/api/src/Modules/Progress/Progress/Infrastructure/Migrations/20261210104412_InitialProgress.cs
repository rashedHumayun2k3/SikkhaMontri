using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Progress.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "progress");

            migrationBuilder.CreateTable(
                name: "leagues",
                schema: "progress",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    name_bn = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    name_en = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    rank_order = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_leagues", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "point_transactions",
                schema: "progress",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    points = table.Column<int>(type: "int", nullable: false),
                    reason = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    ref_type = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    ref_id = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    earned_on = table.Column<DateOnly>(type: "date", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_point_transactions", x => x.id);
                    table.CheckConstraint("ck_point_transactions_reason", "reason IN ('correct_answer','daily_goal','practice','streak_bonus','setup_task','admin')");
                });

            migrationBuilder.CreateTable(
                name: "streak_days",
                schema: "progress",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    streak_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_streak_days", x => x.id);
                    table.CheckConstraint("ck_streak_days_status", "status IN ('active','frozen')");
                });

            migrationBuilder.CreateTable(
                name: "user_daily_points",
                schema: "progress",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    point_date = table.Column<DateOnly>(type: "date", nullable: false),
                    points = table.Column<int>(type: "int", nullable: false),
                    questions_answered = table.Column<int>(type: "int", nullable: false),
                    goal_met = table.Column<bool>(type: "bit", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_daily_points", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_stats",
                schema: "progress",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_public_id = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    total_points = table.Column<int>(type: "int", nullable: false),
                    exams_taken = table.Column<int>(type: "int", nullable: false),
                    current_streak = table.Column<int>(type: "int", nullable: false),
                    longest_streak = table.Column<int>(type: "int", nullable: false),
                    freezes_left = table.Column<int>(type: "int", nullable: false),
                    last_active_date = table.Column<DateOnly>(type: "date", nullable: true),
                    league_code = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_stats", x => x.id);
                });

            migrationBuilder.InsertData(
                schema: "progress",
                table: "leagues",
                columns: new[] { "id", "code", "created_at", "name_bn", "name_en", "rank_order", "updated_at" },
                values: new object[,]
                {
                    { 1L, "iron", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "আয়রন লীগ", "Iron League", 1, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, "bronze", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "ব্রোঞ্জ লীগ", "Bronze League", 2, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, "silver", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "সিলভার লীগ", "Silver League", 3, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4L, "gold", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "গোল্ড লীগ", "Gold League", 4, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5L, "diamond", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "ডায়মন্ড লীগ", "Diamond League", 5, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6L, "infinity", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "ইনফিনিটি লীগ", "Infinity League", 6, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "ix_leagues_code",
                schema: "progress",
                table: "leagues",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_point_transactions_user_public_id_earned_on",
                schema: "progress",
                table: "point_transactions",
                columns: new[] { "user_public_id", "earned_on" });

            migrationBuilder.CreateIndex(
                name: "ix_point_transactions_user_public_id_reason_ref_type_ref_id",
                schema: "progress",
                table: "point_transactions",
                columns: new[] { "user_public_id", "reason", "ref_type", "ref_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_streak_days_user_public_id_streak_date",
                schema: "progress",
                table: "streak_days",
                columns: new[] { "user_public_id", "streak_date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_daily_points_point_date",
                schema: "progress",
                table: "user_daily_points",
                column: "point_date")
                .Annotation("SqlServer:Include", new[] { "user_public_id", "points" });

            migrationBuilder.CreateIndex(
                name: "ix_user_daily_points_user_public_id_point_date",
                schema: "progress",
                table: "user_daily_points",
                columns: new[] { "user_public_id", "point_date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_stats_league_code",
                schema: "progress",
                table: "user_stats",
                column: "league_code");

            migrationBuilder.CreateIndex(
                name: "ix_user_stats_user_public_id",
                schema: "progress",
                table: "user_stats",
                column: "user_public_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "leagues",
                schema: "progress");

            migrationBuilder.DropTable(
                name: "point_transactions",
                schema: "progress");

            migrationBuilder.DropTable(
                name: "streak_days",
                schema: "progress");

            migrationBuilder.DropTable(
                name: "user_daily_points",
                schema: "progress");

            migrationBuilder.DropTable(
                name: "user_stats",
                schema: "progress");
        }
    }
}
