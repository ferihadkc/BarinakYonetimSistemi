# Veritabanı Şeması — BarinakYonetimDb

SQL Server 2019 Express / LocalDB, uyumluluk seviyesi 150.
Bu doküman `Queries/93_sema_dokumu.sql` betiğinin çıktısından üretilmiştir;
şema değiştiğinde betiği tekrar çalıştırıp bu dosyayı güncelleyin.

**17 uygulama tablosu** + 1 denetim tablosu + 1 performans testi tablosu +
1 EF sistem tablosu bulunmaktadır.

---

## 1. Tablo Özeti

| # | Tablo | Rolü | Satır |
|---|---|---|---|
| 1 | `Turler` | Tür (Kedi, Köpek…) | 5 |
| 2 | `Irklar` | Irk/cins | 18 |
| 3 | `Animals` | Hayvan (merkez varlık) | 40 |
| 4 | `Kisiler` | Kişi üst sınıfı (TPT kökü) | 15 |
| 5 | `Sahiplenenler` | Kişi alt sınıfı | 9 |
| 6 | `Personeller` | Kişi alt sınıfı | 6 |
| 7 | `Veterinerler` | Personel alt sınıfı (2. seviye) | 3 |
| 8 | `AdoptionRequests` | Sahiplenme talebi | 50 |
| 9 | `AsiTurleri` | Aşı türü kataloğu | 5 |
| 10 | `AsiKayitlari` | Aşı kaydı (**zayıf varlık**) | 91 |
| 11 | `Tedaviler` | Tedavi kaydı (güçlü varlık) | 15 |
| 12 | `Barinaklar` | Fiziksel tesis | 3 |
| 13 | `Bolumler` | Barınak içi bölüm | 10 |
| 14 | `Kafesler` | Bölüm içi kafes | 20 |
| 15 | `KafesYerlesimleri` | Zamansal yerleşim (**zayıf varlık**) | 46 |
| 16 | `Etiketler` | Özellik etiketi | 8 |
| 17 | `HayvanEtiketleri` | **M:N ara tablosu** | 94 |
| — | `HayvanLog` | Silme denetim kaydı (EF modelinde yok) | 0 |
| — | `PerfTest_AsiKaydi` | İndeks performans demosu tablosu | 300.000 |
| — | `__EFMigrationsHistory` | EF Core sistem tablosu | 9 |

---

## 2. Tablo Şemaları

### 2.1 Turler

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `TurId` | `int` | NOT NULL | **PK**, IDENTITY |
| `TurAdi` | `nvarchar(50)` | NOT NULL | **UNIQUE** (`IX_Turler_TurAdi`) |

### 2.2 Irklar

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `IrkId` | `int` | NOT NULL | **PK**, IDENTITY |
| `IrkAdi` | `nvarchar(80)` | NOT NULL | **UNIQUE** (`TurId`, `IrkAdi`) bileşik |
| `TurId` | `int` | NOT NULL | **FK → `Turler.TurId`** (ON DELETE NO ACTION) |
| `OrtalamaYasamSuresi` | `int` | NOT NULL | Yıl |

### 2.3 Animals

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `Id` | `int` | NOT NULL | **PK**, IDENTITY |
| `Name` | `nvarchar(60)` | NOT NULL | |
| `Age` | `int` | NOT NULL | **CHECK** `Age BETWEEN 0 AND 30` |
| `HealthStatus` | `nvarchar(30)` | NOT NULL | Sağlıklı / Kritik / Tedavi Altında |
| `AdoptionStatus` | `nvarchar(30)` | NOT NULL | Sahiplendirilebilir / Beklemede / Sahiplendirildi |
| `Description` | `nvarchar(MAX)` | NOT NULL | |
| `ImageUrl` | `nvarchar(MAX)` | NOT NULL | |
| `BarinagaGirisTarihi` | `datetime2(7)` | NOT NULL | DEFAULT `'0001-01-01'` ¹ |
| `Cinsiyet` | `nvarchar(10)` | NOT NULL | DEFAULT `N''` ¹ |
| `IrkId` | `int` | NOT NULL | **FK → `Irklar.IrkId`** (NO ACTION), DEFAULT `0` ¹ |
| `Kilo` | `decimal(5,2)` | NOT NULL | **CHECK** `Kilo > 0`, DEFAULT `0.0` ¹ |
| `KisirlastirildiMi` | `bit` | NOT NULL | DEFAULT `0` |
| `MikrocipNo` | `nvarchar(20)` | NULL | **UNIQUE (filtreli)** `WHERE MikrocipNo IS NOT NULL` |
| `SahiplendirilmeTarihi` | `datetime2(7)` | NULL | NULL ⇒ hayvan hâlâ barınakta |

