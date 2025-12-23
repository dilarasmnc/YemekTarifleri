using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YemekTarifleri.Migrations
{
    public partial class UpdateFavoriTarifModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 'TarifId' kolonunun nullable yapılması
            migrationBuilder.AlterColumn<int>(
                name: "TarifId",
                table: "FavoriTarifler",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // Yeni ApiTarifId ve IsApiTarifi kolonları ekleniyor
            migrationBuilder.AddColumn<string>(
                name: "ApiTarifId",
                table: "FavoriTarifler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApiTarifi",
                table: "FavoriTarifler",
                type: "bit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ApiTarifId ve IsApiTarifi kolonlarının geri alınması
            migrationBuilder.DropColumn(
                name: "ApiTarifId",
                table: "FavoriTarifler");

            migrationBuilder.DropColumn(
                name: "IsApiTarifi",
                table: "FavoriTarifler");

            // 'TarifId' kolonunun eski haline getirilmesi (nullable olmadan)
            migrationBuilder.AlterColumn<int>(
                name: "TarifId",
                table: "FavoriTarifler",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
