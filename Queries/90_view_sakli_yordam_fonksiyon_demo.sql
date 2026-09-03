/* =====================================================================
   DEMO 90 - VIEW / SAKLI YORDAM / FONKSIYON TESTI
   ---------------------------------------------------------------------
   Bu betik kod uretmez; bir onceki migration ile olusturulan
   programlanabilir nesnelerin BEKLENDIGI GIBI CALISTIGINI kanitlar:

     dbo.vw_SahiplenenBilgileri   (VIEW  - TCKimlik gizleme + TPT birlestirme)
     dbo.vw_PersonelBilgileri     (VIEW  - Maas gizleme + TPT birlestirme)
     dbo.fn_HayvanKalisGunu       (FN    - barinakta kalis suresi is kurali)
     dbo.sp_SahiplenmeTalebiOnayla(PROC  - cok tablolu onay islemi)

   Calistirma:
     sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -f 65001 ^
            -i 90_view_sakli_yordam_fonksiyon_demo.sql

   ONEMLI: Betik veri BIRAKMAZ. Yordam testi disaridan acilan bir
   transaction icinde calisir ve sonunda ROLLBACK edilir; gecici olarak
   degistirilen tek satir (HealthStatus) betigin sonunda geri yazilir.
   ===================================================================== */

SET NOCOUNT ON;
GO

/* =====================================================================
   BOLUM 1 - vw_SahiplenenBilgileri
   Ihtiyac: hassas veri gizleme (TCKimlik) + TPT hiyerarsisini duzlestirme
   ===================================================================== */
PRINT N'== BOLUM 1: vw_SahiplenenBilgileri ==';
GO

-- 1.1 Kanit: TEMEL TABLODA TCKimlik var, VIEW icinde YOK.
--     (sys.columns uzerinden sutun listeleri karsilastiriliyor)
SELECT
    N'Kisiler (tablo)'        AS [Nesne],
    COUNT(*)                  AS [SutunSayisi],
    MAX(CASE WHEN c.name = N'TCKimlik' THEN N'VAR' ELSE N'' END) AS [TCKimlikSutunu]
FROM sys.columns AS c
WHERE c.object_id = OBJECT_ID(N'dbo.Kisiler')
UNION ALL
SELECT
    N'vw_SahiplenenBilgileri (view)',
    COUNT(*),
    ISNULL(NULLIF(MAX(CASE WHEN c.name = N'TCKimlik' THEN N'VAR' ELSE N'' END), N''), N'YOK')
FROM sys.columns AS c
WHERE c.object_id = OBJECT_ID(N'dbo.vw_SahiplenenBilgileri');
GO

-- 1.2 View'in icerigi: kimlik numarasi maskeli, talep istatistikleri hazir
SELECT TOP (5)
    SahiplenenId, AdSoyad, Telefon, TCKimlikMaskeli,
    EvTipi, BahceVarMi,
    ToplamTalep, OnaylananTalep, BekleyenTalep,
    CAST(SonTalepTarihi AS date) AS SonTalep
FROM dbo.vw_SahiplenenBilgileri
ORDER BY ToplamTalep DESC, SahiplenenId;
GO

