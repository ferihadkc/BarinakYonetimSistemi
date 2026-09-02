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
        public DbSet<Kisi> Kisiler { get; set; }
        public DbSet<Sahiplenen> Sahiplenenler { get; set; }
        public DbSet<Personel> Personeller { get; set; }
        public DbSet<Veteriner> Veterinerler { get; set; }
        public DbSet<AsiTuru> AsiTurleri { get; set; }
        public DbSet<AsiKaydi> AsiKayitlari { get; set; }
        public DbSet<Tedavi> Tedaviler { get; set; }
        public DbSet<Barinak> Barinaklar { get; set; }
        public DbSet<Bolum> Bolumler { get; set; }
        public DbSet<Kafes> Kafesler { get; set; }
        public DbSet<KafesYerlesim> KafesYerlesimleri { get; set; }
        public DbSet<Etiket> Etiketler { get; set; }
        public DbSet<HayvanEtiket> HayvanEtiketleri { get; set; }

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

            // ---- Kisi hiyerarsisi: TPT (Table-Per-Type) mapping ----
            // Her tip kendi tablosuna yazilir. Alt sinif tablolarinin birincil anahtari ayni zamanda
            // ust sinif tablosuna isaret eden yabanci anahtardir; bu da ER diyagramindaki ISA
            // iliskisinin veritabanindaki birebir karsiligidir.
            modelBuilder.Entity<Kisi>().ToTable("Kisiler");
            modelBuilder.Entity<Sahiplenen>().ToTable("Sahiplenenler");
            modelBuilder.Entity<Personel>().ToTable("Personeller");
            modelBuilder.Entity<Veteriner>().ToTable("Veterinerler");

            // Configure One-to-Many Relationship: One Adopter (Sahiplenen) has many Adoption Requests
            modelBuilder.Entity<AdoptionRequest>()
                .HasOne(ar => ar.Sahiplenen)
                .WithMany(s => s.AdoptionRequests)
                .HasForeignKey(ar => ar.SahiplenenId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure One-to-Many Relationship: One Animal has many Adoption Requests
            modelBuilder.Entity<AdoptionRequest>()
                .HasOne(ar => ar.Animal)
                .WithMany(a => a.AdoptionRequests)
                .HasForeignKey(ar => ar.AnimalId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---- AsiKaydi: ZAYIF VARLIK (weak entity) konfigurasyonu ----
            // Bilesik birincil anahtar: (HayvanId, DozNo).
            // HayvanId sahip varliga isaret eden tanimlayici FK, DozNo ise kismi anahtardir.
            // Bilesik anahtarlarda EF Core hicbir sutuna otomatik deger uretmez; DozNo uygulama
            // tarafindan verilir. Bu da zayif varligin "kismi anahtar" semantigiyle birebir ortusur.
            modelBuilder.Entity<AsiKaydi>()
                .HasKey(ak => new { ak.HayvanId, ak.DozNo });

            // Identifying relationship: hayvan silinirse asi kayitlari da silinir.
            modelBuilder.Entity<AsiKaydi>()
                .HasOne(ak => ak.Hayvan)
                .WithMany(a => a.AsiKayitlari)
                .HasForeignKey(ak => ak.HayvanId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AsiKaydi>()
                .HasOne(ak => ak.AsiTuru)
                .WithMany(at => at.AsiKayitlari)
                .HasForeignKey(ak => ak.AsiTuruId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsiKaydi>()
                .HasOne(ak => ak.Veteriner)
                .WithMany(v => v.AsiKayitlari)
                .HasForeignKey(ak => ak.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---- Tedavi: guclu varlik, kendi yapay anahtari var ----
            modelBuilder.Entity<Tedavi>()
                .HasOne(t => t.Hayvan)
                .WithMany(a => a.Tedaviler)
                .HasForeignKey(t => t.HayvanId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tedavi>()
                .HasOne(t => t.Veteriner)
                .WithMany(v => v.Tedaviler)
                .HasForeignKey(t => t.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tedavi>()
                .Property(t => t.Maliyet)
                .HasPrecision(10, 2);

            // Ayni asi adi iki kez tanimlanamaz
            modelBuilder.Entity<AsiTuru>()
                .HasIndex(at => at.Ad)
                .IsUnique();

            // ---- Barinak -> Bolum -> Kafes fiziksel yapisi ----
            modelBuilder.Entity<Bolum>()
                .HasOne(b => b.Barinak)
                .WithMany(ba => ba.Bolumler)
                .HasForeignKey(b => b.BarinakId)
                .OnDelete(DeleteBehavior.Cascade);

            // Bolum belirli bir ture tahsis edilir; tur silinirse bolumler etkilenmemeli.
            modelBuilder.Entity<Bolum>()
                .HasOne(b => b.Tur)
                .WithMany(t => t.Bolumler)
                .HasForeignKey(b => b.TurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Kafes>()
                .HasOne(k => k.Bolum)
                .WithMany(b => b.Kafesler)
                .HasForeignKey(k => k.BolumId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ayni barinakta ayni bolum adi iki kez kullanilamaz
            modelBuilder.Entity<Bolum>()
                .HasIndex(b => new { b.BarinakId, b.Ad })
                .IsUnique();

            // Ayni bolumde ayni kafes numarasi iki kez kullanilamaz
            modelBuilder.Entity<Kafes>()
                .HasIndex(k => new { k.BolumId, k.KafesNo })
                .IsUnique();

            // ---- KafesYerlesim: ZAYIF VARLIK + zamansal kayit ----
            // Uc bilesenli birincil anahtar: (HayvanId, KafesId, GirisTarihi).
            // GirisTarihi kismi anahtardir: ayni hayvan ayni kafese farkli tarihlerde tekrar girebilir.
            modelBuilder.Entity<KafesYerlesim>()
                .HasKey(ky => new { ky.HayvanId, ky.KafesId, ky.GirisTarihi });

            // Identifying relationship: hayvan silinirse yerlesim gecmisi de silinir.
            modelBuilder.Entity<KafesYerlesim>()
                .HasOne(ky => ky.Hayvan)
                .WithMany(a => a.KafesYerlesimleri)
                .HasForeignKey(ky => ky.HayvanId)
                .OnDelete(DeleteBehavior.Cascade);

            // Kafes tarafi Restrict: gecmis yerlesim kaydi olan bir kafes silinemez.
            modelBuilder.Entity<KafesYerlesim>()
                .HasOne(ky => ky.Kafes)
                .WithMany(k => k.KafesYerlesimleri)
                .HasForeignKey(ky => ky.KafesId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---- EF Core <-> trigger uyumu ----
            // EF Core 7+ INSERT/UPDATE sonrasi uretilen anahtari okumak icin "OUTPUT INSERTED" (INTO'suz)
            // kullanir; SQL Server ise trigger'i olan tablolarda bu formu yasaklar (Msg 334).
            // HasTrigger cagrisi EF'e tabloda trigger oldugunu bildirir ve EF eski, uyumlu yazma
            // stratejisine (OUTPUT ... INTO) geri doner. Bu cagri SEMA URETMEZ, yalnizca model bilgisidir.
            modelBuilder.Entity<AdoptionRequest>()
                .ToTable(tb =>
                {
                    tb.HasTrigger("TR_AdoptionRequests_KritikHayvanEngeli");
                    tb.HasTrigger("TR_AdoptionRequests_OnaySonrasiDigerleriniReddet");
                });

            modelBuilder.Entity<Animal>()
                .ToTable(tb => tb.HasTrigger("TR_Animals_SilmeLogu"));

            // ---- Etiket <-> Animal: M:N (cok-a-cok) iliski ----
            // Ara tablonun bilesik birincil anahtari iki yabanci anahtardan olusur;
            // bu, ayni etiketin ayni hayvana iki kez atanmasini veritabani seviyesinde engeller.
            modelBuilder.Entity<HayvanEtiket>()
                .HasKey(he => new { he.HayvanId, he.EtiketId });

            modelBuilder.Entity<HayvanEtiket>()
                .HasOne(he => he.Hayvan)
                .WithMany(a => a.HayvanEtiketleri)
                .HasForeignKey(he => he.HayvanId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HayvanEtiket>()
                .HasOne(he => he.Etiket)
                .WithMany(e => e.HayvanEtiketleri)
                .HasForeignKey(he => he.EtiketId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ayni etiket adi iki kez tanimlanamaz
            modelBuilder.Entity<Etiket>()
                .HasIndex(e => e.Ad)
                .IsUnique();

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

            // T.C. Kimlik numarasi kisinin dogal anahtaridir; sistemde bir kez kayitli olabilir.
            modelBuilder.Entity<Kisi>()
                .HasIndex(k => k.TCKimlik)
                .IsUnique();

            // Diploma numarasi da veterinerler arasinda benzersizdir.
            modelBuilder.Entity<Veteriner>()
                .HasIndex(v => v.DiplomaNo)
                .IsUnique();

            modelBuilder.Entity<Personel>()
                .Property(p => p.Maas)
                .HasPrecision(10, 2);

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

            // Seed Adopters (Sahiplenen) - Kisiler + Sahiplenenler tablolarina yazilir
            modelBuilder.Entity<Sahiplenen>().HasData(
                new Sahiplenen
                {
                    KisiId = 1,
                    TCKimlik = "10000000001",
                    AdSoyad = "Elif Yilmaz",
                    Email = "elif.yilmaz@ornek.com",
                    Telefon = "0555 111 22 33",
                    Adres = "Kadikoy / Istanbul",
                    EvTipi = "Apartman Dairesi",
                    BahceVarMi = false,
                    OncekiDeneyim = "Cocuklugundan beri kedi besliyor, son 6 yildir bir tekir sahibi."
                },
                new Sahiplenen
                {
                    KisiId = 2,
                    TCKimlik = "10000000002",
                    AdSoyad = "Mert Aydin",
                    Email = "mert.aydin@ornek.com",
                    Telefon = "0533 444 55 66",
                    Adres = "Cankaya / Ankara",
                    EvTipi = "Mustakil Ev",
                    BahceVarMi = true,
                    OncekiDeneyim = "Buyuk irk kopek deneyimi var, bahceli evde iki kangal buyuttu."
                },
                new Sahiplenen
                {
                    KisiId = 3,
                    TCKimlik = "10000000003",
                    AdSoyad = "Zeynep Kara",
                    Email = "zeynep.kara@ornek.com",
                    Telefon = "0542 777 88 99",
                    Adres = "Nilufer / Bursa",
                    EvTipi = "Villa",
                    BahceVarMi = true,
                    OncekiDeneyim = null
                }
            );

            // Seed Staff (Personel) - Kisiler + Personeller tablolarina yazilir
            modelBuilder.Entity<Personel>().HasData(
                new Personel
                {
                    KisiId = 4,
                    TCKimlik = "10000000004",
                    AdSoyad = "Hakan Demir",
                    Email = "hakan.demir@barinak.com",
                    Telefon = "0530 123 45 67",
                    Adres = "Kecioren / Ankara",
                    IseGirisTarihi = new DateTime(2023, 2, 13),
                    Maas = 42500.00m,
                    Pozisyon = "Barinak Sorumlusu"
                },
                new Personel
                {
                    KisiId = 5,
                    TCKimlik = "10000000005",
                    AdSoyad = "Selin Ozturk",
                    Email = "selin.ozturk@barinak.com",
                    Telefon = "0537 234 56 78",
                    Adres = "Bornova / Izmir",
                    IseGirisTarihi = new DateTime(2024, 9, 2),
                    Maas = 31000.00m,
                    Pozisyon = "Bakim Personeli"
                }
            );

            // Seed Veterinarians (Veteriner) - Kisiler + Personeller + Veterinerler tablolarinin ucune birden yazilir
            modelBuilder.Entity<Veteriner>().HasData(
                new Veteriner
                {
                    KisiId = 6,
                    TCKimlik = "10000000006",
                    AdSoyad = "Dr. Ayse Korkmaz",
                    Email = "ayse.korkmaz@barinak.com",
                    Telefon = "0545 345 67 89",
                    Adres = "Besiktas / Istanbul",
                    IseGirisTarihi = new DateTime(2022, 6, 20),
                    Maas = 68000.00m,
                    Pozisyon = "Bas Veteriner Hekim",
                    DiplomaNo = "VET-2015-04412",
                    Uzmanlik = "Kucuk Hayvan Cerrahisi"
                },
                new Veteriner
                {
                    KisiId = 7,
                    TCKimlik = "10000000007",
                    AdSoyad = "Dr. Emre Sahin",
                    Email = "emre.sahin@barinak.com",
                    Telefon = "0538 456 78 90",
                    Adres = "Selcuklu / Konya",
                    IseGirisTarihi = new DateTime(2025, 1, 6),
                    Maas = 55000.00m,
                    Pozisyon = "Veteriner Hekim",
                    DiplomaNo = "VET-2021-09876",
                    Uzmanlik = "Ic Hastaliklari"
                }
            );

            // Seed Vaccine Types (AsiTuru)
            modelBuilder.Entity<AsiTuru>().HasData(
                new AsiTuru { AsiTuruId = 1, Ad = "Kuduz", ZorunluMu = true, TekrarPeriyoduGun = 365 },
                new AsiTuru { AsiTuruId = 2, Ad = "Karma (DHPPi) - Kopek", ZorunluMu = true, TekrarPeriyoduGun = 365 },
                new AsiTuru { AsiTuruId = 3, Ad = "Karma (Feline) - Kedi", ZorunluMu = true, TekrarPeriyoduGun = 365 },
                new AsiTuru { AsiTuruId = 4, Ad = "Bordetella", ZorunluMu = false, TekrarPeriyoduGun = 180 },
                new AsiTuru { AsiTuruId = 5, Ad = "Leishmania", ZorunluMu = false, TekrarPeriyoduGun = 365 }
            );

            // Seed Vaccination Records (AsiKaydi) - bilesik anahtar (HayvanId, DozNo) elle veriliyor
            modelBuilder.Entity<AsiKaydi>().HasData(
                new AsiKaydi { HayvanId = 1, DozNo = 1, AsiTuruId = 3, VeterinerId = 6, Tarih = new DateTime(2025, 3, 20), SonrakiDozTarihi = new DateTime(2026, 3, 20) },
                new AsiKaydi { HayvanId = 1, DozNo = 2, AsiTuruId = 1, VeterinerId = 6, Tarih = new DateTime(2025, 4, 5), SonrakiDozTarihi = new DateTime(2026, 4, 5) },
                new AsiKaydi { HayvanId = 2, DozNo = 1, AsiTuruId = 1, VeterinerId = 6, Tarih = new DateTime(2024, 11, 10), SonrakiDozTarihi = new DateTime(2025, 11, 10) },
                new AsiKaydi { HayvanId = 2, DozNo = 2, AsiTuruId = 2, VeterinerId = 7, Tarih = new DateTime(2024, 11, 24), SonrakiDozTarihi = new DateTime(2025, 11, 24) },
                new AsiKaydi { HayvanId = 2, DozNo = 3, AsiTuruId = 4, VeterinerId = 7, Tarih = new DateTime(2025, 5, 18), SonrakiDozTarihi = new DateTime(2025, 11, 14) },
                new AsiKaydi { HayvanId = 3, DozNo = 1, AsiTuruId = 1, VeterinerId = 6, Tarih = new DateTime(2026, 1, 27), SonrakiDozTarihi = new DateTime(2027, 1, 27) },
                new AsiKaydi { HayvanId = 4, DozNo = 1, AsiTuruId = 3, VeterinerId = 7, Tarih = new DateTime(2026, 4, 15), SonrakiDozTarihi = new DateTime(2027, 4, 15) },
                new AsiKaydi { HayvanId = 7, DozNo = 1, AsiTuruId = 3, VeterinerId = 6, Tarih = new DateTime(2025, 12, 12), SonrakiDozTarihi = new DateTime(2026, 12, 12) },
                new AsiKaydi { HayvanId = 8, DozNo = 1, AsiTuruId = 1, VeterinerId = 6, Tarih = new DateTime(2025, 8, 30), SonrakiDozTarihi = new DateTime(2026, 8, 30) },
                new AsiKaydi { HayvanId = 8, DozNo = 2, AsiTuruId = 2, VeterinerId = 6, Tarih = new DateTime(2025, 9, 13), SonrakiDozTarihi = new DateTime(2026, 9, 13) },
                new AsiKaydi { HayvanId = 10, DozNo = 1, AsiTuruId = 1, VeterinerId = 7, Tarih = new DateTime(2026, 5, 26), SonrakiDozTarihi = new DateTime(2027, 5, 26) }
            );

            // Seed Treatments (Tedavi) - BitisTarihi NULL ise tedavi hala suruyor
            modelBuilder.Entity<Tedavi>().HasData(
                new Tedavi { TedaviId = 1, HayvanId = 3, VeterinerId = 6, BaslangicTarihi = new DateTime(2026, 1, 22), BitisTarihi = null, Teshis = "Trafik kazasi sonrasi coklu kirik", Maliyet = 8750.00m },
                new Tedavi { TedaviId = 2, HayvanId = 4, VeterinerId = 7, BaslangicTarihi = new DateTime(2026, 4, 10), BitisTarihi = null, Teshis = "Ust solunum yolu enfeksiyonu", Maliyet = 1250.50m },
                new Tedavi { TedaviId = 3, HayvanId = 8, VeterinerId = 6, BaslangicTarihi = new DateTime(2025, 8, 25), BitisTarihi = null, Teshis = "On pence ligament yaralanmasi", Maliyet = 6400.00m },
                new Tedavi { TedaviId = 4, HayvanId = 2, VeterinerId = 7, BaslangicTarihi = new DateTime(2025, 5, 18), BitisTarihi = new DateTime(2025, 6, 2), Teshis = "Deri enfeksiyonu (dermatit)", Maliyet = 900.00m }
            );

            // Seed Shelters (Barinak)
            modelBuilder.Entity<Barinak>().HasData(
                new Barinak { BarinakId = 1, Ad = "Ankara Merkez Barinagi", Adres = "Cubuk Yolu 14. km, Akyurt", Sehir = "Ankara", Kapasite = 250 },
                new Barinak { BarinakId = 2, Ad = "Izmir Sube Barinagi", Adres = "Kemalpasa Cad. No:212, Bornova", Sehir = "Izmir", Kapasite = 120 }
            );

            // Seed Sections (Bolum) - her bolum bir ture tahsis edilmis
            modelBuilder.Entity<Bolum>().HasData(
                new Bolum { BolumId = 1, BarinakId = 1, Ad = "Kedi Evi A", TurId = 1 },
                new Bolum { BolumId = 2, BarinakId = 1, Ad = "Kopek Padogu A", TurId = 2 },
                new Bolum { BolumId = 3, BarinakId = 1, Ad = "Kus Kafesleri", TurId = 3 },
                new Bolum { BolumId = 4, BarinakId = 2, Ad = "Kedi Evi B", TurId = 1 },
                new Bolum { BolumId = 5, BarinakId = 2, Ad = "Kucuk Memeliler", TurId = 4 }
            );

            // Seed Cages (Kafes)
            modelBuilder.Entity<Kafes>().HasData(
                new Kafes { KafesId = 1, BolumId = 1, KafesNo = "K-A01", Kapasite = 2 },
                new Kafes { KafesId = 2, BolumId = 1, KafesNo = "K-A02", Kapasite = 2 },
                new Kafes { KafesId = 3, BolumId = 2, KafesNo = "P-A01", Kapasite = 1 },
                new Kafes { KafesId = 4, BolumId = 2, KafesNo = "P-A02", Kapasite = 3 },
                new Kafes { KafesId = 5, BolumId = 3, KafesNo = "KU-01", Kapasite = 4 },
                new Kafes { KafesId = 6, BolumId = 4, KafesNo = "K-B01", Kapasite = 2 },
                new Kafes { KafesId = 7, BolumId = 5, KafesNo = "T-01", Kapasite = 3 }
            );

            // Seed Cage Placements (KafesYerlesim) - CikisTarihi NULL => hayvan su an o kafeste
            modelBuilder.Entity<KafesYerlesim>().HasData(
                new KafesYerlesim { HayvanId = 1, KafesId = 1, GirisTarihi = new DateTime(2025, 3, 14), CikisTarihi = null },
                new KafesYerlesim { HayvanId = 2, KafesId = 3, GirisTarihi = new DateTime(2024, 11, 2), CikisTarihi = new DateTime(2025, 6, 15) },
                new KafesYerlesim { HayvanId = 2, KafesId = 4, GirisTarihi = new DateTime(2025, 6, 15), CikisTarihi = null },
                new KafesYerlesim { HayvanId = 3, KafesId = 4, GirisTarihi = new DateTime(2026, 1, 20), CikisTarihi = null },
                new KafesYerlesim { HayvanId = 4, KafesId = 2, GirisTarihi = new DateTime(2026, 4, 8), CikisTarihi = null },
                new KafesYerlesim { HayvanId = 5, KafesId = 5, GirisTarihi = new DateTime(2025, 6, 11), CikisTarihi = new DateTime(2025, 9, 30) },
                new KafesYerlesim { HayvanId = 6, KafesId = 7, GirisTarihi = new DateTime(2026, 2, 17), CikisTarihi = null },
                new KafesYerlesim { HayvanId = 7, KafesId = 1, GirisTarihi = new DateTime(2025, 12, 5), CikisTarihi = null },
                new KafesYerlesim { HayvanId = 8, KafesId = 4, GirisTarihi = new DateTime(2025, 8, 23), CikisTarihi = null },
                new KafesYerlesim { HayvanId = 9, KafesId = 5, GirisTarihi = new DateTime(2026, 3, 30), CikisTarihi = null },
                new KafesYerlesim { HayvanId = 10, KafesId = 3, GirisTarihi = new DateTime(2026, 5, 19), CikisTarihi = null }
            );

            // Seed Tags (Etiket)
            modelBuilder.Entity<Etiket>().HasData(
                new Etiket { EtiketId = 1, Ad = "Cocuk Sever" },
                new Etiket { EtiketId = 2, Ad = "Apartman Uyumlu" },
                new Etiket { EtiketId = 3, Ad = "Diger Hayvanlarla Uyumlu" },
                new Etiket { EtiketId = 4, Ad = "Egitimli" },
                new Etiket { EtiketId = 5, Ad = "Sakin" },
                new Etiket { EtiketId = 6, Ad = "Enerjik" },
                new Etiket { EtiketId = 7, Ad = "Ozel Bakim Gerekli" },
                new Etiket { EtiketId = 8, Ad = "Konuskan" }
            );

            // Seed Animal <-> Tag links (M:N)
            modelBuilder.Entity<HayvanEtiket>().HasData(
                new HayvanEtiket { HayvanId = 1, EtiketId = 1 },
                new HayvanEtiket { HayvanId = 1, EtiketId = 2 },
                new HayvanEtiket { HayvanId = 1, EtiketId = 5 },
                new HayvanEtiket { HayvanId = 2, EtiketId = 1 },
                new HayvanEtiket { HayvanId = 2, EtiketId = 6 },
                new HayvanEtiket { HayvanId = 3, EtiketId = 7 },
                new HayvanEtiket { HayvanId = 4, EtiketId = 2 },
                new HayvanEtiket { HayvanId = 4, EtiketId = 7 },
                new HayvanEtiket { HayvanId = 5, EtiketId = 2 },
                new HayvanEtiket { HayvanId = 5, EtiketId = 8 },
                new HayvanEtiket { HayvanId = 6, EtiketId = 1 },
                new HayvanEtiket { HayvanId = 6, EtiketId = 2 },
                new HayvanEtiket { HayvanId = 7, EtiketId = 2 },
                new HayvanEtiket { HayvanId = 7, EtiketId = 5 },
                new HayvanEtiket { HayvanId = 8, EtiketId = 4 },
                new HayvanEtiket { HayvanId = 8, EtiketId = 7 },
                new HayvanEtiket { HayvanId = 9, EtiketId = 4 },
                new HayvanEtiket { HayvanId = 9, EtiketId = 8 },
                new HayvanEtiket { HayvanId = 10, EtiketId = 1 },
                new HayvanEtiket { HayvanId = 10, EtiketId = 3 },
                new HayvanEtiket { HayvanId = 10, EtiketId = 6 }
            );
        }
    }
}
