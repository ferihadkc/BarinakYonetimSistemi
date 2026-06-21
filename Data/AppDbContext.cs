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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure One-to-Many Relationship: One Animal has many Adoption Requests
            modelBuilder.Entity<AdoptionRequest>()
                .HasOne(ar => ar.Animal)
                .WithMany(a => a.AdoptionRequests)
                .HasForeignKey(ar => ar.AnimalId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Initial Data for Animals
            modelBuilder.Entity<Animal>().HasData(
                new Animal
                {
                    Id = 1,
                    Name = "Pamuk",
                    Species = "Kedi",
                    Breed = "Van Kedisi",
                    Age = 2,
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Çok uysal, bembeyaz tüylü ve mavi-yeşil gözlü bir Van kedisi. İnsanlarla arası çok iyidir.",
                    ImageUrl = "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 2,
                    Name = "Karabaş",
                    Species = "Köpek",
                    Breed = "Sivas Kangalı",
                    Age = 4,
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Barınağımızın koruyucusu, iriyarı ama çocuklarla oynamayı çok seven dost canlısı bir kangal.",
                    ImageUrl = "https://images.unsplash.com/photo-1543466835-00a7907e9de1?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 3,
                    Name = "Şanslı",
                    Species = "Köpek",
                    Breed = "Golden Retriever",
                    Age = 3,
                    HealthStatus = "Kritik", // This will trigger the critical health status validation rule!
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Geçirdiği kaza sonrası tedavisi süren, durumu kritik olan sevimli bir Golden Retriever. Şu an sahiplendirilemez.",
                    ImageUrl = "https://images.unsplash.com/photo-1552053831-71594a27632d?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 4,
                    Name = "Duman",
                    Species = "Kedi",
                    Breed = "British Shorthair",
                    Age = 1,
                    HealthStatus = "Tedavi Altında",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Gri tüyleri ve sarı gözleriyle bilinen, hafif ürkek ama oyuncu bir kedi. Aşısı yapılıyor.",
                    ImageUrl = "https://images.unsplash.com/photo-1533738363-b7f9aef128ce?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 5,
                    Name = "Fıstık",
                    Species = "Kuş",
                    Breed = "Muhabbet Kuşu",
                    Age = 1,
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirildi", // Already adopted animal
                    Description = "Konuşmaya çalışan, cıvıl cıvıl sarı-yeşil renkli çok tatlı bir muhabbet kuşu.",
                    ImageUrl = "https://images.unsplash.com/photo-1522926193341-e9ffd686c60f?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 6,
                    Name = "Tavşan Bülül",
                    Species = "Tavşan",
                    Breed = "Holland Lop",
                    Age = 1,
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Sarkık kulağlı, bembeyaz tüylü ve meraklı gözleriyle kalpleri çalan minik bir Holland Lop tavşanı. Çocuklarla harika anlaşır.",
                    ImageUrl = "https://images.unsplash.com/photo-1585110396000-c9ffd4e4b308?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 7,
                    Name = "Minnos",
                    Species = "Kedi",
                    Breed = "Scottish Fold",
                    Age = 2,
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Beklemede",
                    Description = "Katlanan kulağları ve yuvarlak yüzüyle son derece sevimli bir Scottish Fold. Sakin bir ev ortamını seviyor.",
                    ImageUrl = "https://images.unsplash.com/photo-1574158622682-e40e69881006?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 8,
                    Name = "Hero",
                    Species = "Köpek",
                    Breed = "Alman Çoban Köpeği",
                    Age = 5,
                    HealthStatus = "Tedavi Altında",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Eski bir arama-kurtarma köpeği. Bir kazada yaíralı bir ön pağından tedavi görüyor. Hâlâ çok zeki ve sadık.",
                    ImageUrl = "https://images.unsplash.com/photo-1589941013453-ec89f33b5e95?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 9,
                    Name = "Kivi",
                    Species = "Kuş",
                    Breed = "Afrika Grisi Papagan",
                    Age = 6,
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "30+ kelime bilen, zeki ve konuşkan bir Afrika Grisi Papagan. Eski sahibi taşındığı için barınağa bırakıldı.",
                    ImageUrl = "https://images.unsplash.com/photo-1530041539828-114de669390e?w=600&auto=format&fit=crop"
                },
                new Animal
                {
                    Id = 10,
                    Name = "Gölge",
                    Species = "Köpek",
                    Breed = "Labrador Retriever",
                    Age = 3,
                    HealthStatus = "Sağlıklı",
                    AdoptionStatus = "Sahiplendirilebilir",
                    Description = "Siyah tüylü, enerjik ve oyun seven bir Labrador. Koşmayı ve açık havayı çok seviyor, aktif ailelere ideal.",
                    ImageUrl = "https://images.unsplash.com/photo-1587300003388-59208cc962cb?w=600&auto=format&fit=crop"
                }
            );
        }
    }
}
