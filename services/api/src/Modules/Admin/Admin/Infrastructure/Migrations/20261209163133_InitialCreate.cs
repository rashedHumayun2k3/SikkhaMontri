using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SikkhaMontri.Modules.Admin.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "admin");

            migrationBuilder.CreateTable(
                name: "settings",
                schema: "admin",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    value = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_settings", x => x.id);
                });

            migrationBuilder.InsertData(
                schema: "admin",
                table: "settings",
                columns: new[] { "id", "created_at", "description", "key", "updated_at", "value" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Points per correct answer", "points.per_correct", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "1" },
                    { 2L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Questions needed for the daily goal", "points.daily_goal_questions", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "20" },
                    { 3L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Bonus points when the daily goal is met", "points.daily_goal_bonus", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "5" },
                    { 4L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "No points for a question answered correctly within this many days", "points.repeat_window_days", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "7" },
                    { 5L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Questions answered for a day to count", "streak.min_questions", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "1" },
                    { 6L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Minutes of class watched for a day to count", "streak.min_watch_minutes", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "10" },
                    { 7L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "One freeze earned per this many streak days", "streak.freeze_every_days", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "7" },
                    { 8L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Most freezes held at once", "streak.freeze_max", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "5" },
                    { 9L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Students per weekly league group", "league.group_size", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "50" },
                    { 10L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Top places promoted each week", "league.promote", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "10" },
                    { 11L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Bottom places demoted each week", "league.demote", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "5" },
                    { 12L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Free explanations per day", "free.explanations_per_day", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "5" },
                    { 13L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Free mock exams per day", "free.mocks_per_day", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "3" },
                    { 14L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "AI credits given once on sign-up", "ai.signup_credits", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "50" },
                    { 15L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "AI credits per month on premium", "premium.ai_credits_per_month", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "500" },
                    { 16L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Submitted exams before the leaderboard unlocks", "unlock.leaderboard_exams", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "1" },
                    { 17L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Submitted exams before Progress unlocks", "unlock.progress_exams", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "1" },
                    { 18L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Submitted exams before the personalised report unlocks", "unlock.report_exams", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "3" },
                    { 19L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Marks off per wrong answer when negative marking is on", "exam.negative_mark", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "0.25" },
                    { 20L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Credits per chat reply", "ai.cost.chat", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "1" },
                    { 21L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Credits per photo question", "ai.cost.photo", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "3" },
                    { 22L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Credits per generated exam", "ai.cost.exam", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "2" },
                    { 23L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Credits per Canvas video", "ai.cost.canvas", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "10" },
                    { 24L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Reports from different students that hide a question from exams", "reports.auto_hide_threshold", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "3" },
                    { 25L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Minutes an OTP code stays valid", "auth.otp.ttl_minutes", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "5" },
                    { 26L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Seconds before the app offers to resend a code", "auth.otp.resend_after_seconds", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "60" },
                    { 27L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "OTP sends per phone per 10 minutes", "auth.otp.send_per_phone_10min", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "3" },
                    { 28L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "OTP sends per IP address per hour", "auth.otp.send_per_ip_hour", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "10" },
                    { 29L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Wrong codes before a code is void", "auth.otp.max_wrong", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "5" },
                    { 30L, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Oldest app version allowed (X-App-Version); older gets 426", "app.min_version", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "\"0.0.0\"" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_settings_key",
                schema: "admin",
                table: "settings",
                column: "key",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "settings",
                schema: "admin");
        }
    }
}
