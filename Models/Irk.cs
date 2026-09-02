using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    public class Irk
    {
        public int IrkId { get; set; }

        [Required(ErrorMessage = "Irk adı zorunludur.")]
        [StringLength(80, ErrorMessage = "Irk adı en fazla 80 karakter olabilir.")]
        [Display(Name = "Irk Adı")]
        public string IrkAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür seçimi zorunludur.")]
        [Display(Name = "Türü")]
        public int TurId { get; set; }

        [Range(1, 80, ErrorMessage = "Ortalama yaşam süresi 1-80 yıl aralığında olmalıdır.")]
        [Display(Name = "Ortalama Yaşam Süresi (yıl)")]
        public int OrtalamaYasamSuresi { get; set; }

        // Navigation Properties
        public virtual Tur? Tur { get; set; }

        public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();
    }
}
