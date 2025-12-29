using KutuphaneOtomasyon_Dto.Dtos.UyeDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace KutuphaneOtomasyon_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UyeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UyeController(IHttpClientFactory httpClientFactory)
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
            var response = await client.GetAsync("https://localhost:7084/api/Uye");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<UyeListeleDto>>(jsonData);
                return View(values);
            }
            return View(new List<UyeListeleDto>());
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(UyeEkleDto uyeEkleDto)
        {
            if (!ModelState.IsValid) return View(uyeEkleDto);

            var client = CreateClientWithToken();
            var content = new StringContent(JsonConvert.SerializeObject(uyeEkleDto), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7084/api/Uye", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Üye eklenirken bir hata oluştu.");
            return View(uyeEkleDto);
        }

        public async Task<IActionResult> Sil(int id)
        {
            var client = CreateClientWithToken();
            var response = await client.DeleteAsync($"https://localhost:7084/api/Uye/{id}");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var client = CreateClientWithToken();
            var response = await client.GetAsync($"https://localhost:7084/api/Uye/{id}");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UyeGuncelleDto>(jsonData);
                return View(value);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Guncelle(UyeGuncelleDto uyeGuncelleDto)
        {
            if (!ModelState.IsValid) return View(uyeGuncelleDto);

            var client = CreateClientWithToken();
            var content = new StringContent(JsonConvert.SerializeObject(uyeGuncelleDto), Encoding.UTF8, "application/json");
            var response = await client.PutAsync("https://localhost:7084/api/Uye", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu.");
            return View(uyeGuncelleDto);
        }
    }
}
