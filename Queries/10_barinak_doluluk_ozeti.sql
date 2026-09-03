/* =====================================================================
   SORGU 10 - Ic ice (nested) agregasyon: kafes -> bolum -> barinak
   ---------------------------------------------------------------------
   Soru: Barinak bazinda genel doluluk nedir? Ilan edilen kapasite ile
         kafeslerin gercek toplam kapasitesi tutuyor mu?

   05 numarali sorgudan farki:
     05 -> GROUPING SETS ile TEK bir gruplamadan farkli detay seviyeleri
           uretiyordu (kafes satiri + barinak ozeti + genel toplam).
     10 -> Gercek anlamda IC ICE AGREGASYON yapiyor: bir agregasyonun
           CIKTISI bir sonraki agregasyonun GIRDISI oluyor.

           KafesDoluluk  : kafes basina 1 satir  (COUNT)
                 |
           BolumOzet     : bolum basina 1 satir  (kafes satirlarinin SUM/AVG'i)
                 |
           BarinakOzet   : barinak basina 1 satir (bolum satirlarinin SUM/AVG'i)

     Bu yapinin onemi: AVG(AVG) ile AVG(ham veri) AYNI SEY DEGILDIR.
     Rapor ikisini birden gosteriyor:
       - DolulukYuzde        : agirlikli oran  = toplam hayvan / toplam kapasite
       - BolumOrtalamasiYuzde: bolum yuzdelerinin duz ortalamasi
     Kucuk bir bolum %100 dolu, buyuk bir bolum %20 doluysa bu iki sayi
     birbirinden belirgin sekilde ayrisir; hangisinin dogru olcu oldugu
     sorulan soruya baglidir.

   Kullanilan teknikler:
     - Zincirleme CTE'ler (bir CTE onceki CTE'nin uzerine kuruluyor)
     - LEFT JOIN + COUNT(sutun): bos kafes/bolum 0 ile temsil edilir
     - JOIN kosuluna CikisTarihi IS NULL: WHERE'e yazilsa LEFT JOIN
       INNER JOIN'e donusur ve bos kafesler kaybolurdu
     - Agregasyonun agregasyonu: SUM(SUM), AVG(AVG), MAX(MAX)
     - Ilan edilen kapasite ile fiili kapasitenin tutarlilik kontrolu
     - Raporun sonunda ayrica bolum detayi ve genel toplam satiri
   ===================================================================== */