/* =====================================================================
   BOLUM 2 - vw_PersonelBilgileri
   Ihtiyac: ozluk verisi (Maas) gizleme + uc seviyeli TPT'yi tek listeye indirme
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 2: vw_PersonelBilgileri ==';
GO

-- 2.1 Kanit: Personeller tablosunda Maas var, view'de yok
SELECT
    N'Personeller (tablo)'    AS [Nesne],
    COUNT(*)                  AS [SutunSayisi],
    MAX(CASE WHEN c.name = N'Maas' THEN N'VAR' ELSE N'' END) AS [MaasSutunu]
FROM sys.columns AS c
WHERE c.object_id = OBJECT_ID(N'dbo.Personeller')
UNION ALL
SELECT
    N'vw_PersonelBilgileri (view)',
    COUNT(*),
    ISNULL(NULLIF(MAX(CASE WHEN c.name = N'Maas' THEN N'VAR' ELSE N'' END), N''), N'YOK')
FROM sys.columns AS c
WHERE c.object_id = OBJECT_ID(N'dbo.vw_PersonelBilgileri');
GO

-- 2.2 View'in icerigi: veteriner olan/olmayan personel ayni listede
SELECT
    PersonelId, AdSoyad, Pozisyon, PersonelTipi, KidemYili,
    ISNULL(Uzmanlik, N'-') AS Uzmanlik,
    YaptigiAsi, YaptigiTedavi
FROM dbo.vw_PersonelBilgileri
ORDER BY PersonelTipi, PersonelId;
GO

/* =====================================================================
   BOLUM 3 - GUVENLIK KANITI
   ---------------------------------------------------------------------
   Iki view'in varlik sebebi "sutunu gostermemek" degil, YETKIYI SINIRLAMAK.
   Burada gercek bir kisitli kullanici yaratiliyor:

     - rapor_kullanici'ya YALNIZCA iki view uzerinde SELECT veriliyor
     - Kisiler / Personeller tablolarinda HICBIR yetkisi yok
     - EXECUTE AS USER ile o kullaniciya donusulup ikisi de deneniyor

   Ownership chaining: view ile temel tablonun sahibi ayni (dbo) oldugu icin
   SQL Server view uzerinden okurken temel tablonun yetkisini KONTROL ETMEZ.
   Bu yuzden view calisir, tabloya dogrudan erisim 229 hatasi verir.

   Yetki hatalari batch derlenirken olusabildigi icin dogrudan yazilan bir
   SELECT'i TRY/CATCH yakalayamaz; bu yuzden testler sp_executesql ile
   (calisma aninda derlenen dinamik SQL) yapiliyor.
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 3: Yetki testi (rapor_kullanici) ==';
GO

IF DATABASE_PRINCIPAL_ID(N'rapor_kullanici') IS NOT NULL
    DROP USER rapor_kullanici;
GO

-- Login'i olmayan, yalnizca bu veritabaninda gecerli test kullanicisi
CREATE USER rapor_kullanici WITHOUT LOGIN;
GO

GRANT SELECT ON dbo.vw_SahiplenenBilgileri TO rapor_kullanici;
GRANT SELECT ON dbo.vw_PersonelBilgileri   TO rapor_kullanici;
GO

EXECUTE AS USER = N'rapor_kullanici';

SELECT USER_NAME() AS [AktifKullanici];

-- 3.1 View'lar okunabiliyor mu?  -> EVET
SELECT TOP (2) N'vw_SahiplenenBilgileri' AS [Nesne], AdSoyad, TCKimlikMaskeli
FROM dbo.vw_SahiplenenBilgileri ORDER BY SahiplenenId;

SELECT TOP (2) N'vw_PersonelBilgileri' AS [Nesne], AdSoyad, Pozisyon
FROM dbo.vw_PersonelBilgileri ORDER BY PersonelId;

-- 3.2 Temel tablodaki TCKimlik okunabiliyor mu?  -> HAYIR
BEGIN TRY
    EXEC sp_executesql N'SELECT TOP (1) TCKimlik FROM dbo.Kisiler;';
END TRY
BEGIN CATCH
    SELECT N'dbo.Kisiler.TCKimlik' AS [Denenen],
           ERROR_NUMBER()          AS [HataNo],
           ERROR_MESSAGE()         AS [HataMesaji];
END CATCH

-- 3.3 Temel tablodaki Maas okunabiliyor mu?  -> HAYIR
BEGIN TRY
    EXEC sp_executesql N'SELECT TOP (1) Maas FROM dbo.Personeller;';
END TRY
BEGIN CATCH
    SELECT N'dbo.Personeller.Maas' AS [Denenen],
           ERROR_NUMBER()          AS [HataNo],
           ERROR_MESSAGE()         AS [HataMesaji];
END CATCH

REVERT;   -- dbo kimligine geri don
GO

SELECT USER_NAME() AS [KimligeGeriDonuldu];
GO

DROP USER rapor_kullanici;
GO

/* =====================================================================
   BOLUM 4 - fn_HayvanKalisGunu
   Is kurali: kalis suresi, hayvan sahiplendirildiyse sahiplendirilme
   tarihinde DURUR; hala barinaktaysa bugune kadar isler.
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 4: fn_HayvanKalisGunu ==';
GO

-- 4.1 Iki durumun yan yana kanit: ayni fonksiyon, iki farkli davranis
SELECT TOP (10)
    a.Id                                        AS [HayvanId],
    a.Name                                      AS [Ad],
    a.AdoptionStatus                            AS [Durum],
    CAST(a.BarinagaGirisTarihi AS date)         AS [Giris],
    CAST(a.SahiplendirilmeTarihi AS date)       AS [Cikis],
    dbo.fn_HayvanKalisGunu(a.Id)                AS [KalisGunu],
    CASE WHEN a.SahiplendirilmeTarihi IS NULL
         THEN N'bugune kadar isliyor'
         ELSE N'sahiplendirilmede durdu'
    END                                         AS [Yorum]
FROM dbo.Animals AS a
WHERE a.Id IN (1, 5, 9, 13, 20, 22, 30, 34, 36, 40)
ORDER BY a.AdoptionStatus, a.Id;
GO

-- 4.2 Fonksiyon elle yazilan ifadeyle AYNI sonucu veriyor mu? (dogrulama)
SELECT
    COUNT(*)                                                    AS [ToplamHayvan],
    SUM(CASE WHEN dbo.fn_HayvanKalisGunu(a.Id) =
                  DATEDIFF(DAY,
                           CAST(a.BarinagaGirisTarihi AS date),
                           ISNULL(CAST(a.SahiplendirilmeTarihi AS date),
                                  CAST(SYSDATETIME() AS date)))
             THEN 1 ELSE 0 END)                                 AS [FonksiyonlaEslesen],
    SUM(CASE WHEN dbo.fn_HayvanKalisGunu(a.Id) IS NULL THEN 1 ELSE 0 END) AS [NullDonen]
FROM dbo.Animals AS a;
GO

-- 4.3 Sinir durumlari: olmayan hayvan -> NULL
SELECT
    dbo.fn_HayvanKalisGunu(9999) AS [OlmayanHayvan_NullOlmali],
    dbo.fn_HayvanKalisGunu(NULL) AS [NullParametre_NullOlmali];
GO

-- 4.4 Fonksiyonun rapor icinde kullanimi: en uzun bekleyen 5 hayvan
SELECT TOP (5)
    a.Name                       AS [Hayvan],
    t.TurAdi                     AS [Tur],
    dbo.fn_HayvanKalisGunu(a.Id) AS [BarinaktakiGun]
FROM dbo.Animals AS a
    INNER JOIN dbo.Irklar AS i ON i.IrkId = a.IrkId
    INNER JOIN dbo.Turler AS t ON t.TurId = i.TurId
WHERE a.SahiplendirilmeTarihi IS NULL
ORDER BY dbo.fn_HayvanKalisGunu(a.Id) DESC;
GO

/* =====================================================================
   BOLUM 5 - sp_SahiplenmeTalebiOnayla (BASARILI SENARYO)
   ---------------------------------------------------------------------
   Talep 25: "Minnos" (HayvanId 7) icin 8 numarali kisinin talebi.
   Ayni hayvana ait ikinci bir Beklemede talep daha var (Talep 36) -
   onu yordam DEGIL, TR_AdoptionRequests_OnaySonrasiDigerleriniReddet
   tetikleyicisi reddedecek.

   Yordamin uc tabloyu birden degistirdigini gormek icin ONCE/SONRA
   goruntusu aliniyor. Demo verisi kalici bozulmasin diye tamami disaridan
   acilan bir transaction icinde yapilip ROLLBACK ediliyor: yordamin kendi
   COMMIT'i ic ice (nested) transaction oldugu icin @@TRANCOUNT'u 1'e
   dusurur, disaridaki ROLLBACK ise her seyi geri alir.
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 5: sp_SahiplenmeTalebiOnayla - basarili senaryo ==';
GO

-- 5.1 ONCEKI DURUM
SELECT N'ONCE' AS [Asama], ar.Id AS [TalepId], ar.Status AS [TalepDurumu],
       a.Id AS [HayvanId], a.Name AS [Hayvan], a.AdoptionStatus AS [HayvanDurumu],
       CAST(a.SahiplendirilmeTarihi AS date) AS [SahiplendirilmeTarihi],
       (SELECT COUNT(*) FROM dbo.KafesYerlesimleri y
        WHERE y.HayvanId = a.Id AND y.CikisTarihi IS NULL) AS [AcikKafesYerlesimi]
FROM dbo.AdoptionRequests AS ar
    INNER JOIN dbo.Animals AS a ON a.Id = ar.AnimalId
WHERE ar.Id IN (25, 36);
GO

BEGIN TRANSACTION DemoKapsayici;

EXEC dbo.sp_SahiplenmeTalebiOnayla
        @TalepId    = 25,
        @OnayTarihi = '2026-09-03',
        @Aciklama   = N'Ev ziyareti olumlu sonuclandi.';

-- 5.2 SONRAKI DURUM (henuz commit edilmedi, ayni oturumda gorunur)
SELECT N'SONRA' AS [Asama], ar.Id AS [TalepId], ar.Status AS [TalepDurumu],
       a.Id AS [HayvanId], a.Name AS [Hayvan], a.AdoptionStatus AS [HayvanDurumu],
       CAST(a.SahiplendirilmeTarihi AS date) AS [SahiplendirilmeTarihi],
       (SELECT COUNT(*) FROM dbo.KafesYerlesimleri y
        WHERE y.HayvanId = a.Id AND y.CikisTarihi IS NULL) AS [AcikKafesYerlesimi]
FROM dbo.AdoptionRequests AS ar
    INNER JOIN dbo.Animals AS a ON a.Id = ar.AnimalId
WHERE ar.Id IN (25, 36);

ROLLBACK TRANSACTION DemoKapsayici;   -- demo verisi kalici degismesin
GO

-- 5.3 Geri alindiginin kanit: talepler yeniden 'Beklemede'
SELECT N'ROLLBACK SONRASI' AS [Asama], ar.Id AS [TalepId], ar.Status AS [TalepDurumu],
       a.AdoptionStatus AS [HayvanDurumu],
       (SELECT COUNT(*) FROM dbo.KafesYerlesimleri y
        WHERE y.HayvanId = a.Id AND y.CikisTarihi IS NULL) AS [AcikKafesYerlesimi]
FROM dbo.AdoptionRequests AS ar
    INNER JOIN dbo.Animals AS a ON a.Id = ar.AnimalId
WHERE ar.Id IN (25, 36);
GO

/* =====================================================================
   BOLUM 6 - sp_SahiplenmeTalebiOnayla (HATA SENARYOLARI)
   Yordamdaki her dogrulama kurali ayri ayri tetikleniyor.
   Her cagri kendi transaction'ini geri aldigi icin veri degismiyor.
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 6: sp_SahiplenmeTalebiOnayla - hata senaryolari ==';
GO

-- 6.1 Olmayan talep -> 50010
BEGIN TRY
    EXEC dbo.sp_SahiplenmeTalebiOnayla @TalepId = 9999;
END TRY
BEGIN CATCH
    SELECT N'6.1 Olmayan talep' AS [Senaryo], ERROR_NUMBER() AS [HataNo], ERROR_MESSAGE() AS [Mesaj];
END CATCH
GO

-- 6.2 Zaten onaylanmis talep -> 50011
BEGIN TRY
    EXEC dbo.sp_SahiplenmeTalebiOnayla @TalepId = 4;
END TRY
BEGIN CATCH
    SELECT N'6.2 Zaten onaylanmis' AS [Senaryo], ERROR_NUMBER() AS [HataNo], ERROR_MESSAGE() AS [Mesaj];
END CATCH
GO

-- 6.3 Reddedilmis talep -> 50012
BEGIN TRY
    EXEC dbo.sp_SahiplenmeTalebiOnayla @TalepId = 1;
END TRY
BEGIN CATCH
    SELECT N'6.3 Reddedilmis talep' AS [Senaryo], ERROR_NUMBER() AS [HataNo], ERROR_MESSAGE() AS [Mesaj];
END CATCH
GO

-- 6.4 Onay tarihi barinaga giristen once -> 50015
BEGIN TRY
    EXEC dbo.sp_SahiplenmeTalebiOnayla @TalepId = 21, @OnayTarihi = '2020-01-01';
END TRY
BEGIN CATCH
    SELECT N'6.4 Gecmis tarihli onay' AS [Senaryo], ERROR_NUMBER() AS [HataNo], ERROR_MESSAGE() AS [Mesaj];
END CATCH
GO

-- 6.5 Saglik durumu Kritik olan hayvan -> 50014
--     Veride Kritik hayvana ait Beklemede talep YOK (cunku
--     TR_AdoptionRequests_KritikHayvanEngeli tetikleyicisi boyle bir talebin
--     olusturulmasina zaten izin vermiyor). Bu yuzden 12 numarali hayvan
--     gecici olarak Kritik yapilip test sonunda geri aliniyor.
UPDATE dbo.Animals SET HealthStatus = N'Kritik' WHERE Id = 12;
GO

BEGIN TRY
    EXEC dbo.sp_SahiplenmeTalebiOnayla @TalepId = 21;
END TRY
BEGIN CATCH
    SELECT N'6.5 Kritik hayvan' AS [Senaryo], ERROR_NUMBER() AS [HataNo], ERROR_MESSAGE() AS [Mesaj];
END CATCH
GO

UPDATE dbo.Animals SET HealthStatus = N'Sağlıklı' WHERE Id = 12;   -- geri al
GO

-- 6.6 Hicbir hata senaryosu veriyi degistirmedi mi? (nihai kontrol)
SELECT
    (SELECT COUNT(*) FROM dbo.AdoptionRequests WHERE Status = N'Beklemede')      AS [BeklemedeTalep],
    (SELECT COUNT(*) FROM dbo.AdoptionRequests WHERE Status = N'Onaylandı')      AS [OnaylananTalep],
    (SELECT COUNT(*) FROM dbo.Animals WHERE AdoptionStatus = N'Sahiplendirildi') AS [SahiplendirilenHayvan],
    (SELECT COUNT(*) FROM dbo.Animals WHERE HealthStatus = N'Kritik')            AS [KritikHayvan],
    (SELECT COUNT(*) FROM dbo.KafesYerlesimleri WHERE CikisTarihi IS NULL)       AS [AcikKafesYerlesimi];
GO
