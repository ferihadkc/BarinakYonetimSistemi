using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Alt sınıf: barınakta çalışan personel. "Personeller" tablosuna yazılır.
    /// Kendisi de Veteriner alt sınıfının üst sınıfıdır (iki seviyeli hiyerarşi).
    /// </summary>
    public class Personel : Kisi
    {
        [Required(ErrorMessage = "İşe giriş tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "İşe Giriş Tarihi")]
        public DateTime IseGirisTarihi { get; set; } = DateTime.Today;

        [Range(0, 1000000, ErrorMessage = "Maaş 0 - 1.000.000 aralığında olmalıdır.")]
        [Display(Name = "Maaş")]
        public decimal Maas { get; set; }

        [Required(ErrorMessage = "Pozisyon zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Pozisyon")]
        public string Pozisyon { get; set; } = string.Empty;
    }
}
