using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VokabelnVersenkenServer.Migrations
{
    /// <inheritdoc />
    public partial class AddScoreboardAndGameResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlayerName = table.Column<string>(type: "text", nullable: false),
                    Won = table.Column<bool>(type: "boolean", nullable: false),
                    Moves = table.Column<int>(type: "integer", nullable: false),
                    VocabularyQuestions = table.Column<int>(type: "integer", nullable: false),
                    VocabularyCorrect = table.Column<int>(type: "integer", nullable: false),
                    ShotsFired = table.Column<int>(type: "integer", nullable: false),
                    ShotsHit = table.Column<int>(type: "integer", nullable: false),
                    ShipsSunk = table.Column<int>(type: "integer", nullable: false),
                    PlayedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameResults", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScoreboardEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlayerName = table.Column<string>(type: "text", nullable: false),
                    GamesPlayed = table.Column<int>(type: "integer", nullable: false),
                    GamesWon = table.Column<int>(type: "integer", nullable: false),
                    GamesLost = table.Column<int>(type: "integer", nullable: false),
                    TotalMoves = table.Column<int>(type: "integer", nullable: false),
                    VocabularyQuestions = table.Column<int>(type: "integer", nullable: false),
                    VocabularyCorrect = table.Column<int>(type: "integer", nullable: false),
                    ShotsFired = table.Column<int>(type: "integer", nullable: false),
                    ShotsHit = table.Column<int>(type: "integer", nullable: false),
                    ShipsSunk = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScoreboardEntries", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameResults");

            migrationBuilder.DropTable(
                name: "ScoreboardEntries");
        }
    }
}
