using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PlayerService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "player");

            migrationBuilder.CreateTable(
                name: "Players",
                schema: "player",
                columns: table => new
                {
                    PlayerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsDrafted = table.Column<bool>(type: "bit", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.PlayerId);
                });

            migrationBuilder.InsertData(
                schema: "player",
                table: "Players",
                columns: new[] { "PlayerId", "IsDrafted", "Name", "Position", "TeamId" },
                values: new object[,]
                {
                    { 1, false, "Jake Carter", "QB", null },
                    { 2, false, "Marcus Hill", "RB", null },
                    { 3, false, "Leo Brooks", "WR", null },
                    { 4, false, "Sam Ortiz", "WR", null },
                    { 5, false, "Ty Walker", "TE", null },
                    { 6, false, "Nick Rivera", "K", null },
                    { 7, false, "Owen Price", "QB", null },
                    { 8, false, "Dante Moore", "RB", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Players",
                schema: "player");
        }
    }
}