**Tetikleyici:** `TR_Animals_SilmeLogu` (AFTER DELETE → `HayvanLog`)

### 2.4 Kisiler *(TPT üst sınıfı)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `KisiId` | `int` | NOT NULL | **PK**, IDENTITY |
| `TCKimlik` | `nvarchar(11)` | NOT NULL | **UNIQUE** (`IX_Kisiler_TCKimlik`) |
| `AdSoyad` | `nvarchar(100)` | NOT NULL | |
| `Email` | `nvarchar(150)` | NOT NULL | |
| `Telefon` | `nvarchar(20)` | NOT NULL | |
| `Adres` | `nvarchar(250)` | NOT NULL | |

### 2.5 Sahiplenenler *(TPT alt sınıfı)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `KisiId` | `int` | NOT NULL | **PK** ve aynı zamanda **FK → `Kisiler.KisiId`** (CASCADE) |
| `EvTipi` | `nvarchar(30)` | NOT NULL | |
| `BahceVarMi` | `bit` | NOT NULL | |
| `OncekiDeneyim` | `nvarchar(500)` | NULL | |

### 2.6 Personeller *(TPT alt sınıfı)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `KisiId` | `int` | NOT NULL | **PK** ve **FK → `Kisiler.KisiId`** (CASCADE) |
| `IseGirisTarihi` | `datetime2(7)` | NOT NULL | |
| `Maas` | `decimal(10,2)` | NOT NULL | Özlük verisi — `vw_PersonelBilgileri` görünümünde gizli |
| `Pozisyon` | `nvarchar(50)` | NOT NULL | |

### 2.7 Veterinerler *(TPT 2. seviye alt sınıf)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `KisiId` | `int` | NOT NULL | **PK** ve **FK → `Personeller.KisiId`** (CASCADE) |
| `DiplomaNo` | `nvarchar(30)` | NOT NULL | **UNIQUE (filtreli)** `WHERE DiplomaNo IS NOT NULL` |
| `Uzmanlik` | `nvarchar(80)` | NOT NULL | |

> Bir veteriner satırı **üç tabloda birden** yer alır: `Kisiler` + `Personeller` + `Veterinerler`, aynı `KisiId` değeriyle.

### 2.8 AdoptionRequests

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `Id` | `int` | NOT NULL | **PK**, IDENTITY |
| `RequestDate` | `datetime2(7)` | NOT NULL | |
| `Status` | `nvarchar(30)` | NOT NULL | **CHECK** `IN ('Beklemede','Onaylandı','Reddedildi')` |
| `Notes` | `nvarchar(MAX)` | NOT NULL | |
| `AnimalId` | `int` | NOT NULL | **FK → `Animals.Id`** (ON DELETE **CASCADE**) |
| `SahiplenenId` | `int` | NOT NULL | **FK → `Sahiplenenler.KisiId`** (NO ACTION), DEFAULT `0` ¹ |

**Filtreli UNIQUE indeksler (iş kuralı):**

| İndeks | Sütunlar | Filtre | Kuralın anlamı |
|---|---|---|---|
| `UQ_AdoptionRequests_TekOnayliTalep` | `AnimalId` | `Status = N'Onaylandı'` | Bir hayvanın **en fazla 1** onaylı talebi olabilir |
| `UQ_AdoptionRequests_MukerrerBeklemedeTalep` | `AnimalId, SahiplenenId` | `Status = N'Beklemede'` | Aynı kişi aynı hayvan için **birden fazla bekleyen** talep açamaz |

**Tetikleyiciler:**
- `TR_AdoptionRequests_KritikHayvanEngeli` (AFTER INSERT, UPDATE) — `HealthStatus = 'Kritik'` olan hayvana talep engeli
- `TR_AdoptionRequests_OnaySonrasiDigerleriniReddet` (AFTER UPDATE) — talep onaylanınca aynı hayvanın diğer bekleyen talepleri otomatik reddedilir

