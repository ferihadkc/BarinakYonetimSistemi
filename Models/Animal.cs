using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    public class Animal
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [Display(Name = "Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur (örn. Köpek, Kedi).")]
        [Display(Name = "Türü")]
        public string Species { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk/Cins bilgisi zorunludur.")]
        [Display(Name = "Cinsi")]
        public string Breed { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yaş zorunludur.")]
        [Range(0, 100, ErrorMessage = "Geçersiz yaş aralığı.")]
        [Display(Name = "Yaşı")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Sağlık durumu zorunludur.")]
        [Display(Name = "Sağlık Durumu")]
        public string HealthStatus { get; set; } = "Sağlıklı"; // Sağlıklı, Kritik, Tedavi Altında, vb.

        [Required(ErrorMessage = "Sahiplenme durumu zorunludur.")]
        [Display(Name = "Sahiplenme Durumu")]
        public string AdoptionStatus { get; set; } = "Sahiplendirilebilir"; // Sahiplendirilebilir, Sahiplendirildi, Beklemede

        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Fotoğraf URL")]
        public string ImageUrl { get; set; } = "/images/default-animal.jpg";

        // Navigation Property: A single animal can have multiple adoption requests.
        public virtual ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    }
}
