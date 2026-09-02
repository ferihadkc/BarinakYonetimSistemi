using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Tedavi kaydı. AsiKaydi'nin aksine güçlü varlıktır: kendi yapay birincil anahtarı (TedaviId) vardır,
    /// hayvan ve veteriner ilişkileri normal yabancı anahtarlardır.
    /// </summary>
    public class Tedavi
    {
        public int TedaviId { get; set; }

        [Required(ErrorMessage = "Hayvan seçimi zorunludur.")]
        [Display(Name = "Hayvan")]
        public int HayvanId { get; set; }

        [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
        [Display(Name = "Tedaviyi Yapan Veteriner")]
        public int VeterinerId { get; set; }

        [Required(ErrorMessage = "Tedavi başlangıç tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Başlangıç Tarihi")]
        public DateTime BaslangicTarihi { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Bitiş Tarihi")]
        public DateTime? BitisTarihi { get; set; } // NULL => tedavi hâlâ sürüyor

        [Required(ErrorMessage = "Teşhis zorunludur.")]
        [StringLength(200, ErrorMessage = "Teşhis en fazla 200 karakter olabilir.")]
        [Display(Name = "Teşhis")]
        public string Teshis { get; set; } = string.Empty;

        [Range(0, 999999.99, ErrorMessage = "Maliyet negatif olamaz.")]
        [Display(Name = "Maliyet (TL)")]
        public decimal Maliyet { get; set; }

        // Navigation Properties
        public virtual Animal? Hayvan { get; set; }

        public virtual Veteriner? Veteriner { get; set; }
    }
}
