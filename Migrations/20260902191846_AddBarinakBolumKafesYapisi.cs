using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BarinakYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddBarinakBolumKafesYapisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Barinaklar",
                columns: table => new
                {
                    BarinakId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Sehir = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Barinaklar", x => x.BarinakId);
                });

            migrationBuilder.CreateTable(
                name: "Bolumler",
                columns: table => new
                {
                    BolumId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarinakId = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    TurId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bolumler", x => x.BolumId);
                    table.ForeignKey(
                        name: "FK_Bolumler_Barinaklar_BarinakId",
                        column: x => x.BarinakId,
                        principalTable: "Barinaklar",
                        principalColumn: "BarinakId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bolumler_Turler_TurId",
                        column: x => x.TurId,
                        principalTable: "Turler",
                        principalColumn: "TurId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Kafesler",
                columns: table => new
                {
                    KafesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BolumId = table.Column<int>(type: "int", nullable: false),
                    KafesNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kafesler", x => x.KafesId);
                    table.ForeignKey(
                        name: "FK_Kafesler_Bolumler_BolumId",
                        column: x => x.BolumId,
                        principalTable: "Bolumler",
                        principalColumn: "BolumId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KafesYerlesimleri",
                columns: table => new
                {
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    KafesId = table.Column<int>(type: "int", nullable: false),
                    GirisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CikisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KafesYerlesimleri", x => new { x.HayvanId, x.KafesId, x.GirisTarihi });
                    table.ForeignKey(
                        name: "FK_KafesYerlesimleri_Animals_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KafesYerlesimleri_Kafesler_KafesId",
                        column: x => x.KafesId,
                        principalTable: "Kafesler",
                        principalColumn: "KafesId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Barinaklar",
                columns: new[] { "BarinakId", "Ad", "Adres", "Kapasite", "Sehir" },
                values: new object[,]
                {
                    { 1, "Ankara Merkez Barinagi", "Cubuk Yolu 14. km, Akyurt", 250, "Ankara" },
                    { 2, "Izmir Sube Barinagi", "Kemalpasa Cad. No:212, Bornova", 120, "Izmir" }
                });

            migrationBuilder.InsertData(
                table: "Bolumler",
                columns: new[] { "BolumId", "Ad", "BarinakId", "TurId" },
                values: new object[,]
                {
                    { 1, "Kedi Evi A", 1, 1 },
                    { 2, "Kopek Padogu A", 1, 2 },
                    { 3, "Kus Kafesleri", 1, 3 },
                    { 4, "Kedi Evi B", 2, 1 },
                    { 5, "Kucuk Memeliler", 2, 4 }
                });

            migrationBuilder.InsertData(
                table: "Kafesler",
                columns: new[] { "KafesId", "BolumId", "KafesNo", "Kapasite" },
                values: new object[,]
                {
                    { 1, 1, "K-A01", 2 },
                    { 2, 1, "K-A02", 2 },
                    { 3, 2, "P-A01", 1 },
                    { 4, 2, "P-A02", 3 },
                    { 5, 3, "KU-01", 4 },
                    { 6, 4, "K-B01", 2 },
                    { 7, 5, "T-01", 3 }
                });

            migrationBuilder.InsertData(
                table: "KafesYerlesimleri",
                columns: new[] { "GirisTarihi", "HayvanId", "KafesId", "CikisTarihi" },
                values: new object[,]
                {
                    { new DateTime(2025, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, null },
                    { new DateTime(2024, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 3, new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, null },
                    { new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 4, null },
                    { new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, null },
                    { new DateTime(2025, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 5, new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 7, null },
                    { new DateTime(2025, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 1, null },
                    { new DateTime(2025, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 4, null },
                    { new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 5, null },
                    { new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 3, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bolumler_BarinakId_Ad",
                table: "Bolumler",
                columns: new[] { "BarinakId", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bolumler_TurId",
                table: "Bolumler",
                column: "TurId");

            migrationBuilder.CreateIndex(
                name: "IX_Kafesler_BolumId_KafesNo",
                table: "Kafesler",
                columns: new[] { "BolumId", "KafesNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KafesYerlesimleri_KafesId",
                table: "KafesYerlesimleri",
                column: "KafesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KafesYerlesimleri");

            migrationBuilder.DropTable(
                name: "Kafesler");

            migrationBuilder.DropTable(
                name: "Bolumler");

            migrationBuilder.DropTable(
                name: "Barinaklar");
        }
    }
}
