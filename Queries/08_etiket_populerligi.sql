/* =====================================================================
   SORGU 8 - M:N tablo uzerinde GROUP BY + HAVING
   ---------------------------------------------------------------------
   Soru: Hangi etiketler en az 2 hayvanda kullaniliyor? Bu etiketler
         hangi turlerde yogunlasiyor ve sahiplendirilme oranlari nedir?

   Kullanilan teknikler:
     - M:N iliskinin uc tablosu birden: Etiketler -> HayvanEtiketleri -> Animals
       (ara tablo olmadan bu soru cevaplanamaz)
     - GROUP BY + HAVING ayrimi:
         WHERE  -> gruplama ONCESI tek tek SATIRLARI eler
         HAVING -> gruplama SONRASI GRUPLARI eler (burada: >= 2 hayvan)
       "En az 2 hayvanda kullanilan" kosulu bir GRUP kosulu oldugu icin
       WHERE'e yazilamaz; HAVING zorunludur.
     - COUNT(DISTINCT ...) : ayni hayvan birden fazla satirla gelirse bile
       tek sayilir (ara tablonun bilesik PK'si zaten bunu garantiler, ancak
       JOIN'lerden sonra guvenli olmak icin DISTINCT kullaniliyor).
     - Kosullu agregasyon: SUM(CASE WHEN ... THEN 1 ELSE 0 END) ile ayni
       gruplamadan birden fazla sayac uretiliyor.
     - STRING_AGG + DISTINCT turetilmis tablo: etiketin gectigi turler tek
       hucrede, tekrarsiz olarak birlestiriliyor.
     - dbo.fn_HayvanKalisGunu ile etiket basina ortalama kalis suresi.
     - Karsilastirma icin, HAVING kosulunu SAGLAMAYAN etiketler de raporun
       sonunda ayri bir sonuc kumesi olarak listeleniyor (nadir etiketler).
   ===================================================================== */

-- ---------------------------------------------------------------------
-- 1) POPULER ETIKETLER: en az 2 hayvanda kullanilanlar
-- ---------------------------------------------------------------------
SELECT
    e.Ad                                        AS [Etiket],
    COUNT(DISTINCT he.HayvanId)                 AS [HayvanSayisi],

    -- Kosullu agregasyon: ayni gruptan birden fazla olcut
    SUM(CASE WHEN a.AdoptionStatus = N'Sahiplendirildi' THEN 1 ELSE 0 END)
                                                AS [Sahiplendirilen],
    SUM(CASE WHEN a.AdoptionStatus = N'Sahiplendirilebilir' THEN 1 ELSE 0 END)
                                                AS [Sahiplendirilebilir],
    SUM(CASE WHEN a.HealthStatus = N'Kritik' THEN 1 ELSE 0 END)
                                                AS [Kritik],

    CAST(100.0 * SUM(CASE WHEN a.AdoptionStatus = N'Sahiplendirildi' THEN 1 ELSE 0 END)
         / NULLIF(COUNT(DISTINCT he.HayvanId), 0) AS decimal(5,1))
                                                AS [SahiplendirilmeOraniYuzde],

    CAST(AVG(dbo.fn_HayvanKalisGunu(a.Id) * 1.0) AS decimal(7,1))
                                                AS [OrtKalisGunu],

    -- Etiketin gectigi turler tek hucrede.
    -- STRING_AGG DISTINCT kabul etmedigi icin once tekilleyen bir turetilmis
    -- tablo (derived table) kuruluyor; e.EtiketId'ye bagli oldugu icin bu
    -- alt sorgu correlated'dir ve GROUP BY listesinde oldugundan gecerlidir.
    (SELECT STRING_AGG(x.TurAdi, N', ') WITHIN GROUP (ORDER BY x.TurAdi)
     FROM (SELECT DISTINCT t2.TurAdi
           FROM dbo.HayvanEtiketleri AS he2
               INNER JOIN dbo.Animals AS a2 ON a2.Id    = he2.HayvanId
               INNER JOIN dbo.Irklar  AS i2 ON i2.IrkId = a2.IrkId
               INNER JOIN dbo.Turler  AS t2 ON t2.TurId = i2.TurId
           WHERE he2.EtiketId = e.EtiketId) AS x)
                                                AS [Turler],

    CASE
        WHEN COUNT(DISTINCT he.HayvanId) >= 6 THEN N'Cok yaygin'
        WHEN COUNT(DISTINCT he.HayvanId) >= 4 THEN N'Yaygin'
        ELSE N'Orta'
    END                                         AS [Yayginlik]
FROM dbo.Etiketler AS e
    INNER JOIN dbo.HayvanEtiketleri AS he ON he.EtiketId = e.EtiketId
    INNER JOIN dbo.Animals          AS a  ON a.Id        = he.HayvanId
    INNER JOIN dbo.Irklar           AS i  ON i.IrkId     = a.IrkId
    INNER JOIN dbo.Turler           AS t  ON t.TurId     = i.TurId
GROUP BY e.EtiketId, e.Ad
HAVING COUNT(DISTINCT he.HayvanId) >= 2      -- <-- GRUP kosulu: WHERE'e yazilamaz
ORDER BY [HayvanSayisi] DESC, [Etiket];

-- ---------------------------------------------------------------------
-- 2) KARSILASTIRMA: HAVING kosulunu saglamayan etiketler
--    (hic kullanilmayanlar dahil -> LEFT JOIN + COUNT(sutun))
--
--    Mevcut veride bu sorgu BOS DONER; bu bir hata degil, birinci sorgunun
--    tamamlayicisidir: 8 etiketin tamami en az 2 hayvanda kullanildigi icin
--    HAVING kosulunun disinda kalan etiket yoktur. Iki sorgunun satir
--    sayilari toplami her zaman toplam etiket sayisina esittir.
-- ---------------------------------------------------------------------
SELECT
    e.Ad                        AS [NadirVeyaKullanilmayanEtiket],
    COUNT(he.HayvanId)          AS [HayvanSayisi],   -- COUNT(*) degil: bos etikette 0 doner
    CASE WHEN COUNT(he.HayvanId) = 0 THEN N'Hic kullanilmamis'
         ELSE N'Tek hayvanda kullanilmis'
    END                         AS [Durum]
FROM dbo.Etiketler AS e
    LEFT JOIN dbo.HayvanEtiketleri AS he ON he.EtiketId = e.EtiketId
GROUP BY e.EtiketId, e.Ad
HAVING COUNT(DISTINCT he.HayvanId) < 2
ORDER BY [HayvanSayisi] DESC, [NadirVeyaKullanilmayanEtiket];
