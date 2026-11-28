# Personel Yönetim Sistemi

ASP.NET Core MVC ve Entity Framework Core kullanılarak geliştirilen, SQLite veritabanı destekli bir Personel Yönetim Sistemi web uygulamasıdır. Uygulama; personel kayıtlarının yönetilmesini, departman bazlı filtreleme yapılmasını ve temel personel istatistiklerinin görüntülenmesini sağlar.

## Özellikler

- **Dashboard:** Toplam personel sayısı, aktif departman sayısı ve ortalama maaş istatistikleri.
- **Personel Yönetimi (CRUD):** Personel ekleme, listeleme, detay görüntüleme, güncelleme ve silme işlemleri.
- **Arama ve Filtreleme:** Ad, soyad, e-posta ve pozisyona göre arama; departmana göre filtreleme.
- **Veri Doğrulama:** Data Annotations ile zorunlu alan, e-posta, maaş aralığı ve karakter uzunluğu kontrolleri.
- **Güvenlik:** Benzersiz e-posta kontrolü ve CSRF koruması (`ValidateAntiForgeryToken`).
- **Otomatik Veritabanı Oluşturma:** İlk çalıştırmada SQLite veritabanının oluşturulması ve örnek personel verilerinin eklenmesi.
- **Birim Testleri:** xUnit ve bellek içi SQLite kullanılarak controller işlemleri ve model doğrulama testleri.

## Ekran Görüntüleri

### Dashboard
![Dashboard](screenshots/dashboard.png)

### Personel Listesi
![Personel Listesi](screenshots/personel-listesi.png)

### Personel Ekleme ve Düzenleme
![Personel Formu](screenshots/personel-formu.png)

### Personel Detay
![Personel Detay](screenshots/personel-detay.png)

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama geliştirme dili |
| .NET 10 | Uygulama platformu |
| ASP.NET Core MVC | Web uygulaması mimarisi |
| Entity Framework Core 10 | ORM ve veritabanı işlemleri |
| SQLite | Veritabanı |
| Bootstrap 5 | Arayüz tasarımı |
| jQuery Validation | Form doğrulama |
| xUnit | Birim testleri |

## Proje Yapısı

```text
AspNetCore-Personel-Yonetim-Sistemi/
│
├── PersonelYonetimSistemi/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Views/
│   ├── wwwroot/
│   ├── Program.cs
│   └── PersonelYonetimSistemi.csproj
│
├── PersonelYonetimSistemi.Tests/
│   ├── PersonelControllerTests.cs
│   └── PersonelValidationTests.cs
│
├── screenshots/
│   ├── dashboard.png
│   ├── personel-listesi.png
│   ├── personel-formu.png
│   └── personel-detay.png
│
├── .gitignore
├── PersonelYonetimSistemi.slnx
└── README.md
```

## Kurulum ve Çalıştırma

### Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio veya uyumlu bir .NET geliştirme ortamı

### 1. Depoyu klonlayın

```bash
git clone https://github.com/busedagli06/AspNetCore-Personel-Yonetim-Sistemi.git
```

### 2. Proje klasörüne gidin

```bash
cd AspNetCore-Personel-Yonetim-Sistemi
```

### 3. Uygulamayı çalıştırın

```bash
dotnet run --project PersonelYonetimSistemi/PersonelYonetimSistemi.csproj
```

Uygulama ilk çalıştırıldığında SQLite veritabanı otomatik oluşturulur ve örnek personel kayıtları eklenir.

### 4. Testleri çalıştırın

```bash
dotnet test
```

## Testler

Projede xUnit kullanılarak personel controller işlemleri ve model veri doğrulama kuralları test edilmektedir. Testlerde veritabanı işlemleri için bellek içi SQLite kullanılmaktadır.
