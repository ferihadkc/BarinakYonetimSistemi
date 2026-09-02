using System;
using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    public class AdoptionRequest
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Başvuru Tarihi")]
        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        [Display(Name = "Başvuru Durumu")]
        public string Status { get; set; } = "Beklemede"; // Beklemede, Onaylandı, Reddedildi

        [Display(Name = "Başvuru Notları")]
        public string Notes { get; set; } = string.Empty;

        // Foreign key to Animal
        [Required]
        [Display(Name = "Sahiplenilecek Hayvan")]
        public int AnimalId { get; set; }

        // Foreign key to Sahiplenen: başvuran kişi artık Kisi hiyerarşisinde tutuluyor.
        [Required]
        [Display(Name = "Başvuran Kişi")]
        public int SahiplenenId { get; set; }

        // Navigation Properties
        public virtual Animal? Animal { get; set; }

        public virtual Sahiplenen? Sahiplenen { get; set; }
    }
}