### 2.9 AsiTurleri

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `AsiTuruId` | `int` | NOT NULL | **PK**, IDENTITY |
| `Ad` | `nvarchar(80)` | NOT NULL | **UNIQUE** (`IX_AsiTurleri_Ad`) |
| `ZorunluMu` | `bit` | NOT NULL | |
| `TekrarPeriyoduGun` | `int` | NOT NULL | |

### 2.10 AsiKayitlari *(zayıf varlık)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `HayvanId` | `int` | NOT NULL | **PK (1/2)** + **FK → `Animals.Id`** (ON DELETE **CASCADE**) |
| `DozNo` | `int` | NOT NULL | **PK (2/2)** — kısmi anahtar (partial key) |
| `AsiTuruId` | `int` | NOT NULL | **FK → `AsiTurleri.AsiTuruId`** (NO ACTION) |
| `VeterinerId` | `int` | NOT NULL | **FK → `Veterinerler.KisiId`** (NO ACTION) |
| `Tarih` | `datetime2(7)` | NOT NULL | |
| `SonrakiDozTarihi` | `datetime2(7)` | NULL | |

> **Zayıf varlık:** kendi başına kimliği yoktur; `DozNo` yalnızca aynı hayvanın kayıtları içinde ayırt edicidir. Tanımlayıcı ilişki (identifying relationship) olduğu için hayvan silinince aşı kayıtları da silinir.

### 2.11 Tedaviler *(güçlü varlık)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `TedaviId` | `int` | NOT NULL | **PK**, IDENTITY |
| `HayvanId` | `int` | NOT NULL | **FK → `Animals.Id`** (ON DELETE **CASCADE**) |
| `VeterinerId` | `int` | NOT NULL | **FK → `Veterinerler.KisiId`** (NO ACTION) |
| `BaslangicTarihi` | `datetime2(7)` | NOT NULL | |
| `BitisTarihi` | `datetime2(7)` | NULL | NULL ⇒ tedavi sürüyor |
| `Teshis` | `nvarchar(200)` | NOT NULL | |
| `Maliyet` | `decimal(10,2)` | NOT NULL | **CHECK** `Maliyet >= 0` |

> `AsiKayitlari`'ndan farkı: kendi yapay birincil anahtarı (`TedaviId`) vardır, bu yüzden **güçlü** varlıktır.

### 2.12 Barinaklar

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `BarinakId` | `int` | NOT NULL | **PK**, IDENTITY |
| `Ad` | `nvarchar(120)` | NOT NULL | |
| `Adres` | `nvarchar(250)` | NOT NULL | |
| `Sehir` | `nvarchar(50)` | NOT NULL | |
| `Kapasite` | `int` | NOT NULL | İlan edilen toplam kapasite |

### 2.13 Bolumler

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `BolumId` | `int` | NOT NULL | **PK**, IDENTITY |
| `BarinakId` | `int` | NOT NULL | **FK → `Barinaklar.BarinakId`** (ON DELETE **CASCADE**) |
| `Ad` | `nvarchar(80)` | NOT NULL | **UNIQUE** (`BarinakId`, `Ad`) bileşik |
| `TurId` | `int` | NOT NULL | **FK → `Turler.TurId`** (NO ACTION) — bölümün tahsis edildiği tür |

### 2.14 Kafesler

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `KafesId` | `int` | NOT NULL | **PK**, IDENTITY |
| `BolumId` | `int` | NOT NULL | **FK → `Bolumler.BolumId`** (ON DELETE **CASCADE**) |
| `KafesNo` | `nvarchar(20)` | NOT NULL | **UNIQUE** (`BolumId`, `KafesNo`) bileşik |
| `Kapasite` | `int` | NOT NULL | Aynı anda barındırılabilecek hayvan sayısı |

### 2.15 KafesYerlesimleri *(zayıf + zamansal varlık)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `HayvanId` | `int` | NOT NULL | **PK (1/3)** + **FK → `Animals.Id`** (ON DELETE **CASCADE**) |
| `KafesId` | `int` | NOT NULL | **PK (2/3)** + **FK → `Kafesler.KafesId`** (NO ACTION) |
| `GirisTarihi` | `datetime2(7)` | NOT NULL | **PK (3/3)** — kısmi anahtar |
| `CikisTarihi` | `datetime2(7)` | NULL | NULL ⇒ hayvan **hâlâ o kafeste** |

