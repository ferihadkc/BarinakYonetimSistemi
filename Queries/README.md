# Queries/

Ileri Veri Tabani Sistemleri odevi icin hazirlanan analiz sorgulari ve
veritabani nesnesi demolari. Her dosya tek bir senaryoyu ve kullandigi
teknikleri kendi basliginda aciklar.

## 10 karmasik sorgu

| Dosya | Senaryo | Teknik |
|---|---|---|
| `01_tur_irk_ortalama_kalis.sql` | Tur/irk bazinda ortalama kalis suresi (>= 3 hayvanli gruplar) | 3 tablolu JOIN + GROUP BY + HAVING + kosullu agregasyon |
| `02_kendi_turunun_ustunde_yas.sql` | Kendi turunun ortalama yasindan buyuk hayvanlar | Correlated subquery (WHERE ve SELECT icinde) |
| `03_zorunlu_asisi_olmayanlar.sql` | Zorunlu asisi eksik hayvanlar | NOT EXISTS anti-join + VALUES tablo yapicisi + CTE |
| `04_tur_icinde_bekleme_siralamasi.sql` | Her tur icinde en uzun bekleyen ilk 3 hayvan | ROW_NUMBER / RANK / AVG OVER PARTITION BY |
| `05_kafes_doluluk_orani.sql` | Kafes doluluk orani (bos kafesler dahil) | LEFT JOIN + COUNT(sutun) + GROUPING SETS + CASE |
| `06_veteriner_performans_analizi.sql` | Veteriner basina tedavi/maliyet/sahiplendirme orani | Ic ice skaler alt sorgular + IN (SELECT) + CASE WHEN |
| `07_aylik_sahiplendirme_trendi.sql` | Aylik sahiplendirme trendi (bos aylar dahil) | GROUP BY tarih parcasi + ozyinelemeli takvim CTE + LAG / SUM OVER / hareketli ortalama |
| `08_etiket_populerligi.sql` | En az 2 hayvanda kullanilan etiketler | M:N uzerinde GROUP BY + HAVING + COUNT(DISTINCT) + STRING_AGG |
| `09_personel_is_yuku_karsilastirmasi.sql` | Personel/veteriner is yuku (asi + tedavi) | Coklu JOIN + on-agregasyon CTE ile fan-out engelleme + RANK / SUM OVER |
| `10_barinak_doluluk_ozeti.sql` | Barinak bazinda doluluk (kafes -> bolum -> barinak) | Zincirleme CTE ile ic ice agregasyon (SUM(SUM), AVG(AVG)) |

## Veritabani nesnesi ve transaction demolari

| Dosya | Ne gosteriyor |
|---|---|
| `90_view_sakli_yordam_fonksiyon_demo.sql` | `vw_SahiplenenBilgileri`, `vw_PersonelBilgileri`, `fn_HayvanKalisGunu`, `sp_SahiplenmeTalebiOnayla` nesnelerinin testi; kisitli bir kullanici yaratilip view'in gercekten yetki sinirladigi kanitlaniyor |
| `91_transaction_kafes_transferi.sql` | Kafes transferinin "ya hep ya hic" davranisi: basarili COMMIT, kapasite asiminda ROLLBACK, beklenmeyen hatada (FK ihlali) ROLLBACK |
| `92_eszamanlilik_oturum1_kilidi_tutar.sql` + `92_eszamanlilik_oturum2_bloklanir.sql` | Iki oturumlu eszamanlilik testi: son bos kafes yeri icin yarisan iki transfer, `UPDLOCK + HOLDLOCK` ile siraya sokuluyor (Msg 1222) |
| `99_indeks_performans_demo.sql` | Ayni sorgunun indekssiz/indeksli karsilastirmasi (300k satirlik test tablosu, Table Scan -> Index Seek) |

Nesnelerin kendisi `Migrations/20260903110946_AddViewSakliYordamVeFonksiyon.cs`
icinde tanimlidir; bu klasordeki betikler yalnizca onlari test eder.

## Calistirma

```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -f 65001 -i 01_tur_irk_ortalama_kalis.sql
```

* `-I` bayragi onemli: `QUOTED_IDENTIFIER ON` yapar. Animals ve AdoptionRequests
  tablolarinda filtered index bulundugu icin bu tablolara yazan islemler bu ayar
  olmadan `Msg 1934` hatasi verir.
* `-f 65001` cikti kod sayfasini UTF-8 yapar; olmadan Turkce karakterler
  (`Köpek`, `Sağlıklı`) bozuk yazilir.

### Iki oturumlu eszamanlilik demosu

92 numarali demo iki ayri baglanti ister. Once birinci betik arka planda
baslatilir, hemen ardindan ikincisi calistirilir:

```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -f 65001 \
       -i 92_eszamanlilik_oturum1_kilidi_tutar.sql &
sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -f 65001 \
       -i 92_eszamanlilik_oturum2_bloklanir.sql
```

Ikinci betik sabit bir bekleme yerine `sys.dm_tran_locks` uzerinden birinci
oturumun kilidi almasini yokladigi icin baslama sirasi kaymalarindan
etkilenmez.

### Veri kalicilar mi?

90, 91 ve 92 numarali demolar veri **birakmaz**: yaptiklari degisiklikleri ya
transaction ile geri alirlar ya da betigin sonundaki temizlik bloguyla
baslangic durumuna donerler. Her betigin son sorgusu bunu sayarak kanitlar.

## Ciktilar

* `results/NN_...__sonuc.txt` - sorgunun uretttigi sonuc kumesi
* `plans/NN_...__plan.txt`    - `SET SHOWPLAN_TEXT ON` ile operator agaci (tahmini plan)
* `plans/99_indeks_performans__before_after.txt` - indeksli/indekssiz karsilastirma

Plani yeniden uretmek icin:

```sql
SET SHOWPLAN_TEXT ON;
GO
-- sorgu buraya
GO
SET SHOWPLAN_TEXT OFF;
GO
```
