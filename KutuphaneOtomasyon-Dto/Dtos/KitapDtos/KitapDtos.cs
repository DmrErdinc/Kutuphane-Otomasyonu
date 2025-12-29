using System.ComponentModel.DataAnnotations;

namespace KutuphaneOtomasyon_Dto.Dtos.KitapDtos
{
    public class KitapEkleDto
    {
        [Required(ErrorMessage = "ISBN alanı zorunludur.")]
        [RegularExpression(@"^(?=(?:\D*\d){10}(?:(?:\D*\d){3})?$)[\d-]+$", ErrorMessage = "Geçersiz ISBN formatı. (10 veya 13 haneli olmalıdır)")]
        public string Isbn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kitap başlığı zorunludur.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Başlık 2 ile 200 karakter arasında olmalıdır.")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Yazar adı en fazla 100 karakter olabilir.")]
        public string Yazar { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Geçerli bir yayın yılı giriniz (1000-2100).")]
        public int YayinYili { get; set; }

        [Required(ErrorMessage = "Kategori alanı zorunludur.")]
        public string Kategori { get; set; } = string.Empty;
    }

    public class KitapGuncelleDto
    {
        public int KitapId { get; set; }

        [Required(ErrorMessage = "ISBN alanı zorunludur.")]
        [RegularExpression(@"^(?=(?:\D*\d){10}(?:(?:\D*\d){3})?$)[\d-]+$", ErrorMessage = "Geçersiz ISBN formatı.")]
        public string Isbn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kitap başlığı zorunludur.")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar adı zorunludur.")]
        public string Yazar { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Geçerli bir yayın yılı giriniz.")]
        public int YayinYili { get; set; }

        [Required(ErrorMessage = "Kategori alanı zorunludur.")]
        public string Kategori { get; set; } = string.Empty;
    }

    public class KitapListeleDto
    {
        public int KitapId { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Baslik { get; set; } = string.Empty;
        public string Yazar { get; set; } = string.Empty;
        public int YayinYili { get; set; }
        public string Kategori { get; set; } = string.Empty;
    }
}
