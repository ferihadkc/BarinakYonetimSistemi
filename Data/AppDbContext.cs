using BarinakYonetimSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarinakYonetimSistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<AdoptionRequest> AdoptionRequests { get; set; }
        public DbSet<Tur> Turler { get; set; }
        public DbSet<Irk> Irklar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure One-to-Many Relationship: One Species (Tur) has many Breeds (Irk)
            modelBuilder.Entity<Irk>()
                .HasOne(i => i.Tur)
                .WithMany(t => t.Irklar)
                .HasForeignKey(i => i.TurId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure One-to-Many Relationship: One Breed (Irk) has many Animals
            modelBuilder.Entity<Animal>()
                .HasOne(a => a.Irk)
                .WithMany(i => i.Animals)
                .HasForeignKey(a => a.IrkId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure One-to-Many Relationship: One Animal has many Adoption Requests
            modelBuilder.Entity<AdoptionRequest>()
                .HasOne(ar => ar.Animal)
                .WithMany(a => a.AdoptionRequests)
                .HasForeignKey(ar => ar.AnimalId)
                .OnDelete(DeleteBehavior.Cascade);

            // A species name may only be registered once
            modelBuilder.Entity<Tur>()
                .HasIndex(t => t.TurAdi)
                .IsUnique();

            // The same breed name may not be registered twice for the same species
            modelBuilder.Entity<Irk>()
                .HasIndex(i => new { i.TurId, i.IrkAdi })
                .IsUnique();

            // Microchip numbers are unique, but animals without a chip (NULL) are allowed.
            // A filtered index is required here: a plain UNIQUE index would permit only a single NULL row.
            modelBuilder.Entity<Animal>()
                .HasIndex(a => a.MikrocipNo)
                .IsUnique()
                .HasFilter("[MikrocipNo] IS NOT NULL");

            modelBuilder.Entity<Animal>()
                .Property(a => a.Kilo)
                .HasPrecision(5, 2);

            // Seed Species (Tur)
            modelBuilder.Entity<Tur>().HasData(
                new Tur { TurId = 1, TurAdi = "Kedi" },
                new Tur { TurId = 2, TurAdi = "Köpek" },
                new Tur { TurId = 3, TurAdi = "Kuş" },
                new Tur { TurId = 4, TurAdi = "Tavşan" }
            );

            // Seed Breeds (Irk)
            modelBuilder.Entity<Irk>().HasData(
                new Irk { IrkId = 1, IrkAdi = "Van Kedisi", TurId = 1, OrtalamaYasamSuresi = 15 },
                new Irk { IrkId = 2, IrkAdi = "Sivas Kangalı", TurId = 2, OrtalamaYasamSuresi = 13 },
                new Irk { IrkId = 3, IrkAdi = "Golden Retriever", TurId = 2, OrtalamaYasamSuresi = 12 },
                new Irk { IrkId = 4, IrkAdi = "British Shorthair", TurId = 1, OrtalamaYasamSuresi = 15 },
                new Irk { IrkId = 5, IrkAdi = "Muhabbet Kuşu", TurId = 3, OrtalamaYasamSuresi = 8 },
                new Irk { IrkId = 6, IrkAdi = "Holland Lop", TurId = 4, OrtalamaYasamSuresi = 9 },
                new Irk { IrkId = 7, IrkAdi = "Scottish Fold", TurId = 1, OrtalamaYasamSuresi = 14 },
                new Irk { IrkId = 8, IrkAdi = "Alman Çoban Köpeği", TurId = 2, OrtalamaYasamSuresi = 11 },
                new Irk { IrkId = 9, IrkAdi = "Afrika Grisi Papağan", TurId = 3, OrtalamaYasamSuresi = 50 },
                new Irk { IrkId = 10, IrkAdi = "Labrador Retriever", TurId = 2, OrtalamaYasamSuresi = 12 }
            );

            // Seed Initial Data for Animals
            modelBuilder.Entity<Animal>().HasData(
                new Animal
                {
                    Id = 1,
                    Name = "Pamuk",
                    IrkId = 1,
                    Age = 2,
                    Cinsiyet = "Dişi",
                    Kilo = 3.80m,
                    MikrocipNo = "TR-CHIP-000001",
                    KisirlastirildiMi = true,
                    BarinagaGirisTarihi = new DateTime(2025, 3, 14),
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Çok uysal, bembeyaz tüylü ve mavi-yeşil gözlü bir Van kedisi. İnsanlarla arası çok iyidir.",
                    ImageUrl = "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 2,
                    Name = "Karabaş",
                    IrkId = 2,
                    Age = 4,
                    Cinsiyet = "Erkek",
                    Kilo = 52.50m,
                    MikrocipNo = "TR-CHIP-000002",
                    KisirlastirildiMi = false,
                    BarinagaGirisTarihi = new DateTime(2024, 11, 2),
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Barınağımızın koruyucusu, iriyarı ama çocuklarla oynamayı çok seven dost canlısı bir kangal.",
                    ImageUrl = "https://images.unsplash.com/photo-1543466835-00a7907e9de1?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 3,
                    Name = "Şanslı",
                    IrkId = 3,
                    Age = 3,
                    Cinsiyet = "Erkek",
                    Kilo = 28.40m,
                    MikrocipNo = "TR-CHIP-000003",
                    KisirlastirildiMi = true,
                    BarinagaGirisTarihi = new DateTime(2026, 1, 20),
                    HealthStatus = "Kritik", // This will trigger the critical health status validation rule!
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Geçirdiği kaza sonrası tedavisi süren, durumu kritik olan sevimli bir Golden Retriever. Şu an sahiplendirilemez.",
                    ImageUrl = "https://images.unsplash.com/photo-1552053831-71594a27632d?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 4,
                    Name = "Duman",
                    IrkId = 4,
                    Age = 1,
                    Cinsiyet = "Erkek",
                    Kilo = 4.20m,
                    MikrocipNo = "TR-CHIP-000004",
                    KisirlastirildiMi = false,
                    BarinagaGirisTarihi = new DateTime(2026, 4, 8),
                    HealthStatus = "Tedavi Altında",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Gri tüyleri ve sarı gözleriyle bilinen, hafif ürkek ama oyuncu bir kedi. Aşısı yapılıyor.",
                    ImageUrl = "https://images.unsplash.com/photo-1533738363-b7f9aef128ce?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 5,
                    Name = "Fıstık",
                    IrkId = 5,
                    Age = 1,
                    Cinsiyet = "Dişi",
                    Kilo = 0.05m,
                    MikrocipNo = null, // Kuşlara mikroçip takılmadığı için NULL
                    KisirlastirildiMi = false,
                    BarinagaGirisTarihi = new DateTime(2025, 6, 11),
                    SahiplendirilmeTarihi = new DateTime(2025, 9, 30),
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirildi", // Already adopted animal
                    Description = "Konuşmaya çalışan, cıvıl cıvıl sarı-yeşil renkli çok tatlı bir muhabbet kuşu.",
                    ImageUrl = "https://images.unsplash.com/photo-1522926193341-e9ffd686c60f?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 6,
                    Name = "Tavşan Bülül",
                    IrkId = 6,
                    Age = 1,
                    Cinsiyet = "Dişi",
                    Kilo = 1.60m,
                    MikrocipNo = null,
                    KisirlastirildiMi = false,
                    BarinagaGirisTarihi = new DateTime(2026, 2, 17),
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Sarkık kulağlı, bembeyaz tüylü ve meraklı gözleriyle kalpleri çalan minik bir Holland Lop tavşanı. Çocuklarla harika anlaşır.",
                    ImageUrl = "https://images.unsplash.com/photo-1585110396000-c9ffd4e4b308?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 7,
                    Name = "Minnos",
                    IrkId = 7,
                    Age = 2,
                    Cinsiyet = "Dişi",
                    Kilo = 4.10m,
                    MikrocipNo = "TR-CHIP-000007",
                    KisirlastirildiMi = true,
                    BarinagaGirisTarihi = new DateTime(2025, 12, 5),
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Beklemede",
                    Description = "Katlanan kulağları ve yuvarlak yüzüyle son derece sevimli bir Scottish Fold. Sakin bir ev ortamını seviyor.",
                    ImageUrl = "https://images.unsplash.com/photo-1574158622682-e40e69881006?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 8,
                    Name = "Hero",
                    IrkId = 8,
                    Age = 5,
                    Cinsiyet = "Erkek",
                    Kilo = 34.00m,
                    MikrocipNo = "TR-CHIP-000008",
                    KisirlastirildiMi = true,
                    BarinagaGirisTarihi = new DateTime(2025, 8, 23),
                    HealthStatus = "Tedavi Altında",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Eski bir arama-kurtarma köpeği. Bir kazada yaralanan ön pençesinden tedavi görüyor. Hâlâ çok zeki ve sadık.",
                    ImageUrl = "https://images.unsplash.com/photo-1589941013453-ec89f33b5e95?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 9,
                    Name = "Kivi",
                    IrkId = 9,
                    Age = 6,
                    Cinsiyet = "Erkek",
                    Kilo = 0.45m,
                    MikrocipNo = null,
                    KisirlastirildiMi = false,
                    BarinagaGirisTarihi = new DateTime(2026, 3, 30),
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "30+ kelime bilen, zeki ve konuşkan bir Afrika Grisi Papağan. Eski sahibi taşındığı için barınağa bırakıldı.",
                    ImageUrl = "https://images.unsplash.com/photo-1530041539828-114de669390e?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 10,
                    Name = "Gölge",
                    IrkId = 10,
                    Age = 3,
                    Cinsiyet = "Erkek",
                    Kilo = 30.20m,
                    MikrocipNo = "TR-CHIP-000010",
                    KisirlastirildiMi = true,
                    BarinagaGirisTarihi = new DateTime(2026, 5, 19),
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Siyah tüylü, enerjik ve oyun seven bir Labrador. Koşmayı ve açık havayı çok seviyor, aktif ailelere ideal.",
                    ImageUrl = "https://images.unsplash.com/photo-1587300003388-59208cc962cb?w=600&auto=format&fit=crop"
                }
            );
        }
    }
}
