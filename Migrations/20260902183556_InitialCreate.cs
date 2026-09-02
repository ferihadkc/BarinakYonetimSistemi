using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BarinakYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Animals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Species = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Breed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    HealthStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdoptionStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdoptionRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequesterName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequesterEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequesterPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnimalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdoptionRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdoptionRequests_Animals_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Animals",
                columns: new[] { "Id", "AdoptionStatus", "Age", "Breed", "Description", "HealthStatus", "ImageUrl", "Name", "Species" },
                values: new object[,]
                {
                    { 1, "Sahiplendirilebilir", 2, "Van Kedisi", "Çok uysal, bembeyaz tüylü ve mavi-yeşil gözlü bir Van kedisi. İnsanlarla arası çok iyidir.", "Sağlıklı", "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?w=600&auto=format&fit=crop", "Pamuk", "Kedi" },
                    { 2, "Sahiplendirilebilir", 4, "Sivas Kangalı", "Barınağımızın koruyucusu, iriyarı ama çocuklarla oynamayı çok seven dost canlısı bir kangal.", "Sağlıklı", "https://images.unsplash.com/photo-1543466835-00a7907e9de1?w=600&auto=format&fit=crop", "Karabaş", "Köpek" },
                    { 3, "Sahiplendirilebilir", 3, "Golden Retriever", "Geçirdiği kaza sonrası tedavisi süren, durumu kritik olan sevimli bir Golden Retriever. Şu an sahiplendirilemez.", "Kritik", "https://images.unsplash.com/photo-1552053831-71594a27632d?w=600&auto=format&fit=crop", "Şanslı", "Köpek" },
                    { 4, "Sahiplendirilebilir", 1, "British Shorthair", "Gri tüyleri ve sarı gözleriyle bilinen, hafif ürkek ama oyuncu bir kedi. Aşısı yapılıyor.", "Tedavi Altında", "https://images.unsplash.com/photo-1533738363-b7f9aef128ce?w=600&auto=format&fit=crop", "Duman", "Kedi" },
                    { 5, "Sahiplendirildi", 1, "Muhabbet Kuşu", "Konuşmaya çalışan, cıvıl cıvıl sarı-yeşil renkli çok tatlı bir muhabbet kuşu.", "Sağlıklı", "https://images.unsplash.com/photo-1522926193341-e9ffd686c60f?w=600&auto=format&fit=crop", "Fıstık", "Kuş" },
                    { 6, "Sahiplendirilebilir", 1, "Holland Lop", "Sarkık kulağlı, bembeyaz tüylü ve meraklı gözleriyle kalpleri çalan minik bir Holland Lop tavşanı. Çocuklarla harika anlaşır.", "Sağlıklı", "https://images.unsplash.com/photo-1585110396000-c9ffd4e4b308?w=600&auto=format&fit=crop", "Tavşan Bülül", "Tavşan" },
                    { 7, "Beklemede", 2, "Scottish Fold", "Katlanan kulağları ve yuvarlak yüzüyle son derece sevimli bir Scottish Fold. Sakin bir ev ortamını seviyor.", "Sağlıklı", "https://images.unsplash.com/photo-1574158622682-e40e69881006?w=600&auto=format&fit=crop", "Minnos", "Kedi" },
                    { 8, "Sahiplendirilebilir", 5, "Alman Çoban Köpeği", "Eski bir arama-kurtarma köpeği. Bir kazada yaíralı bir ön pağından tedavi görüyor. Hâlâ çok zeki ve sadık.", "Tedavi Altında", "https://images.unsplash.com/photo-1589941013453-ec89f33b5e95?w=600&auto=format&fit=crop", "Hero", "Köpek" },
                    { 9, "Sahiplendirilebilir", 6, "Afrika Grisi Papagan", "30+ kelime bilen, zeki ve konuşkan bir Afrika Grisi Papagan. Eski sahibi taşındığı için barınağa bırakıldı.", "Sağlıklı", "https://images.unsplash.com/photo-1530041539828-114de669390e?w=600&auto=format&fit=crop", "Kivi", "Kuş" },
                    { 10, "Sahiplendirilebilir", 3, "Labrador Retriever", "Siyah tüylü, enerjik ve oyun seven bir Labrador. Koşmayı ve açık havayı çok seviyor, aktif ailelere ideal.", "Sağlıklı", "https://images.unsplash.com/photo-1587300003388-59208cc962cb?w=600&auto=format&fit=crop", "Gölge", "Köpek" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdoptionRequests_AnimalId",
                table: "AdoptionRequests",
                column: "AnimalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdoptionRequests");

            migrationBuilder.DropTable(
                name: "Animals");
        }
    }
}
