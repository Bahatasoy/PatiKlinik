using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatiKlinik.Migrations
{
    /// <inheritdoc />
    public partial class HekimEposta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Eposta",
                table: "Veterinerler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 1,
                column: "Eposta",
                value: "elif@patiklinik.com");

            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 2,
                column: "Eposta",
                value: "murat@patiklinik.com");

            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 3,
                column: "Eposta",
                value: "selin@patiklinik.com");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Eposta",
                table: "Veterinerler");
        }
    }
}
