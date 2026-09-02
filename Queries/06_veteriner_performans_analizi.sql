/* =====================================================================
   SORGU 6 - Ic ice (nested) alt sorgular + CASE WHEN
   ---------------------------------------------------------------------
   Soru: Veteriner basina toplam tedavi sayisi, ortalama/toplam maliyet ve
         tedavi ettigi hayvanlarin sonrasinda sahiplendirilme orani nedir?

   Kullanilan teknikler:
     - SELECT listesinde skaler alt sorgular (her biri dis sorgudaki
       v.KisiId'ye bagimli -> correlated)
     - Ic ice alt sorgu: IN (SELECT ...) ile veterinerin tedavi ettigi
       hayvan kumesi belirlenip o kume uzerinde sayim yapiliyor
     - CASE WHEN ile hem sifira bolme korumasi hem performans etiketi
     - "Sonrasinda sahiplendirilme": SahiplendirilmeTarihi tedavinin
       baslangicindan SONRA olmali (nedensellik sirasi korunuyor)
   ===================================================================== */

SELECT
    ki.AdSoyad                                      AS [Veteriner],
    v.Uzmanlik                                      AS [Uzmanlik],
    p.Pozisyon                                      AS [Pozisyon],

    (SELECT COUNT(*)
     FROM dbo.Tedaviler AS t
     WHERE t.VeterinerId = v.KisiId)                AS [ToplamTedavi],

    (SELECT COUNT(DISTINCT t.HayvanId)
     FROM dbo.Tedaviler AS t
     WHERE t.VeterinerId = v.KisiId)                AS [TedaviEdilenHayvan],

    (SELECT COUNT(*)
     FROM dbo.Tedaviler AS t
     WHERE t.VeterinerId = v.KisiId
       AND t.BitisTarihi IS NULL)                   AS [DevamEdenTedavi],

    ISNULL((SELECT CAST(AVG(t.Maliyet) AS decimal(10,2))
            FROM dbo.Tedaviler AS t
            WHERE t.VeterinerId = v.KisiId), 0)     AS [OrtalamaMaliyet],

    ISNULL((SELECT SUM(t.Maliyet)
            FROM dbo.Tedaviler AS t
            WHERE t.VeterinerId = v.KisiId), 0)     AS [ToplamMaliyet],

    (SELECT COUNT(*)
     FROM dbo.AsiKayitlari AS k
     WHERE k.VeterinerId = v.KisiId)                AS [YaptigiAsi],

    -- Ic ice alt sorgu: once veterinerin tedavi ettigi hayvan kumesi,
    -- sonra bu kume icinde tedavi sonrasi sahiplendirilenlerin sayisi
    (SELECT COUNT(*)
     FROM dbo.Animals AS a
     WHERE a.Id IN (SELECT t.HayvanId
                    FROM dbo.Tedaviler AS t
                    WHERE t.VeterinerId = v.KisiId
                      AND a.SahiplendirilmeTarihi >= t.BaslangicTarihi)
       AND a.SahiplendirilmeTarihi IS NOT NULL)     AS [SonrasindaSahiplendirilen],

    CASE
        WHEN (SELECT COUNT(DISTINCT t.HayvanId)
              FROM dbo.Tedaviler AS t
              WHERE t.VeterinerId = v.KisiId) = 0 THEN NULL
        ELSE CAST(100.0 *
             (SELECT COUNT(*)
              FROM dbo.Animals AS a
              WHERE a.Id IN (SELECT t.HayvanId
                             FROM dbo.Tedaviler AS t
                             WHERE t.VeterinerId = v.KisiId
                               AND a.SahiplendirilmeTarihi >= t.BaslangicTarihi)
                AND a.SahiplendirilmeTarihi IS NOT NULL)
             /
             (SELECT COUNT(DISTINCT t.HayvanId)
              FROM dbo.Tedaviler AS t
              WHERE t.VeterinerId = v.KisiId) AS decimal(5,1))
    END                                             AS [SahiplendirilmeOraniYuzde],

    CASE
        WHEN (SELECT COUNT(*) FROM dbo.Tedaviler AS t WHERE t.VeterinerId = v.KisiId) >= 6
            THEN N'Yuksek is yuku'
        WHEN (SELECT COUNT(*) FROM dbo.Tedaviler AS t WHERE t.VeterinerId = v.KisiId) >= 3
            THEN N'Orta is yuku'
        ELSE N'Dusuk is yuku'
    END                                             AS [IsYukuKategorisi]
FROM dbo.Veterinerler AS v
    INNER JOIN dbo.Personeller AS p ON p.KisiId = v.KisiId
    INNER JOIN dbo.Kisiler     AS ki ON ki.KisiId = v.KisiId
ORDER BY [ToplamTedavi] DESC, [ToplamMaliyet] DESC;
