using KutuphaneOtomasyon_Bussiness.Abstract;
using KutuphaneOtomasyon_Dto.Dtos.UyeDtos;
using KutuphaneOtomasyon_Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KutuphaneOtomasyon.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UyeController : ControllerBase
    {
        private readonly IUyeService _uyeService;

        public UyeController(IUyeService uyeService)
        {
            _uyeService = uyeService;
        }

        [HttpGet]
        public async Task<IActionResult> UyeListesi()
        {
            var values = await _uyeService.TGetListAllAsync();
            var result = values.Select(x => new UyeListeleDto
            {
                UyeId = x.UyeId,
                AdSoyad = x.AdSoyad,
                Email = x.Email,
                Telefon = x.Telefon,
                DurumText = x.Durum.ToString(),
                TurText = x.Tur.ToString(),
                Puan = x.Puan,
                ToplamCeza = x.ToplamCeza
            }).ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> UyeEkle(UyeEkleDto uyeEkleDto)
        {
            var uye = new Uye
            {
                AdSoyad = uyeEkleDto.AdSoyad,
                Email = uyeEkleDto.Email,
                Telefon = uyeEkleDto.Telefon,
                Durum = uyeEkleDto.Durum,
                Tur = uyeEkleDto.Tur,
                KatilmaTarihi = DateTime.Now,
                Puan = 100,
                ToplamCeza = 0
            };
            await _uyeService.TInsertAsync(uye);
            return Ok("Üye başarıyla eklendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> UyeSil(int id)
        {
            var value = await _uyeService.TGetByIdAsync(id);
            if (value == null) return NotFound("Üye bulunamadı");
            await _uyeService.TDeleteAsync(value);
            return Ok("Üye başarıyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> UyeGetir(int id)
        {
            var value = await _uyeService.TGetByIdAsync(id);
            if (value == null) return NotFound("Üye bulunamadı");
            
            var result = new UyeGuncelleDto
            {
                UyeId = value.UyeId,
                AdSoyad = value.AdSoyad,
                Email = value.Email,
                Telefon = value.Telefon,
                Durum = value.Durum,
                Tur = value.Tur
            };
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UyeGuncelle(UyeGuncelleDto uyeGuncelleDto)
        {
            var existingUye = await _uyeService.TGetByIdAsync(uyeGuncelleDto.UyeId);
            if (existingUye == null) return NotFound("Üye bulunamadı");

            existingUye.AdSoyad = uyeGuncelleDto.AdSoyad;
            existingUye.Email = uyeGuncelleDto.Email;
            existingUye.Telefon = uyeGuncelleDto.Telefon;
            existingUye.Durum = uyeGuncelleDto.Durum;
            existingUye.Tur = uyeGuncelleDto.Tur;

            await _uyeService.TUpdateAsync(existingUye);
            return Ok("Üye başarıyla güncellendi");
        }
    }
}
