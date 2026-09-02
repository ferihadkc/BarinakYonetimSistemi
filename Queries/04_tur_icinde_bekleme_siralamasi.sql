/* =====================================================================
   SORGU 4 - Window function (RANK / ROW_NUMBER / AVG OVER)
   ---------------------------------------------------------------------
   Soru: Her tur icinde en uzun suredir sahiplendirilmeyi bekleyen
         hayvanlar hangileri? (tur bazinda ilk 3)

   Kullanilan teknikler:
     - ROW_NUMBER() OVER (PARTITION BY ... ORDER BY ...) -> tur ici siralama
     - RANK()       OVER (ORDER BY ...)                  -> genel siralama
     - AVG() ve COUNT() OVER (PARTITION BY ...)          -> grup istatistigi
       satir detayini kaybetmeden (GROUP BY'in yapamadigi sey)
     - Pencere fonksiyonlari WHERE'de kullanilamadigi icin disdaki
       sorguda filtreleniyor (klasik kalip)
   ===================================================================== */

WITH BekleyenHayvanlar AS
(
    SELECT
        a.Id,
        a.Name,
        t.TurAdi,
        i.IrkAdi,
        a.HealthStatus,
        a.AdoptionStatus,
        a.BarinagaGirisTarihi,
        DATEDIFF(DAY, a.BarinagaGirisTarihi, CAST(GETDATE() AS date)) AS BekleyenGun
    FROM dbo.Animals AS a
        INNER JOIN dbo.Irklar AS i ON i.IrkId = a.IrkId
        INNER JOIN dbo.Turler AS t ON t.TurId = i.TurId
    WHERE a.AdoptionStatus <> N'Sahiplendirildi'
),
Siralanmis AS
(
    SELECT
        b.*,
        ROW_NUMBER() OVER (PARTITION BY b.TurAdi ORDER BY b.BekleyenGun DESC, b.Id) AS TurIciSira,
        RANK()       OVER (                      ORDER BY b.BekleyenGun DESC)       AS GenelSira,
        COUNT(*)     OVER (PARTITION BY b.TurAdi)                                   AS TurdekiBekleyenSayisi,
        CAST(AVG(CAST(b.BekleyenGun AS decimal(9,1)))
             OVER (PARTITION BY b.TurAdi) AS decimal(9,1))                          AS TurOrtBeklemeGun
    FROM BekleyenHayvanlar AS b
)
SELECT
    s.TurAdi                                        AS [Tur],
    s.TurIciSira                                    AS [TurIciSira],
    s.Name                                          AS [Ad],
    s.IrkAdi                                        AS [Irk],
    CONVERT(varchar(10), s.BarinagaGirisTarihi, 23) AS [BarinagaGiris],
    s.BekleyenGun                                   AS [BekleyenGun],
    s.TurOrtBeklemeGun                              AS [TurOrtBeklemeGun],
    s.TurdekiBekleyenSayisi                         AS [TurdekiBekleyen],
    s.GenelSira                                     AS [GenelSira],
    s.HealthStatus                                  AS [SaglikDurumu]
FROM Siralanmis AS s
WHERE s.TurIciSira <= 3
ORDER BY s.TurAdi, s.TurIciSira;