WITH KafesDoluluk AS
(
    -- 1. SEVIYE: her kafes icin tek satir
    SELECT
        k.KafesId                 AS KafesId,
        k.BolumId                 AS BolumId,
        k.Kapasite                AS Kapasite,
        COUNT(y.HayvanId)         AS MevcutHayvan     -- bos kafeste 0
    FROM dbo.Kafesler AS k
        LEFT JOIN dbo.KafesYerlesimleri AS y
               ON y.KafesId = k.KafesId
              AND y.CikisTarihi IS NULL              -- <-- JOIN kosulunda
    GROUP BY k.KafesId, k.BolumId, k.Kapasite
),
BolumOzet AS
(
    -- 2. SEVIYE: kafes satirlari bolum bazinda ozetleniyor
    SELECT
        bo.BolumId                          AS BolumId,
        bo.BarinakId                        AS BarinakId,
        bo.Ad                               AS BolumAdi,
        t.TurAdi                            AS Tur,
        COUNT(kd.KafesId)                   AS KafesSayisi,
        SUM(CASE WHEN kd.MevcutHayvan = 0 THEN 1 ELSE 0 END)               AS BosKafes,
        SUM(CASE WHEN kd.MevcutHayvan >= kd.Kapasite THEN 1 ELSE 0 END)    AS DoluKafes,
        SUM(kd.Kapasite)                    AS Kapasite,
        SUM(kd.MevcutHayvan)                AS MevcutHayvan,
        MAX(kd.MevcutHayvan)                AS EnKalabalikKafes,
        -- Bolum ici doluluk yuzdesi (bir sonraki seviyede ORTALAMASI alinacak)
        CAST(100.0 * SUM(kd.MevcutHayvan) / NULLIF(SUM(kd.Kapasite), 0) AS decimal(5,1))
                                            AS BolumDolulukYuzde
    FROM dbo.Bolumler AS bo
        INNER JOIN dbo.Turler AS t  ON t.TurId = bo.TurId
        LEFT  JOIN KafesDoluluk AS kd ON kd.BolumId = bo.BolumId
    GROUP BY bo.BolumId, bo.BarinakId, bo.Ad, t.TurAdi
),
BarinakOzet AS
(
    -- 3. SEVIYE: bolum satirlari barinak bazinda ozetleniyor
    --    Dikkat: burada SUM(SUM(...)) degil, ONCEKI CTE'nin sonuclarinin SUM'i alinir.
    SELECT
        b.BarinakId                         AS BarinakId,
        b.Ad                                AS BarinakAdi,
        b.Sehir                             AS Sehir,
        b.Kapasite                          AS IlanEdilenKapasite,
        COUNT(bz.BolumId)                   AS BolumSayisi,
        ISNULL(SUM(bz.KafesSayisi), 0)      AS KafesSayisi,
        ISNULL(SUM(bz.BosKafes), 0)         AS BosKafes,
        ISNULL(SUM(bz.DoluKafes), 0)        AS DoluKafes,
        ISNULL(SUM(bz.Kapasite), 0)         AS FiiliKapasite,
        ISNULL(SUM(bz.MevcutHayvan), 0)     AS MevcutHayvan,
        MAX(bz.EnKalabalikKafes)            AS EnKalabalikKafes,
        -- AGREGASYONUN AGREGASYONU: bolum yuzdelerinin duz ortalamasi
        CAST(AVG(bz.BolumDolulukYuzde) AS decimal(5,1)) AS BolumOrtalamasiYuzde
    FROM dbo.Barinaklar AS b
        LEFT JOIN BolumOzet AS bz ON bz.BarinakId = b.BarinakId
    GROUP BY b.BarinakId, b.Ad, b.Sehir, b.Kapasite
)
SELECT
    bo.BarinakAdi                           AS [Barinak],
    bo.Sehir                                AS [Sehir],
    bo.BolumSayisi                          AS [Bolum],
    bo.KafesSayisi                          AS [Kafes],
    bo.BosKafes                             AS [BosKafes],
    bo.DoluKafes                            AS [DoluKafes],
    bo.FiiliKapasite                        AS [FiiliKapasite],
    bo.MevcutHayvan                         AS [MevcutHayvan],
    bo.FiiliKapasite - bo.MevcutHayvan      AS [BosYer],

    -- Agirlikli oran: toplam hayvan / toplam kapasite
    CAST(100.0 * bo.MevcutHayvan / NULLIF(bo.FiiliKapasite, 0) AS decimal(5,1))
                                            AS [DolulukYuzde],

    -- Bolum yuzdelerinin duz ortalamasi (yukaridakinden farkli olabilir)
    bo.BolumOrtalamasiYuzde                 AS [BolumOrtalamasiYuzde],

    bo.EnKalabalikKafes                     AS [EnKalabalikKafes],

    -- Tutarlilik kontrolu: Barinaklar.Kapasite ile kafeslerin toplami
    bo.IlanEdilenKapasite                   AS [IlanEdilenKapasite],
    bo.IlanEdilenKapasite - bo.FiiliKapasite AS [Fark],
    CASE
        WHEN bo.FiiliKapasite = 0                          THEN N'Kafes tanimlanmamis'
        WHEN bo.FiiliKapasite > bo.IlanEdilenKapasite      THEN N'UYARI: kafesler ilan edilen kapasiteyi asiyor'
        WHEN bo.FiiliKapasite < bo.IlanEdilenKapasite / 2  THEN N'Kafes kurulumu yarim kalmis'
        ELSE N'Tutarli'
    END                                     AS [KapasiteKontrolu],

    CASE
        WHEN bo.MevcutHayvan = 0                                              THEN N'Bos'
        WHEN bo.MevcutHayvan >= bo.FiiliKapasite                              THEN N'DOLU'
        WHEN 100.0 * bo.MevcutHayvan / NULLIF(bo.FiiliKapasite, 0) >= 80.0    THEN N'Kritik doluluk'
        ELSE N'Uygun'
    END                                     AS [Durum]
FROM BarinakOzet AS bo
ORDER BY [DolulukYuzde] DESC, [Barinak];

-- ---------------------------------------------------------------------
-- DETAY: ayni hiyerarsinin bir alt seviyesi (bolum bazinda)
-- Ust rapordaki barinak satirlarinin hangi bolumlerden olustugu gorulsun.
-- ---------------------------------------------------------------------
WITH KafesDoluluk AS
(
    SELECT k.KafesId, k.BolumId, k.Kapasite, COUNT(y.HayvanId) AS MevcutHayvan
    FROM dbo.Kafesler AS k
        LEFT JOIN dbo.KafesYerlesimleri AS y
               ON y.KafesId = k.KafesId AND y.CikisTarihi IS NULL
    GROUP BY k.KafesId, k.BolumId, k.Kapasite
)
SELECT
    b.Ad                                AS [Barinak],
    bo.Ad                               AS [Bolum],
    t.TurAdi                            AS [Tur],
    COUNT(kd.KafesId)                   AS [Kafes],
    ISNULL(SUM(kd.Kapasite), 0)         AS [Kapasite],
    ISNULL(SUM(kd.MevcutHayvan), 0)     AS [MevcutHayvan],
    CAST(100.0 * SUM(kd.MevcutHayvan) / NULLIF(SUM(kd.Kapasite), 0) AS decimal(5,1))
                                        AS [DolulukYuzde],
    -- Bolumun kendi barinagi icindeki payi (pencere fonksiyonu ile)
    CAST(100.0 * SUM(kd.MevcutHayvan)
         / NULLIF(SUM(SUM(kd.MevcutHayvan)) OVER (PARTITION BY b.BarinakId), 0) AS decimal(5,1))
                                        AS [BarinakIcindekiPayYuzde]
FROM dbo.Barinaklar AS b
    INNER JOIN dbo.Bolumler AS bo ON bo.BarinakId = b.BarinakId
    INNER JOIN dbo.Turler   AS t  ON t.TurId      = bo.TurId
    LEFT  JOIN KafesDoluluk AS kd ON kd.BolumId   = bo.BolumId
GROUP BY b.BarinakId, b.Ad, bo.BolumId, bo.Ad, t.TurAdi
ORDER BY [Barinak], [DolulukYuzde] DESC, [Bolum];
