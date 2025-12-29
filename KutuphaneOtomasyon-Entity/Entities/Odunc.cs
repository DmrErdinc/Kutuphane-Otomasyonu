using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneOtomasyon_Entity.Entities
{
    public class Odunc
    {
        [Key]
        public int OduncId { get; set; }

        [Required]
        public int KopyaId { get; set; }

        [ForeignKey("KopyaId")]
        public KitapKopya? Kopya { get; set; }

        [Required]
        public int UyeId { get; set; }

        [ForeignKey("UyeId")]
        public Uye? Uye { get; set; }

        [Required]
        public DateTime VerilmeTarihi { get; set; } = DateTime.Now;

        [Required]
        public DateTime SonTeslimTarihi { get; set; }

        public DateTime? IadeTarihi { get; set; }
    }
}
