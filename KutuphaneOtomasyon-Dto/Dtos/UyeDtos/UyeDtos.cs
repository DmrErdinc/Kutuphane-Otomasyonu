using KutuphaneOtomasyon_Entity.Enums;
using System.ComponentModel.DataAnnotations;

namespace KutuphaneOtomasyon_Dto.Dtos.UyeDtos
{
    public class UyeEkleDto
    {
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad Soyad 3-100 karakter arası olmalıdır.")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta formatı.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [RegularExpression(@"^(05|5)\d{9}$", ErrorMessage = "Geçersiz telefon formatı. (Örn: 05xx xxxxxxx)")]
        public string Telefon { get; set; } = string.Empty;

        public UyeDurumu Durum { get; set; } = UyeDurumu.Aktif;
        public UyeTuru Tur { get; set; } = UyeTuru.Okuyucu;
    }

    public class UyeGuncelleDto
    {
        public int UyeId { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta formatı.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [RegularExpression(@"^(05|5)\d{9}$", ErrorMessage = "Geçersiz telefon formatı.")]
        public string Telefon { get; set; } = string.Empty;

        public UyeDurumu Durum { get; set; }
        public UyeTuru Tur { get; set; }
    }

    public class UyeListeleDto
    {
        public int UyeId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string DurumText { get; set; } = string.Empty;
        public string TurText { get; set; } = string.Empty;
        public int Puan { get; set; } = 100;
        public decimal ToplamCeza { get; set; } = 0;
    }
}
