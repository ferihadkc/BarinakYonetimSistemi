using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BarinakYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddEtiketVeHayvanEtiketMN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Etiketler",
                columns: table => new
                {
                    EtiketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etiketler", x => x.EtiketId);
                });

            migrationBuilder.CreateTable(
                name: "HayvanEtiketleri",
                columns: table => new
                {
                    HayvanId = table.Column<int>(type: "int", nullable: false),
                    EtiketId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HayvanEtiketleri", x => new { x.HayvanId, x.EtiketId });
                    table.ForeignKey(
                        name: "FK_HayvanEtiketleri_Animals_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HayvanEtiketleri_Etiketler_EtiketId",
                        column: x => x.EtiketId,
                        principalTable: "Etiketler",
                        principalColumn: "EtiketId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Etiketler",
                columns: new[] { "EtiketId", "Ad" },
                values: new object[,]
                {
                    { 1, "Cocuk Sever" },
                    { 2, "Apartman Uyumlu" },
                    { 3, "Diger Hayvanlarla Uyumlu" },
                    { 4, "Egitimli" },
                    { 5, "Sakin" },
                    { 6, "Enerjik" },
                    { 7, "Ozel Bakim Gerekli" },
                    { 8, "Konuskan" }
                });

            migrationBuilder.InsertData(
                table: "HayvanEtiketleri",
                columns: new[] { "EtiketId", "HayvanId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 5, 1 },
                    { 1, 2 },
                    { 6, 2 },
                    { 7, 3 },
                    { 2, 4 },
                    { 7, 4 },
                    { 2, 5 },
                    { 8, 5 },
                    { 1, 6 },
                    { 2, 6 },
                    { 2, 7 },
                    { 5, 7 },
                    { 4, 8 },
                    { 7, 8 },
                    { 4, 9 },
                    { 8, 9 },
                    { 1, 10 },
                    { 3, 10 },
                    { 6, 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Etiketler_Ad",
                table: "Etiketler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HayvanEtiketleri_EtiketId",
                table: "HayvanEtiketleri",
                column: "EtiketId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HayvanEtiketleri");

            migrationBuilder.DropTable(
                name: "Etiketler");
        }
    }
}
