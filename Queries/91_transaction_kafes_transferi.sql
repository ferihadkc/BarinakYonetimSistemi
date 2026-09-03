/* =====================================================================
   DEMO 91 - TRANSACTION / "YA HEP YA HIC" (ATOMICITY)
   ---------------------------------------------------------------------
   SENARYO: Bir hayvani bir kafesten digerine tasima.

   Bu islem TEK bir UPDATE degildir; KafesYerlesimleri tablosunda IKI
   degisiklik gerektirir:

       1. Eski yerlesim kaydini KAPAT   -> CikisTarihi = transfer tarihi
       2. Hedef kafeste YENI satir AC   -> (HayvanId, KafesId, GirisTarihi)

   Ikisi de olmali ya da hicbiri olmamali:
     - Sadece 1 olursa  : hayvan hicbir kafeste gorunmez ("kayip hayvan"),
                          05_kafes_doluluk_orani.sql raporu eksik sayar.
     - Sadece 2 olursa  : hayvan AYNI ANDA iki kafeste gorunur, doluluk
                          raporu kapasiteyi asmis gibi cikar.

   Bu yuzden iki ifade tek transaction icine alinir.

   UC SENARYO test ediliyor:
     (a) Normal, basarili transfer            -> COMMIT
     (b) Hedef kafes DOLU (kapasite asimi)    -> bilincli THROW -> ROLLBACK
     (c) Beklenmeyen sistem hatasi (gecersiz  -> otomatik hata  -> ROLLBACK
         KafesId, yabanci anahtar ihlali)

   Her senaryodan sonra SELECT ile "hicbir satir degismedi" kanitlaniyor.

   ESZAMANLILIK NOTU:
     Kapasite kontrolu WITH (UPDLOCK, HOLDLOCK) ile yapiliyor. Bu kilit
     ipuclari olmadan iki kullanici ayni anda son bos yere transfer
     yapabilirdi: ikisi de "1 bos yer var" okur, ikisi de INSERT eder ve
     kapasite asilir (write skew). HOLDLOCK (SERIALIZABLE) araligi kilitler,
     UPDLOCK ise iki okuyucunun ayni anda paylasimli kilit alip sonra
     birbirini bekleyerek DEADLOCK'a girmesini engeller.
     Bu kilitlerin gercekten calistiginin iki oturumlu kaniti:
         92_eszamanlilik_iki_oturum.sql

   Calistirma:
     sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -f 65001 ^
            -i 91_transaction_kafes_transferi.sql

   ONEMLI: Betik veri BIRAKMAZ. (a) senaryosu gercekten COMMIT edilir,
   sonunda BOLUM 5'teki temizlik bloguyla baslangic durumuna dondurulur.
   ===================================================================== */

SET NOCOUNT ON;
SET XACT_ABORT ON;   -- calisma zamani hatasinda transaction otomatik "doomed" olur
GO

/* =====================================================================
   BOLUM 0 - BASLANGIC DURUMU
   Transfer edilecek hayvan : 12  (Zeytin, kedi)
   Kaynak kafes             : 10  (K-C03, kapasite 2, 1 dolu)
   Hedef kafes (basarili)   :  8  (K-C01, kapasite 3, 0 dolu)
   Hedef kafes (basarisiz)  :  1  (K-A01, kapasite 2, 2 dolu -> DOLU)
   ===================================================================== */
PRINT N'== BOLUM 0: baslangic durumu ==';
GO

SELECT
    k.KafesId, k.KafesNo, bo.Ad AS Bolum, k.Kapasite,
    COUNT(y.HayvanId)               AS Dolu,
    k.Kapasite - COUNT(y.HayvanId)  AS BosYer
FROM dbo.Kafesler AS k
    INNER JOIN dbo.Bolumler AS bo ON bo.BolumId = k.BolumId
    LEFT  JOIN dbo.KafesYerlesimleri AS y
           ON y.KafesId = k.KafesId AND y.CikisTarihi IS NULL
WHERE k.KafesId IN (1, 8, 10)
GROUP BY k.KafesId, k.KafesNo, bo.Ad, k.Kapasite
ORDER BY k.KafesId;

SELECT
    N'Zeytin (HayvanId 12) yerlesim gecmisi' AS [Kayit],
    y.KafesId, k.KafesNo,
    CAST(y.GirisTarihi AS date) AS GirisTarihi,
    CAST(y.CikisTarihi AS date) AS CikisTarihi,
    CASE WHEN y.CikisTarihi IS NULL THEN N'AKTIF' ELSE N'kapali' END AS Durum
