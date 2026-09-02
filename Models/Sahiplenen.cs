using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// Alt sınıf: sahiplenme başvurusunda bulunan kişi. "Sahiplenenler" tablosuna yazılır.
    /// </summary>
    public class Sahiplenen : Kisi
    {
        [Required(ErrorMessage = "Ev tipi zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Ev Tipi")]
        public string EvTipi { get; set; } = "Apartman Dairesi"; // Apartman Dairesi, Müstakil Ev, Villa

        [Display(Name = "Bahçe Var mı?")]
        public bool BahceVarMi { get; set; }

        [StringLength(500, ErrorMessage = "Önceki deneyim en fazla 500 karakter olabilir.")]
        [Display(Name = "Önceki Hayvan Deneyimi")]
        public string? OncekiDeneyim { get; set; }

        // Navigation Property: A single adopter can submit multiple adoption requests.
        public virtual ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    }
}
