using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YemekTarifleri.Migrations
{
    /// <inheritdoc />
    public partial class RemoveYapilisAndMalzemelerColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Yapilis",
                table: "Tarifler");

            migrationBuilder.DropColumn(
                name: "Malzemeler",
                table: "Tarifler");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Yapilis",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Malzemeler",
                table: "Tarifler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
