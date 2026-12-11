using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PatiKlinik.Migrations
{
    /// <inheritdoc />
    public partial class HazirVeterinerler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Veterinerler",
                columns: new[] { "Id", "AdSoyad", "BaslamaSaati", "BitisSaati", "Uzmanlik" },
                values: new object[,]
                {
                    { 1, "Elif Yalçın", 9, 17, "Küçük Hayvan" },
                    { 2, "Murat Kaya", 10, 19, "Cerrahi" },
                    { 3, "Selin Aksoy", 9, 14, "Egzotik" }
                });

            migrationBuilder.InsertData(
                table: "HizmetVeteriner",
                columns: new[] { "HizmetlerId", "VeterinerlerId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 2, 1 },
                    { 2, 3 },
                    { 3, 2 },
                    { 4, 2 },
                    { 5, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
