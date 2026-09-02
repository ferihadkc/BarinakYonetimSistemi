/* =====================================================================
   SORGU 3 - NOT EXISTS (anti-join)
   ---------------------------------------------------------------------
   Soru: Hangi hayvanlarin zorunlu asilarindan biri hic yapilmamis?

   Kullanilan teknikler:
     - VALUES tablo yapicisi ile tur-asi zorunluluk matrisi (CTE)
       (Kuduz her ikisine, Karma-Feline kediye, Karma-DHPPi kopege zorunlu)
     - NOT EXISTS ile anti-join: karsiligi olmayan satirlari bulur.
       NOT IN'e gore NULL guvenlidir ve genelde daha iyi plan uretir.
     - Sahiplendirilmis hayvanlar kapsam disi (artik barinakta degiller)
   ===================================================================== */

WITH TurAsiZorunlulugu AS
(
    -- Hangi turde hangi asi zorunlu (domain kurali)
    SELECT * FROM (VALUES
        (1, 1),   -- Kedi   -> Kuduz
        (1, 3),   -- Kedi   -> Karma (Feline)
        (2, 1),   -- Kopek  -> Kuduz
        (2, 2)    -- Kopek  -> Karma (DHPPi)
    ) AS z (TurId, AsiTuruId)
)
SELECT
    a.Id                                            AS [HayvanId],
    a.Name                                          AS [Ad],
    t.TurAdi                                        AS [Tur],
    ast.Ad                                          AS [EksikZorunluAsi],
    a.HealthStatus                                  AS [SaglikDurumu],
    CONVERT(varchar(10), a.BarinagaGirisTarihi, 23) AS [BarinagaGiris],
    DATEDIFF(DAY, a.BarinagaGirisTarihi, CAST(GETDATE() AS date))
                                                    AS [BarinaktakiGun]
FROM dbo.Animals AS a
    INNER JOIN dbo.Irklar AS i   ON i.IrkId = a.IrkId
    INNER JOIN dbo.Turler AS t   ON t.TurId = i.TurId
    INNER JOIN TurAsiZorunlulugu AS z   ON z.TurId = t.TurId
    INNER JOIN dbo.AsiTurleri AS ast    ON ast.AsiTuruId = z.AsiTuruId
WHERE a.AdoptionStatus <> N'Sahiplendirildi'
  AND NOT EXISTS (SELECT 1
                  FROM dbo.AsiKayitlari AS k
                  WHERE k.HayvanId  = a.Id
                    AND k.AsiTuruId = z.AsiTuruId)
ORDER BY [BarinaktakiGun] DESC, a.Name;
