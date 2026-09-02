using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Aşı türü tanım tablosu (Kuduz, Karma, Bordetella vb.).
    /// Güçlü varlıktır: kendi başına kimliği vardır ve başka bir varlığa varoluşsal bağımlı değildir.
    /// </summary>
    public class AsiTuru
    {
        public int AsiTuruId { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(80, ErrorMessage = "Aşı adı en fazla 80 karakter olabilir.")]
        [Display(Name = "Aşı Adı")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Zorunlu mu?")]
        public bool ZorunluMu { get; set; }

        [Range(0, 3650, ErrorMessage = "Tekrar periyodu 0 - 3650 gün aralığında olmalıdır.")]
        [Display(Name = "Tekrar Periyodu (gün)")]
        public int TekrarPeriyoduGun { get; set; } // 0 => tek doz, tekrarı yok

        // Navigation Property
        public virtual ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    }
}
