using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VokabelnVersenkenServer.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerIdToGameResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PlayerId",
                table: "GameResults",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlayerId",
                table: "GameResults");
        }
    }
}
