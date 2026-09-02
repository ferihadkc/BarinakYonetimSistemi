using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarinakYonetimSistemi.Migrations
{
    /// <summary>
    /// Demo/analiz verisi. Bilincli olarak HasData yerine ham SQL kullanildi:
    ///   - HasData ile eklenen her satir model snapshot'ina ve BUTUN migration'larin
    ///     Designer dosyalarina kopyalanir; ~300 satirlik demo verisi her yeni
    ///     migration'da tekrar tekrar yazilarak repoyu sisirirdi.
    ///   - Bu veri "model" degil "ornek veri"; EF'in yonetmesi gerekmiyor.
    ///
    /// Not: migrationBuilder.Sql ham INSERT uretir (OUTPUT clause yok), bu yuzden
    /// trigger'li Animals/AdoptionRequests tablolarina sorunsuz yazar. Talepler
    /// mevcut is kurallarini ihlal etmeyecek sekilde uretildi:
    ///   - hicbir Kritik hayvana talep acilmadi  (TR_AdoptionRequests_KritikHayvanEngeli)
    ///   - her hayvanin en fazla bir Onaylandi talebi var (UQ_..._TekOnayliTalep)
    ///   - ayni kisinin ayni hayvana tek bekleyen talebi var (UQ_..._MukerrerBeklemedeTalep)
    /// </summary>
    public partial class SeedDemoVerisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) Ek tur ve irk tanimlari
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [Turler] ON;
                INSERT INTO [Turler] ([TurId], [TurAdi]) VALUES
                    (5, N'Kemirgen');
                SET IDENTITY_INSERT [Turler] OFF;
                
                SET IDENTITY_INSERT [Irklar] ON;
                INSERT INTO [Irklar] ([IrkId], [IrkAdi], [TurId], [OrtalamaYasamSuresi]) VALUES
                    (11, N'Tekir', 1, 16),
                    (12, N'Ankara Kedisi', 1, 15),
                    (13, N'Beagle', 2, 13),
                    (14, N'Jack Russell Terrier', 2, 14),
                    (15, N'Pomeranian', 2, 14),
                    (16, N'Kanarya', 3, 10),
                    (17, N'Hollanda Cucesi', 4, 8),
                    (18, N'Suriye Hamsteri', 5, 3);
                SET IDENTITY_INSERT [Irklar] OFF;
            ");

            // 2) Hayvanlar (11-40): tur/irk/yas/cinsiyet/saglik dagilimi karisik,
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [Animals] ON;
                INSERT INTO [Animals] ([Id], [Name], [IrkId], [Age], [Cinsiyet], [Kilo], [MikrocipNo],
                    [KisirlastirildiMi], [BarinagaGirisTarihi], [SahiplendirilmeTarihi], [HealthStatus],
                    [AdoptionStatus], [Description], [ImageUrl]) VALUES
                    (11, N'Boncuk', 1, 3, N'Erkek', 3.17, N'TR-CHIP-000111', 1, '2025-10-18', NULL, N'Tedavi Altında', N'Sahiplendirilebilir', N'Utangac baslasa da guven kurunca cok sevecen.', N'/images/default-animal.jpg'),
                    (12, N'Zeytin', 4, 14, N'Erkek', 5.51, N'TR-CHIP-000112', 0, '2025-05-18', NULL, N'Sağlıklı', N'Beklemede', N'Enerjik, oyun oynamayi cok seviyor.', N'/images/default-animal.jpg'),
                    (13, N'Mirmir', 7, 2, N'Dişi', 4.23, NULL, 0, '2025-12-06', '2026-02-25', N'Sağlıklı', N'Sahiplendirildi', N'Enerjik, oyun oynamayi cok seviyor.', N'/images/default-animal.jpg'),
                    (14, N'Tarcin', 11, 11, N'Dişi', 6.36, N'TR-CHIP-000114', 1, '2024-09-02', '2025-04-02', N'Sağlıklı', N'Sahiplendirildi', N'Utangac baslasa da guven kurunca cok sevecen.', N'/images/default-animal.jpg'),
                    (15, N'Badem', 11, 7, N'Erkek', 5.62, N'TR-CHIP-000115', 0, '2025-07-18', NULL, N'Sağlıklı', N'Sahiplendirilebilir', N'Barinaga sokaktan getirildi, kisa surede ortama alisti.', N'/images/default-animal.jpg'),
                    (16, N'Komur', 12, 9, N'Dişi', 4.32, N'TR-CHIP-000116', 1, '2026-04-10', '2026-05-06', N'Tedavi Altında', N'Sahiplendirildi', N'Cok uysal ve insana alisik bir dostumuz.', N'/images/default-animal.jpg'),
                    (17, N'Seker', 12, 8, N'Erkek', 3.92, N'TR-CHIP-000117', 1, '2025-08-03', NULL, N'Sağlıklı', N'Beklemede', N'Sahibi tasindigi icin barinagimiza birakildi.', N'/images/default-animal.jpg'),
                    (18, N'Findik', 1, 3, N'Erkek', 4.29, N'TR-CHIP-000118', 0, '2026-01-21', NULL, N'Kritik', N'Sahiplendirilebilir', N'Sakin bir ev ortami arayan huzurlu bir dostumuz.', N'/images/default-animal.jpg'),
                    (19, N'Mavis', 11, 14, N'Erkek', 3.81, N'TR-CHIP-000119', 1, '2025-03-18', NULL, N'Sağlıklı', N'Beklemede', N'Utangac baslasa da guven kurunca cok sevecen.', N'/images/default-animal.jpg'),
                    (20, N'Pasa', 4, 7, N'Erkek', 5.57, N'TR-CHIP-000120', 0, '2025-12-29', '2026-05-03', N'Sağlıklı', N'Sahiplendirildi', N'Diger hayvanlarla arasi gayet iyi.', N'/images/default-animal.jpg'),
                    (21, N'Leblebi', 2, 11, N'Erkek', 46.87, N'TR-CHIP-000121', 1, '2025-12-26', '2026-08-16', N'Tedavi Altında', N'Sahiplendirildi', N'Enerjik, oyun oynamayi cok seviyor.', N'/images/default-animal.jpg'),
                    (22, N'Yumak', 3, 4, N'Erkek', 28.20, N'TR-CHIP-000122', 0, '2025-01-11', NULL, N'Tedavi Altında', N'Sahiplendirilebilir', N'Diger hayvanlarla arasi gayet iyi.', N'/images/default-animal.jpg'),
                    (23, N'Bulut', 8, 1, N'Erkek', 34.53, N'TR-CHIP-000123', 1, '2025-07-27', '2025-12-11', N'Sağlıklı', N'Sahiplendirildi', N'Sahibi tasindigi icin barinagimiza birakildi.', N'/images/default-animal.jpg'),
                    (24, N'Zipzip', 10, 7, N'Dişi', 35.61, N'TR-CHIP-000124', 1, '2025-09-18', NULL, N'Tedavi Altında', N'Beklemede', N'Utangac baslasa da guven kurunca cok sevecen.', N'/images/default-animal.jpg'),
                    (25, N'Nar', 13, 11, N'Dişi', 12.32, N'TR-CHIP-000125', 1, '2025-08-18', '2025-09-14', N'Sağlıklı', N'Sahiplendirildi', N'Barinaga sokaktan getirildi, kisa surede ortama alisti.', N'/images/default-animal.jpg'),
                    (26, N'Kestane', 13, 7, N'Erkek', 13.72, N'TR-CHIP-000126', 0, '2025-10-23', '2026-03-20', N'Sağlıklı', N'Sahiplendirildi', N'Yavruyken bulundu, barinakta buyudu.', N'/images/default-animal.jpg'),
                    (27, N'Limon', 14, 13, N'Dişi', 7.17, NULL, 0, '2026-02-26', NULL, N'Sağlıklı', N'Sahiplendirilebilir', N'Diger hayvanlarla arasi gayet iyi.', N'/images/default-animal.jpg'),
                    (28, N'Cakil', 15, 2, N'Erkek', 2.65, NULL, 1, '2025-03-25', NULL, N'Sağlıklı', N'Sahiplendirilebilir', N'Barinaga sokaktan getirildi, kisa surede ortama alisti.', N'/images/default-animal.jpg'),
                    (29, N'Mercan', 15, 10, N'Dişi', 2.27, N'TR-CHIP-000129', 1, '2026-02-13', NULL, N'Sağlıklı', N'Sahiplendirilebilir', N'Barinaga sokaktan getirildi, kisa surede ortama alisti.', N'/images/default-animal.jpg'),
                    (30, N'Toprak', 10, 11, N'Dişi', 31.75, N'TR-CHIP-000130', 1, '2025-01-24', '2025-12-30', N'Sağlıklı', N'Sahiplendirildi', N'Barinaga sokaktan getirildi, kisa surede ortama alisti.', N'/images/default-animal.jpg'),
                    (31, N'Poyraz', 3, 3, N'Dişi', 34.47, N'TR-CHIP-000131', 1, '2025-05-31', NULL, N'Sağlıklı', N'Beklemede', N'Sakin bir ev ortami arayan huzurlu bir dostumuz.', N'/images/default-animal.jpg'),
                    (32, N'Alev', 5, 3, N'Erkek', 0.04, NULL, 1, '2026-01-27', '2026-04-11', N'Sağlıklı', N'Sahiplendirildi', N'Utangac baslasa da guven kurunca cok sevecen.', N'/images/default-animal.jpg'),
                    (33, N'Kar', 9, 8, N'Dişi', 0.45, NULL, 1, '2026-06-18', NULL, N'Kritik', N'Sahiplendirilebilir', N'Utangac baslasa da guven kurunca cok sevecen.', N'/images/default-animal.jpg'),
                    (34, N'Ruzgar', 16, 3, N'Erkek', 0.02, NULL, 0, '2024-11-05', NULL, N'Sağlıklı', N'Sahiplendirilebilir', N'Yavruyken bulundu, barinakta buyudu.', N'/images/default-animal.jpg'),
                    (35, N'Damla', 16, 4, N'Erkek', 0.03, NULL, 0, '2026-07-19', NULL, N'Kritik', N'Sahiplendirilebilir', N'Diger hayvanlarla arasi gayet iyi.', N'/images/default-animal.jpg'),
                    (36, N'Cikolata', 6, 8, N'Erkek', 2.23, NULL, 1, '2025-02-02', NULL, N'Sağlıklı', N'Sahiplendirilebilir', N'Enerjik, oyun oynamayi cok seviyor.', N'/images/default-animal.jpg'),
                    (37, N'Misir', 17, 6, N'Erkek', 1.19, NULL, 1, '2025-12-30', NULL, N'Sağlıklı', N'Sahiplendirilebilir', N'Sahibi tasindigi icin barinagimiza birakildi.', N'/images/default-animal.jpg'),
                    (38, N'Ceviz', 17, 2, N'Dişi', 1.96, NULL, 1, '2026-07-28', NULL, N'Sağlıklı', N'Beklemede', N'Cok uysal ve insana alisik bir dostumuz.', N'/images/default-animal.jpg'),
                    (39, N'Kivircik', 18, 0, N'Dişi', 0.12, NULL, 0, '2025-05-01', NULL, N'Sağlıklı', N'Sahiplendirilebilir', N'Barinaga sokaktan getirildi, kisa surede ortama alisti.', N'/images/default-animal.jpg'),
                    (40, N'Yildiz', 18, 2, N'Erkek', 0.14, NULL, 1, '2025-09-07', NULL, N'Sağlıklı', N'Beklemede', N'Enerjik, oyun oynamayi cok seviyor.', N'/images/default-animal.jpg');
                SET IDENTITY_INSERT [Animals] OFF;
            ");

            // 3) Kisiler (8-15): TPT hiyerarsisi - Sahiplenen / Personel / Veteriner
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [Kisiler] ON;
                INSERT INTO [Kisiler] ([KisiId], [TCKimlik], [AdSoyad], [Email], [Telefon], [Adres]) VALUES
                    (8, N'10000000008', N'Burak Yildirim', N'burak.yildirim@ornek.com', N'0532 118 44 21', N'Kadikoy / Istanbul'),
                    (9, N'10000000009', N'Ceren Aslan', N'ceren.aslan@ornek.com', N'0543 229 55 32', N'Karsiyaka / Izmir'),
                    (10, N'10000000010', N'Deniz Koc', N'deniz.koc@ornek.com', N'0555 330 66 43', N'Cankaya / Ankara'),
                    (11, N'10000000011', N'Ebru Sen', N'ebru.sen@ornek.com', N'0536 441 77 54', N'Muratpasa / Antalya'),
                    (12, N'10000000012', N'Fatih Erdogan', N'fatih.erdogan@ornek.com', N'0507 552 88 65', N'Nilufer / Bursa'),
                    (13, N'10000000013', N'Gizem Polat', N'gizem.polat@ornek.com', N'0544 663 99 76', N'Konak / Izmir'),
                    (14, N'10000000014', N'Halil Cetin', N'halil.cetin@barinak.com', N'0531 774 10 87', N'Akyurt / Ankara'),
                    (15, N'10000000015', N'Dr. Irem Yalcin', N'irem.yalcin@barinak.com', N'0546 885 21 98', N'Bornova / Izmir');
                SET IDENTITY_INSERT [Kisiler] OFF;
                
                INSERT INTO [Sahiplenenler] ([KisiId], [EvTipi], [BahceVarMi], [OncekiDeneyim]) VALUES
                    (8, N'Apartman Dairesi', 0, N'Uzun yillar kedi besledi.'),
                    (9, N'Mustakil Ev', 1, N'Bahceli evde iki kopek buyuttu.'),
                    (10, N'Apartman Dairesi', 0, NULL),
                    (11, N'Villa', 1, N'Kus ve kemirgen deneyimi var.'),
                    (12, N'Mustakil Ev', 1, N'Ilk kez hayvan sahiplenecek.'),
                    (13, N'Apartman Dairesi', 0, N'Iki kedisi var, ucuncuyu dusunuyor.');
                
                INSERT INTO [Personeller] ([KisiId], [IseGirisTarihi], [Maas], [Pozisyon]) VALUES
                    (14, '2025-04-14', 36500.00, N'Bakim Personeli'),
                    (15, '2024-10-07', 61000.00, N'Veteriner Hekim');
                
                INSERT INTO [Veterinerler] ([KisiId], [DiplomaNo], [Uzmanlik]) VALUES
                    (15, N'VET-2019-07731', N'Kus ve Egzotik Hayvanlar');
            ");

            // 4) Sahiplenme talepleri: bir hayvanin en fazla bir Onaylandi talebi var,
            //    ayni kisinin ayni hayvana tek bekleyen talebi var ve Kritik hayvanlara hic
            //    talep acilmadi (UQ_* filtered index'leri ve KritikHayvanEngeli trigger'i uyumlu).
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [AdoptionRequests] ON;
                INSERT INTO [AdoptionRequests] ([Id], [RequestDate], [Status], [Notes], [AnimalId], [SahiplenenId]) VALUES
                    (1, '2024-12-11', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 2, 10),
                    (2, '2025-02-08', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 14, 9),
                    (3, '2025-03-10', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 14, 11),
                    (4, '2025-03-25', N'Onaylandı', N'Barinagi ziyaret ettim, cok etkilendim.', 14, 8),
                    (5, '2025-04-17', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 36, 1),
                    (6, '2025-05-19', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 30, 9),
                    (7, '2025-06-14', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 5, 3),
                    (8, '2025-07-23', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 5, 11),
                    (9, '2025-08-01', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 23, 11),
                    (10, '2025-08-24', N'Onaylandı', N'Daha once ayni turden hayvan besledim.', 25, 2),
                    (11, '2025-08-24', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 25, 10),
                    (12, '2025-09-25', N'Onaylandı', N'Veteriner kontrollerini duzenli yaptirabilirim.', 5, 2),
                    (13, '2025-10-04', N'Beklemede', N'Daha once ayni turden hayvan besledim.', 31, 12),
                    (14, '2025-10-12', N'Beklemede', N'Daha once ayni turden hayvan besledim.', 19, 13),
                    (15, '2025-10-16', N'Beklemede', N'Ailece cok istiyoruz.', 24, 9),
                    (16, '2025-11-18', N'Beklemede', N'Daha once ayni turden hayvan besledim.', 31, 10),
                    (17, '2025-12-01', N'Onaylandı', N'Barinagi ziyaret ettim, cok etkilendim.', 23, 9),
                    (18, '2025-12-04', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 11, 1),
                    (19, '2025-12-16', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 26, 13),
                    (20, '2025-12-21', N'Onaylandı', N'Uzun sureli bir yol arkadasi ariyorum.', 30, 2),
                    (21, '2025-12-28', N'Beklemede', N'Veteriner kontrollerini duzenli yaptirabilirim.', 12, 11),
                    (22, '2026-01-11', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 2, 12),
                    (23, '2026-01-12', N'Beklemede', N'Hafta ici evde birileri surekli bulunuyor.', 40, 1),
                    (24, '2026-01-13', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 11, 13),
                    (25, '2026-01-21', N'Beklemede', N'Veteriner kontrollerini duzenli yaptirabilirim.', 7, 8),
                    (26, '2026-02-08', N'Onaylandı', N'Veteriner kontrollerini duzenli yaptirabilirim.', 13, 9),
                    (27, '2026-02-19', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 39, 8),
                    (28, '2026-02-28', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 39, 2),
                    (29, '2026-03-06', N'Beklemede', N'Barinagi ziyaret ettim, cok etkilendim.', 24, 8),
                    (30, '2026-03-08', N'Onaylandı', N'Uzun sureli bir yol arkadasi ariyorum.', 26, 1),
                    (31, '2026-03-11', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 32, 8),
                    (32, '2026-03-20', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 22, 9),
                    (33, '2026-03-27', N'Onaylandı', N'Bahcemiz cocuklar icin de guvenli.', 32, 11),
                    (34, '2026-04-01', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 20, 9),
                    (35, '2026-04-02', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 20, 2),
                    (36, '2026-04-04', N'Beklemede', N'Veteriner kontrollerini duzenli yaptirabilirim.', 7, 9),
                    (37, '2026-04-11', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 9, 8),
                    (38, '2026-04-14', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 16, 2),
                    (39, '2026-04-20', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 16, 9),
                    (40, '2026-04-21', N'Onaylandı', N'Barinagi ziyaret ettim, cok etkilendim.', 16, 12),
                    (41, '2026-04-22', N'Onaylandı', N'Veteriner kontrollerini duzenli yaptirabilirim.', 20, 3),
                    (42, '2026-04-26', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 29, 12),
                    (43, '2026-06-04', N'Beklemede', N'Ailece cok istiyoruz.', 17, 10),
                    (44, '2026-06-09', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 27, 3),
                    (45, '2026-06-18', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 21, 10),
                    (46, '2026-07-22', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 6, 9),
                    (47, '2026-07-28', N'Reddedildi', N'Basvuru degerlendirildi, sartlar uyusmadi.', 37, 13),
                    (48, '2026-08-10', N'Onaylandı', N'Hafta ici evde birileri surekli bulunuyor.', 21, 11),
                    (49, '2026-08-25', N'Beklemede', N'Ailece cok istiyoruz.', 38, 13),
                    (50, '2026-08-27', N'Beklemede', N'Barinagi ziyaret ettim, cok etkilendim.', 38, 10);
                SET IDENTITY_INSERT [AdoptionRequests] OFF;
            ");

            // 5) Asi kayitlari (zayif varlik): DozNo her hayvan icinde 1'den baslar
            migrationBuilder.Sql(@"
                INSERT INTO [AsiKayitlari] ([HayvanId], [DozNo], [AsiTuruId], [VeterinerId], [Tarih], [SonrakiDozTarihi]) VALUES
                    (11, 1, 1, 7, '2025-10-23', '2026-10-23'),
                    (11, 2, 1, 6, '2026-01-19', '2027-01-19'),
                    (11, 3, 3, 6, '2026-06-08', '2027-06-08'),
                    (12, 1, 1, 6, '2025-05-27', '2026-05-27'),
                    (12, 2, 3, 15, '2025-10-12', '2026-10-12'),
                    (12, 3, 3, 7, '2026-02-28', '2027-02-28'),
                    (13, 1, 1, 15, '2025-12-10', '2026-12-10'),
                    (13, 2, 1, 6, '2026-03-11', '2027-03-11'),
                    (13, 3, 3, 7, '2026-07-14', '2027-07-14'),
                    (14, 1, 1, 15, '2024-09-08', '2025-09-08'),
                    (14, 2, 1, 15, '2025-02-11', '2026-02-11'),
                    (14, 3, 3, 15, '2025-06-08', '2026-06-08'),
                    (14, 4, 3, 7, '2025-08-20', '2026-08-20'),
                    (14, 5, 1, 6, '2025-11-04', '2026-11-04'),
                    (15, 1, 3, 15, '2025-07-24', '2026-07-24'),
                    (15, 2, 3, 7, '2025-09-17', '2026-09-17'),
                    (15, 3, 3, 6, '2025-11-28', '2026-11-28'),
                    (15, 4, 3, 6, '2026-02-18', '2027-02-18'),
                    (15, 5, 1, 7, '2026-04-13', '2027-04-13'),
                    (15, 6, 3, 7, '2026-07-05', '2027-07-05'),
                    (16, 1, 3, 7, '2026-04-27', '2027-04-27'),
                    (16, 2, 1, 15, '2026-07-18', '2027-07-18'),
                    (17, 1, 1, 6, '2025-08-19', '2026-08-19'),
                    (17, 2, 3, 7, '2025-12-21', '2026-12-21'),
                    (17, 3, 1, 15, '2026-03-01', '2027-03-01'),
                    (18, 1, 1, 15, '2026-02-09', '2027-02-09'),
                    (18, 2, 1, 7, '2026-06-21', '2027-06-21'),
                    (18, 3, 1, 15, '2026-08-02', '2027-08-02'),
                    (19, 1, 3, 15, '2025-04-05', '2026-04-05'),
                    (19, 2, 1, 15, '2025-07-09', '2026-07-09'),
                    (19, 3, 3, 6, '2025-09-29', '2026-09-29'),
                    (19, 4, 1, 15, '2026-01-18', '2027-01-18'),
                    (19, 5, 1, 6, '2026-03-14', '2027-03-14'),
                    (19, 6, 3, 6, '2026-04-29', '2027-04-29'),
                    (20, 1, 1, 6, '2026-01-16', '2027-01-16'),
                    (20, 2, 1, 7, '2026-03-05', '2027-03-05'),
                    (20, 3, 3, 6, '2026-04-19', '2027-04-19'),
                    (21, 1, 5, 6, '2026-01-06', '2027-01-06'),
                    (21, 2, 5, 7, '2026-06-12', '2027-06-12'),
                    (22, 1, 5, 6, '2025-01-24', '2026-01-24'),
                    (22, 2, 4, 7, '2025-03-11', '2025-09-07'),
                    (22, 3, 2, 6, '2025-08-06', '2026-08-06'),
                    (23, 1, 4, 7, '2025-08-09', '2026-02-05'),
                    (23, 2, 4, 7, '2026-01-04', '2026-07-03'),
                    (23, 3, 5, 6, '2026-02-14', '2027-02-14'),
                    (23, 4, 4, 15, '2026-06-09', '2026-12-06'),
                    (24, 1, 5, 6, '2025-09-25', '2026-09-25'),
                    (24, 2, 4, 6, '2026-01-28', '2026-07-27'),
                    (24, 3, 4, 15, '2026-06-30', '2026-12-27'),
                    (25, 1, 2, 15, '2025-09-01', '2026-09-01'),
                    (25, 2, 5, 7, '2026-01-13', '2027-01-13'),
                    (25, 3, 4, 15, '2026-06-10', '2026-12-07'),
                    (25, 4, 4, 7, '2026-08-12', '2027-02-08'),
                    (26, 1, 5, 6, '2025-11-10', '2026-11-10'),
                    (26, 2, 5, 15, '2026-01-25', '2027-01-25'),
                    (26, 3, 1, 6, '2026-06-02', '2027-06-02'),
                    (26, 4, 2, 7, '2026-08-05', '2027-08-05'),
                    (27, 1, 4, 15, '2026-03-11', '2026-09-07'),
                    (27, 2, 2, 15, '2026-05-04', '2027-05-04'),
                    (28, 1, 1, 7, '2025-04-05', '2026-04-05'),
                    (28, 2, 5, 6, '2025-08-31', '2026-08-31'),
                    (28, 3, 1, 6, '2025-12-29', '2026-12-29'),
                    (28, 4, 4, 7, '2026-05-31', '2026-11-27'),
                    (29, 1, 1, 6, '2026-02-20', '2027-02-20'),
                    (29, 2, 1, 7, '2026-07-19', '2027-07-19'),
                    (30, 1, 2, 15, '2025-01-30', '2026-01-30'),
                    (30, 2, 1, 6, '2025-06-11', '2026-06-11'),
                    (30, 3, 4, 15, '2025-10-20', '2026-04-18'),
                    (30, 4, 1, 7, '2026-02-19', '2027-02-19'),
                    (30, 5, 2, 15, '2026-06-26', '2027-06-26'),
                    (31, 1, 2, 15, '2025-06-16', '2026-06-16'),
                    (31, 2, 1, 6, '2025-11-05', '2026-11-05'),
                    (31, 3, 2, 15, '2026-01-19', '2027-01-19'),
                    (36, 1, 1, 7, '2025-02-09', '2026-02-09'),
                    (36, 2, 1, 7, '2025-06-30', '2026-06-30'),
                    (36, 3, 1, 15, '2025-10-07', '2026-10-07'),
                    (37, 1, 1, 7, '2026-01-07', '2027-01-07'),
                    (37, 2, 1, 6, '2026-03-05', '2027-03-05'),
                    (37, 3, 1, 6, '2026-08-03', '2027-08-03'),
                    (38, 1, 1, 7, '2026-08-01', '2027-08-01');
            ");

            // 6) Tedaviler: BitisTarihi NULL olanlar hala devam eden tedaviler
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [Tedaviler] ON;
                INSERT INTO [Tedaviler] ([TedaviId], [HayvanId], [VeterinerId], [BaslangicTarihi], [BitisTarihi], [Teshis], [Maliyet]) VALUES
                    (5, 11, 15, '2025-10-25', NULL, N'Ust solunum yolu enfeksiyonu', 1530.61),
                    (6, 16, 15, '2026-04-21', NULL, N'Parazit tedavisi', 692.09),
                    (7, 18, 6, '2026-02-12', NULL, N'Dis tasi temizligi ve dis cekimi', 1571.60),
                    (8, 21, 7, '2026-02-02', NULL, N'Kirik operasyonu', 6350.82),
                    (9, 22, 6, '2025-01-25', NULL, N'Deri enfeksiyonu (dermatit)', 1730.82),
                    (10, 24, 15, '2025-10-22', NULL, N'Goz enfeksiyonu', 439.74),
                    (11, 33, 7, '2026-07-19', NULL, N'Kisirlastirma operasyonu', 2215.14),
                    (12, 35, 7, '2026-07-30', NULL, N'Kulak enfeksiyonu', 860.37),
                    (13, 26, 6, '2025-11-07', '2025-11-23', N'Beslenme bozuklugu takibi', 741.46),
                    (14, 25, 6, '2025-08-25', '2025-09-10', N'Yara pansumani ve antibiyotik tedavisi', 1815.25),
                    (15, 32, 15, '2026-02-26', '2026-03-16', N'Kalp yetmezligi takibi', 4149.50);
                SET IDENTITY_INSERT [Tedaviler] OFF;
            ");

            // 7) Ek barinak, bolum ve kafesler
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [Barinaklar] ON;
                INSERT INTO [Barinaklar] ([BarinakId], [Ad], [Adres], [Sehir], [Kapasite]) VALUES
                    (3, N'Bursa Bolge Barinagi', N'Gorukle Kampus Yolu No:8', N'Bursa', 180);
                SET IDENTITY_INSERT [Barinaklar] OFF;
                
                SET IDENTITY_INSERT [Bolumler] ON;
                INSERT INTO [Bolumler] ([BolumId], [BarinakId], [Ad], [TurId]) VALUES
                    (6, 1, N'Kedi Evi C', 1),
                    (7, 1, N'Kopek Padogu B', 2),
                    (8, 3, N'Kedi Evi D', 1),
                    (9, 3, N'Kopek Padogu C', 2),
                    (10, 3, N'Kus ve Kemirgen Odasi', 3);
                SET IDENTITY_INSERT [Bolumler] OFF;
                
                SET IDENTITY_INSERT [Kafesler] ON;
                INSERT INTO [Kafesler] ([KafesId], [BolumId], [KafesNo], [Kapasite]) VALUES
                    (8, 6, N'K-C01', 3),
                    (9, 6, N'K-C02', 3),
                    (10, 6, N'K-C03', 2),
                    (11, 7, N'P-B01', 2),
                    (12, 7, N'P-B02', 3),
                    (13, 7, N'P-B03', 2),
                    (14, 8, N'K-D01', 3),
                    (15, 8, N'K-D02', 2),
                    (16, 9, N'P-C01', 3),
                    (17, 9, N'P-C02', 2),
                    (18, 10, N'KU-02', 4),
                    (19, 10, N'KE-01', 3),
                    (20, 10, N'KE-02', 3);
                SET IDENTITY_INSERT [Kafesler] OFF;
            ");

            // 8) Kafes yerlesimleri: CikisTarihi NULL = hayvan su an o kafeste.
            //    Kafes kapasiteleri asilmadi; birkac hayvanin tasinma gecmisi de var.
            migrationBuilder.Sql(@"
                INSERT INTO [KafesYerlesimleri] ([HayvanId], [KafesId], [GirisTarihi], [CikisTarihi]) VALUES
                    (11, 10, '2025-10-18', '2026-04-03'),
                    (12, 15, '2025-05-18', '2025-11-08'),
                    (13, 10, '2025-12-06', '2026-02-25'),
                    (14, 15, '2024-09-02', '2025-04-02'),
                    (15, 9, '2025-07-18', '2025-10-13'),
                    (16, 2, '2026-04-10', '2026-05-06'),
                    (17, 15, '2025-08-03', NULL),
                    (18, 14, '2026-01-21', NULL),
                    (19, 9, '2025-03-18', '2025-06-17'),
                    (20, 8, '2025-12-29', '2026-05-03'),
                    (21, 11, '2025-12-26', '2026-08-16'),
                    (22, 13, '2025-01-11', NULL),
                    (23, 13, '2025-07-27', '2025-12-11'),
                    (24, 12, '2025-09-18', '2026-02-19'),
                    (25, 17, '2025-08-18', '2025-09-14'),
                    (26, 11, '2025-10-23', '2026-03-20'),
                    (27, 17, '2026-02-26', NULL),
                    (28, 13, '2025-03-25', NULL),
                    (29, 11, '2026-02-13', NULL),
                    (30, 16, '2025-01-24', '2025-12-30'),
                    (31, 16, '2025-05-31', NULL),
                    (32, 5, '2026-01-27', '2026-04-11'),
                    (33, 5, '2026-06-18', NULL),
                    (34, 5, '2024-11-05', NULL),
                    (35, 5, '2026-07-19', NULL),
                    (36, 19, '2025-02-02', NULL),
                    (37, 7, '2025-12-30', NULL),
                    (38, 7, '2026-07-28', NULL),
                    (39, 19, '2025-05-01', NULL),
                    (40, 19, '2025-09-07', NULL),
                    (11, 6, '2026-04-03', NULL),
                    (12, 10, '2025-11-08', NULL),
                    (15, 2, '2025-10-13', NULL),
                    (19, 6, '2025-06-17', NULL),
                    (24, 16, '2026-02-19', NULL);
            ");

            // 9) Hayvan-etiket M:N baglari (tur ve saglik durumuna gore gercekci dagitildi)
            migrationBuilder.Sql(@"
                INSERT INTO [HayvanEtiketleri] ([HayvanId], [EtiketId]) VALUES
                    (11, 7),
                    (11, 1),
                    (12, 2),
                    (12, 5),
                    (13, 3),
                    (13, 1),
                    (13, 2),
                    (14, 2),
                    (14, 5),
                    (14, 3),
                    (15, 2),
                    (15, 5),
                    (15, 3),
                    (16, 5),
                    (16, 2),
                    (16, 1),
                    (17, 2),
                    (17, 5),
                    (18, 7),
                    (18, 1),
                    (18, 2),
                    (19, 3),
                    (19, 2),
                    (19, 1),
                    (20, 2),
                    (20, 1),
                    (20, 5),
                    (21, 3),
                    (21, 6),
                    (22, 7),
                    (22, 6),
                    (23, 1),
                    (23, 6),
                    (24, 7),
                    (24, 6),
                    (25, 4),
                    (25, 3),
                    (25, 6),
                    (26, 4),
                    (26, 3),
                    (27, 4),
                    (27, 6),
                    (27, 3),
                    (28, 1),
                    (28, 6),
                    (29, 6),
                    (29, 2),
                    (30, 6),
                    (30, 1),
                    (30, 2),
                    (31, 3),
                    (31, 4),
                    (32, 5),
                    (32, 2),
                    (33, 7),
                    (33, 8),
                    (33, 2),
                    (34, 5),
                    (34, 8),
                    (34, 2),
                    (35, 7),
                    (35, 5),
                    (35, 2),
                    (36, 2),
                    (36, 5),
                    (37, 5),
                    (37, 2),
                    (38, 2),
                    (38, 1),
                    (39, 2),
                    (39, 5),
                    (40, 5),
                    (40, 2);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Seed verisi ters sirada temizleniyor (once cocuk tablolar).
            // Animals silinirken TR_Animals_SilmeLogu tetiklenip HayvanLog'u kirletmesin diye
            // trigger gecici olarak devre disi birakiliyor.
            migrationBuilder.Sql(@"
                DELETE FROM [HayvanEtiketleri] WHERE [HayvanId] BETWEEN 11 AND 40;
                DELETE FROM [KafesYerlesimleri] WHERE [HayvanId] BETWEEN 11 AND 40;
                DELETE FROM [AsiKayitlari]      WHERE [HayvanId] BETWEEN 11 AND 40;
                DELETE FROM [Tedaviler]         WHERE [TedaviId] BETWEEN 5 AND 15;
                DELETE FROM [AdoptionRequests]  WHERE [Id] BETWEEN 1 AND 50;
            ");

            migrationBuilder.Sql(@"
                DELETE FROM [Kafesler]   WHERE [KafesId] BETWEEN 8 AND 20;
                DELETE FROM [Bolumler]   WHERE [BolumId] BETWEEN 6 AND 10;
                DELETE FROM [Barinaklar] WHERE [BarinakId] = 3;
            ");

            migrationBuilder.Sql(@"
                DELETE FROM [Veterinerler]  WHERE [KisiId] BETWEEN 8 AND 15;
                DELETE FROM [Personeller]   WHERE [KisiId] BETWEEN 8 AND 15;
                DELETE FROM [Sahiplenenler] WHERE [KisiId] BETWEEN 8 AND 15;
                DELETE FROM [Kisiler]       WHERE [KisiId] BETWEEN 8 AND 15;
            ");

            migrationBuilder.Sql(@"
                DISABLE TRIGGER [TR_Animals_SilmeLogu] ON [Animals];
                DELETE FROM [Animals] WHERE [Id] BETWEEN 11 AND 40;
                ENABLE TRIGGER [TR_Animals_SilmeLogu] ON [Animals];

                DELETE FROM [Irklar] WHERE [IrkId] BETWEEN 11 AND 18;
                DELETE FROM [Turler] WHERE [TurId] = 5;
            ");
        }
    }
}
