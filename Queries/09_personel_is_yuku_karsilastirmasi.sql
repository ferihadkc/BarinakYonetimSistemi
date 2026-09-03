/* =====================================================================
   SORGU 9 - Coklu JOIN + fan-out'tan kacinma + pencere fonksiyonlari
   ---------------------------------------------------------------------
   Soru: Barinaktaki her personelin is yuku nedir? Kim kac asi, kac tedavi
         yapmis; toplam is yukunun yuzde kaci kime dusuyor?

   06 numarali sorgudan farki:
     06 -> yalnizca veterinerleri, SELECT icindeki skaler alt sorgularla
           inceliyordu.
     09 -> TUM personeli (veteriner olmayanlar dahil) kapsiyor ve sayimlari
           alt sorguyla degil JOIN ile yapiyor. Bu, "coklu JOIN" senaryosunun
           en klasik tuzagini gorunur kiliyor:

   FAN-OUT (kartezyen cogalma) TUZAGI:
     Personeller ile AsiKayitlari ve Tedaviler DOGRUDAN join edilseydi
     her asi satiri her tedavi satiriyla eslesir, sonuc satir sayisi
     (asi x tedavi) kadar cogalirdi. Ornegin 35 asi ve 6 tedavisi olan bir
     veteriner icin COUNT(asi) = 210 cikardi. Bu yuzden her 1:N tablo ONCE
     kendi icinde CTE'de ozetlenip (bir satira indirgenip) sonra LEFT JOIN
     ediliyor. Dogrulama icin sorgunun sonunda hatali (naif) surumun
     urettigi sisirilmis sayilar da gosteriliyor.

   Kullanilan teknikler:
     - Uc seviyeli TPT kalitimi uzerinde JOIN:
       Kisiler -> Personeller -> Veterinerler (LEFT JOIN: veteriner olmayan
       personel de listede kalsin)
     - On-agregasyon CTE'leri (AsiOzet, TedaviOzet) ile fan-out engelleme
     - LEFT JOIN + ISNULL: hic islem yapmamis personel 0 ile gorunur
     - RANK() OVER (ORDER BY ...) ile is yuku siralamasi
     - SUM(...) OVER () ile toplam is yukune gore yuzde pay
     - NTILE / CASE yerine acik esiklerle is yuku kategorisi
   ===================================================================== */

