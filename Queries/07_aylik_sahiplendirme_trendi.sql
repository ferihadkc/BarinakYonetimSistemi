/* =====================================================================
   SORGU 7 - Tarih parcasina gore gruplama + takvim CTE'si + LAG
   ---------------------------------------------------------------------
   Soru: Sahiplendirmeler aydan aya nasil seyrediyor? Hangi ay artis,
         hangi ay dusus var ve kumulatif toplam nereye geldi?

   Kullanilan teknikler:
     - GROUP BY tarih parcasi: YEAR() / MONTH() yerine
       DATEFROMPARTS(YEAR(...), MONTH(...), 1) ile ayin ILK GUNU uretiliyor.
       Boylece hem gruplama hem siralama tek sutunla dogru yapiliyor
       (metin olarak '2026-1' < '2026-10' hatasina dusulmuyor).
     - OZYINELEMELI (recursive) CTE ile takvim uretimi: hic sahiplendirme
       yapilmayan aylar da raporda 0 olarak gorunsun diye once tum aylar
       uretilip veriye LEFT JOIN ediliyor. Sadece GROUP BY yapilsaydi bos
       aylar satir olarak hic cikmaz, trend yaniltici gorunurdu.
     - Pencere (window) fonksiyonlari:
         LAG(...)          -> onceki ayin degeri (ay bazinda degisim)
         SUM(...) OVER     -> kumulatif (running) toplam
         AVG(...) OVER     -> 3 aylik hareketli ortalama (ROWS BETWEEN)
     - dbo.fn_HayvanKalisGunu fonksiyonu: o ay sahiplendirilen hayvanlarin
       barinakta ortalama kac gun kaldigi. Kalis suresi kurali tek yerde
       tanimli oldugu icin burada tekrar yazilmiyor.
     - NULLIF ile sifira bolme korumasi.

   Not: OPTION (MAXRECURSION 0) takvim CTE'sinin varsayilan 100 adim
   sinirina takilmamasi icin verildi.
   ===================================================================== */

WITH Sinirlar AS
(
    -- Raporun kapsayacagi ilk ve son ay
    SELECT
        DATEFROMPARTS(YEAR(MIN(a.SahiplendirilmeTarihi)), MONTH(MIN(a.SahiplendirilmeTarihi)), 1) AS IlkAy,
        DATEFROMPARTS(YEAR(MAX(a.SahiplendirilmeTarihi)), MONTH(MAX(a.SahiplendirilmeTarihi)), 1) AS SonAy
    FROM dbo.Animals AS a
    WHERE a.SahiplendirilmeTarihi IS NOT NULL
),
Takvim AS
(
    -- Ozyinelemeli CTE: ilk aydan son aya kadar tum aylar
    SELECT IlkAy AS Ay, SonAy FROM Sinirlar
    UNION ALL
    SELECT DATEADD(MONTH, 1, t.Ay), t.SonAy
    FROM Takvim AS t
    WHERE t.Ay < t.SonAy
),
AylikVeri AS
(
    -- Asil gruplama: sahiplendirilme tarihinin ay parcasina gore
    SELECT
        DATEFROMPARTS(YEAR(a.SahiplendirilmeTarihi), MONTH(a.SahiplendirilmeTarihi), 1) AS Ay,
        COUNT(*)                                        AS Sahiplendirilen,
        AVG(dbo.fn_HayvanKalisGunu(a.Id) * 1.0)         AS OrtKalisGunu,
        SUM(CASE WHEN t.TurAdi = N'Kedi'  THEN 1 ELSE 0 END) AS Kedi,
        SUM(CASE WHEN t.TurAdi = N'Köpek' THEN 1 ELSE 0 END) AS Kopek,
        SUM(CASE WHEN t.TurAdi NOT IN (N'Kedi', N'Köpek') THEN 1 ELSE 0 END) AS Diger
    FROM dbo.Animals AS a
        INNER JOIN dbo.Irklar AS i ON i.IrkId = a.IrkId
        INNER JOIN dbo.Turler AS t ON t.TurId = i.TurId
    WHERE a.SahiplendirilmeTarihi IS NOT NULL
    GROUP BY DATEFROMPARTS(YEAR(a.SahiplendirilmeTarihi), MONTH(a.SahiplendirilmeTarihi), 1)
),
Birlestirilmis AS
(
    -- Bos aylar da 0 ile temsil edilsin diye takvime LEFT JOIN
    SELECT
        tk.Ay                              AS Ay,
        ISNULL(av.Sahiplendirilen, 0)      AS Sahiplendirilen,
        av.OrtKalisGunu                    AS OrtKalisGunu,
        ISNULL(av.Kedi,  0)                AS Kedi,
        ISNULL(av.Kopek, 0)                AS Kopek,
        ISNULL(av.Diger, 0)                AS Diger
    FROM Takvim AS tk
        LEFT JOIN AylikVeri AS av ON av.Ay = tk.Ay
)
SELECT
    FORMAT(b.Ay, 'yyyy-MM')                             AS [Ay],
    DATENAME(MONTH, b.Ay) + N' ' + CAST(YEAR(b.Ay) AS nvarchar(4))
                                                        AS [AyAdi],
    b.Sahiplendirilen                                   AS [Sahiplendirilen],
    b.Kedi                                              AS [Kedi],
    b.Kopek                                             AS [Kopek],
    b.Diger                                             AS [Diger],
    CAST(b.OrtKalisGunu AS decimal(7,1))                AS [OrtKalisGunu],

    -- Kumulatif toplam: rapor basindan o aya kadar
    SUM(b.Sahiplendirilen) OVER (ORDER BY b.Ay
                                 ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW)
                                                        AS [KumulatifToplam],

    -- Onceki ay ve degisim
    LAG(b.Sahiplendirilen) OVER (ORDER BY b.Ay)         AS [OncekiAy],
    b.Sahiplendirilen - LAG(b.Sahiplendirilen) OVER (ORDER BY b.Ay)
                                                        AS [Degisim],
    CASE
        WHEN LAG(b.Sahiplendirilen) OVER (ORDER BY b.Ay) IS NULL THEN NULL
        ELSE CAST(100.0 * (b.Sahiplendirilen - LAG(b.Sahiplendirilen) OVER (ORDER BY b.Ay))
                  / NULLIF(LAG(b.Sahiplendirilen) OVER (ORDER BY b.Ay), 0) AS decimal(7,1))
    END                                                 AS [DegisimYuzde],

    -- 3 aylik hareketli ortalama (mevsimsel dalgalanmayi yumusatir)
    CAST(AVG(b.Sahiplendirilen * 1.0) OVER (ORDER BY b.Ay
                                            ROWS BETWEEN 2 PRECEDING AND CURRENT ROW)
         AS decimal(7,2))                               AS [HareketliOrt3Ay],

    CASE
        WHEN LAG(b.Sahiplendirilen) OVER (ORDER BY b.Ay) IS NULL THEN N'ilk ay'
        WHEN b.Sahiplendirilen = 0 THEN N'Hic sahiplendirme yok'
        WHEN b.Sahiplendirilen > LAG(b.Sahiplendirilen) OVER (ORDER BY b.Ay) THEN N'Artis'
        WHEN b.Sahiplendirilen < LAG(b.Sahiplendirilen) OVER (ORDER BY b.Ay) THEN N'Dusus'
        ELSE N'Sabit'
    END                                                 AS [Trend]
FROM Birlestirilmis AS b
ORDER BY b.Ay
OPTION (MAXRECURSION 0);
