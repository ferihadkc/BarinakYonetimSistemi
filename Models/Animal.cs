using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    public class Animal
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(60, ErrorMessage = "Hayvan adı en fazla 60 karakter olabilir.")]
        [Display(Name = "Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk/Cins seçimi zorunludur.")]
        [Display(Name = "Irkı / Cinsi")]
        public int IrkId { get; set; }

        [Required(ErrorMessage = "Yaş zorunludur.")]
        [Range(0, 30, ErrorMessage = "Yaş 0-30 aralığında olmalıdır.")] // CK_Animals_Age ile aynı aralık
        [Display(Name = "Yaşı")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Cinsiyet zorunludur.")]
        [StringLength(10)]
        [Display(Name = "Cinsiyet")]
        public string Cinsiyet { get; set; } = "Erkek"; // Erkek, Dişi

        [Range(0.01, 999.99, ErrorMessage = "Kilo 0,01 - 999,99 kg aralığında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public decimal Kilo { get; set; }

        [StringLength(20, ErrorMessage = "Mikroçip numarası en fazla 20 karakter olabilir.")]
        [Display(Name = "Mikroçip No")]
        public string? MikrocipNo { get; set; }

        [Display(Name = "Kısırlaştırıldı mı?")]
        public bool KisirlastirildiMi { get; set; }

        [Required(ErrorMessage = "Barınağa giriş tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Barınağa Giriş Tarihi")]
        public DateTime BarinagaGirisTarihi { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Sahiplendirilme Tarihi")]
        public DateTime? SahiplendirilmeTarihi { get; set; }

        [Required(ErrorMessage = "Sağlık durumu zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Sağlık Durumu")]
        public string HealthStatus { get; set; } = "Sağlıklı"; // Sağlıklı, Kritik, Tedavi Altında, vb.

        [Required(ErrorMessage = "Sahiplenme durumu zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Sahiplenme Durumu")]
        public string AdoptionStatus { get; set; } = "Sahiplendirilebilir"; // Sahiplendirilebilir, Sahiplendirildi, Beklemede

        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Fotoğraf URL")]
        public string ImageUrl { get; set; } = "/images/default-animal.jpg";

        // Navigation Property: Every animal belongs to exactly one breed (which in turn belongs to a species).
        public virtual Irk? Irk { get; set; }

        // Navigation Property: A single animal can have multiple adoption requests.
        public virtual ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();

        // Navigation Property: vaccination records are weak entities owned by this animal.
        public virtual ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();

        // Navigation Property: treatment records belonging to this animal.
        public virtual ICollection<Tedavi> Tedaviler { get; set; } = new List<Tedavi>();

        // Navigation Property: cage placement history (weak entity).
        public virtual ICollection<KafesYerlesim> KafesYerlesimleri { get; set; } = new List<KafesYerlesim>();

        // Navigation Property: many-to-many link to descriptive tags.
        public virtual ICollection<HayvanEtiket> HayvanEtiketleri { get; set; } = new List<HayvanEtiket>();
    }
}
