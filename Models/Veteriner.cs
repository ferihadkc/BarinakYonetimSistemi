using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Alt sınıfın alt sınıfı: Personel -> Veteriner. "Veterinerler" tablosuna yazılır.
    /// Bir veteriner satırı Kisiler + Personeller + Veterinerler tablolarının üçünde birden yer alır.
    /// </summary>
    public class Veteriner : Personel
    {
        [Required(ErrorMessage = "Diploma numarası zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Diploma No")]
        public string DiplomaNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(80)]
        [Display(Name = "Uzmanlık Alanı")]
        public string Uzmanlik { get; set; } = string.Empty;

        // Navigation Properties
        public virtual ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();

        public virtual ICollection<Tedavi> Tedaviler { get; set; } = new List<Tedavi>();
    }
}
