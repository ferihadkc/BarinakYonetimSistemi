using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Fiziksel barınak tesisi. Bölüm -> Kafes -> KafesYerlesim zincirinin kökü.
    /// </summary>
    public class Barinak
    {
        public int BarinakId { get; set; }

        [Required(ErrorMessage = "Barınak adı zorunludur.")]
        [StringLength(120, ErrorMessage = "Barınak adı en fazla 120 karakter olabilir.")]
        [Display(Name = "Barınak Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(250, ErrorMessage = "Adres en fazla 250 karakter olabilir.")]
        [Display(Name = "Adres")]
        public string Adres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir zorunludur.")]
        [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir.")]
        [Display(Name = "Şehir")]
        public string Sehir { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "Kapasite 1 - 10000 aralığında olmalıdır.")]
        [Display(Name = "Toplam Kapasite")]
        public int Kapasite { get; set; }

        // Navigation Property
        public virtual ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
    }
}
