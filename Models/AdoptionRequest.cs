using System;
using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    public class AdoptionRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string RequesterName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta adresi.")]
        [Display(Name = "E-posta")]
        public string RequesterEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçersiz telefon numarası.")]
        [Display(Name = "Telefon")]
        public string RequesterPhone { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Başvuru Tarihi")]
        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Başvuru Durumu")]
        public string Status { get; set; } = "Beklemede"; // Beklemede, Onaylandı, Reddedildi

        [Display(Name = "Başvuru Notları")]
        public string Notes { get; set; } = string.Empty;

        // Foreign key to Animal
        [Required]
        [Display(Name = "Sahiplenilecek Hayvan")]
        public int AnimalId { get; set; }

        // Navigation Property
        public virtual Animal? Animal { get; set; }
    }
}