FROM dbo.KafesYerlesimleri AS y
    INNER JOIN dbo.Kafesler AS k ON k.KafesId = y.KafesId
WHERE y.HayvanId = 12
ORDER BY y.GirisTarihi;
GO

/* =====================================================================
   BOLUM 1 - SENARYO (a): BASARILI TRANSFER  (10 -> 8)
   Iki ifade de basarili oluyor, transaction COMMIT ediliyor.
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 1: SENARYO (a) - basarili transfer, Kafes 10 -> Kafes 8 ==';
GO

DECLARE @HayvanId      int  = 12,
        @KaynakKafes   int  = 10,
        @HedefKafes    int  = 8,
        @TransferTarih date = '2026-09-03',
        @Kapasite      int,
        @Dolu          int;

BEGIN TRY
    BEGIN TRANSACTION KafesTransferi;

    -- 1) Hedef kafesin kapasitesini KILITLEYEREK oku.
    --    UPDLOCK + HOLDLOCK: transaction bitene kadar bu kafese baska bir
    --    oturum yerlesim ekleyemez -> kapasite kontrolu yaristan etkilenmez.
    SELECT @Kapasite = k.Kapasite
    FROM dbo.Kafesler AS k WITH (UPDLOCK, HOLDLOCK)
    WHERE k.KafesId = @HedefKafes;

    SELECT @Dolu = COUNT(*)
    FROM dbo.KafesYerlesimleri AS y WITH (UPDLOCK, HOLDLOCK)
    WHERE y.KafesId = @HedefKafes AND y.CikisTarihi IS NULL;

    IF @Kapasite IS NULL
        THROW 50020, N'Hedef kafes bulunamadı.', 1;

    IF @Dolu >= @Kapasite
        THROW 50021, N'Hedef kafes dolu; kapasite aşılamaz.', 1;

    -- 2) ESKI yerlesimi kapat
    UPDATE dbo.KafesYerlesimleri
    SET CikisTarihi = @TransferTarih
    WHERE HayvanId = @HayvanId
      AND KafesId  = @KaynakKafes
      AND CikisTarihi IS NULL;

    IF @@ROWCOUNT = 0
        THROW 50022, N'Hayvanın kaynak kafeste açık bir yerleşim kaydı yok.', 1;

    -- 3) YENI yerlesimi ac
    INSERT INTO dbo.KafesYerlesimleri (HayvanId, KafesId, GirisTarihi, CikisTarihi)
    VALUES (@HayvanId, @HedefKafes, @TransferTarih, NULL);

    COMMIT TRANSACTION KafesTransferi;

    PRINT N'(a) COMMIT edildi.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    SELECT N'(a) BEKLENMEYEN HATA' AS [Sonuc], ERROR_NUMBER() AS [HataNo], ERROR_MESSAGE() AS [Mesaj];
END CATCH
GO

-- 1.1 KANIT: iki degisiklik de kalici oldu
SELECT
    N'(a) sonrasi' AS [Asama],
    y.KafesId, k.KafesNo,
    CAST(y.GirisTarihi AS date) AS GirisTarihi,
    CAST(y.CikisTarihi AS date) AS CikisTarihi,
    CASE WHEN y.CikisTarihi IS NULL THEN N'AKTIF' ELSE N'kapali' END AS Durum
FROM dbo.KafesYerlesimleri AS y
    INNER JOIN dbo.Kafesler AS k ON k.KafesId = y.KafesId
WHERE y.HayvanId = 12
ORDER BY y.GirisTarihi;
GO

/* =====================================================================
   BOLUM 2 - SENARYO (b): HEDEF KAFES DOLU  (8 -> 1)
   ---------------------------------------------------------------------
   Kafes 1 (K-A01) kapasitesi 2, icinde 2 hayvan var -> DOLU.

   Sirayi BILEREK sunun gibi kuruyoruz:
       once ESKI kaydi kapat (bu ifade BASARILI olur),
       sonra kapasite kontrolunu yap (bu ifade HATA firlatir).

   Boylece transaction'in ortasinda veritabani gercekten degismis olur;
   ROLLBACK'in yalnizca "hicbir sey yapilmadi" degil, "YAPILAN IS GERI
   ALINDI" anlamina geldigi gorulebilir.
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 2: SENARYO (b) - hedef kafes dolu, Kafes 8 -> Kafes 1 ==';
GO

DECLARE @HayvanId      int  = 12,
        @KaynakKafes   int  = 8,
        @HedefKafes    int  = 1,    -- DOLU kafes
        @TransferTarih date = '2026-09-04',
        @Kapasite      int,
        @Dolu          int;

BEGIN TRY
    BEGIN TRANSACTION KafesTransferi;

    -- 1) ESKI yerlesimi kapat -> BU IFADE BASARILI OLUR
    UPDATE dbo.KafesYerlesimleri
    SET CikisTarihi = @TransferTarih
    WHERE HayvanId = @HayvanId
      AND KafesId  = @KaynakKafes
      AND CikisTarihi IS NULL;

    -- Transaction ICINDE ara goruntu: degisiklik gercekten yapildi
    SELECT N'(b) transaction ICINDE - ROLLBACK oncesi' AS [Asama],
           y.KafesId,
           CAST(y.CikisTarihi AS date) AS CikisTarihi,
           CASE WHEN y.CikisTarihi IS NULL THEN N'AKTIF' ELSE N'kapali' END AS Durum,
           @@TRANCOUNT AS [TranCount]
    FROM dbo.KafesYerlesimleri AS y
    WHERE y.HayvanId = @HayvanId AND y.KafesId = @KaynakKafes;

    -- 2) Kapasite kontrolu -> BU IFADE HATA FIRLATIR
    SELECT @Kapasite = k.Kapasite
    FROM dbo.Kafesler AS k WITH (UPDLOCK, HOLDLOCK)
    WHERE k.KafesId = @HedefKafes;

    SELECT @Dolu = COUNT(*)
    FROM dbo.KafesYerlesimleri AS y WITH (UPDLOCK, HOLDLOCK)
    WHERE y.KafesId = @HedefKafes AND y.CikisTarihi IS NULL;

    IF @Dolu >= @Kapasite
        THROW 50021, N'Hedef kafes dolu; kapasite aşılamaz.', 1;

    -- 3) Buraya HIC ULASILMAZ
    INSERT INTO dbo.KafesYerlesimleri (HayvanId, KafesId, GirisTarihi, CikisTarihi)
    VALUES (@HayvanId, @HedefKafes, @TransferTarih, NULL);

    COMMIT TRANSACTION KafesTransferi;
    PRINT N'(b) COMMIT edildi (BEKLENMEYEN).';
END TRY
BEGIN CATCH
    SELECT N'(b) HATA YAKALANDI' AS [Sonuc],
           ERROR_NUMBER()        AS [HataNo],
           ERROR_MESSAGE()       AS [Mesaj],
           @@TRANCOUNT           AS [RollbackOncesiTranCount],
           XACT_STATE()          AS [XactState];

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    SELECT N'(b) ROLLBACK yapildi' AS [Sonuc], @@TRANCOUNT AS [RollbackSonrasiTranCount];
END CATCH
GO

-- 2.1 KANIT: ROLLBACK sonrasi HICBIR SATIR DEGISMEDI.
--     Kafes 8'deki kaydin CikisTarihi yine NULL (AKTIF) ve
--     Kafes 1 icin yeni satir olusmadi.
SELECT
    N'(b) sonrasi' AS [Asama],
    y.KafesId, k.KafesNo,
    CAST(y.GirisTarihi AS date) AS GirisTarihi,
    CAST(y.CikisTarihi AS date) AS CikisTarihi,
    CASE WHEN y.CikisTarihi IS NULL THEN N'AKTIF' ELSE N'kapali' END AS Durum
FROM dbo.KafesYerlesimleri AS y
    INNER JOIN dbo.Kafesler AS k ON k.KafesId = y.KafesId
WHERE y.HayvanId = 12
ORDER BY y.GirisTarihi;

SELECT
    N'(b) hedef kafes (1) doluluk - degismedi' AS [Kontrol],
    k.Kapasite,
    (SELECT COUNT(*) FROM dbo.KafesYerlesimleri y
     WHERE y.KafesId = 1 AND y.CikisTarihi IS NULL) AS [Dolu]
FROM dbo.Kafesler AS k WHERE k.KafesId = 1;
GO

/* =====================================================================
   BOLUM 3 - SENARYO (c): BEKLENMEYEN SISTEM HATASI
   ---------------------------------------------------------------------
   (b) senaryosunda hatayi biz firlattik. Peki hatayi biz DEGIL de
   veritabani firlatirsa? Burada hedef kafes olarak var olmayan bir
   KafesId (999) veriliyor; INSERT yabanci anahtar kisitina takilir.
   SET XACT_ABORT ON sayesinde transaction otomatik olarak geri alinabilir
   hale gelir ve CATCH blogu tamamini ROLLBACK eder.
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 3: SENARYO (c) - beklenmeyen hata (FK ihlali) ==';
GO

DECLARE @HayvanId      int  = 12,
        @KaynakKafes   int  = 8,
        @HedefKafes    int  = 999,   -- boyle bir kafes YOK
        @TransferTarih date = '2026-09-05';

BEGIN TRY
    BEGIN TRANSACTION KafesTransferi;

    UPDATE dbo.KafesYerlesimleri
    SET CikisTarihi = @TransferTarih
    WHERE HayvanId = @HayvanId
      AND KafesId  = @KaynakKafes
      AND CikisTarihi IS NULL;

    -- FK_KafesYerlesimleri_Kafesler ihlali -> Msg 547
    INSERT INTO dbo.KafesYerlesimleri (HayvanId, KafesId, GirisTarihi, CikisTarihi)
    VALUES (@HayvanId, @HedefKafes, @TransferTarih, NULL);

    COMMIT TRANSACTION KafesTransferi;
    PRINT N'(c) COMMIT edildi (BEKLENMEYEN).';
END TRY
BEGIN CATCH
    SELECT N'(c) HATA YAKALANDI' AS [Sonuc],
           ERROR_NUMBER()        AS [HataNo],
           LEFT(ERROR_MESSAGE(), 120) AS [Mesaj],
           XACT_STATE()          AS [XactState];   -- -1 => geri alinabilir (doomed)

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
END CATCH
GO

-- 3.1 KANIT: UPDATE de geri alindi, kayit hala AKTIF
SELECT
    N'(c) sonrasi' AS [Asama],
    y.KafesId, k.KafesNo,
    CAST(y.GirisTarihi AS date) AS GirisTarihi,
    CAST(y.CikisTarihi AS date) AS CikisTarihi,
    CASE WHEN y.CikisTarihi IS NULL THEN N'AKTIF' ELSE N'kapali' END AS Durum
FROM dbo.KafesYerlesimleri AS y
    INNER JOIN dbo.Kafesler AS k ON k.KafesId = y.KafesId
WHERE y.HayvanId = 12
ORDER BY y.GirisTarihi;
GO

/* =====================================================================
   BOLUM 4 - OZET
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 4: ozet ==';
GO

SELECT N'(a) 10 -> 8   : kapasite uygun'   AS [Senaryo], N'COMMIT'   AS [Sonuc],
       N'Eski kayit kapandi + yeni kayit acildi (2 satir degisti)' AS [Etki]
UNION ALL
SELECT N'(b) 8  -> 1   : hedef kafes dolu', N'ROLLBACK',
       N'UPDATE yapilmisti, geri alindi (0 satir degisti)'
UNION ALL
SELECT N'(c) 8  -> 999 : gecersiz kafes',   N'ROLLBACK',
       N'UPDATE yapilmisti, geri alindi (0 satir degisti)';
GO

/* =====================================================================
   BOLUM 5 - DEMO TEMIZLIGI
   (a) senaryosu gercekten COMMIT edildigi icin veri degisti.
   Betigin tekrar tekrar calistirilabilmesi ve diger sorgu ciktilariyla
   tutarli kalmasi icin baslangic durumu geri yukleniyor.
   Bu blok da tek transaction icinde: temizlik de "ya hep ya hic".
   ===================================================================== */
