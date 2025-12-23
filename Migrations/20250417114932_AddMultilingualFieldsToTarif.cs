using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YemekTarifleri.Migrations
{
    public partial class AddMultilingualFieldsToTarif : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CevirilenAd",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrijinalTalimatlarTR",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrijinalTalimatlarEN",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CevirilenTalimatlarTR",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CevirilenTalimatlarEN",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrijinalMalzemelerTR",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrijinalMalzemelerEN",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CevirilenMalzemelerTR",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CevirilenMalzemelerEN",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CevirilenAd",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "OrijinalTalimatlarTR",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "OrijinalTalimatlarEN",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "CevirilenTalimatlarTR",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "CevirilenTalimatlarEN",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "OrijinalMalzemelerTR",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "OrijinalMalzemelerEN",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "CevirilenMalzemelerTR",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "CevirilenMalzemelerEN",
                table: "Tarifler");
        }
    }
}
