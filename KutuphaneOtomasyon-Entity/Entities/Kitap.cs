using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace KutuphaneOtomasyon_Entity.Entities
{
    public class Kitap
    {
        [Key]
        public int KitapId { get; set; }

        [Required]
        [StringLength(20)]
        public string Isbn { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Baslik { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Yazar { get; set; } = string.Empty;

        public int YayinYili { get; set; }

        [StringLength(100)]
        public string Kategori { get; set; } = string.Empty;

        public ICollection<KitapKopya>? Kopyalar { get; set; }
    }
}
