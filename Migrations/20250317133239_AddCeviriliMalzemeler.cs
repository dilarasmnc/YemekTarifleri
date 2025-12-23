using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YemekTarifleri.Migrations
{
    /// <inheritdoc />
    public partial class AddCeviriliMalzemeler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CeviriliMalzemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApiTarifId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Malzeme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Olcu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CeviriTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CeviriliMalzemeler", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CeviriliMalzemeler");
        }
    }
}
