using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BarinakYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddAsiVeTedaviKayitlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsiTurleri",
                columns: table => new
                {
                    AsiTuruId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ZorunluMu = table.Column<bool>(type: "bit", nullable: false),
                    TekrarPeriyoduGun = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiTurleri", x => x.AsiTuruId);
                });

            migrationBuilder.CreateTable(
                name: "Tedaviler",
                columns: table => new
                {
                    TedaviId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    VeterinerId = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Teshis = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Maliyet = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tedaviler", x => x.TedaviId);
                    table.ForeignKey(
                        name: "FK_Tedaviler_Animals_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tedaviler_Veterinerler_VeterinerId",
                        column: x => x.VeterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "KisiId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AsiKayitlari",
                columns: table => new
                {
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    DozNo = table.Column<int>(type: "int", nullable: false),
                    AsiTuruId = table.Column<int>(type: "int", nullable: false),
                    VeterinerId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonrakiDozTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiKayitlari", x => new { x.HayvanId, x.DozNo });
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_Animals_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_AsiTurleri_AsiTuruId",
                        column: x => x.AsiTuruId,
                        principalTable: "AsiTurleri",
                        principalColumn: "AsiTuruId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_Veterinerler_VeterinerId",
                        column: x => x.VeterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "KisiId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AsiTurleri",
                columns: new[] { "AsiTuruId", "Ad", "TekrarPeriyoduGun", "ZorunluMu" },
                values: new object[,]
                {
                    { 1, "Kuduz", 365, true },
                    { 2, "Karma (DHPPi) - Kopek", 365, true },
                    { 3, "Karma (Feline) - Kedi", 365, true },
                    { 4, "Bordetella", 180, false },
                    { 5, "Leishmania", 365, false }
                });

            migrationBuilder.InsertData(
                table: "Tedaviler",
                columns: new[] { "TedaviId", "BaslangicTarihi", "BitisTarihi", "HayvanId", "Maliyet", "Teshis", "VeterinerId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 8750.00m, "Trafik kazasi sonrasi coklu kirik", 6 },
                    { 2, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 1250.50m, "Ust solunum yolu enfeksiyonu", 7 },
                    { 3, new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8, 6400.00m, "On pence ligament yaralanmasi", 6 },
                    { 4, new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 900.00m, "Deri enfeksiyonu (dermatit)", 7 }
                });

            migrationBuilder.InsertData(
                table: "AsiKayitlari",
                columns: new[] { "DozNo", "HayvanId", "AsiTuruId", "SonrakiDozTarihi", "Tarih", "VeterinerId" },
                values: new object[,]
                {
                    { 1, 1, 3, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 2, 1, 1, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 1, 2, 1, new DateTime(2025, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 2, 2, 2, new DateTime(2025, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 3, 2, 4, new DateTime(2025, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 1, 3, 1, new DateTime(2027, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 1, 4, 3, new DateTime(2027, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 1, 7, 3, new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 1, 8, 1, new DateTime(2026, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 2, 8, 2, new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 1, 10, 1, new DateTime(2027, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_AsiTuruId",
                table: "AsiKayitlari",
                column: "AsiTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_VeterinerId",
                table: "AsiKayitlari",
                column: "VeterinerId");

            migrationBuilder.CreateIndex(
                name: "IX_AsiTurleri_Ad",
                table: "AsiTurleri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tedaviler_HayvanId",
                table: "Tedaviler",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Tedaviler_VeterinerId",
                table: "Tedaviler",
                column: "VeterinerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsiKayitlari");

            migrationBuilder.DropTable(
                name: "Tedaviler");

            migrationBuilder.DropTable(
                name: "AsiTurleri");
        }
    }
}
