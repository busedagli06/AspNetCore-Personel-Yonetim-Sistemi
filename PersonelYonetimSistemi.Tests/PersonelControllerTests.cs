using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PersonelYonetimSistemi.Controllers;
using PersonelYonetimSistemi.Data;
using PersonelYonetimSistemi.Models;

namespace PersonelYonetimSistemi.Tests
{
    public class PersonelControllerTests
    {
        private static async Task<(UygulamaDbContext Context, SqliteConnection Connection)> CreateSeededContextAsync()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<UygulamaDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new UygulamaDbContext(options);
            await DbSeeder.InitializeAsync(context);

            return (context, connection);
        }

        private static PersonelController CreateController(UygulamaDbContext context)
        {
            return new PersonelController(context)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), new TestTempDataProvider())
            };
        }

        [Fact]
        public async Task Index_ReturnsAllSeededPersonnel()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var controller = CreateController(context);

            var result = await controller.Index(null, null);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Personel>>(viewResult.Model);
            Assert.Equal(5, model.Count());
        }

        [Fact]
        public async Task Index_FiltersBySearchAndDepartment()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var controller = CreateController(context);

            var result = await controller.Index("ahmet", "Yazılım Geliştirme");

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Personel>>(viewResult.Model).ToList();
            Assert.Single(model);
            Assert.Equal("ahmet.yilmaz@ornekfirma.com", model[0].Email);
        }

        [Fact]
        public async Task Details_ReturnsNotFound_WhenIdIsMissingOrUnknown()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var controller = CreateController(context);

            Assert.IsType<NotFoundResult>(await controller.Details(null));
            Assert.IsType<NotFoundResult>(await controller.Details(9999));
        }

        [Fact]
        public async Task Create_ValidPersonel_AddsRecordAndRedirects()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var controller = CreateController(context);
            var yeniPersonel = new Personel
            {
                Ad = "  Deniz ",
                Soyad = "Arslan ",
                Email = "deniz.arslan@ornekfirma.com",
                Departman = "Pazarlama",
                Pozisyon = "Dijital Pazarlama Uzmanı",
                Maas = 39000m,
                IseGirisTarihi = new DateTime(2026, 2, 1)
            };

            var result = await controller.Create(yeniPersonel);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(PersonelController.Index), redirect.ActionName);

            var kaydedilen = await context.Personeller.FirstOrDefaultAsync(p => p.Email == "deniz.arslan@ornekfirma.com");
            Assert.NotNull(kaydedilen);
            Assert.Equal("Deniz", kaydedilen.Ad);
            Assert.Equal("Arslan", kaydedilen.Soyad);
            Assert.True(controller.TempData.ContainsKey("BasariMesaji"));
        }

        [Fact]
        public async Task Create_DuplicateEmail_ReturnsViewWithModelError()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var controller = CreateController(context);
            var kopyaEmailPersonel = new Personel
            {
                Ad = "Test",
                Soyad = "Kullanıcı",
                Email = "AHMET.YILMAZ@ORNEKFIRMA.COM",
                Departman = "Finans",
                Pozisyon = "Uzman",
                Maas = 30000m,
                IseGirisTarihi = DateTime.Today
            };

            var result = await controller.Create(kopyaEmailPersonel);

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Personel.Email)));
            Assert.Equal(5, await context.Personeller.CountAsync());
        }

        [Fact]
        public async Task Edit_ValidPersonel_UpdatesRecordAndRedirects()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var mevcut = await context.Personeller.FirstAsync();
            var controller = CreateController(context);

            var guncel = new Personel
            {
                Id = mevcut.Id,
                Ad = mevcut.Ad,
                Soyad = mevcut.Soyad,
                Email = mevcut.Email,
                Departman = "Ar-Ge",
                Pozisyon = "Senior Developer",
                Maas = 72000m,
                IseGirisTarihi = mevcut.IseGirisTarihi
            };

            var result = await controller.Edit(mevcut.Id, guncel);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(PersonelController.Index), redirect.ActionName);

            var dbKaydi = await context.Personeller.FindAsync(mevcut.Id);
            Assert.NotNull(dbKaydi);
            Assert.Equal("Ar-Ge", dbKaydi.Departman);
            Assert.Equal(72000m, dbKaydi.Maas);
        }

        [Fact]
        public async Task Edit_MismatchedId_ReturnsNotFound()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var controller = CreateController(context);
            var personel = new Personel { Id = 1 };

            var result = await controller.Edit(99, personel);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteConfirmed_RemovesRecordAndRedirects()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var mevcut = await context.Personeller.FirstAsync();
            var controller = CreateController(context);

            var result = await controller.DeleteConfirmed(mevcut.Id);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(PersonelController.Index), redirect.ActionName);
            Assert.Null(await context.Personeller.FindAsync(mevcut.Id));
        }

        [Fact]
        public async Task DeleteConfirmed_UnknownId_ReturnsNotFound()
        {
            var (context, connection) = await CreateSeededContextAsync();
            await using var _ = connection;
            await using var __ = context;

            var controller = CreateController(context);

            var result = await controller.DeleteConfirmed(9999);

            Assert.IsType<NotFoundResult>(result);
        }

        private sealed class TestTempDataProvider : ITempDataProvider
        {
            private readonly Dictionary<string, object?> _data = new();

            public IDictionary<string, object?> LoadTempData(HttpContext context) => _data;

            public void SaveTempData(HttpContext context, IDictionary<string, object?> values)
            {
                _data.Clear();
                foreach (var item in values)
                {
                    _data[item.Key] = item.Value;
                }
            }
        }
    }
}
