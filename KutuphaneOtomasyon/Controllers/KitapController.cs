using KutuphaneOtomasyon_Bussiness.Abstract;
using KutuphaneOtomasyon_Dto.Dtos.KitapDtos;
using KutuphaneOtomasyon_Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneOtomasyon.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KitapController : ControllerBase
    {
        private readonly IKitapService _kitapService;
        private readonly KutuphaneOtomasyon_DataAccess.Context.KutuphaneDbContext _context;

        public KitapController(IKitapService kitapService, KutuphaneOtomasyon_DataAccess.Context.KutuphaneDbContext context)
        {
            _kitapService = kitapService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> KitapListesi()
        {
            var values = await _kitapService.TGetListAllAsync();
            // SOFT DELETE FILTER: Sadece silinmemiş (IsDeleted=false) kitapları getir.
            var activeBooks = values.Where(x => !x.IsDeleted).ToList();
            
            var result = activeBooks.Select(x => new KitapListeleDto
            {
                KitapId = x.KitapId,
                Isbn = x.Isbn,
                Baslik = x.Baslik,
                Yazar = x.Yazar,
                YayinYili = x.YayinYili,
                Kategori = x.Kategori
            }).ToList();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> KitapEkle(KitapEkleDto kitapEkleDto)
        {
            var kitap = new Kitap
            {
                Isbn = kitapEkleDto.Isbn,
                Baslik = kitapEkleDto.Baslik,
                Yazar = kitapEkleDto.Yazar,
                YayinYili = kitapEkleDto.YayinYili,
                Kategori = kitapEkleDto.Kategori
            };
            await _kitapService.TInsertAsync(kitap);
            return Ok("Kitap başarıyla eklendi");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> KitapSil(int id)
        {
            // SOFT DELETE (GİZLEME) İŞLEMİ
            // 1. Kitabı Bul
            var kitap = await _context.Kitaplar
                .Include(k => k.Kopyalar)
                .FirstOrDefaultAsync(x => x.KitapId == id);
                
            if (kitap == null) return NotFound("Kitap bulunamadı");
            if (kitap.IsDeleted) return BadRequest("Kitap zaten silinmiş.");

            // 2. Kopyalar için kontrol (Opsiyonel: Ödünçteki kitap varsa silme işlemi engellenebilir)
            /*
            if (kitap.Kopyalar != null && kitap.Kopyalar.Any(k => k.Durum == KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.OduncVerildi))
            {
                 return BadRequest("Bu kitaba ait ödünç verilmiş kopyalar var. Önce iade almalısınız.");
            }
            */

            // 3. Kopyaları Gizle (Soft Delete)
            if (kitap.Kopyalar != null)
            {
                foreach (var kopya in kitap.Kopyalar)
                {
                    kopya.Durum = KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.EnvanterdenDusuruldu;
                }
            }

            // 4. Kitabı Gizle (Soft Delete)
            kitap.IsDeleted = true;

            await _context.SaveChangesAsync();
            return Ok("Kitap ve kopyaları başarıyla envanterden düşürüldü (Raporlar korunmaktadır).");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> KitapGetir(int id)
        {
            var value = await _kitapService.TGetByIdAsync(id);
            if (value == null || value.IsDeleted) return NotFound("Kitap bulunamadı");

            var result = new KitapListeleDto
            {
                KitapId = value.KitapId,
                Isbn = value.Isbn,
                Baslik = value.Baslik,
                Yazar = value.Yazar,
                YayinYili = value.YayinYili,
                Kategori = value.Kategori
            };
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> KitapGuncelle(KitapGuncelleDto kitapGuncelleDto)
        {
            var existingKitap = await _kitapService.TGetByIdAsync(kitapGuncelleDto.KitapId);
            if (existingKitap == null) return NotFound("Kitap bulunamadı");

            existingKitap.Isbn = kitapGuncelleDto.Isbn;
            existingKitap.Baslik = kitapGuncelleDto.Baslik;
            existingKitap.Yazar = kitapGuncelleDto.Yazar;
            existingKitap.YayinYili = kitapGuncelleDto.YayinYili;
            existingKitap.Kategori = kitapGuncelleDto.Kategori;

            await _kitapService.TUpdateAsync(existingKitap);
            return Ok("Kitap başarıyla güncellendi");
        }
    }
}
