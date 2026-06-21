using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BarinakYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAnimalImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Animals",
                columns: new[] { "Id", "AdoptionStatus", "Age", "Breed", "Description", "HealthStatus", "ImageUrl", "Name", "Species" },
                values: new object[,]
                {
                    { 6, "Sahiplendirilebilir", 1, "Holland Lop", "Sarkık kulağlı, bembeyaz tüylü ve meraklı gözleriyle kalpleri çalan minik bir Holland Lop tavşanı. Çocuklarla harika anlaşır.", "Sağlıklı", "https://images.unsplash.com/photo-1585110396000-c9ffd4e4b308?w=500&q=80", "Tavşan Bülül", "Tavşan" },
                    { 7, "Beklemede", 2, "Scottish Fold", "Katlanan kulağları ve yuvarlak yüzüyle son derece sevimli bir Scottish Fold. Sakin bir ev ortamını seviyor.", "Sağlıklı", "https://images.unsplash.com/photo-1598188306155-25b87f9f4985?w=500&q=80", "Minnos", "Kedi" },
                    { 8, "Sahiplendirilebilir", 5, "Alman Çoban Köpeği", "Eski bir arama-kurtarma köpeği. Bir kazada yaíralı bir ön pağından tedavi görüyor. Hâlâ çok zeki ve sadık.", "Tedavi Altında", "https://images.unsplash.com/photo-1589941013453-ec89f33b5e95?w=500&q=80", "Hero", "Köpek" },
                    { 9, "Sahiplendirilebilir", 6, "Afrika Grisi Papagan", "30+ kelime bilen, zeki ve konuşkan bir Afrika Grisi Papagan. Eski sahibi taşındığı için barınağa bırakıldı.", "Sağlıklı", "https://images.unsplash.com/photo-1548767797-d8c844163c4a?w=500&q=80", "Kivi", "Kuş" },
                    { 10, "Sahiplendirilebilir", 3, "Labrador Retriever", "Siyah tüylü, enerjik ve oyun seven bir Labrador. Koşmayı ve açık havayı çok seviyor, aktif ailelere ideal.", "Sağlıklı", "https://images.unsplash.com/photo-1579213838346-5e64e45d7b63?w=500&q=80", "Gölge", "Köpek" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
