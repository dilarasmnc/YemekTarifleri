using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YemekTarifleri.Migrations
{
    /// <inheritdoc />
    public partial class AddCeviriliTarifler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CeviriliTarifler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApiTarifId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrijinalDil = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CeviriDil = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CevirilenAd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CevirilenTalimatlar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CeviriTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CeviriliTarifler", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CeviriliTarifler");
        }
    }
}
