using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// ZAYIF VARLIK (weak entity).
    /// Kendi başına bir kimliği yoktur; yalnızca ait olduğu hayvanla birlikte anlam kazanır.
    /// Birincil anahtar bileşiktir: (HayvanId, DozNo)
    ///   - HayvanId : sahip (owner) varlığa işaret eden tanımlayıcı yabancı anahtar
    ///   - DozNo    : kısmi anahtar (partial key), yalnızca aynı hayvanın kayıtları içinde ayırt edicidir
    /// Hayvan silindiğinde aşı kayıtları da silinir (identifying relationship => CASCADE).
    /// </summary>
    public class AsiKaydi
    {
        [Display(Name = "Hayvan")]
        public int HayvanId { get; set; }

        [Display(Name = "Doz No")]
        [Range(1, 50, ErrorMessage = "Doz numarası 1 - 50 aralığında olmalıdır.")]
        public int DozNo { get; set; }

        [Required(ErrorMessage = "Aşı türü zorunludur.")]
        [Display(Name = "Aşı Türü")]
        public int AsiTuruId { get; set; }

        [Required(ErrorMessage = "Aşıyı yapan veteriner zorunludur.")]
        [Display(Name = "Uygulayan Veteriner")]
        public int VeterinerId { get; set; }

        [Required(ErrorMessage = "Aşı tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Aşı Tarihi")]
        public DateTime Tarih { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Doz Tarihi")]
        public DateTime? SonrakiDozTarihi { get; set; }

        // Navigation Properties
        public virtual Animal? Hayvan { get; set; }

        public virtual AsiTuru? AsiTuru { get; set; }

        public virtual Veteriner? Veteriner { get; set; }
    }
}
