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
    public class CezaController : ControllerBase
    {
        private readonly KutuphaneDbContext _context;

        public CezaController(KutuphaneDbContext context)
        {
            _context = context;
        }

        // Tüm cezalar
        [HttpGet]
        public async Task<IActionResult> TumCezalar()
        {
            var cezalar = await _context.GecikmeCezalari
                .Include(c => c.Uye)
                .Include(c => c.Odunc)
                    .ThenInclude(o => o!.Kopya)
                        .ThenInclude(k => k!.Kitap)
                .OrderByDescending(c => c.OlusturmaTarihi)
                .Select(c => new
                {
                    c.CezaId,
                    UyeAdSoyad = c.Uye!.AdSoyad,
                    KitapBaslik = c.Odunc!.Kopya!.Kitap!.Baslik,
                    c.GecikmeGunSayisi,
                    c.ToplamCezaTutari,
                    c.DusulenPuan,
                    c.OdenmeDurumu,
                    c.OlusturmaTarihi,
                    c.OdemeTarihi
                })
                .ToListAsync();

            return Ok(cezalar);
        }

        // Ödenmemiş cezalar
        [HttpGet("Odenmemis")]
        public async Task<IActionResult> OdenmemisCezalar()
        {
            var cezalar = await _context.GecikmeCezalari
                .Include(c => c.Uye)
                .Include(c => c.Odunc)
                    .ThenInclude(o => o!.Kopya)
                        .ThenInclude(k => k!.Kitap)
                .Where(c => !c.OdenmeDurumu)
                .OrderByDescending(c => c.OlusturmaTarihi)
                .Select(c => new
                {
                    c.CezaId,
                    UyeAdSoyad = c.Uye!.AdSoyad,
                    KitapBaslik = c.Odunc!.Kopya!.Kitap!.Baslik,
                    c.GecikmeGunSayisi,
                    c.ToplamCezaTutari,
                    c.DusulenPuan,
                    c.OlusturmaTarihi
                })
                .ToListAsync();

            return Ok(cezalar);
        }

        // Üyeye ait cezalar
        [HttpGet("Uye/{uyeId}")]
        public async Task<IActionResult> UyeCezalari(int uyeId)
        {
            var uye = await _context.Uyeler.FindAsync(uyeId);
            if (uye == null)
                return NotFound("Üye bulunamadı.");

            var cezalar = await _context.GecikmeCezalari
                .Include(c => c.Odunc)
                    .ThenInclude(o => o!.Kopya)
                        .ThenInclude(k => k!.Kitap)
                .Where(c => c.UyeId == uyeId)
                .OrderByDescending(c => c.OlusturmaTarihi)
                .Select(c => new
                {
                    c.CezaId,
                    KitapBaslik = c.Odunc!.Kopya!.Kitap!.Baslik,
                    c.GecikmeGunSayisi,
                    c.ToplamCezaTutari,
                    c.DusulenPuan,
                    c.OdenmeDurumu,
                    c.OlusturmaTarihi,
                    c.OdemeTarihi
                })
                .ToListAsync();

            return Ok(new
            {
                Uye = new
                {
                    uye.UyeId,
                    uye.AdSoyad,
                    uye.Puan,
                    uye.ToplamCeza,
                    OdenmemisBorc = cezalar.Where(c => !c.OdenmeDurumu).Sum(c => c.ToplamCezaTutari)
                },
                Cezalar = cezalar
            });
        }

        // Ceza ödeme
        [HttpPost("Ode/{cezaId}")]
        public async Task<IActionResult> CezaOde(int cezaId)
        {
            var ceza = await _context.GecikmeCezalari
                .Include(c => c.Uye)
                .FirstOrDefaultAsync(c => c.CezaId == cezaId);

            if (ceza == null)
                return NotFound("Ceza kaydı bulunamadı.");

            if (ceza.OdenmeDurumu)
                return BadRequest("Bu ceza zaten ödenmiş.");

            // Cezayı ödenmiş olarak işaretle
            ceza.OdenmeDurumu = true;
            ceza.OdemeTarihi = DateTime.Now;

            // Üyenin toplam cezasından düş
            if (ceza.Uye != null)
            {
                ceza.Uye.ToplamCeza = Math.Max(0, ceza.Uye.ToplamCeza - ceza.ToplamCezaTutari);
                _context.Uyeler.Update(ceza.Uye);
            }

            _context.GecikmeCezalari.Update(ceza);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mesaj = "Ceza ödemesi başarıyla alındı. ✅",
                OdenenTutar = ceza.ToplamCezaTutari,
                OdemeTarihi = ceza.OdemeTarihi
            });
        }

        // Üye puan sıralaması
        [HttpGet("PuanSiralamasi")]
        public async Task<IActionResult> PuanSiralamasi()
        {
            var uyeler = await _context.Uyeler
                .OrderByDescending(u => u.Puan)
                .Take(20)
                .Select(u => new
                {
                    u.UyeId,
                    u.AdSoyad,
                    u.Puan,
                    u.ToplamCeza,
                    ToplamOdunc = _context.Oduncler.Count(o => o.UyeId == u.UyeId),
                    Durum = u.Puan >= 80 ? "🏆 Altın" : u.Puan >= 50 ? "🥈 Gümüş" : u.Puan >= 20 ? "🥉 Bronz" : "⚠️ Uyarı"
                })
                .ToListAsync();

            return Ok(uyeler);
        }

        // İstatistikler
        [HttpGet("Istatistikler")]
        public async Task<IActionResult> Istatistikler()
        {
            var toplamCeza = await _context.GecikmeCezalari.SumAsync(c => c.ToplamCezaTutari);
            var tahsilEdilen = await _context.GecikmeCezalari.Where(c => c.OdenmeDurumu).SumAsync(c => c.ToplamCezaTutari);
            var bekleyen = toplamCeza - tahsilEdilen;
            var toplamCezaSayisi = await _context.GecikmeCezalari.CountAsync();
            var odenmemisCezaSayisi = await _context.GecikmeCezalari.CountAsync(c => !c.OdenmeDurumu);

            return Ok(new
            {
                ToplamCezaTutari = toplamCeza,
                TahsilEdilenTutar = tahsilEdilen,
                BekleyenTutar = bekleyen,
                ToplamCezaSayisi = toplamCezaSayisi,
                OdenmemisCezaSayisi = odenmemisCezaSayisi,
                TahsilOrani = toplamCeza > 0 ? Math.Round((tahsilEdilen / toplamCeza) * 100, 2) : 0
            });
        }
    }
}
