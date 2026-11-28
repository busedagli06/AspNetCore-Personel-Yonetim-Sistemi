using Microsoft.EntityFrameworkCore;
using PersonelYonetimSistemi.Models;

namespace PersonelYonetimSistemi.Data
{
    /// <summary>
    /// Uygulama açılışında veritabanı migrasyonlarını uygular ve başlangıç verilerini ekler.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task InitializeAsync(UygulamaDbContext context)
        {
            if (context.Database.IsRelational())
            {
                await context.Database.MigrateAsync();
            }
            else
            {
                await context.Database.EnsureCreatedAsync();
            }

            if (await context.Personeller.AnyAsync())
            {
                return;
            }

            var ornekPersoneller = new List<Personel>
            {
                new()
                {
                    Ad = "Ahmet",
                    Soyad = "Yılmaz",
                    Email = "ahmet.yilmaz@ornekfirma.com",
                    Departman = "Yazılım Geliştirme",
                    Pozisyon = "Junior .NET Developer",
                    Maas = 42000m,
                    IseGirisTarihi = new DateTime(2025, 3, 10)
                },
                new()
                {
                    Ad = "Elif",
                    Soyad = "Kaya",
                    Email = "elif.kaya@ornekfirma.com",
                    Departman = "İnsan Kaynakları",
                    Pozisyon = "İK Uzmanı",
                    Maas = 38500m,
                    IseGirisTarihi = new DateTime(2024, 9, 2)
                },
                new()
                {
                    Ad = "Mehmet",
                    Soyad = "Demir",
                    Email = "mehmet.demir@ornekfirma.com",
                    Departman = "Yazılım Geliştirme",
                    Pozisyon = "Backend Developer",
                    Maas = 56000m,
                    IseGirisTarihi = new DateTime(2023, 6, 15)
                },
                new()
                {
                    Ad = "Zeynep",
                    Soyad = "Çelik",
                    Email = "zeynep.celik@ornekfirma.com",
                    Departman = "Ürün Yönetimi",
                    Pozisyon = "Product Owner",
                    Maas = 61000m,
                    IseGirisTarihi = new DateTime(2024, 1, 22)
                },
                new()
                {
                    Ad = "Can",
                    Soyad = "Aydın",
                    Email = "can.aydin@ornekfirma.com",
                    Departman = "Finans",
                    Pozisyon = "Finans Analisti",
                    Maas = 45000m,
                    IseGirisTarihi = new DateTime(2025, 5, 5)
                }
            };

            await context.Personeller.AddRangeAsync(ornekPersoneller);
            await context.SaveChangesAsync();
        }
    }
}
