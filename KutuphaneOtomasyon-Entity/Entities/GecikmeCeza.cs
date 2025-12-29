using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneOtomasyon_Entity.Entities
{
    public class GecikmeCeza
    {
        [Key]
        public int CezaId { get; set; }

        [Required]
        public int OduncId { get; set; }

        [Required]
        public int UyeId { get; set; }

        // Gecikilen gün sayısı
        public int GecikmeGunSayisi { get; set; }

        // Günlük ceza tutarı (TL) - varsayılan 5 TL
        [Column(TypeName = "decimal(18,2)")]
        public decimal GunlukCezaTutari { get; set; } = 5.00m;

        // Toplam ceza tutarı
        [Column(TypeName = "decimal(18,2)")]
        public decimal ToplamCezaTutari { get; set; }

        // Düşülen puan (her gün için 2 puan)
        public int DusulenPuan { get; set; }

        // Cezanın oluşturulma tarihi
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Cezanın ödenip ödenmediği
        public bool OdenmeDurumu { get; set; } = false;

        // Ödeme tarihi
        public DateTime? OdemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OduncId")]
        public Odunc? Odunc { get; set; }

        [ForeignKey("UyeId")]
        public Uye? Uye { get; set; }
    }
}
