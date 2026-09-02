using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Barınak içindeki bölüm (kedi evi, köpek padoğu vb.).
    /// Her bölüm belirli bir türe tahsis edilir; bu yüzden Tur tablosuna da bağlıdır.
    /// </summary>
    public class Bolum
    {
        public int BolumId { get; set; }

        [Required(ErrorMessage = "Barınak seçimi zorunludur.")]
        [Display(Name = "Barınak")]
        public int BarinakId { get; set; }

        [Required(ErrorMessage = "Bölüm adı zorunludur.")]
        [StringLength(80, ErrorMessage = "Bölüm adı en fazla 80 karakter olabilir.")]
        [Display(Name = "Bölüm Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür seçimi zorunludur.")]
        [Display(Name = "Tahsis Edilen Tür")]
        public int TurId { get; set; }

        // Navigation Properties
        public virtual Barinak? Barinak { get; set; }

        public virtual Tur? Tur { get; set; }

        public virtual ICollection<Kafes> Kafesler { get; set; } = new List<Kafes>();
    }
}
