/* =====================================================================
   SORGU 5 - LEFT JOIN + COUNT (bos kafesler dahil)
   ---------------------------------------------------------------------
   Soru: Kafeslerin doluluk orani nedir? Bos kafesler de listelensin.

   Kullanilan teknikler:
     - LEFT JOIN + COUNT(y.HayvanId): COUNT(*) yerine SUTUN sayilir, boylece
       eslesme olmayan (bos) kafeslerde 0 doner. COUNT(*) 1 dondururdu.
     - JOIN kosuluna CikisTarihi IS NULL eklendi: filtre WHERE'e yazilsaydi
       LEFT JOIN'i INNER JOIN'e cevirir ve bos kafesler kaybolurdu.
     - Doluluk sayimi ONCE kafes basina CTE icinde yapiliyor. Aksi halde
       LEFT JOIN her yerlesim satiri icin kafes satirini cogaltir ve
       ust seviyedeki SUM(Kapasite) mukerrer toplar (fan-out hatasi).
     - CASE WHEN ile doluluk durumu etiketleniyor
     - GROUPING SETS ile kafes detayi + barinak ozeti + genel toplam
   ===================================================================== */

WITH KafesDoluluk AS
(
    SELECT
        b.Ad        AS Barinak,
        b.Sehir     AS Sehir,
        bo.Ad       AS Bolum,
        k.KafesNo   AS KafesNo,
        k.Kapasite  AS Kapasite,
        COUNT(y.HayvanId) AS MevcutHayvan   -- bos kafeste 0 doner
    FROM dbo.Kafesler AS k
        INNER JOIN dbo.Bolumler   AS bo ON bo.BolumId  = k.BolumId
        INNER JOIN dbo.Barinaklar AS b  ON b.BarinakId = bo.BarinakId
        LEFT  JOIN dbo.KafesYerlesimleri AS y
               ON y.KafesId = k.KafesId
              AND y.CikisTarihi IS NULL     -- <-- JOIN kosulunda, WHERE'de degil
    GROUP BY b.Ad, b.Sehir, bo.Ad, k.KafesNo, k.Kapasite
)
SELECT
    ISNULL(kd.Barinak, N'*** TUM BARINAKLAR ***')   AS [Barinak],
    ISNULL(kd.Bolum,   N'-- toplam --')             AS [Bolum],
    ISNULL(kd.KafesNo, N'')                         AS [KafesNo],
    SUM(kd.Kapasite)                                AS [Kapasite],
    SUM(kd.MevcutHayvan)                            AS [MevcutHayvan],
    SUM(kd.Kapasite) - SUM(kd.MevcutHayvan)         AS [BosYer],
    CAST(100.0 * SUM(kd.MevcutHayvan) / NULLIF(SUM(kd.Kapasite), 0) AS decimal(5,1))
                                                    AS [DolulukYuzde],
    CASE
        WHEN SUM(kd.MevcutHayvan) = 0                   THEN N'Bos'
        WHEN SUM(kd.MevcutHayvan) >= SUM(kd.Kapasite)   THEN N'DOLU'
        ELSE N'Kismen dolu'
    END                                             AS [Durum]
FROM KafesDoluluk AS kd
GROUP BY GROUPING SETS
(
    (kd.Barinak, kd.Bolum, kd.KafesNo),   -- kafes detayi
    (kd.Barinak),                         -- barinak ozeti
    ()                                    -- genel toplam
)
ORDER BY GROUPING(kd.Barinak), kd.Barinak, GROUPING(kd.Bolum), kd.Bolum, kd.KafesNo;
