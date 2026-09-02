using System.ComponentModel.DataAnnotations;

namespace BarinakYonetimSistemi.Models
{
    /// <summary>
    /// ZAYIF VARLIK (weak entity) + zamansal (temporal) kayıt.
    /// Bir hayvanın hangi kafeste, hangi tarih aralığında barındığını tutar.
    /// Birincil anahtar üç bileşenlidir: (HayvanId, KafesId, GirisTarihi)
    ///   - HayvanId    : sahip (owner) varlığa işaret eden tanımlayıcı yabancı anahtar
    ///   - KafesId     : yerleşimin yapıldığı kafes
    ///   - GirisTarihi : kısmi anahtar; aynı hayvan aynı kafese farklı tarihlerde tekrar girebilir
    /// CikisTarihi NULL ise hayvan hâlâ o kafeste bulunuyor demektir.
    /// </summary>
    public class KafesYerlesim
    {
        [Display(Name = "Hayvan")]
        public int HayvanId { get; set; }

        [Display(Name = "Kafes")]
        public int KafesId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Giriş Tarihi")]
        public DateTime GirisTarihi { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Çıkış Tarihi")]
        public DateTime? CikisTarihi { get; set; } // NULL => hayvan şu an bu kafeste

        // Navigation Properties
        public virtual Animal? Hayvan { get; set; }

        public virtual Kafes? Kafes { get; set; }
    }
}
