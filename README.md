# Barınak Yönetim Sistemi

Hayvan barınakları için geliştirilmiş, hayvanların ve sahiplenme taleplerinin yönetilebildiği bir **ASP.NET Core 8 MVC** web uygulaması.

## Özellikler

- Hayvan kayıtlarının listelenmesi, eklenmesi, güncellenmesi ve silinmesi
- Sahiplenme talebi (AdoptionRequest) yönetimi
- Repository + Service katmanlı mimari
- Entity Framework Core ile SQL Server (LocalDB) veritabanı

## Kullanılan Teknolojiler

- .NET 8 / ASP.NET Core MVC
- Entity Framework Core 8 (SQL Server)
- Razor Views

## Proje Yapısı

```
Controllers/    -> MVC controller'ları
Models/         -> Veri modelleri (Animal, AdoptionRequest)
Data/           -> AppDbContext (EF Core)
Repositories/   -> Veri erişim katmanı
Services/       -> İş mantığı katmanı
Views/          -> Razor görünümleri
Migrations/     -> EF Core migration'ları
```

## Çalıştırma

1. .NET 8 SDK ve SQL Server LocalDB kurulu olmalı.
2. Bağlantı dizesini gerekirse `appsettings.json` içinden düzenleyin.
3. Veritabanını oluşturun:
   ```bash
   dotnet ef database update
   ```
4. Uygulamayı başlatın:
   ```bash
   dotnet run
   ```
