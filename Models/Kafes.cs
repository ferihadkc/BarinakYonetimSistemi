using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Bölüm içindeki tekil kafes/bölme. Kapasite alanı, aynı anda barındırılabilecek
    /// hayvan sayısını sınırlar (bu kural ileride veritabanı seviyesinde trigger ile zorlanabilir).
    /// </summary>
    public class Kafes
    {
        public int KafesId { get; set; }

        [Required(ErrorMessage = "Bölüm seçimi zorunludur.")]
        [Display(Name = "Bölüm")]
        public int BolumId { get; set; }

        [Required(ErrorMessage = "Kafes numarası zorunludur.")]
        [StringLength(20, ErrorMessage = "Kafes numarası en fazla 20 karakter olabilir.")]
        [Display(Name = "Kafes No")]
        public string KafesNo { get; set; } = string.Empty;

        [Range(1, 50, ErrorMessage = "Kapasite 1 - 50 aralığında olmalıdır.")]
        [Display(Name = "Kapasite")]
        public int Kapasite { get; set; }

        // Navigation Properties
        public virtual Bolum? Bolum { get; set; }

        public virtual ICollection<KafesYerlesim> KafesYerlesimleri { get; set; } = new List<KafesYerlesim>();
    }
}