WITH AsiOzet AS
(
    -- Her veteriner icin TEK satir: asi sayaclari
    SELECT
        k.VeterinerId                                   AS PersonelId,
        COUNT(*)                                        AS AsiSayisi,
        COUNT(DISTINCT k.HayvanId)                      AS AsiYapilanHayvan,
        MIN(k.Tarih)                                    AS IlkAsi,
        MAX(k.Tarih)                                    AS SonAsi
    FROM dbo.AsiKayitlari AS k
    GROUP BY k.VeterinerId
),
TedaviOzet AS
(
    -- Her veteriner icin TEK satir: tedavi sayaclari
    SELECT
        t.VeterinerId                                   AS PersonelId,
        COUNT(*)                                        AS TedaviSayisi,
        COUNT(DISTINCT t.HayvanId)                      AS TedaviEdilenHayvan,
        SUM(CASE WHEN t.BitisTarihi IS NULL THEN 1 ELSE 0 END) AS DevamEdenTedavi,
        SUM(t.Maliyet)                                  AS ToplamMaliyet,
        AVG(t.Maliyet)                                  AS OrtMaliyet
    FROM dbo.Tedaviler AS t
    GROUP BY t.VeterinerId
),
IsYuku AS
(
    SELECT
        ki.KisiId                                       AS PersonelId,
        ki.AdSoyad                                      AS AdSoyad,
        p.Pozisyon                                      AS Pozisyon,
        CASE WHEN v.KisiId IS NULL THEN N'Personel' ELSE N'Veteriner' END AS PersonelTipi,
        ISNULL(v.Uzmanlik, N'-')                        AS Uzmanlik,
        ISNULL(ao.AsiSayisi, 0)                         AS AsiSayisi,
        ISNULL(ao.AsiYapilanHayvan, 0)                  AS AsiYapilanHayvan,
        ISNULL(tzo.TedaviSayisi, 0)                     AS TedaviSayisi,
        ISNULL(tzo.TedaviEdilenHayvan, 0)               AS TedaviEdilenHayvan,
        ISNULL(tzo.DevamEdenTedavi, 0)                  AS DevamEdenTedavi,
        ISNULL(tzo.ToplamMaliyet, 0)                    AS ToplamMaliyet,
        ISNULL(ao.AsiSayisi, 0) + ISNULL(tzo.TedaviSayisi, 0) AS ToplamIslem,
        ao.SonAsi                                       AS SonAsi
    FROM dbo.Kisiler AS ki
        INNER JOIN dbo.Personeller  AS p   ON p.KisiId   = ki.KisiId
        LEFT  JOIN dbo.Veterinerler AS v   ON v.KisiId   = p.KisiId
        LEFT  JOIN AsiOzet          AS ao  ON ao.PersonelId  = p.KisiId
        LEFT  JOIN TedaviOzet       AS tzo ON tzo.PersonelId = p.KisiId
)
SELECT
    iy.AdSoyad                                          AS [Personel],
    iy.Pozisyon                                         AS [Pozisyon],
    iy.PersonelTipi                                     AS [Tip],
    iy.Uzmanlik                                         AS [Uzmanlik],
    iy.AsiSayisi                                        AS [Asi],
    iy.AsiYapilanHayvan                                 AS [AsiYapilanHayvan],
    iy.TedaviSayisi                                     AS [Tedavi],
    iy.TedaviEdilenHayvan                               AS [TedaviEdilenHayvan],
    iy.DevamEdenTedavi                                  AS [DevamEden],
    iy.ToplamIslem                                      AS [ToplamIslem],
    CAST(iy.ToplamMaliyet AS decimal(12,2))             AS [ToplamMaliyet],

    -- Toplam is yukunun yuzde kaci bu kisiye dusuyor
    CAST(100.0 * iy.ToplamIslem / NULLIF(SUM(iy.ToplamIslem) OVER (), 0) AS decimal(5,1))
                                                        AS [IsYukuPayiYuzde],

    RANK() OVER (ORDER BY iy.ToplamIslem DESC)          AS [Sira],

    -- Veterinerler kendi icinde ayrica siralaniyor
    CASE WHEN iy.PersonelTipi = N'Veteriner'
         THEN RANK() OVER (PARTITION BY iy.PersonelTipi ORDER BY iy.ToplamIslem DESC)
    END                                                 AS [VeterinerSirasi],

    CASE
        WHEN iy.ToplamIslem = 0  THEN N'Klinik islem yapmiyor'
        WHEN iy.ToplamIslem >= 40 THEN N'Yuksek is yuku'
        WHEN iy.ToplamIslem >= 30 THEN N'Orta is yuku'
        ELSE N'Dusuk is yuku'
    END                                                 AS [Kategori],

    CAST(iy.SonAsi AS date)                             AS [SonAsiTarihi]
FROM IsYuku AS iy
ORDER BY iy.ToplamIslem DESC, iy.AdSoyad;

-- ---------------------------------------------------------------------
-- FAN-OUT KANITI
-- Ayni soru "naif" bicimde, on-agregasyon YAPILMADAN sorulursa asi ve
-- tedavi satirlari birbiriyle carpilir ve sayilar sisar. Asagidaki sonuc
-- kumesi yukaridakiyle karsilastirilinca farkin buyuklugu gorulur.
-- (Bu sorgu YANLIS sonucu bilerek uretiyor; yalnizca gosterim amaclidir.)
-- ---------------------------------------------------------------------
SELECT
    ki.AdSoyad                          AS [Personel],
    COUNT(*)                            AS [SisirilmisSatirSayisi],
    -- Dogru sayilar ancak DISTINCT ile geri kazanilabilir. AsiKayitlari'nin
    -- birincil anahtari bilesik oldugu icin (HayvanId, DozNo) tek metne
    -- birlestiriliyor; TedaviId ise tek sutunlu oldugu icin dogrudan sayiliyor.
    COUNT(DISTINCT CONCAT(k.HayvanId, N'-', k.DozNo)) AS [GercekAsiSayisi_DISTINCT_ile],
    COUNT(DISTINCT t.TedaviId)                        AS [GercekTedaviSayisi_DISTINCT_ile]
FROM dbo.Kisiler AS ki
    INNER JOIN dbo.Veterinerler  AS v ON v.KisiId      = ki.KisiId
    INNER JOIN dbo.AsiKayitlari  AS k ON k.VeterinerId = v.KisiId
    INNER JOIN dbo.Tedaviler     AS t ON t.VeterinerId = v.KisiId   -- <-- fan-out burada
GROUP BY ki.KisiId, ki.AdSoyad
ORDER BY [SisirilmisSatirSayisi] DESC;
