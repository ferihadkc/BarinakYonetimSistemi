using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Hayvan özelliği etiketi ("Çocuk Sever", "Apartman Uyumlu" vb.).
    /// Daha önce Animal.Description içinde serbest metin olarak gömülü duran bilgiyi
    /// normalize eder ve HayvanEtiket ara tablosu üzerinden M:N ilişki kurar.
    /// </summary>
    public class Etiket
    {
        public int EtiketId { get; set; }

        [Required(ErrorMessage = "Etiket adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Etiket adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Etiket Adı")]
        public string Ad { get; set; } = string.Empty;

        // Navigation Property
        public virtual ICollection<HayvanEtiket> HayvanEtiketleri { get; set; } = new List<HayvanEtiket>();
    }
}
