using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PatiKlinik.Migrations
{
    /// <inheritdoc />
    public partial class HekimIsimleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Baha Atasoy", "baha@patiklinik.com" });

            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Talha Sefer", "talha@patiklinik.com" });

            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Eren Aktaş", "eren@patiklinik.com" });

            migrationBuilder.InsertData(
                table: "Veterinerler",
                columns: new[] { "Id", "AdSoyad", "BaslamaSaati", "BitisSaati", "Eposta", "Uzmanlik" },
                values: new object[] { 4, "Egemen Çeliker", 11, 18, "egemen@patiklinik.com", "Dermatoloji" });

            migrationBuilder.InsertData(
                table: "HizmetVeteriner",
                columns: new[] { "HizmetlerId", "VeterinerlerId" },
                values: new object[,]
                {
                    { 1, 4 },
                    { 5, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "HizmetVeteriner",
                keyColumns: new[] { "HizmetlerId", "VeterinerlerId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Elif Yalçın", "elif@patiklinik.com" });

            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Murat Kaya", "murat@patiklinik.com" });

            migrationBuilder.UpdateData(
                table: "Veterinerler",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AdSoyad", "Eposta" },
                values: new object[] { "Selin Aksoy", "selin@patiklinik.com" });
        }
    }
}
