using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Üst sınıf (superclass). Barınakla ilişkisi olan her gerçek kişinin ortak nitelikleri burada tutulur.
    /// TPT mapping ile "Kisiler" tablosuna yazılır; alt sınıflar yalnızca kendi ek niteliklerini kendi
    /// tablolarında saklar ve aynı KisiId değerini birincil anahtar olarak paylaşır.
    /// </summary>
    public class Kisi
    {
        public int KisiId { get; set; }

        [Required(ErrorMessage = "T.C. Kimlik numarası zorunludur.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "T.C. Kimlik numarası 11 haneli olmalıdır.")]
        [Display(Name = "T.C. Kimlik No")]
        public string TCKimlik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta adresi.")]
        [StringLength(150)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçersiz telefon numarası.")]
        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(250, ErrorMessage = "Adres en fazla 250 karakter olabilir.")]
        [Display(Name = "Adres")]
        public string Adres { get; set; } = string.Empty;
    }
}
