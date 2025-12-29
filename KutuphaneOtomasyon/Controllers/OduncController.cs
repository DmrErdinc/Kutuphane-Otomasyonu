using KutuphaneOtomasyon_Bussiness.Abstract;
using KutuphaneOtomasyon_Dto.Dtos.OduncDtos;
using KutuphaneOtomasyon_DataAccess.Context;
using KutuphaneOtomasyon_Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneOtomasyon.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class OduncController : ControllerBase
    {
        private readonly IOduncService _oduncService;
        private readonly KutuphaneDbContext _context;

        public OduncController(IOduncService oduncService, KutuphaneDbContext context)
        {
            _oduncService = oduncService;
            _context = context;
        }

        [HttpGet("MevcutKopyalar")]
        public async Task<IActionResult> MevcutKopyalar()
        {
            var values = await _context.KitapKopyalari
                .Include(x => x.Kitap)
                .Where(x => x.Durum == KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.Mevcut)
                .Select(x => new
                {
                    KopyaId = x.KopyaId,
                    KitapBaslik = x.Kitap != null ? x.Kitap.Baslik : "Bilinmeyen Kitap",
                    RafKonumu = x.RafKonumu ?? "Belirtilmemiş"
                })
                .ToListAsync();
            
            return Ok(values);
        }

        [HttpGet("TestKopyalar")]
        public async Task<IActionResult> TestKopyalar()
        {
            var allCopies = await _context.KitapKopyalari
                .Include(x => x.Kitap)
                .Select(x => new
                {
                    KopyaId = x.KopyaId,
                    KitapId = x.KitapId,
                    KitapBaslik = x.Kitap != null ? x.Kitap.Baslik : "NULL",
                    RafKonumu = x.RafKonumu,
                    Durum = x.Durum,
                    DurumText = x.Durum.ToString()
                })
                .ToListAsync();
            
            return Ok(new { 
                TotalCopies = allCopies.Count,
                Copies = allCopies 
            });
        }

        [HttpGet]
        public async Task<IActionResult> TumOduncler()
        {
            var values = await _context.Oduncler
                .Include(x => x.Uye)
                .Include(x => x.Kopya)
                    .ThenInclude(k => k!.Kitap)
                .Select(x => new OduncListeleDto
                {
                    OduncId = x.OduncId,
                    UyeAdSoyad = x.Uye!.AdSoyad,
                    KitapBaslik = x.Kopya!.Kitap!.Baslik,
                    VerilmeTarihi = x.VerilmeTarihi,
                    SonTeslimTarihi = x.SonTeslimTarihi,
                    IadeTarihi = x.IadeTarihi,
                    GecikmeGunSayisi = x.IadeTarihi == null && DateTime.Now > x.SonTeslimTarihi 
                        ? (int)(DateTime.Now - x.SonTeslimTarihi).TotalDays : 0
                }).ToListAsync();
            return Ok(values);
        }

        [HttpPost("OduncVer")]
        public async Task<IActionResult> OduncVer(OduncAlDto dto)
        {
            try 
            {
                // Üye durumu kontrolü
                var uye = await _context.Uyeler.FindAsync(dto.UyeId);
                if (uye == null)
                    return BadRequest("Üye bulunamadı.");

                if (uye.Durum == KutuphaneOtomasyon_Entity.Enums.UyeDurumu.AskiyaAlindi)
                    return BadRequest("⛔ Bu üye askıya alınmış! Kitap ödünç verilemez.");

                if (uye.Durum == KutuphaneOtomasyon_Entity.Enums.UyeDurumu.Pasif)
                    return BadRequest("⛔ Bu üye pasif durumda! Kitap ödünç verilemez.");

                // Toplam ceza kontrolü - 50 TL üzeri borcu varsa kitap verilmez
                if (uye.ToplamCeza > 50)
                    return BadRequest($"⚠️ Bu üyenin {uye.ToplamCeza:C2} ödenmemiş cezası var. Önce cezayı ödemesi gerekiyor.");

                await _oduncService.TBorrowBookAsync(dto.UyeId, dto.KopyaId);
                return Ok("Ödünç verme işlemi başarıyla tamamlandı.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("IadeAl/{loanId}")]
        public async Task<IActionResult> IadeAl(int loanId)
        {
            try
            {
                // Önce ödünç kaydını kontrol et
                var odunc = await _context.Oduncler
                    .Include(o => o.Uye)
                    .Include(o => o.Kopya)
                    .FirstOrDefaultAsync(o => o.OduncId == loanId);

                if (odunc == null)
                    return NotFound("Ödünç kaydı bulunamadı.");

                if (odunc.IadeTarihi != null)
                    return BadRequest("Bu kitap zaten iade edilmiş.");

                GecikmeCeza? ceza = null;
                int gecikmeGun = 0;

                // Gecikme kontrolü
                if (DateTime.Now > odunc.SonTeslimTarihi)
                {
                    gecikmeGun = (int)(DateTime.Now - odunc.SonTeslimTarihi).TotalDays;
                    
                    if (gecikmeGun > 0)
                    {
                        // Günlük ceza: 5 TL, Puan düşümü: gün başına 2 puan
                        decimal gunlukCeza = 5.00m;
                        int puanDusumu = 2;

                        ceza = new GecikmeCeza
                        {
                            OduncId = loanId,
                            UyeId = odunc.UyeId,
                            GecikmeGunSayisi = gecikmeGun,
                            GunlukCezaTutari = gunlukCeza,
                            ToplamCezaTutari = gecikmeGun * gunlukCeza,
                            DusulenPuan = gecikmeGun * puanDusumu,
                            OlusturmaTarihi = DateTime.Now,
                            OdenmeDurumu = false
                        };

                        // Ceza kaydı oluştur
                        _context.GecikmeCezalari.Add(ceza);

                        // Üye bilgilerini güncelle
                        if (odunc.Uye != null)
                        {
                            odunc.Uye.ToplamCeza += ceza.ToplamCezaTutari;
                            odunc.Uye.Puan = Math.Max(0, odunc.Uye.Puan - ceza.DusulenPuan); // Minimum 0 puan
                            _context.Uyeler.Update(odunc.Uye);
                        }
                    }
                }

                // İade işlemini gerçekleştir
                await _oduncService.TReturnBookAsync(loanId);

                // KARIŞIKLIK ÖNLEME: Kopya durumunu burada da garantiye al
                // Repo'daki transaction bazen context takibini karıştırabilir.
                // Burada manuel olarak tekrar yükleyip durumu güncelliyoruz.
                if (odunc.Kopya != null)
                {
                    odunc.Kopya.Durum = KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.Mevcut;
                    _context.Entry(odunc.Kopya).State = EntityState.Modified;
                }
                else
                {
                     var copyToFix = await _context.KitapKopyalari.FindAsync(odunc.KopyaId);
                     if (copyToFix != null)
                     {
                         copyToFix.Durum = KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.Mevcut;
                         _context.KitapKopyalari.Update(copyToFix);
                     }
                }

                await _context.SaveChangesAsync();

                if (ceza != null)
                {
                    return Ok(new 
                    { 
                        Mesaj = "İade işlemi tamamlandı.",
                        Uyari = $"⚠️ {gecikmeGun} gün gecikme tespit edildi!",
                        CezaTutari = $"{ceza.ToplamCezaTutari:C2}",
                        DusulenPuan = ceza.DusulenPuan,
                        CezaId = ceza.CezaId
                    });
                }

                return Ok(new { Mesaj = "İade işlemi başarıyla tamamlandı. Zamanında teslim için teşekkürler! 🎉" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("AktifOduncler")]
        public async Task<IActionResult> AktifOduncler()
        {
            // vw_active_loans view sorgusu
            var values = await _context.Oduncler
                .Where(x => x.IadeTarihi == null)
                .Include(x => x.Uye)
                .Include(x => x.Kopya)
                    .ThenInclude(k => k!.Kitap)
                .Select(x => new AktifOduncListeleDto
                {
                    OduncId = x.OduncId,
                    UyeAdSoyad = x.Uye!.AdSoyad,
                    KitapBaslik = x.Kopya!.Kitap!.Baslik,
                    SonTeslimTarihi = x.SonTeslimTarihi,
                    GecikmeGunSayisi = (int)(DateTime.Now - x.SonTeslimTarihi).TotalDays
                }).ToListAsync();
            return Ok(values);
        }

        [HttpGet("EnCokOkunanlar")]
        public async Task<IActionResult> EnCokOkunanlar()
        {
            // vw_top_books_last30 view mantigi
            var result = await _context.Oduncler
                .Where(o => o.VerilmeTarihi >= DateTime.Now.AddDays(-30))
                .GroupBy(o => o.Kopya!.Kitap!.Baslik)
                .Select(g => new
                {
                    Baslik = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync();
            return Ok(result);
        }

        [HttpGet("UyeBazindaOdunc")]
        public async Task<IActionResult> UyeBazindaOdunc()
        {
            var result = await _context.Oduncler
                .Include(x => x.Uye)
                .GroupBy(o => o.Uye!.AdSoyad)
                .Select(g => new
                {
                    UyeAd = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToListAsync();
            return Ok(result);
        }

        [HttpPost("UyeCezasiOde/{uyeId}")]
        public async Task<IActionResult> UyeCezasiOde(int uyeId)
        {
            var uye = await _context.Uyeler.FindAsync(uyeId);
            if (uye == null)
                return NotFound("Üye bulunamadı.");

            // Find unpaid fines
            var unpaidFines = await _context.GecikmeCezalari
                .Where(x => x.UyeId == uyeId && !x.OdenmeDurumu)
                .ToListAsync();

            if (!unpaidFines.Any() && uye.ToplamCeza == 0)
                return BadRequest("Bu üyenin ödenmemiş cezası bulunmamaktadır.");

            // Mark as paid
            foreach (var fine in unpaidFines)
            {
                fine.OdenmeDurumu = true;
                fine.OdemeTarihi = DateTime.Now;
            }

            // Reset member total debt
            uye.ToplamCeza = 0;

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Ceza başarıyla ödendi. Üye tekrar kitap ödünç alabilir." });
        }
    }
}
