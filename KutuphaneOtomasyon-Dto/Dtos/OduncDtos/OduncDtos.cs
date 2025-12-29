namespace KutuphaneOtomasyon_Dto.Dtos.OduncDtos
{
    public class OduncAlDto
    {
        public int UyeId { get; set; }
        public int KopyaId { get; set; }
    }

    public class OduncListeleDto
    {
        public int OduncId { get; set; }
        public string UyeAdSoyad { get; set; } = string.Empty;
        public string KitapBaslik { get; set; } = string.Empty;
        public DateTime VerilmeTarihi { get; set; }
        public DateTime SonTeslimTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }
        public int GecikmeGunSayisi { get; set; }
    }

    public class AktifOduncListeleDto
    {
        public int OduncId { get; set; }
        public string UyeAdSoyad { get; set; } = string.Empty;
        public string KitapBaslik { get; set; } = string.Empty;
        public DateTime SonTeslimTarihi { get; set; }
        public int GecikmeGunSayisi { get; set; }
    }
}
