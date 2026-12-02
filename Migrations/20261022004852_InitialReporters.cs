using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StoryTracker.Migrations
{
    /// <inheritdoc />
    public partial class InitialReporters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reporters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Beat = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    WordsPerDay = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reporters", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Reporters",
                columns: new[] { "Id", "Beat", "Email", "Name", "WordsPerDay" },
                values: new object[,]
                {
                    { 1, "State Politics", "dana.whitcomb@example.com", "Dana Whitcomb", 900 },
                    { 2, "Business", "marcus.ouellette@example.com", "Marcus Ouellette", 700 },
                    { 3, "Environment", "priya.raman@example.com", "Priya Raman", 600 },
                    { 4, "Sports", "sam.thibodeau@example.com", "Sam Thibodeau", 1200 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reporters_Email",
                table: "Reporters",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reporters");
        }
    }
}
