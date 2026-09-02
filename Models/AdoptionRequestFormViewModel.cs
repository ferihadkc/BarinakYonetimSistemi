using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Sahiplenme başvuru formu; tek ekranda hem başvuran kişinin (Sahiplenen) hem de
    /// talebin (AdoptionRequest) bilgilerini topladığı için ayrı bir view model kullanılıyor.
    /// </summary>
    public class AdoptionRequestFormViewModel
    {
        [Required]
        public int AnimalId { get; set; }

        public Animal? Animal { get; set; }

        // --- Kisi bilgileri ---

        [Required(ErrorMessage = "T.C. Kimlik numarası zorunludur.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "T.C. Kimlik numarası 11 haneli olmalıdır.")]
        [Display(Name = "T.C. Kimlik No")]
        public string TCKimlik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100)]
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
        [StringLength(250)]
        [Display(Name = "Adres")]
        public string Adres { get; set; } = string.Empty;

        // --- Sahiplenen bilgileri ---

        [Required(ErrorMessage = "Ev tipi zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Ev Tipi")]
        public string EvTipi { get; set; } = "Apartman Dairesi";

        [Display(Name = "Bahçe Var mı?")]
        public bool BahceVarMi { get; set; }

        [StringLength(500)]
        [Display(Name = "Önceki Hayvan Deneyimi")]
        public string? OncekiDeneyim { get; set; }

        // --- Talep bilgileri ---

        [Display(Name = "Başvuru Notları")]
        public string Notes { get; set; } = string.Empty;
    }
}
