using KutuphaneOtomasyon_Dto.Dtos.KitapDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace KutuphaneOtomasyon_UI.Controllers
{
    [Authorize]
    public class KitapController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public KitapController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient CreateClientWithToken()
        {
            var client = _httpClientFactory.CreateClient();
            var token = User.Claims.FirstOrDefault(x => x.Type == "Token")?.Value;
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        public async Task<IActionResult> Index()
        {
            var client = CreateClientWithToken();
            var response = await client.GetAsync("https://localhost:7084/api/Kitap");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<KitapListeleDto>>(jsonData);
                return View(values);
            }
            return View(new List<KitapListeleDto>());
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(KitapEkleDto kitapEkleDto)
        {
            if (!ModelState.IsValid) return View(kitapEkleDto);

            var client = CreateClientWithToken();
            var content = new StringContent(JsonConvert.SerializeObject(kitapEkleDto), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7084/api/Kitap", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            
            ModelState.AddModelError("", "Kitap eklenirken bir hata oluştu.");
            return View(kitapEkleDto);
        }

        public async Task<IActionResult> Sil(int id)
        {
            var client = CreateClientWithToken();
            var response = await client.DeleteAsync($"https://localhost:7084/api/Kitap/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var client = CreateClientWithToken();
            var response = await client.GetAsync($"https://localhost:7084/api/Kitap/{id}");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<KitapGuncelleDto>(jsonData);
                return View(value);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Guncelle(KitapGuncelleDto kitapGuncelleDto)
        {
            if (!ModelState.IsValid) return View(kitapGuncelleDto);

            var client = CreateClientWithToken();
            var content = new StringContent(JsonConvert.SerializeObject(kitapGuncelleDto), Encoding.UTF8, "application/json");
            var response = await client.PutAsync("https://localhost:7084/api/Kitap", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu.");
            return View(kitapGuncelleDto);
        }
    }
}
