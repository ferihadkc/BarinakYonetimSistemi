/* =====================================================================
   SORGU 1 - Coklu JOIN + GROUP BY + HAVING
   ---------------------------------------------------------------------
   Soru: Tur/irk bazinda ortalama barinakta kalis suresi en yuksek olan
         gruplar hangileri? (yalnizca en az 3 hayvani olan gruplar)

   Kullanilan teknikler:
     - 3 tablolu INNER JOIN zinciri (Animals -> Irklar -> Turler)
     - GROUP BY ile tur+irk kirilimi
     - HAVING ile grup seviyesinde filtre (WHERE ile yapilamaz)
     - Kosullu agregasyon: SUM(CASE WHEN ... THEN 1 ELSE 0 END)
     - Hala barinakta olan hayvanlar icin kalis suresi bugune kadar sayilir
   ===================================================================== */

SELECT
    t.TurAdi                                        AS [Tur],
    i.IrkAdi                                        AS [Irk],
    COUNT(*)                                        AS [HayvanSayisi],
    AVG(DATEDIFF(DAY, a.BarinagaGirisTarihi,
        ISNULL(a.SahiplendirilmeTarihi, CAST(GETDATE() AS date))))
                                                    AS [OrtalamaKalisGun],
    MAX(DATEDIFF(DAY, a.BarinagaGirisTarihi,
        ISNULL(a.SahiplendirilmeTarihi, CAST(GETDATE() AS date))))
                                                    AS [EnUzunKalisGun],
    SUM(CASE WHEN a.AdoptionStatus = N'Sahiplendirildi' THEN 1 ELSE 0 END)
                                                    AS [Sahiplendirilen],
    SUM(CASE WHEN a.HealthStatus IN (N'Kritik', N'Tedavi Altında') THEN 1 ELSE 0 END)
                                                    AS [TedaviGerektiren]
FROM dbo.Animals AS a
    INNER JOIN dbo.Irklar AS i ON i.IrkId = a.IrkId
    INNER JOIN dbo.Turler AS t ON t.TurId = i.TurId
GROUP BY t.TurAdi, i.IrkAdi
HAVING COUNT(*) >= 3
ORDER BY [OrtalamaKalisGun] DESC;
