using KutuphaneOtomasyon_Bussiness.Abstract;
using KutuphaneOtomasyon_Entity.Entities;
using KutuphaneOtomasyon_Entity.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KutuphaneOtomasyon_DataAccess.Context;

namespace KutuphaneOtomasyon.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class KitapKopyaController : ControllerBase
    {
        private readonly KutuphaneDbContext _context;

        public KitapKopyaController(KutuphaneDbContext context)
        {
            _context = context;
        }

        [HttpGet("{kitapId}")]
        public async Task<IActionResult> KitapKopyalari(int kitapId)
        {
            var values = await _context.KitapKopyalari
                .Where(x => x.KitapId == kitapId && x.Durum != KopyaDurumu.EnvanterdenDusuruldu)
                .ToListAsync();
            return Ok(values);
        }

        [HttpPost]
        public async Task<IActionResult> KopyaEkle(KitapKopya kopya)
        {
            _context.KitapKopyalari.Add(kopya);
            await _context.SaveChangesAsync();
            return Ok("Kopya başarıyla eklendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> KopyaSil(int id)
        {
            var copy = await _context.KitapKopyalari.FindAsync(id);
            if (copy == null) return NotFound();

            // ÖDÜNÇ KONTROLÜ: Ödünçteki kitap SİLİNEMEZ/GİZLENEMEZ.
            if (copy.Durum == KopyaDurumu.OduncVerildi)
            {
                return BadRequest("⚠️ Bu kopya şu anda ÖDÜNÇTE olduğu için işlem yapılamaz! Önce iade almanız gerekmektedir.");
            }

            // SOFT DELETE: Kaydı silmek yerine "Envanterden Düşürüldü" olarak işaretliyoruz.
            // Bu sayede geçmiş raporlar ve ödünç logları SİLİNMEZ.
            copy.Durum = KopyaDurumu.EnvanterdenDusuruldu;
            
            _context.KitapKopyalari.Update(copy);
            await _context.SaveChangesAsync();
            return Ok("Kopya envanterden düşürüldü (Raporlar için saklanıyor).");
        }
    }
}
