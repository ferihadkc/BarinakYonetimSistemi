/* =====================================================================
   SORGU 7 - INDEKS PERFORMANS DEMOSU (oncesi / sonrasi)
   ---------------------------------------------------------------------
   Amac: Ayni sorgunun indekssiz ve indeksli halini karsilastirmak.

   Gercek tablolarda 40 hayvan / 91 asi kaydi oldugu icin her plan zaten
   birkac sayfa okur; fark olculemez. Bu yuzden AsiKayitlari ile ayni
   sekle sahip 300.000 satirlik bir test tablosu uretiliyor.

   Calistirma sirasi:
     ADIM 1  test tablosunu olustur ve doldur
     ADIM 2  INDEKSSIZ sorgu   -> Table Scan bekleniyor
     ADIM 3  indeksi olustur
     ADIM 4  INDEKSLI sorgu    -> Index Seek bekleniyor
     ADIM 5  temizlik (istege bagli)

   Olcum icin sorgudan once su iki ayari acin:
       SET STATISTICS IO ON;
       SET STATISTICS TIME ON;
   ===================================================================== */

-------------------------------------------------------------------- ADIM 1
IF OBJECT_ID('dbo.PerfTest_AsiKaydi', 'U') IS NOT NULL
    DROP TABLE dbo.PerfTest_AsiKaydi;
GO

CREATE TABLE dbo.PerfTest_AsiKaydi
(
    KayitId      int           NOT NULL,
    HayvanId     int           NOT NULL,
    AsiTuruId    int           NOT NULL,
    VeterinerId  int           NOT NULL,
    Tarih        date          NOT NULL,
    Aciklama     nvarchar(200) NOT NULL,
    CONSTRAINT PK_PerfTest_AsiKaydi PRIMARY KEY CLUSTERED (KayitId)
);
GO

-- Deterministik 300.000 satir (sys.all_columns capraz carpimi ile sayac uretimi)
INSERT INTO dbo.PerfTest_AsiKaydi (KayitId, HayvanId, AsiTuruId, VeterinerId, Tarih, Aciklama)
SELECT TOP (300000)
    ROW_NUMBER() OVER (ORDER BY (SELECT NULL)),
    (ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) % 40) + 1,
    (ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) %  5) + 1,
    CASE (ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) % 3) WHEN 0 THEN 6 WHEN 1 THEN 7 ELSE 15 END,
    DATEADD(DAY, -(ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) % 900), CAST('2026-09-02' AS date)),
    REPLICATE(N'asi kayit aciklamasi ', 5)
FROM sys.all_columns AS a
    CROSS JOIN sys.all_columns AS b;
GO

-------------------------------------------------------------------- ADIM 2
-- INDEKSSIZ: AsiTuruId uzerinde indeks yok -> tum tablo taranir
SELECT
    COUNT(*)       AS [KayitSayisi],
    MIN(Tarih)     AS [EnEski],
    MAX(Tarih)     AS [EnYeni],
    COUNT(DISTINCT HayvanId) AS [FarkliHayvan]
FROM dbo.PerfTest_AsiKaydi
WHERE AsiTuruId = 3
  AND Tarih >= '2025-01-01'
  AND Tarih <  '2025-07-01';
GO

-------------------------------------------------------------------- ADIM 3
CREATE NONCLUSTERED INDEX IX_PerfTest_AsiTuru_Tarih
    ON dbo.PerfTest_AsiKaydi (AsiTuruId, Tarih)
    INCLUDE (HayvanId);
GO

-------------------------------------------------------------------- ADIM 4
-- INDEKSLI: ayni sorgu -> Index Seek + covering index (INCLUDE sayesinde
-- ana tabloya key lookup yapilmaz)
SELECT
    COUNT(*)       AS [KayitSayisi],
    MIN(Tarih)     AS [EnEski],
    MAX(Tarih)     AS [EnYeni],
    COUNT(DISTINCT HayvanId) AS [FarkliHayvan]
FROM dbo.PerfTest_AsiKaydi
WHERE AsiTuruId = 3
  AND Tarih >= '2025-01-01'
  AND Tarih <  '2025-07-01';
GO

-------------------------------------------------------------------- ADIM 5
-- Temizlik (raporu hazirladiktan sonra calistirin)
-- DROP TABLE dbo.PerfTest_AsiKaydi;
