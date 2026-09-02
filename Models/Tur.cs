using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    public class Tur
    {
        public int TurId { get; set; }

        [Required(ErrorMessage = "Tür adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Tür adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Tür Adı")]
        public string TurAdi { get; set; } = string.Empty;

        // Navigation Property: A single species can have multiple breeds.
        public virtual ICollection<Irk> Irklar { get; set; } = new List<Irk>();

        // Navigation Property: shelter sections allocated to this species.
        public virtual ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
    }
}
