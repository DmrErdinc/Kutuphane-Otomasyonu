using KutuphaneOtomasyon_Entity.Enums;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace KutuphaneOtomasyon_Entity.Entities
{
    public class Uye
    {
        [Key]
        public int UyeId { get; set; }

        [Required]
        [StringLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]

        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string Telefon { get; set; } = string.Empty;

        public DateTime KatilmaTarihi { get; set; } = DateTime.Now;

        [Required]
        public UyeDurumu Durum { get; set; } = UyeDurumu.Aktif;

        [Required]
        public UyeTuru Tur { get; set; } = UyeTuru.Okuyucu;

        // Puanlama sistemi - başlangıç 100 puan
        public int Puan { get; set; } = 100;

        // Toplam ödenmemiş ceza tutarı (TL)
        public decimal ToplamCeza { get; set; } = 0;

        public ICollection<Odunc>? Oduncler { get; set; }
        public ICollection<GecikmeCeza>? Cezalar { get; set; }
    }
}
