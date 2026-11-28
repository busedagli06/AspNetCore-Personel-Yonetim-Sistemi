# Personel Yönetim Sistemi

ASP.NET Core MVC ve Entity Framework Core (SQLite) kullanılarak geliştirilmiş, temiz CRUD mimarisine sahip bir **Personel Yönetim Sistemi** web uygulamasıdır.

## Özellikler

- **Özet Kontrol Paneli (Dashboard):** Toplam personel sayısı, aktif departman sayısı ve ortalama maaş istatistikleri.
- **Personel CRUD İşlemleri:** Personel listeleme, detay görüntüleme, ekleme, güncelleme ve onaylı silme.
- **Arama ve Departman Filtreleme:** Ad, soyad, e-posta veya pozisyona göre arama ve departmana göre filtreleme.
- **Sunucu ve İstemci Taraflı Doğrulama:** Data Annotations (`[Required]`, `[EmailAddress]`, `[Range]`, `[StringLength]`), benzersiz e-posta kontrolü ve CSRF koruması (`[ValidateAntiForgeryToken]`).
- **Otomatik Migrasyon ve Örnek Veri (Seed Data):** İlk çalıştırmada SQLite veritabanı otomatik oluşturulur ve örnek personel kayıtları eklenir.
- **Birim Testleri:** `xUnit` ve bellek içi SQLite kullanılarak controller ve model doğrulama testleri.

## Kullanılan Teknolojiler

- **.NET 10** / **ASP.NET Core MVC**
- **Entity Framework Core 10** (SQLite)
- **Bootstrap 5** & **jQuery Validation**
- **xUnit** (Birim Testleri)

## Proje Yapısı

```text
PersonelYonetimSistemi/
├── PersonelYonetimSistemi/
│   ├── Controllers/          # HomeController & PersonelController
│   ├── Data/                 # UygulamaDbContext & DbSeeder
│   ├── Migrations/           # EF Core veritabanı migrasyonları
│   ├── Models/               # Personel & DashboardViewModel
│   ├── Views/                # Razor görünümleri ve paylaşılan şablonlar
│   └── Program.cs            # Uygulama yapılandırması ve başlangıç
└── PersonelYonetimSistemi.Tests/
    ├── PersonelControllerTests.cs
    └── PersonelValidationTests.cs
```

## Kurulum ve Çalıştırma

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Adımlar

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adin>/PersonelYonetimSistemi.git
   cd PersonelYonetimSistemi
   ```

2. Uygulamayı çalıştırın:
   ```bash
   dotnet run --project PersonelYonetimSistemi/PersonelYonetimSistemi.csproj
   ```
   > Uygulama ilk açılışta `personeller.db` SQLite veritabanını otomatik oluşturur ve örnek verileri yükler.

## Ekran Görüntüleri

### Dashboard
![Dashboard](screenshots/dashboard.png)

### Personel Listesi
![Personel Listesi](screenshots/personel-listesi.png)

### Personel Ekleme
![Personel Formu](screenshots/personel-formu.png)

### Personel Detay
![Personel Detay](screenshots/personel-detay.png)
3. Testleri çalıştırın:
   ```bash
   dotnet test
   ```