PRINT N'';
PRINT N'== BOLUM 5: demo temizligi ==';
GO

BEGIN TRY
    BEGIN TRANSACTION DemoTemizligi;

    DELETE FROM dbo.KafesYerlesimleri
    WHERE HayvanId = 12 AND KafesId = 8 AND GirisTarihi = '2026-09-03';

    UPDATE dbo.KafesYerlesimleri
    SET CikisTarihi = NULL
    WHERE HayvanId = 12 AND KafesId = 10;

    COMMIT TRANSACTION DemoTemizligi;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO

-- 5.1 Baslangic durumuna donuldu mu?
SELECT
    N'temizlik sonrasi' AS [Asama],
    y.KafesId, k.KafesNo,
    CAST(y.GirisTarihi AS date) AS GirisTarihi,
    CAST(y.CikisTarihi AS date) AS CikisTarihi,
    CASE WHEN y.CikisTarihi IS NULL THEN N'AKTIF' ELSE N'kapali' END AS Durum
FROM dbo.KafesYerlesimleri AS y
    INNER JOIN dbo.Kafesler AS k ON k.KafesId = y.KafesId
WHERE y.HayvanId = 12
ORDER BY y.GirisTarihi;

SELECT
    (SELECT COUNT(*) FROM dbo.KafesYerlesimleri)                        AS [ToplamYerlesimSatiri],
    (SELECT COUNT(*) FROM dbo.KafesYerlesimleri WHERE CikisTarihi IS NULL) AS [AcikYerlesim];
GO