> Üç bileşenli anahtar sayesinde aynı hayvan aynı kafese farklı tarihlerde tekrar girebilir. Aktif yerleşim koşulu her yerde `CikisTarihi IS NULL`'dur.

### 2.16 Etiketler

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `EtiketId` | `int` | NOT NULL | **PK**, IDENTITY |
| `Ad` | `nvarchar(50)` | NOT NULL | **UNIQUE** (`IX_Etiketler_Ad`) |

### 2.17 HayvanEtiketleri *(saf M:N ara tablosu)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `HayvanId` | `int` | NOT NULL | **PK (1/2)** + **FK → `Animals.Id`** (ON DELETE **CASCADE**) |
| `EtiketId` | `int` | NOT NULL | **PK (2/2)** + **FK → `Etiketler.EtiketId`** (ON DELETE **CASCADE**) |

> `AsiKayitlari` ve `KafesYerlesimleri`'nden farkı: **kısmi anahtarı yoktur**, anahtarı tamamen iki yabancı anahtardan oluşur ve hiç öznitelik taşımaz.

### 2.18 HayvanLog *(denetim tablosu — EF modelinde yok)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `LogId` | `int` | NOT NULL | **PK**, IDENTITY |
| `HayvanId` | `int` | NOT NULL | FK **yok** (silinen kaydı işaret ettiği için) |
| `Ad` | `nvarchar(60)` | NOT NULL | |
| `SilinmeTarihi` | `datetime2(7)` | NOT NULL | DEFAULT `SYSDATETIME()` |
| `SilenKullanici` | `nvarchar(128)` | NULL | `SUSER_SNAME()` |

### 2.19 PerfTest_AsiKaydi *(indeks performans demosu)*

| Sütun | Veri Tipi | Null | Kısıt / Açıklama |
|---|---|---|---|
| `KayitId` | `int` | NOT NULL | **PK** |
| `HayvanId` | `int` | NOT NULL | FK yok (sentetik test verisi) |
| `AsiTuruId` | `int` | NOT NULL | |
| `VeterinerId` | `int` | NOT NULL | |
| `Tarih` | `date` | NOT NULL | |
| `Aciklama` | `nvarchar(200)` | NOT NULL | |

---

## 3. Kısıt Listeleri (toplu)

### 3.1 Birincil anahtarlar

