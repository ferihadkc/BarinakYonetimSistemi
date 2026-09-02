using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// M:N ara tablosu (junction / associative table): bir hayvanın birden çok etiketi,
    /// bir etiketin birden çok hayvanı olabilir.
    /// Birincil anahtar bileşiktir: (HayvanId, EtiketId) — aynı etiket aynı hayvana
    /// iki kez atanamaz. AsiKaydi ve KafesYerlesim'den farkı, kısmi anahtarının
    /// olmaması ve tamamen iki yabancı anahtardan oluşmasıdır.
    /// </summary>
    public class HayvanEtiket
    {
        [Display(Name = "Hayvan")]
        public int HayvanId { get; set; }

        [Display(Name = "Etiket")]
        public int EtiketId { get; set; }

        // Navigation Properties
        public virtual Animal? Hayvan { get; set; }

        public virtual Etiket? Etiket { get; set; }
    }
}
