/* =====================================================================
   SORGU 2 - Correlated (iliskili) alt sorgu
   ---------------------------------------------------------------------
   Soru: Hangi hayvanlar KENDI TURUNUN ortalama yasindan buyuk?

   Kullanilan teknikler:
     - WHERE icinde correlated subquery: alt sorgu, dis sorgudaki i.TurId
       degerine bagimli oldugu icin her satir icin yeniden degerlendirilir
     - Ayni correlated alt sorgu SELECT listesinde de kullanilarak
       karsilastirma degeri raporlaniyor
   Not: Alt sorgu dis sorguya bagimli oldugundan tek basina calistirilamaz;
        klasik "correlated subquery" ornegidir.
   ===================================================================== */

SELECT
    a.Id                                            AS [HayvanId],
    a.Name                                          AS [Ad],
    t.TurAdi                                        AS [Tur],
    i.IrkAdi                                        AS [Irk],
    a.Age                                           AS [Yas],
    CAST((SELECT AVG(CAST(a2.Age AS decimal(6,2)))
          FROM dbo.Animals AS a2
              INNER JOIN dbo.Irklar AS i2 ON i2.IrkId = a2.IrkId
          WHERE i2.TurId = i.TurId) AS decimal(6,2))
                                                    AS [TurOrtalamaYas],
    a.Age - CAST((SELECT AVG(CAST(a2.Age AS decimal(6,2)))
                  FROM dbo.Animals AS a2
                      INNER JOIN dbo.Irklar AS i2 ON i2.IrkId = a2.IrkId
                  WHERE i2.TurId = i.TurId) AS decimal(6,2))
                                                    AS [OrtalamadanFark],
    a.HealthStatus                                  AS [SaglikDurumu]
FROM dbo.Animals AS a
    INNER JOIN dbo.Irklar AS i ON i.IrkId = a.IrkId
    INNER JOIN dbo.Turler AS t ON t.TurId = i.TurId
WHERE a.Age > (SELECT AVG(CAST(a2.Age AS decimal(6,2)))
               FROM dbo.Animals AS a2
                   INNER JOIN dbo.Irklar AS i2 ON i2.IrkId = a2.IrkId
               WHERE i2.TurId = i.TurId)
ORDER BY t.TurAdi, [OrtalamadanFark] DESC;