| Tablo | PK Adı | Sütun(lar) | Tip |
|---|---|---|---|
| `Animals` | `PK_Animals` | `Id` | Tekil, yapay |
| `AdoptionRequests` | `PK_AdoptionRequests` | `Id` | Tekil, yapay |
| `Turler` | `PK_Turler` | `TurId` | Tekil, yapay |
| `Irklar` | `PK_Irklar` | `IrkId` | Tekil, yapay |
| `Kisiler` | `PK_Kisiler` | `KisiId` | Tekil, yapay |
| `Sahiplenenler` | `PK_Sahiplenenler` | `KisiId` | Tekil, **paylaşılan** (TPT) |
| `Personeller` | `PK_Personeller` | `KisiId` | Tekil, **paylaşılan** (TPT) |
| `Veterinerler` | `PK_Veterinerler` | `KisiId` | Tekil, **paylaşılan** (TPT) |
| `AsiTurleri` | `PK_AsiTurleri` | `AsiTuruId` | Tekil, yapay |
| `AsiKayitlari` | `PK_AsiKayitlari` | `HayvanId, DozNo` | **Bileşik** (zayıf varlık) |
| `Tedaviler` | `PK_Tedaviler` | `TedaviId` | Tekil, yapay |
| `Barinaklar` | `PK_Barinaklar` | `BarinakId` | Tekil, yapay |
| `Bolumler` | `PK_Bolumler` | `BolumId` | Tekil, yapay |
| `Kafesler` | `PK_Kafesler` | `KafesId` | Tekil, yapay |
| `KafesYerlesimleri` | `PK_KafesYerlesimleri` | `HayvanId, KafesId, GirisTarihi` | **Bileşik** (3'lü) |
| `Etiketler` | `PK_Etiketler` | `EtiketId` | Tekil, yapay |
| `HayvanEtiketleri` | `PK_HayvanEtiketleri` | `HayvanId, EtiketId` | **Bileşik** (M:N) |
| `HayvanLog` | `PK_HayvanLog` | `LogId` | Tekil, yapay |

### 3.2 Yabancı anahtarlar (19 adet)

| # | Kaynak Tablo.Sütun | → Hedef Tablo.Sütun | ON DELETE |
|---|---|---|---|
| 1 | `AdoptionRequests.AnimalId` | `Animals.Id` | **CASCADE** |
| 2 | `AdoptionRequests.SahiplenenId` | `Sahiplenenler.KisiId` | NO ACTION |
| 3 | `Animals.IrkId` | `Irklar.IrkId` | NO ACTION |
| 4 | `AsiKayitlari.HayvanId` | `Animals.Id` | **CASCADE** |
| 5 | `AsiKayitlari.AsiTuruId` | `AsiTurleri.AsiTuruId` | NO ACTION |
| 6 | `AsiKayitlari.VeterinerId` | `Veterinerler.KisiId` | NO ACTION |
| 7 | `Bolumler.BarinakId` | `Barinaklar.BarinakId` | **CASCADE** |
| 8 | `Bolumler.TurId` | `Turler.TurId` | NO ACTION |
| 9 | `HayvanEtiketleri.HayvanId` | `Animals.Id` | **CASCADE** |
| 10 | `HayvanEtiketleri.EtiketId` | `Etiketler.EtiketId` | **CASCADE** |
| 11 | `Irklar.TurId` | `Turler.TurId` | NO ACTION |
| 12 | `Kafesler.BolumId` | `Bolumler.BolumId` | **CASCADE** |
| 13 | `KafesYerlesimleri.HayvanId` | `Animals.Id` | **CASCADE** |
| 14 | `KafesYerlesimleri.KafesId` | `Kafesler.KafesId` | NO ACTION |
| 15 | `Personeller.KisiId` | `Kisiler.KisiId` | **CASCADE** |
| 16 | `Sahiplenenler.KisiId` | `Kisiler.KisiId` | **CASCADE** |
| 17 | `Tedaviler.HayvanId` | `Animals.Id` | **CASCADE** |
| 18 | `Tedaviler.VeterinerId` | `Veterinerler.KisiId` | NO ACTION |
| 19 | `Veterinerler.KisiId` | `Personeller.KisiId` | **CASCADE** |

> **CASCADE deseni:** sahiplik (ownership) ilişkilerinde CASCADE, referans (lookup) ilişkilerinde NO ACTION kullanılmıştır. Örneğin hayvan silinince aşı/tedavi/yerleşim/etiket kayıtları da silinir; ama tür silinmek istendiğinde ırklar buna izin vermez.

### 3.3 UNIQUE kısıtları (11 adet)

| Tablo | İndeks | Sütun(lar) | Filtre |
|---|---|---|---|
| `Turler` | `IX_Turler_TurAdi` | `TurAdi` | — |
| `Irklar` | `IX_Irklar_TurId_IrkAdi` | `TurId, IrkAdi` | — |
| `Animals` | `IX_Animals_MikrocipNo` | `MikrocipNo` | `MikrocipNo IS NOT NULL` |
| `Kisiler` | `IX_Kisiler_TCKimlik` | `TCKimlik` | — |
| `Veterinerler` | `IX_Veterinerler_DiplomaNo` | `DiplomaNo` | `DiplomaNo IS NOT NULL` |
| `AsiTurleri` | `IX_AsiTurleri_Ad` | `Ad` | — |
| `Etiketler` | `IX_Etiketler_Ad` | `Ad` | — |
| `Bolumler` | `IX_Bolumler_BarinakId_Ad` | `BarinakId, Ad` | — |
| `Kafesler` | `IX_Kafesler_BolumId_KafesNo` | `BolumId, KafesNo` | — |
| `AdoptionRequests` | `UQ_AdoptionRequests_TekOnayliTalep` | `AnimalId` | `Status = N'Onaylandı'` |
| `AdoptionRequests` | `UQ_AdoptionRequests_MukerrerBeklemedeTalep` | `AnimalId, SahiplenenId` | `Status = N'Beklemede'` |

> Filtreli (partial) indeksler sayesinde kural yalnızca ilgili satırlara uygulanır: mikroçipi olmayan hayvanlar veya reddedilmiş talepler kısıtın dışında kalır.

### 3.4 CHECK kısıtları (4 adet)

| Tablo | Kısıt | Tanım |
|---|---|---|
| `Animals` | `CK_Animals_Age` | `Age >= 0 AND Age <= 30` |
| `Animals` | `CK_Animals_Kilo` | `Kilo > 0` |
| `Tedaviler` | `CK_Tedaviler_Maliyet` | `Maliyet >= 0` |
| `AdoptionRequests` | `CK_AdoptionRequests_Status` | `Status IN (N'Beklemede', N'Onaylandı', N'Reddedildi')` |

### 3.5 Tetikleyiciler (3 adet)

| Tablo | Tetikleyici | Olay | İşlevi |
|---|---|---|---|
| `AdoptionRequests` | `TR_AdoptionRequests_KritikHayvanEngeli` | AFTER INSERT, UPDATE | Kritik sağlık durumundaki hayvana talep açılmasını engeller (ROLLBACK + THROW 50001) |
| `AdoptionRequests` | `TR_AdoptionRequests_OnaySonrasiDigerleriniReddet` | AFTER UPDATE | Talep onaylanınca aynı hayvanın diğer bekleyen taleplerini otomatik reddeder |
| `Animals` | `TR_Animals_SilmeLogu` | AFTER DELETE | Silinen hayvanı `HayvanLog` tablosuna yazar |

---

## 4. İlişki Özeti

### 4.1 ISA / Kalıtım (TPT — Table Per Type)

| Üst Sınıf | Alt Sınıf | Paylaşılan Anahtar | Not |
|---|---|---|---|
| `Kisiler` | `Sahiplenenler` | `KisiId` | 1. seviye |
| `Kisiler` | `Personeller` | `KisiId` | 1. seviye |
| `Personeller` | `Veterinerler` | `KisiId` | **2. seviye** (alt sınıfın alt sınıfı) |

Hiyerarşi:

```
Kisiler (KisiId)
   ├── Sahiplenenler (KisiId)
   └── Personeller  (KisiId)
            └── Veterinerler (KisiId)
```

Alt sınıf tablosunun birincil anahtarı **aynı zamanda** üst sınıfa giden yabancı anahtardır; bu yüzden ilişki 1:1'dir ve alt sınıf satırı üst sınıf satırı olmadan var olamaz.

### 4.2 Bire-çok (1:N) ilişkiler — 14 adet

| # | Bir (1) | Çok (N) | Yabancı Anahtar | Anlamı |
|---|---|---|---|---|
| 1 | `Turler` | `Irklar` | `Irklar.TurId` | Bir türün birden çok ırkı olur |
| 2 | `Irklar` | `Animals` | `Animals.IrkId` | Bir ırkta birden çok hayvan olur |
| 3 | `Turler` | `Bolumler` | `Bolumler.TurId` | Bir tür birden çok bölüme tahsis edilebilir |
| 4 | `Barinaklar` | `Bolumler` | `Bolumler.BarinakId` | Bir barınağın birden çok bölümü olur |
| 5 | `Bolumler` | `Kafesler` | `Kafesler.BolumId` | Bir bölümde birden çok kafes olur |
| 6 | `Animals` | `AdoptionRequests` | `AdoptionRequests.AnimalId` | Bir hayvana birden çok talep gelebilir |
| 7 | `Sahiplenenler` | `AdoptionRequests` | `AdoptionRequests.SahiplenenId` | Bir kişi birden çok talep açabilir |
| 8 | `Animals` | `AsiKayitlari` | `AsiKayitlari.HayvanId` | **Tanımlayıcı** (identifying) |
| 9 | `AsiTurleri` | `AsiKayitlari` | `AsiKayitlari.AsiTuruId` | Bir aşı türü birçok kayıtta kullanılır |
| 10 | `Veterinerler` | `AsiKayitlari` | `AsiKayitlari.VeterinerId` | Bir veteriner birçok aşı yapar |
| 11 | `Animals` | `Tedaviler` | `Tedaviler.HayvanId` | Bir hayvan birçok kez tedavi edilir |
| 12 | `Veterinerler` | `Tedaviler` | `Tedaviler.VeterinerId` | Bir veteriner birçok tedavi yapar |
| 13 | `Animals` | `KafesYerlesimleri` | `KafesYerlesimleri.HayvanId` | **Tanımlayıcı** (identifying) |
| 14 | `Kafesler` | `KafesYerlesimleri` | `KafesYerlesimleri.KafesId` | Bir kafeste zaman içinde birçok hayvan barınır |

Zincir hiyerarşisi:

```
Turler ──< Irklar ──< Animals
Barinaklar ──< Bolumler ──< Kafesler ──< KafesYerlesimleri >── Animals
```

### 4.3 Çoka-çok (M:N) ilişkiler — 5 adet

| # | Taraf A | Taraf B | Ara Tablo | Ara tablonun öznitelikleri | Tür |
|---|---|---|---|---|---|
| 1 | `Animals` | `Etiketler` | `HayvanEtiketleri` | *yok* | **Saf M:N** |
| 2 | `Animals` | `Kafesler` | `KafesYerlesimleri` | `GirisTarihi` (anahtarın parçası), `CikisTarihi` | **Zamansal M:N** |
| 3 | `Animals` | `Sahiplenenler` | `AdoptionRequests` | `RequestDate`, `Status`, `Notes` | Öznitelikli M:N |
| 4 | `Animals` | `AsiTurleri` | `AsiKayitlari` | `Tarih`, `SonrakiDozTarihi`, `VeterinerId` | Öznitelikli M:N |
| 5 | `Animals` | `Veterinerler` | `Tedaviler` (+ `AsiKayitlari`) | `Teshis`, `Maliyet`, tarihler | Öznitelikli M:N |

Yalnızca 1 numaralı ilişki *saf* ara tablodur (anahtarı iki FK'den ibarettir, hiç özniteliği yoktur). Diğerleri kendi özniteliklerini taşıdıkları için ilişkisel modelde bağımsız varlık olarak da okunabilir.

### 4.4 Zayıf varlıklar (weak entities)

| Zayıf Varlık | Sahip (owner) Varlık | Kısmi Anahtar | Silme davranışı |
|---|---|---|---|
| `AsiKayitlari` | `Animals` | `DozNo` | CASCADE (tanımlayıcı ilişki) |
| `KafesYerlesimleri` | `Animals` | `GirisTarihi` | CASCADE (tanımlayıcı ilişki) |

`HayvanEtiketleri` zayıf varlık **değildir**: kısmi anahtarı yoktur, tamamen iki yabancı anahtardan oluşan bir bağlantı (junction) tablosudur.

---

## 5. Türetilmiş nesneler

Bu nesneler tablo değildir, ancak şemanın parçasıdır
(`Migrations/20260903110946_AddViewSakliYordamVeFonksiyon.cs`):

| Nesne | Tip | Dayandığı tablolar | Amaç |
|---|---|---|---|
| `vw_SahiplenenBilgileri` | VIEW | `Kisiler` + `Sahiplenenler` (+ `AdoptionRequests`) | `TCKimlik` gizlenir/maskelenir, TPT düzleştirilir |
| `vw_PersonelBilgileri` | VIEW | `Kisiler` + `Personeller` + `Veterinerler` | `Maas` gizlenir, üç seviyeli TPT tek listeye iner |
| `fn_HayvanKalisGunu` | Skaler fonksiyon | `Animals` | Barınakta kalış günü iş kuralı |
| `sp_SahiplenmeTalebiOnayla` | Saklı yordam | `AdoptionRequests`, `Animals`, `KafesYerlesimleri` | Talep onayını tek transaction'da yürütür |

---

¹ **Not — anlamsız varsayılan değerler:** `Animals.BarinagaGirisTarihi`,
`Animals.Cinsiyet`, `Animals.IrkId`, `Animals.Kilo` ve
`AdoptionRequests.SahiplenenId` sütunlarındaki DEFAULT değerleri EF Core
migration artığıdır: bu sütunlar var olan satırlara **NOT NULL** olarak
eklendiği için SQL Server geçici bir varsayılan istemiştir. Uygulama
katmanı her zaman gerçek değer yazar; bu varsayılanlar iş kuralı değildir.
