using System.ComponentModel.DataAnnotations;

namespace PersonelYonetimSistemi.Models
{
    /// <summary>
    /// Sistemde kayıtlı bir personelin temel bilgilerini temsil eder.
    /// </summary>
    public class Personel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Departman alanı zorunludur.")]
        [StringLength(60, ErrorMessage = "Departman en fazla 60 karakter olabilir.")]
        [Display(Name = "Departman")]
        public string Departman { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pozisyon alanı zorunludur.")]
        [StringLength(60, ErrorMessage = "Pozisyon en fazla 60 karakter olabilir.")]
        [Display(Name = "Pozisyon")]
        public string Pozisyon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maaş alanı zorunludur.")]
        [Range(0, 10_000_000, ErrorMessage = "Maaş 0 ile 10.000.000 arasında olmalıdır.")]
        [Display(Name = "Maaş")]
        public decimal Maas { get; set; }

        [Required(ErrorMessage = "İşe giriş tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "İşe Giriş Tarihi")]
        public DateTime IseGirisTarihi { get; set; } = DateTime.Today;
    }
}
