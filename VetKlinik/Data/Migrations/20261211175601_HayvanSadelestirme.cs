using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetKlinik.Data.Migrations
{
    /// <inheritdoc />
    public partial class HayvanSadelestirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoYolu",
                table: "EvcilHayvanlar");

            migrationBuilder.DropColumn(
                name: "Irk",
                table: "EvcilHayvanlar");

            migrationBuilder.DropColumn(
                name: "Kilo",
                table: "EvcilHayvanlar");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FotoYolu",
                table: "EvcilHayvanlar",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Irk",
                table: "EvcilHayvanlar",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Kilo",
                table: "EvcilHayvanlar",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
