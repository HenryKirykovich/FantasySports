using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PerformanceService.Migrations
{
    // Note for Breshna (added by Henry): this migration was missing, so the
    // perf.PerformanceStats table was never created and Simulate would fail with
    // "Invalid object name". It is the same as running Add-Migration InitialCreate
    // for PerformanceService. Database.Migrate() in Program.cs applies it on startup.
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "perf");

            migrationBuilder.CreateTable(
                name: "PerformanceStats",
                schema: "perf",
                columns: table => new
                {
                    StatId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: true),
                    CompetitionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerformanceStats", x => x.StatId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PerformanceStats",
                schema: "perf");
        }
    }
}
