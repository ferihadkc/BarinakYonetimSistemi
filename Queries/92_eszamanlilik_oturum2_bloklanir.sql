/* =====================================================================
   DEMO 92 / OTURUM 2 - BLOKLANAN TARAF
   ---------------------------------------------------------------------
   92_eszamanlilik_oturum1_kilidi_tutar.sql calistirildiktan HEMEN SONRA,
   AYRI bir baglantida calistirilir.

   Adimlar:
     0. Oturum 1'in kilidi gercekten almasi BEKLENIR. Sabit bir WAITFOR
        yerine sys.dm_tran_locks dongu ile yoklaniyor; boylece iki betigin
        baslama farki ne olursa olsun test deterministik calisir.
     1. SET LOCK_TIMEOUT 5000 ile ayni transfer denenir -> BLOKLANIR.
        5 saniye sonra "Msg 1222 - Lock request time out period exceeded"
        hatasi alinir. Bu hata, kapasite kontrolunun gercekten seri hale
        getirildiginin (serialize edildiginin) kanitidir.
     2. Bloklanma aninda hangi oturumun hangi kaynagi kilitledigi
        sys.dm_tran_locks uzerinden raporlanir.
     3. Oturum 1'in ROLLBACK etmesi beklenir ve AYNI islem tekrar denenir;
        bu kez basarili olur. Yani kilit kalici bir engel degil, isleri
        siraya sokan bir mekanizmadir.
     4. Bu oturum da kendi transaction'ini ROLLBACK eder -> veri degismez.

   Calistirma:
     sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -f 65001 ^
            -i 92_eszamanlilik_oturum2_bloklanir.sql
   ===================================================================== */

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Sonsuza kadar beklemek yerine 5 saniyede vazgec (varsayilan: -1 = sonsuz).
-- Bu ayar olmasaydi betik oturum 1 bitene kadar sessizce beklerdi ve
-- "bloklandi" durumu ciktida gorunmezdi.
SET LOCK_TIMEOUT 5000;
GO

/* ---------------------------------------------------------------------
   ADIM 0 - Oturum 1 kilidi alana kadar bekle (en fazla 30 sn)
   --------------------------------------------------------------------- */
DECLARE @Bas datetime2 = SYSDATETIME();

PRINT N'(OTURUM 2) SPID = ' + CAST(@@SPID AS nvarchar(10));

WHILE NOT EXISTS
(
    SELECT 1
    FROM sys.dm_tran_locks AS l
    WHERE l.resource_database_id = DB_ID()
      AND l.request_session_id  <> @@SPID
      AND l.request_mode IN (N'U', N'X', N'IX', N'RangeS-U', N'RangeX-X')
)
AND DATEDIFF(SECOND, @Bas, SYSDATETIME()) < 30
BEGIN
    WAITFOR DELAY '00:00:01';
END

SELECT N'OTURUM 2 - ADIM 0: oturum 1 kilidi aldi, deneme baslıyor' AS [Asama],
       CONVERT(varchar(12), SYSDATETIME(), 114)                    AS [Zaman],
       DATEDIFF(MILLISECOND, @Bas, SYSDATETIME())                  AS [BeklenenMs];
GO

/* ---------------------------------------------------------------------
   ADIM 1 - Bloklanan deneme
   --------------------------------------------------------------------- */
DECLARE @HayvanId    int  = 7,       -- Minnos
        @KaynakKafes int  = 1,
        @HedefKafes  int  = 10,
        @Tarih       date = '2026-09-03',
        @Kapasite    int,
        @Dolu        int,
        @Baslangic   datetime2 = SYSDATETIME();

BEGIN TRY
    BEGIN TRANSACTION KafesTransferi;

    -- Oturum 1 ayni kafesi UPDLOCK+HOLDLOCK ile tuttugu icin bu SELECT bloklanir
    SELECT @Kapasite = k.Kapasite
    FROM dbo.Kafesler AS k WITH (UPDLOCK, HOLDLOCK)
    WHERE k.KafesId = @HedefKafes;

    SELECT @Dolu = COUNT(*)
    FROM dbo.KafesYerlesimleri AS y WITH (UPDLOCK, HOLDLOCK)
    WHERE y.KafesId = @HedefKafes AND y.CikisTarihi IS NULL;

    SELECT N'OTURUM 2 - ADIM 1: BEKLENMEYEN, bloklanmadi' AS [Asama],
           @Kapasite AS [Kapasite], @Dolu AS [Dolu];

    COMMIT TRANSACTION KafesTransferi;
END TRY
BEGIN CATCH
    SELECT N'OTURUM 2 - ADIM 1: BLOKLANDI'                        AS [Asama],
           CONVERT(varchar(12), SYSDATETIME(), 114)               AS [Zaman],
           @@SPID                                                 AS [SPID],
           ERROR_NUMBER()                                         AS [HataNo],
           LEFT(ERROR_MESSAGE(), 70)                              AS [Mesaj],
           DATEDIFF(MILLISECOND, @Baslangic, SYSDATETIME())       AS [BeklenenMs];

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
END CATCH
GO

/* ---------------------------------------------------------------------
   ADIM 2 - Kilidi kim tutuyor?
   Oturum 1 hala transaction icinde oldugu icin kilitleri gorunur durumda.
   --------------------------------------------------------------------- */
