using System.ComponentModel.DataAnnotations;
using PersonelYonetimSistemi.Models;

namespace PersonelYonetimSistemi.Tests
{
    public class PersonelValidationTests
    {
        private static IList<ValidationResult> ValidateModel(Personel model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model);
            Validator.TryValidateObject(model, context, results, validateAllProperties: true);
            return results;
        }

        [Fact]
        public void ValidPersonel_HasNoValidationErrors()
        {
            var personel = new Personel
            {
                Ad = "Ayşe",
                Soyad = "Yıldız",
                Email = "ayse.yildiz@ornekfirma.com",
                Departman = "Yazılım Geliştirme",
                Pozisyon = "QA Engineer",
                Maas = 40000m,
                IseGirisTarihi = new DateTime(2025, 1, 15)
            };

            var errors = ValidateModel(personel);

            Assert.Empty(errors);
        }

        [Theory]
        [InlineData("", "Soyad", "test@firma.com", "IT", "Dev", 30000)]
        [InlineData("Ad", "Soyad", "gecersiz-email", "IT", "Dev", 30000)]
        [InlineData("Ad", "Soyad", "test@firma.com", "", "Dev", 30000)]
        [InlineData("Ad", "Soyad", "test@firma.com", "IT", "Dev", -100)]
        public void InvalidPersonel_ProducesValidationErrors(
            string ad,
            string soyad,
            string email,
            string departman,
            string pozisyon,
            decimal maas)
        {
            var personel = new Personel
            {
                Ad = ad,
                Soyad = soyad,
                Email = email,
                Departman = departman,
                Pozisyon = pozisyon,
                Maas = maas,
                IseGirisTarihi = DateTime.Today
            };

            var errors = ValidateModel(personel);

            Assert.NotEmpty(errors);
        }
    }
}
