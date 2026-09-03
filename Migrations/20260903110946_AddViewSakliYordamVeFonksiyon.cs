using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarinakYonetimSistemi.Migrations
{
    /// <summary>
    /// Bu migration da şema değil, VERİTABANI PROGRAMLANABİLİR NESNELERİ ekler:
    /// iki VIEW, bir SKALER FONKSİYON ve bir SAKLI YORDAM.
    ///
    /// Neden migration içinde?
    ///   Trigger ve CHECK kısıtlarında olduğu gibi bu nesneler de veritabanının
    ///   parçasıdır; ayrı bir .sql dosyasında tutulsalardı "dotnet ef database update"
    ///   ile kurulan temiz bir veritabanında eksik kalırlardı. Migration'a konulduğunda
    ///   kurulum tek komutla tekrar üretilebilir (reproducible) olur.
    ///
    /// İki teknik önkoşul (AddIsKurallariKisitVeTriggerlar migration'ı ile aynı gerekçe):
    ///
    /// 1) CREATE VIEW / PROCEDURE / FUNCTION ifadeleri kendi batch'lerinin İLK ifadesi
    ///    olmak zorundadır. MigrationBuilder.Sql() ise her çağrıyı tek batch olarak
    ///    gönderir ve önüne SET seçeneklerini koymamız gerekir; bu yüzden nesneler
    ///    EXEC(N'...') içinde oluşturuluyor.
    ///
    /// 2) Animals ve AdoptionRequests tablolarında filtered index bulunduğu için bu
    ///    tablolara YAZAN her nesne (sp_SahiplenmeTalebiOnayla) QUOTED_IDENTIFIER ON
    ///    ile derlenmiş olmalıdır; aksi halde çalışma anında "Msg 1934" alınır.
    ///    SET seçenekleri nesnenin oluşturulduğu andaki değerleriyle nesneye
    ///    KAYDEDİLİR, çağıran oturumun ayarı dikkate alınmaz. Bu yüzden her blok
    ///    SET QUOTED_IDENTIFIER ON / SET ANSI_NULLS ON ile başlıyor.
    /// </summary>
    public partial class AddViewSakliYordamVeFonksiyon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ============================================================================
            // 1) VIEW: vw_SahiplenenBilgileri
            //
            //    HANGİ İHTİYACI KARŞILIYOR?
            //
            //    a) GÜVENLİK / hassas veri gizleme:
            //       Kisiler tablosundaki TCKimlik sütunu kişisel veridir (KVKK anlamında
            //       "kimlik verisi"). Barınak personelinin sahiplenme başvurularını
            //       değerlendirmek için ada, iletişime ve ev koşullarına ihtiyacı vardır;
            //       T.C. kimlik numarasına İHTİYACI YOKTUR. View, TCKimlik sütununu
            //       SELECT listesinden tamamen çıkarır ve yerine yalnızca son 2 hanesini
            //       gösteren maskelenmiş bir sütun sunar (kaydı doğrulamak için yeterli,
            //       kimlik bilgisini ele geçirmek için yetersiz).
            //       Raporlama kullanıcılarına Kisiler/Sahiplenenler tablolarında SELECT
            //       yetkisi VERİLMEZ, yalnızca bu view'a GRANT SELECT verilir:
            //           GRANT SELECT ON dbo.vw_SahiplenenBilgileri TO <rol>;
            //       View ile tablonun sahibi aynı olduğu için "ownership chaining" devreye
            //       girer: kullanıcı view üzerinden okuyabilir ama tabloya doğrudan
            //       erişemez. Bu senaryonun kanıtı:
            //           Queries/90_view_sakli_yordam_fonksiyon_demo.sql
            //
            //    b) BASİTLEŞTİRME:
            //       Sahiplenen bilgisi TPT (table-per-type) kalıtımı nedeniyle iki tabloya
            //       yayılmıştır (Kisiler + Sahiplenenler). Her raporda bu JOIN'i ve talep
            //       sayımlarını yeniden yazmak yerine view tek bir "düz" tablo sunar.
            //
            //    NOT: İçinde alt sorgular bulunduğu için bu view GÜNCELLENEBİLİR DEĞİLDİR
            //    (INSERT/UPDATE/DELETE hedefi olamaz); yalnızca okuma amaçlıdır. Zaten
            //    yazma işlemleri uygulama katmanından temel tablolara yapılıyor.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                EXEC(N'
                CREATE VIEW [dbo].[vw_SahiplenenBilgileri]
                AS
                SELECT
                    k.[KisiId]                                   AS [SahiplenenId],
                    k.[AdSoyad]                                  AS [AdSoyad],
                    k.[Email]                                    AS [Email],
                    k.[Telefon]                                  AS [Telefon],
                    k.[Adres]                                    AS [Adres],

                    -- TCKimlik SÜTUNU BİLEREK SEÇİLMEDİ. Yerine maskelenmiş biçim:
                    REPLICATE(N''*'', 9) + RIGHT(k.[TCKimlik], 2) AS [TCKimlikMaskeli],

                    s.[EvTipi]                                   AS [EvTipi],
                    s.[BahceVarMi]                               AS [BahceVarMi],
                    s.[OncekiDeneyim]                            AS [OncekiDeneyim],

                    (SELECT COUNT(*)
                     FROM [dbo].[AdoptionRequests] AS ar
                     WHERE ar.[SahiplenenId] = k.[KisiId])       AS [ToplamTalep],

                    (SELECT COUNT(*)
                     FROM [dbo].[AdoptionRequests] AS ar
                     WHERE ar.[SahiplenenId] = k.[KisiId]
                       AND ar.[Status] = N''Onaylandı'')         AS [OnaylananTalep],

                    (SELECT COUNT(*)
                     FROM [dbo].[AdoptionRequests] AS ar
                     WHERE ar.[SahiplenenId] = k.[KisiId]
                       AND ar.[Status] = N''Beklemede'')         AS [BekleyenTalep],

                    (SELECT MAX(ar.[RequestDate])
                     FROM [dbo].[AdoptionRequests] AS ar
                     WHERE ar.[SahiplenenId] = k.[KisiId])       AS [SonTalepTarihi]
                FROM [dbo].[Kisiler] AS k
                    INNER JOIN [dbo].[Sahiplenenler] AS s ON s.[KisiId] = k.[KisiId];
                ');
            ");

            // ============================================================================
            // 2) VIEW: vw_PersonelBilgileri
            //
            //    HANGİ İHTİYACI KARŞILIYOR?
            //
            //    a) GÜVENLİK / hassas veri gizleme:
            //       Maas sütunu özlük verisidir; yalnızca insan kaynakları görmelidir.
            //       Buna karşılık "hangi veteriner kaç aşı/tedavi yaptı", "kim hangi
            //       pozisyonda" gibi bilgilere barınak içinde herkesin erişmesi gerekir.
            //       View, Maas sütununu SELECT listesinden tamamen çıkarır; TCKimlik de
            //       aynı gerekçeyle (bkz. vw_SahiplenenBilgileri) maskelenerek verilir.
            //       Böylece tek bir "personel rehberi" nesnesi, temel tablolara hiç yetki
            //       vermeden paylaşılabilir hale gelir.
            //
            //    b) BASİTLEŞTİRME:
            //       Personel/veteriner ayrımı üç seviyeli TPT hiyerarşisindedir
            //       (Kisiler -> Personeller -> Veterinerler). LEFT JOIN sayesinde
            //       veteriner OLMAYAN personel de listede kalır ve PersonelTipi sütunu
            //       hangi alt sınıfta olduğunu tek bakışta gösterir; her raporda üç
            //       tablolu JOIN yazma zorunluluğu ortadan kalkar.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                EXEC(N'
                CREATE VIEW [dbo].[vw_PersonelBilgileri]
                AS
                SELECT
                    k.[KisiId]                                   AS [PersonelId],
                    k.[AdSoyad]                                  AS [AdSoyad],
                    k.[Email]                                    AS [Email],
                    k.[Telefon]                                  AS [Telefon],

                    -- TCKimlik açık gösterilmiyor:
                    REPLICATE(N''*'', 9) + RIGHT(k.[TCKimlik], 2) AS [TCKimlikMaskeli],

                    p.[Pozisyon]                                 AS [Pozisyon],
                    p.[IseGirisTarihi]                           AS [IseGirisTarihi],

                    -- Maas SÜTUNU BİLEREK SEÇİLMEDİ (özlük verisi).
                    -- Yerine yalnızca kıdem bilgisi veriliyor. DATEDIFF(YEAR, ...) tek
                    -- başına yıl SINIRI sayar (31.12 -> 01.01 arası 1 yıl sayardı); bu
                    -- yüzden yıldönümü henüz gelmemişse 1 çıkarılıyor:
                    DATEDIFF(YEAR, p.[IseGirisTarihi], CAST(SYSDATETIME() AS date))
                      - CASE WHEN DATEADD(YEAR,
                                          DATEDIFF(YEAR, p.[IseGirisTarihi], CAST(SYSDATETIME() AS date)),
                                          CAST(p.[IseGirisTarihi] AS date)) > CAST(SYSDATETIME() AS date)
                             THEN 1 ELSE 0 END                    AS [KidemYili],

                    CASE WHEN v.[KisiId] IS NULL THEN N''Personel'' ELSE N''Veteriner'' END
                                                                 AS [PersonelTipi],
                    v.[DiplomaNo]                                AS [DiplomaNo],
                    v.[Uzmanlik]                                 AS [Uzmanlik],

                    (SELECT COUNT(*)
                     FROM [dbo].[AsiKayitlari] AS a
                     WHERE a.[VeterinerId] = p.[KisiId])         AS [YaptigiAsi],

                    (SELECT COUNT(*)
                     FROM [dbo].[Tedaviler] AS t
                     WHERE t.[VeterinerId] = p.[KisiId])         AS [YaptigiTedavi]
                FROM [dbo].[Kisiler] AS k
                    INNER JOIN [dbo].[Personeller]  AS p ON p.[KisiId] = k.[KisiId]
                    LEFT  JOIN [dbo].[Veterinerler] AS v ON v.[KisiId] = p.[KisiId];
                ');
            ");

            // ============================================================================
            // 3) SKALER FONKSİYON: fn_HayvanKalisGunu(@HayvanId)
            //
            //    HANGİ İŞ KURALINI KARŞILIYOR?
            //      "Bir hayvanın barınakta kaç gün kaldığı" bilgisi raporların yarısında
            //      kullanılıyor (bekleme süresi sıralaması, tür bazında ortalama kalış,
            //      aşısı eksik hayvanların barınaktaki günü...). Kuralın iki ayağı var:
            //        - Hayvan HÂLÂ barınaktaysa  : girişten bugüne kadar geçen gün
            //        - Hayvan SAHİPLENDİRİLDİYSE : giriş -> sahiplendirilme arası gün
            //      Bu koşul her sorguda
            //      "DATEDIFF(DAY, BarinagaGirisTarihi, ISNULL(SahiplendirilmeTarihi, ...))"
            //      olarak elle tekrarlanırsa bir yerde unutulduğunda sahiplendirilmiş
            //      hayvanların kalış süresi sonsuza kadar büyümeye devam eder. Fonksiyon
            //      kuralı TEK BİR YERDE tanımlar.
            //
            //    Ayrıntılar:
            //      - Olmayan HayvanId için NULL döner (0 dönseydi ""aynı gün içinde
            //        sahiplendirilmiş hayvan"" ile karışırdı).
            //      - Negatif sonuç 0'a çekilir: veri hatası nedeniyle sahiplendirilme
            //        tarihi girişten önce olsa bile rapora eksi gün yazılmaz.
            //      - SYSDATETIME() kullandığı için fonksiyon DETERMİNİSTİK DEĞİLDİR;
            //        bu yüzden persisted computed column veya indeksli view içinde
            //        kullanılamaz. Rapor sorgularında serbestçe kullanılabilir.
            //      - SQL Server 2019 (uyumluluk seviyesi 150) skaler UDF inlining (FROID)
            //        özelliğini desteklediği için bu fonksiyon uygun sorgularda
            //        satır satır çağrılmak yerine plana gömülür.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                EXEC(N'
                CREATE FUNCTION [dbo].[fn_HayvanKalisGunu] (@HayvanId int)
                RETURNS int
                AS
                BEGIN
                    DECLARE @Giris date, @Cikis date, @Gun int;

                    SELECT @Giris = CAST(a.[BarinagaGirisTarihi]   AS date),
                           @Cikis = CAST(a.[SahiplendirilmeTarihi] AS date)
                    FROM [dbo].[Animals] AS a
                    WHERE a.[Id] = @HayvanId;

                    -- Hayvan yoksa NULL dön (0 ile karışmasın)
                    IF @Giris IS NULL
                        RETURN NULL;

                    -- Sahiplendirildiyse kalış orada biter, değilse bugüne kadar sürer
                    SET @Gun = DATEDIFF(DAY, @Giris, ISNULL(@Cikis, CAST(SYSDATETIME() AS date)));

                    RETURN CASE WHEN @Gun < 0 THEN 0 ELSE @Gun END;
                END
                ');
            ");

            // ============================================================================
            // 4) SAKLI YORDAM: sp_SahiplenmeTalebiOnayla(@TalepId, @OnayTarihi, @Aciklama)
            //
            //    HANGİ İŞ KURALINI KARŞILIYOR?
            //      "Bir sahiplenme talebinin onaylanması" tek bir UPDATE değildir; üç
            //      tabloya birden dokunan bir İŞ İŞLEMİDİR:
            //        1. AdoptionRequests : talep 'Onaylandı' olur
            //        2. Animals          : AdoptionStatus = 'Sahiplendirildi' ve
            //                              SahiplendirilmeTarihi set edilir
            //        3. KafesYerlesimleri: hayvan barınaktan ayrıldığı için açık kafes
            //                              yerleşimi kapatılır (CikisTarihi)
            //      Bu üçü ya HEP BİRLİKTE olmalı ya da HİÇBİRİ olmamalıdır. Uygulama
            //      katmanında üç ayrı SaveChanges ile yapılsaydı ikincisi hata verdiğinde
            //      "talebi onaylanmış ama hâlâ sahiplendirilebilir görünen" hayvan
            //      oluşurdu. Yordam üçünü tek transaction içinde yürütür.
            //
            //    MEVCUT TETİKLEYİCİLERLE ÇAKIŞMAMA KURALI (önemli):
            //      Veritabanında zaten iki tetikleyici var:
            //        - TR_AdoptionRequests_KritikHayvanEngeli
            //             (Kritik sağlık durumlu hayvan için talep INSERT/UPDATE'ini reddeder)
            //        - TR_AdoptionRequests_OnaySonrasiDigerleriniReddet
            //             (bir talep onaylanınca aynı hayvanın diğer 'Beklemede'
            //              taleplerini otomatik 'Reddedildi' yapar)
            //      Bu yordam DİĞER TALEPLERE HİÇ DOKUNMAZ; yalnızca kendi talebini
            //      günceller ve gerisini tetikleyiciye bırakır. Yani yordam yalnızca
            //      "INSERT/UPDATE tetikleyen taraf"tır. Aynı işi hem yordam hem
            //      tetikleyici yapsaydı Notes alanına açıklama iki kez eklenir,
            //      etkilenen satır sayıları da yanıltıcı olurdu.
            //
            //    EŞZAMANLILIK:
            //      Talep ve hayvan satırları WITH (UPDLOCK, ROWLOCK) ile okunur. İki
            //      kullanıcı aynı anda aynı hayvan için farklı talepleri onaylamaya
            //      çalışırsa ikincisi birincinin COMMIT'ini bekler ve ardından
            //      "hayvan zaten sahiplendirilmiş" hatasını alır. Kilit alınmasaydı ikisi
            //      de kontrolü geçer, ikincisi ancak UQ_AdoptionRequests_TekOnayliTalep
            //      filtered unique index'ine takılıp anlaşılmaz bir 2601 hatası verirdi.
            //
            //    HATA YÖNETİMİ:
            //      Doğrulamalar 50010-50015 aralığında THROW eder. CATCH bloğu
            //      @@TRANCOUNT > 0 kontrolüyle ROLLBACK yapar: KritikHayvanEngeli
            //      tetikleyicisi kendi içinde zaten ROLLBACK yaptığı için koşulsuz ikinci
            //      bir ROLLBACK "no corresponding BEGIN TRANSACTION" hatası verirdi.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                EXEC(N'
                CREATE PROCEDURE [dbo].[sp_SahiplenmeTalebiOnayla]
                    @TalepId    int,
                    @OnayTarihi date          = NULL,
                    @Aciklama   nvarchar(300) = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SET XACT_ABORT ON;

                    IF @OnayTarihi IS NULL
                        SET @OnayTarihi = CAST(SYSDATETIME() AS date);

                    DECLARE @HayvanId          int,
                            @TalepDurumu       nvarchar(30),
                            @HayvanDurumu      nvarchar(30),
                            @SaglikDurumu      nvarchar(30),
                            @GirisTarihi       date,
                            @HayvanAdi         nvarchar(60),
                            @KapatilanYerlesim int;

                    BEGIN TRY
                        BEGIN TRANSACTION;

                        -- Talebi kilitleyerek oku (eşzamanlı ikinci onay burada bekler)
                        SELECT @HayvanId    = ar.[AnimalId],
                               @TalepDurumu = ar.[Status]
                        FROM [dbo].[AdoptionRequests] AS ar WITH (UPDLOCK, ROWLOCK)
                        WHERE ar.[Id] = @TalepId;

                        IF @HayvanId IS NULL
                            THROW 50010, N''Belirtilen sahiplenme talebi bulunamadı.'', 1;

                        IF @TalepDurumu = N''Onaylandı''
                            THROW 50011, N''Bu talep zaten onaylanmış; yordam ikinci kez çalıştırılamaz.'', 1;

                        IF @TalepDurumu = N''Reddedildi''
                            THROW 50012, N''Reddedilmiş bir talep onaylanamaz.'', 1;

                        -- Hayvanı da kilitleyerek oku
                        SELECT @HayvanDurumu = a.[AdoptionStatus],
                               @SaglikDurumu = a.[HealthStatus],
                               @GirisTarihi  = CAST(a.[BarinagaGirisTarihi] AS date),
                               @HayvanAdi    = a.[Name]
                        FROM [dbo].[Animals] AS a WITH (UPDLOCK, ROWLOCK)
                        WHERE a.[Id] = @HayvanId;

                        IF @HayvanDurumu = N''Sahiplendirildi''
                            THROW 50013, N''Bu hayvan zaten sahiplendirilmiş.'', 1;

                        -- Aynı kural TR_AdoptionRequests_KritikHayvanEngeli tetikleyicisinde de var;
                        -- burada ÖNCEDEN kontrol edilmesinin sebebi, tetikleyicinin ROLLBACK + THROW
                        -- ile batch i düşürmesi yerine anlaşılır bir hata mesajı verebilmektir.
                        IF @SaglikDurumu = N''Kritik''
                            THROW 50014, N''Sağlık durumu Kritik olan hayvan sahiplendirilemez.'', 1;

                        IF @OnayTarihi < @GirisTarihi
                            THROW 50015, N''Onay tarihi hayvanın barınağa giriş tarihinden önce olamaz.'', 1;

                        -- 1) Talebi onayla.
                        --    Aynı hayvana ait diğer Beklemede talepleri BİLEREK güncellemiyoruz:
                        --    onu TR_AdoptionRequests_OnaySonrasiDigerleriniReddet tetikleyicisi yapar.
                        UPDATE [dbo].[AdoptionRequests]
                        SET [Status] = N''Onaylandı'',
                            [Notes]  = CASE
                                          WHEN @Aciklama IS NULL THEN [Notes]
                                          ELSE ISNULL([Notes], N'''') + N'' | '' + @Aciklama
                                       END
                        WHERE [Id] = @TalepId;

                        -- 2) Hayvanı sahiplendirildi olarak işaretle
                        UPDATE [dbo].[Animals]
                        SET [AdoptionStatus]        = N''Sahiplendirildi'',
                            [SahiplendirilmeTarihi] = @OnayTarihi
                        WHERE [Id] = @HayvanId;

                        -- 3) Hayvan barınaktan ayrıldığı için açık kafes yerleşimini kapat
                        UPDATE [dbo].[KafesYerlesimleri]
                        SET [CikisTarihi] = @OnayTarihi
                        WHERE [HayvanId] = @HayvanId
                          AND [CikisTarihi] IS NULL;

                        SET @KapatilanYerlesim = @@ROWCOUNT;

                        COMMIT TRANSACTION;

                        -- Çağırana özet döndür (uygulama katmanı bunu doğrudan okuyabilir)
                        SELECT @TalepId                AS [TalepId],
                               @HayvanId               AS [HayvanId],
                               @HayvanAdi              AS [Hayvan],
                               N''Onaylandı''          AS [YeniTalepDurumu],
                               N''Sahiplendirildi''    AS [YeniHayvanDurumu],
                               @OnayTarihi             AS [SahiplendirilmeTarihi],
                               @KapatilanYerlesim      AS [KapatilanKafesYerlesimi],
                               (SELECT COUNT(*)
                                FROM [dbo].[AdoptionRequests] AS ar
                                WHERE ar.[AnimalId] = @HayvanId
                                  AND ar.[Id] <> @TalepId
                                  AND ar.[Status] = N''Reddedildi'')
                                                       AS [AyniHayvandakiReddedilenTalep];
                    END TRY
                    BEGIN CATCH
                        -- KritikHayvanEngeli tetikleyicisi kendi içinde ROLLBACK yaptığı için
                        -- @@TRANCOUNT kontrolü şart.
                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;
                        THROW;
                    END CATCH
                END
                ');
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Up() ile ters sırada geri alınıyor.
            migrationBuilder.Sql(@"DROP PROCEDURE IF EXISTS [dbo].[sp_SahiplenmeTalebiOnayla];");
            migrationBuilder.Sql(@"DROP FUNCTION  IF EXISTS [dbo].[fn_HayvanKalisGunu];");
            migrationBuilder.Sql(@"DROP VIEW      IF EXISTS [dbo].[vw_PersonelBilgileri];");
            migrationBuilder.Sql(@"DROP VIEW      IF EXISTS [dbo].[vw_SahiplenenBilgileri];");
        }
    }
}
