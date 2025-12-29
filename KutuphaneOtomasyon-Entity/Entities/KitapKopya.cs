using KutuphaneOtomasyon_Entity.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace KutuphaneOtomasyon_Entity.Entities
{
    public class KitapKopya
    {
        [Key]
        public int KopyaId { get; set; }

        [Required]
        public int KitapId { get; set; }

        [ForeignKey("KitapId")]
        public Kitap? Kitap { get; set; }

        [StringLength(50)]
        public string RafKonumu { get; set; } = string.Empty;

        [Required]
        public KopyaDurumu Durum { get; set; } = KopyaDurumu.Mevcut;

        public ICollection<Odunc>? Oduncler { get; set; }
    }
}
