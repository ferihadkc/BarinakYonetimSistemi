/* =====================================================================
   DEMO 92 / OTURUM 1 - KILIDI TUTAN TARAF
   ---------------------------------------------------------------------
   Bu betik 92_eszamanlilik_oturum2_bloklanir.sql ile BIRLIKTE, iki ayri
   baglanti uzerinden calistirilmak uzere yazildi.

   Senaryo: Kafes 10 (K-C03) kapasitesi 2, icinde 1 hayvan var -> TEK bos yer.
   Iki bakici ayni anda kendi kedisini bu son bos yere tasimak istiyor:

       Oturum 1 : Pamuk  (HayvanId 1)  Kafes 1 -> Kafes 10
       Oturum 2 : Minnos (HayvanId 7)  Kafes 1 -> Kafes 10

   (Ikisi de Ankara Merkez Barinagi'ndaki kedilerdir; Kafes 10 icinde su an
    yalnizca Zeytin bulunuyor.)

   Kilit alinmasaydi iki oturum da "1 bos yer var" okur, ikisi de INSERT
   ederdi ve kafeste 3 hayvan olurdu (kapasite asimi / write skew).
   UPDLOCK + HOLDLOCK ile ilk oturum kapasiteyi okudugu anda araligi
   kilitler; ikinci oturum COMMIT/ROLLBACK olana kadar BEKLER.

   Bu oturum kilidi 20 saniye tutar, sonra ROLLBACK eder (demo verisi kalmaz).

   Calistirma (once BU betik, hemen ardindan oturum 2):
     sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -f 65001 ^
            -i 92_eszamanlilik_oturum1_kilidi_tutar.sql
   ===================================================================== */

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

DECLARE @HayvanId    int  = 1,       -- Pamuk
        @KaynakKafes int  = 1,
        @HedefKafes  int  = 10,
        @Tarih       date = '2026-09-03',
        @Kapasite    int,
        @Dolu        int;

PRINT N'(OTURUM 1) SPID = ' + CAST(@@SPID AS nvarchar(10));

BEGIN TRANSACTION KafesTransferi;

-- Kapasiteyi KILITLEYEREK oku. Oturum 2 ayni satirlari okumaya calistiginda
-- bu transaction bitene kadar bekleyecek.
SELECT @Kapasite = k.Kapasite
FROM dbo.Kafesler AS k WITH (UPDLOCK, HOLDLOCK)
WHERE k.KafesId = @HedefKafes;

SELECT @Dolu = COUNT(*)
FROM dbo.KafesYerlesimleri AS y WITH (UPDLOCK, HOLDLOCK)
WHERE y.KafesId = @HedefKafes AND y.CikisTarihi IS NULL;

SELECT N'OTURUM 1 - kapasite kilitlenerek okundu'      AS [Asama],
       CONVERT(varchar(12), SYSDATETIME(), 114)        AS [Zaman],
       @@SPID                                          AS [SPID],
       @Kapasite                                       AS [Kapasite],
       @Dolu                                           AS [Dolu],
       @Kapasite - @Dolu                               AS [BosYer];

-- Transferi yaz (henuz COMMIT yok)
UPDATE dbo.KafesYerlesimleri
SET CikisTarihi = @Tarih
WHERE HayvanId = @HayvanId AND KafesId = @KaynakKafes AND CikisTarihi IS NULL;

INSERT INTO dbo.KafesYerlesimleri (HayvanId, KafesId, GirisTarihi, CikisTarihi)
VALUES (@HayvanId, @HedefKafes, @Tarih, NULL);

SELECT N'OTURUM 1 - satirlar yazildi, COMMIT EDILMEDI' AS [Asama],
       CONVERT(varchar(12), SYSDATETIME(), 114)        AS [Zaman],
       @@TRANCOUNT                                     AS [TranCount];

PRINT N'(OTURUM 1) kilit 20 saniye tutuluyor...';
WAITFOR DELAY '00:00:20';

-- Demo verisi kalmasin diye COMMIT degil ROLLBACK.
ROLLBACK TRANSACTION KafesTransferi;

SELECT N'OTURUM 1 - ROLLBACK edildi, kilitler birakildi' AS [Asama],
       CONVERT(varchar(12), SYSDATETIME(), 114)          AS [Zaman],
       @@TRANCOUNT                                       AS [TranCount];
GO
