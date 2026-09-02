using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BarinakYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddKisiHiyerarsisiTPT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequesterEmail",
                table: "AdoptionRequests");

            migrationBuilder.DropColumn(
                name: "RequesterName",
                table: "AdoptionRequests");

            migrationBuilder.DropColumn(
                name: "RequesterPhone",
                table: "AdoptionRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "AdoptionRequests",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "SahiplenenId",
                table: "AdoptionRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Kisiler",
                columns: table => new
                {
                    KisiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TCKimlik = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kisiler", x => x.KisiId);
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    KisiId = table.Column<int>(type: "int", nullable: false),
                    IseGirisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Maas = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Pozisyon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.KisiId);
                    table.ForeignKey(
                        name: "FK_Personeller_Kisiler_KisiId",
                        column: x => x.KisiId,
                        principalTable: "Kisiler",
                        principalColumn: "KisiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sahiplenenler",
                columns: table => new
                {
                    KisiId = table.Column<int>(type: "int", nullable: false),
                    EvTipi = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    BahceVarMi = table.Column<bool>(type: "bit", nullable: false),
                    OncekiDeneyim = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sahiplenenler", x => x.KisiId);
                    table.ForeignKey(
                        name: "FK_Sahiplenenler_Kisiler_KisiId",
                        column: x => x.KisiId,
                        principalTable: "Kisiler",
                        principalColumn: "KisiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Veterinerler",
                columns: table => new
                {
                    KisiId = table.Column<int>(type: "int", nullable: false),
                    DiplomaNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Uzmanlik = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinerler", x => x.KisiId);
                    table.ForeignKey(
                        name: "FK_Veterinerler_Personeller_KisiId",
                        column: x => x.KisiId,
                        principalTable: "Personeller",
                        principalColumn: "KisiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kisiler",
                columns: new[] { "KisiId", "AdSoyad", "Adres", "Email", "TCKimlik", "Telefon" },
                values: new object[,]
                {
                    { 1, "Elif Yilmaz", "Kadikoy / Istanbul", "elif.yilmaz@ornek.com", "10000000001", "0555 111 22 33" },
                    { 2, "Mert Aydin", "Cankaya / Ankara", "mert.aydin@ornek.com", "10000000002", "0533 444 55 66" },
                    { 3, "Zeynep Kara", "Nilufer / Bursa", "zeynep.kara@ornek.com", "10000000003", "0542 777 88 99" },
                    { 4, "Hakan Demir", "Kecioren / Ankara", "hakan.demir@barinak.com", "10000000004", "0530 123 45 67" },
                    { 5, "Selin Ozturk", "Bornova / Izmir", "selin.ozturk@barinak.com", "10000000005", "0537 234 56 78" },
                    { 6, "Dr. Ayse Korkmaz", "Besiktas / Istanbul", "ayse.korkmaz@barinak.com", "10000000006", "0545 345 67 89" },
                    { 7, "Dr. Emre Sahin", "Selcuklu / Konya", "emre.sahin@barinak.com", "10000000007", "0538 456 78 90" }
                });

            migrationBuilder.InsertData(
                table: "Personeller",
                columns: new[] { "KisiId", "IseGirisTarihi", "Maas", "Pozisyon" },
                values: new object[,]
                {
                    { 4, new DateTime(2023, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 42500.00m, "Barinak Sorumlusu" },
                    { 5, new DateTime(2024, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 31000.00m, "Bakim Personeli" },
                    { 6, new DateTime(2022, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 68000.00m, "Bas Veteriner Hekim" },
                    { 7, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 55000.00m, "Veteriner Hekim" }
                });

            migrationBuilder.InsertData(
                table: "Sahiplenenler",
                columns: new[] { "KisiId", "BahceVarMi", "EvTipi", "OncekiDeneyim" },
                values: new object[,]
                {
                    { 1, false, "Apartman Dairesi", "Cocuklugundan beri kedi besliyor, son 6 yildir bir tekir sahibi." },
                    { 2, true, "Mustakil Ev", "Buyuk irk kopek deneyimi var, bahceli evde iki kangal buyuttu." },
                    { 3, true, "Villa", null }
                });

            migrationBuilder.InsertData(
                table: "Veterinerler",
                columns: new[] { "KisiId", "DiplomaNo", "Uzmanlik" },
                values: new object[,]
                {
                    { 6, "VET-2015-04412", "Kucuk Hayvan Cerrahisi" },
                    { 7, "VET-2021-09876", "Ic Hastaliklari" }
                });

            // Mevcut sahiplenme talepleri SahiplenenId = 0 ile kalir ve asagidaki foreign key adimini
            // patlatir. Talep satirlarini silmemek icin bunlari "Bilinmeyen Basvuran" placeholder
            // kaydina bagliyoruz; boylece migration dolu bir veritabaninda da ileri dogru calisir.
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM [AdoptionRequests] WHERE [SahiplenenId] NOT IN (SELECT [KisiId] FROM [Sahiplenenler]))
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM [Kisiler] WHERE [TCKimlik] = N'00000000000')
                        INSERT INTO [Kisiler] ([TCKimlik], [AdSoyad], [Email], [Telefon], [Adres])
                        VALUES (N'00000000000', N'Bilinmeyen Basvuran', N'bilinmiyor@barinak.local', N'0000000000', N'Bilinmiyor');

                    DECLARE @kisiId int = (SELECT [KisiId] FROM [Kisiler] WHERE [TCKimlik] = N'00000000000');

                    IF NOT EXISTS (SELECT 1 FROM [Sahiplenenler] WHERE [KisiId] = @kisiId)
                        INSERT INTO [Sahiplenenler] ([KisiId], [EvTipi], [BahceVarMi], [OncekiDeneyim])
                        VALUES (@kisiId, N'Apartman Dairesi', 0, NULL);

                    UPDATE [AdoptionRequests]
                    SET [SahiplenenId] = @kisiId
                    WHERE [SahiplenenId] NOT IN (SELECT [KisiId] FROM [Sahiplenenler]);
                END
            ");

            migrationBuilder.CreateIndex(
                name: "IX_AdoptionRequests_SahiplenenId",
                table: "AdoptionRequests",
                column: "SahiplenenId");

            migrationBuilder.CreateIndex(
                name: "IX_Kisiler_TCKimlik",
                table: "Kisiler",
                column: "TCKimlik",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Veterinerler_DiplomaNo",
                table: "Veterinerler",
                column: "DiplomaNo",
                unique: true,
                filter: "[DiplomaNo] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_AdoptionRequests_Sahiplenenler_SahiplenenId",
                table: "AdoptionRequests",
                column: "SahiplenenId",
                principalTable: "Sahiplenenler",
                principalColumn: "KisiId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdoptionRequests_Sahiplenenler_SahiplenenId",
                table: "AdoptionRequests");

            migrationBuilder.DropTable(
                name: "Sahiplenenler");

            migrationBuilder.DropTable(
                name: "Veterinerler");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "Kisiler");

            migrationBuilder.DropIndex(
                name: "IX_AdoptionRequests_SahiplenenId",
                table: "AdoptionRequests");

            migrationBuilder.DropColumn(
                name: "SahiplenenId",
                table: "AdoptionRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "AdoptionRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<string>(
                name: "RequesterEmail",
                table: "AdoptionRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RequesterName",
                table: "AdoptionRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RequesterPhone",
                table: "AdoptionRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
