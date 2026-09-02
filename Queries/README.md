# Queries/

Ileri Veri Tabani Sistemleri odevi icin hazirlanan analiz sorgulari.
Her dosya tek bir sorgu senaryosunu ve kullandigi teknikleri aciklar.

| Dosya | Senaryo | Teknik |
|---|---|---|
| `01_tur_irk_ortalama_kalis.sql` | Tur/irk bazinda ortalama kalis suresi (>= 3 hayvanli gruplar) | 3 tablolu JOIN + GROUP BY + HAVING + kosullu agregasyon |
| `02_kendi_turunun_ustunde_yas.sql` | Kendi turunun ortalama yasindan buyuk hayvanlar | Correlated subquery (WHERE ve SELECT icinde) |
| `03_zorunlu_asisi_olmayanlar.sql` | Zorunlu asisi eksik hayvanlar | NOT EXISTS anti-join + VALUES tablo yapicisi + CTE |
| `04_tur_icinde_bekleme_siralamasi.sql` | Her tur icinde en uzun bekleyen ilk 3 hayvan | ROW_NUMBER / RANK / AVG OVER PARTITION BY |
| `05_kafes_doluluk_orani.sql` | Kafes doluluk orani (bos kafesler dahil) | LEFT JOIN + COUNT(sutun) + GROUPING SETS + CASE |
| `06_veteriner_performans_analizi.sql` | Veteriner basina tedavi/maliyet/sahiplendirme orani | Ic ice skaler alt sorgular + IN (SELECT) + CASE WHEN |
| `07_indeks_performans_demo.sql` | Ayni sorgunun indekssiz/indeksli karsilastirmasi | 300k satirlik test tablosu, Table Scan -> Index Seek |

## Calistirma

```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -i 01_tur_irk_ortalama_kalis.sql
```

`-I` bayragi onemli: `QUOTED_IDENTIFIER ON` yapar. Animals ve AdoptionRequests
tablolarinda filtered index bulundugu icin bu tablolara yazan islemler bu ayar
olmadan `Msg 1934` hatasi verir.

## Execution plan yakalama

`plans/` klasorunde her sorgu icin iki cikti vardir:

* `NN_...__plan.txt`  - `SET SHOWPLAN_TEXT ON` ile operator agaci (tahmini plan)
* `NN_...__io.txt`    - `SET STATISTICS IO/TIME ON` ile gercek okuma ve sure

Yeniden uretmek icin:

```sql
SET SHOWPLAN_TEXT ON;
GO
-- sorgu buraya
GO
SET SHOWPLAN_TEXT OFF;
GO
```
