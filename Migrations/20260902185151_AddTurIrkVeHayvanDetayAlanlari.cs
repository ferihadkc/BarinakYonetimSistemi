using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BarinakYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddTurIrkVeHayvanDetayAlanlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Breed",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "Species",
                table: "Animals");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Animals",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "HealthStatus",
                table: "Animals",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AdoptionStatus",
                table: "Animals",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "BarinagaGirisTarihi",
                table: "Animals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Cinsiyet",
                table: "Animals",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "IrkId",
                table: "Animals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Kilo",
                table: "Animals",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "KisirlastirildiMi",
                table: "Animals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MikrocipNo",
                table: "Animals",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SahiplendirilmeTarihi",
                table: "Animals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Turler",
                columns: table => new
                {
                    TurId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TurAdi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turler", x => x.TurId);
                });

            migrationBuilder.CreateTable(
                name: "Irklar",
                columns: table => new
                {
                    IrkId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IrkAdi = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    TurId = table.Column<int>(type: "int", nullable: false),
                    OrtalamaYasamSuresi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Irklar", x => x.IrkId);
                    table.ForeignKey(
                        name: "FK_Irklar_Turler_TurId",
                        column: x => x.TurId,
                        principalTable: "Turler",
                        principalColumn: "TurId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2025, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dişi", 1, 3.80m, true, "TR-CHIP-000001", null });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2024, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Erkek", 2, 52.50m, false, "TR-CHIP-000002", null });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Erkek", 3, 28.40m, true, "TR-CHIP-000003", null });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Erkek", 4, 4.20m, false, "TR-CHIP-000004", null });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2025, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dişi", 5, 0.05m, false, null, new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dişi", 6, 1.60m, false, null, null });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2025, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dişi", 7, 4.10m, true, "TR-CHIP-000007", null });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "Description", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2025, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Erkek", "Eski bir arama-kurtarma köpeği. Bir kazada yaralanan ön pençesinden tedavi görüyor. Hâlâ çok zeki ve sadık.", 8, 34.00m, true, "TR-CHIP-000008", null });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "Description", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Erkek", "30+ kelime bilen, zeki ve konuşkan bir Afrika Grisi Papağan. Eski sahibi taşındığı için barınağa bırakıldı.", 9, 0.45m, false, null, null });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BarinagaGirisTarihi", "Cinsiyet", "IrkId", "Kilo", "KisirlastirildiMi", "MikrocipNo", "SahiplendirilmeTarihi" },
                values: new object[] { new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Erkek", 10, 30.20m, true, "TR-CHIP-000010", null });

            migrationBuilder.InsertData(
                table: "Turler",
                columns: new[] { "TurId", "TurAdi" },
                values: new object[,]
                {
                    { 1, "Kedi" },
                    { 2, "Köpek" },
                    { 3, "Kuş" },
                    { 4, "Tavşan" }
                });

            migrationBuilder.InsertData(
                table: "Irklar",
                columns: new[] { "IrkId", "IrkAdi", "OrtalamaYasamSuresi", "TurId" },
                values: new object[,]
                {
                    { 1, "Van Kedisi", 15, 1 },
                    { 2, "Sivas Kangalı", 13, 2 },
                    { 3, "Golden Retriever", 12, 2 },
                    { 4, "British Shorthair", 15, 1 },
                    { 5, "Muhabbet Kuşu", 8, 3 },
                    { 6, "Holland Lop", 9, 4 },
                    { 7, "Scottish Fold", 14, 1 },
                    { 8, "Alman Çoban Köpeği", 11, 2 },
                    { 9, "Afrika Grisi Papağan", 50, 3 },
                    { 10, "Labrador Retriever", 12, 2 }
                });

            // Seed disi hayvan kayitlari (UI uzerinden eklenmis satirlar) IrkId = 0 ile kalir ve
            // asagidaki foreign key olusturma adimini patlatir. Bu satirlari "Bilinmiyor" irkina
            // baglayarak migration'in dolu bir veritabaninda da ileri dogru calismasini garanti ediyoruz.
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM [Animals] WHERE [IrkId] NOT IN (SELECT [IrkId] FROM [Irklar]))
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM [Turler] WHERE [TurAdi] = N'Bilinmiyor')
                        INSERT INTO [Turler] ([TurAdi]) VALUES (N'Bilinmiyor');

                    DECLARE @turId int = (SELECT [TurId] FROM [Turler] WHERE [TurAdi] = N'Bilinmiyor');

                    IF NOT EXISTS (SELECT 1 FROM [Irklar] WHERE [TurId] = @turId AND [IrkAdi] = N'Bilinmiyor')
                        INSERT INTO [Irklar] ([IrkAdi], [TurId], [OrtalamaYasamSuresi])
                        VALUES (N'Bilinmiyor', @turId, 1);

                    DECLARE @irkId int = (SELECT [IrkId] FROM [Irklar] WHERE [TurId] = @turId AND [IrkAdi] = N'Bilinmiyor');

                    UPDATE [Animals]
                    SET [IrkId] = @irkId
                    WHERE [IrkId] NOT IN (SELECT [IrkId] FROM [Irklar]);
                END
            ");

            migrationBuilder.CreateIndex(
                name: "IX_Animals_IrkId",
                table: "Animals",
                column: "IrkId");

            migrationBuilder.CreateIndex(
                name: "IX_Animals_MikrocipNo",
                table: "Animals",
                column: "MikrocipNo",
                unique: true,
                filter: "[MikrocipNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Irklar_TurId_IrkAdi",
                table: "Irklar",
                columns: new[] { "TurId", "IrkAdi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Turler_TurAdi",
                table: "Turler",
                column: "TurAdi",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Animals_Irklar_IrkId",
                table: "Animals",
                column: "IrkId",
                principalTable: "Irklar",
                principalColumn: "IrkId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animals_Irklar_IrkId",
                table: "Animals");

            migrationBuilder.DropTable(
                name: "Irklar");

            migrationBuilder.DropTable(
                name: "Turler");

            migrationBuilder.DropIndex(
                name: "IX_Animals_IrkId",
                table: "Animals");

            migrationBuilder.DropIndex(
                name: "IX_Animals_MikrocipNo",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "BarinagaGirisTarihi",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "Cinsiyet",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "IrkId",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "Kilo",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "KisirlastirildiMi",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "MikrocipNo",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "SahiplendirilmeTarihi",
                table: "Animals");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Animals",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "HealthStatus",
                table: "Animals",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "AdoptionStatus",
                table: "Animals",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<string>(
                name: "Breed",
                table: "Animals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Species",
                table: "Animals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Breed", "Species" },
                values: new object[] { "Van Kedisi", "Kedi" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Breed", "Species" },
                values: new object[] { "Sivas Kangalı", "Köpek" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Breed", "Species" },
                values: new object[] { "Golden Retriever", "Köpek" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Breed", "Species" },
                values: new object[] { "British Shorthair", "Kedi" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Breed", "Species" },
                values: new object[] { "Muhabbet Kuşu", "Kuş" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Breed", "Species" },
                values: new object[] { "Holland Lop", "Tavşan" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Breed", "Species" },
                values: new object[] { "Scottish Fold", "Kedi" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Breed", "Description", "Species" },
                values: new object[] { "Alman Çoban Köpeği", "Eski bir arama-kurtarma köpeği. Bir kazada yaíralı bir ön pağından tedavi görüyor. Hâlâ çok zeki ve sadık.", "Köpek" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Breed", "Description", "Species" },
                values: new object[] { "Afrika Grisi Papagan", "30+ kelime bilen, zeki ve konuşkan bir Afrika Grisi Papagan. Eski sahibi taşındığı için barınağa bırakıldı.", "Kuş" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Breed", "Species" },
                values: new object[] { "Labrador Retriever", "Köpek" });
        }
    }
}