WITH Kilitler AS
(
    SELECT
        l.request_session_id AS SPID,
        l.resource_type      AS KaynakTipi,
        l.request_mode       AS KilitModu,
        l.request_status     AS Durum,
        CASE WHEN l.resource_type = N'OBJECT'
             THEN OBJECT_NAME(l.resource_associated_entity_id)
             ELSE OBJECT_NAME(p.object_id)
        END                  AS Tablo
    FROM sys.dm_tran_locks AS l
        LEFT JOIN sys.partitions AS p ON p.hobt_id = l.resource_associated_entity_id
    WHERE l.resource_database_id = DB_ID()
      AND l.resource_type IN (N'OBJECT', N'PAGE', N'KEY', N'RID')
)
SELECT
    N'OTURUM 2 - ADIM 2: aktif kilitler' AS [Asama],
    SPID,
    CASE WHEN SPID = @@SPID THEN N'BU OTURUM' ELSE N'DIGER OTURUM (kilidi tutan)' END AS [Kim],
    Tablo      AS [Tablo],
    KaynakTipi AS [KaynakTipi],
    KilitModu  AS [KilitModu],
    Durum      AS [Durum],
    COUNT(*)   AS [Adet]
FROM Kilitler
WHERE Tablo IN (N'Kafesler', N'KafesYerlesimleri')
GROUP BY SPID, Tablo, KaynakTipi, KilitModu, Durum
ORDER BY [SPID], [Tablo], [KaynakTipi];
GO

/* ---------------------------------------------------------------------
   ADIM 3 - Oturum 1'in kilitleri birakmasini bekle, ayni islemi tekrar dene
   --------------------------------------------------------------------- */
DECLARE @Bas2 datetime2 = SYSDATETIME();

WHILE EXISTS
(
    SELECT 1
    FROM sys.dm_tran_locks AS l
    WHERE l.resource_database_id = DB_ID()
      AND l.request_session_id  <> @@SPID
      AND l.request_mode IN (N'U', N'X', N'IX', N'RangeS-U', N'RangeX-X')
)
AND DATEDIFF(SECOND, @Bas2, SYSDATETIME()) < 40
BEGIN
    WAITFOR DELAY '00:00:01';
END

SELECT N'OTURUM 2 - ADIM 3: oturum 1 kilitleri birakti' AS [Asama],
       CONVERT(varchar(12), SYSDATETIME(), 114)          AS [Zaman],
       DATEDIFF(MILLISECOND, @Bas2, SYSDATETIME())       AS [BeklenenMs];
GO

DECLARE @HayvanId    int  = 7,
        @KaynakKafes int  = 1,
        @HedefKafes  int  = 10,
        @Tarih       date = '2026-09-03',
        @Kapasite    int,
        @Dolu        int;

BEGIN TRY
    BEGIN TRANSACTION KafesTransferi;

    SELECT @Kapasite = k.Kapasite
    FROM dbo.Kafesler AS k WITH (UPDLOCK, HOLDLOCK)
    WHERE k.KafesId = @HedefKafes;

    SELECT @Dolu = COUNT(*)
    FROM dbo.KafesYerlesimleri AS y WITH (UPDLOCK, HOLDLOCK)
    WHERE y.KafesId = @HedefKafes AND y.CikisTarihi IS NULL;

    IF @Dolu >= @Kapasite
        THROW 50021, N'Hedef kafes dolu; kapasite aşılamaz.', 1;

    UPDATE dbo.KafesYerlesimleri
    SET CikisTarihi = @Tarih
    WHERE HayvanId = @HayvanId AND KafesId = @KaynakKafes AND CikisTarihi IS NULL;

    INSERT INTO dbo.KafesYerlesimleri (HayvanId, KafesId, GirisTarihi, CikisTarihi)
    VALUES (@HayvanId, @HedefKafes, @Tarih, NULL);

    SELECT N'OTURUM 2 - ADIM 3: kilit serbest, ayni transfer BASARILI' AS [Asama],
           CONVERT(varchar(12), SYSDATETIME(), 114)                    AS [Zaman],
           @Kapasite AS [Kapasite], @Dolu AS [OncekiDolu],
           @@TRANCOUNT AS [TranCount];

    -- Demo verisi kalmasin
    ROLLBACK TRANSACTION KafesTransferi;

    SELECT N'OTURUM 2 - ADIM 3: demo icin ROLLBACK edildi' AS [Asama],
           @@TRANCOUNT AS [TranCount];
END TRY
BEGIN CATCH
    SELECT N'OTURUM 2 - ADIM 3: HATA' AS [Asama],
           ERROR_NUMBER() AS [HataNo], ERROR_MESSAGE() AS [Mesaj];
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END CATCH
GO

/* ---------------------------------------------------------------------
   ADIM 4 - Nihai kontrol: iki oturum da ROLLBACK ettigi icin veri ayni
   --------------------------------------------------------------------- */
SELECT
    N'OTURUM 2 - ADIM 4: nihai kontrol' AS [Asama],
    (SELECT COUNT(*) FROM dbo.KafesYerlesimleri)                           AS [ToplamYerlesimSatiri],
    (SELECT COUNT(*) FROM dbo.KafesYerlesimleri WHERE CikisTarihi IS NULL) AS [AcikYerlesim],
    (SELECT COUNT(*) FROM dbo.KafesYerlesimleri
     WHERE KafesId = 10 AND CikisTarihi IS NULL)                           AS [Kafes10Doluluk];
GO
