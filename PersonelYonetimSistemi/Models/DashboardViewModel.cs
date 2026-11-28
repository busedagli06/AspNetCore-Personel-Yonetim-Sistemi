namespace PersonelYonetimSistemi.Models
{
    /// <summary>
    /// Ana sayfa özet istatistikleri için görünüm modeli.
    /// </summary>
    public class DashboardViewModel
    {
        public int ToplamPersonel { get; set; }
        public int DepartmanSayisi { get; set; }
        public decimal OrtalamaMaas { get; set; }
    }
}
