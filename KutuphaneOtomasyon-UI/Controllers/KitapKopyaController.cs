using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using KutuphaneOtomasyon_Entity.Entities;

namespace KutuphaneOtomasyon_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KitapKopyaController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public KitapKopyaController(IHttpClientFactory httpClientFactory)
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

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var client = CreateClientWithToken();
            
            // KitapId'yi ViewBag'e kaydet
            ViewBag.KitapId = id;
            
            // Kitap başlığını alalım
            var kitapResp = await client.GetAsync($"https://localhost:7084/api/Kitap/{id}");
            if (kitapResp.IsSuccessStatusCode)
            {
                var kitapData = await kitapResp.Content.ReadAsStringAsync();
                ViewBag.Kitap = JsonConvert.DeserializeObject<dynamic>(kitapData);
            }

            var response = await client.GetAsync($"https://localhost:7084/api/KitapKopya/{id}");
            if (response.IsSuccessStatusCode)
            {
                var values = JsonConvert.DeserializeObject<List<KitapKopya>>(await response.Content.ReadAsStringAsync());
                return View(values);
            }
            return View(new List<KitapKopya>());
        }

        [HttpPost]
        public async Task<IActionResult> KopyaEkle(int KitapId, string RafKonumu)
        {
            var client = CreateClientWithToken();
            var kopya = new KitapKopya { KitapId = KitapId, RafKonumu = RafKonumu };
            var content = new StringContent(JsonConvert.SerializeObject(kopya), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7084/api/KitapKopya", content);
            
            return RedirectToAction("Index", new { id = KitapId });
        }

        public async Task<IActionResult> KopyaSil(int id, int kitapId)
        {
            var client = CreateClientWithToken();
            var response = await client.DeleteAsync($"https://localhost:7084/api/KitapKopya/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Kopya başarıyla silindi.";
            }
            else
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = "Silinemedi: " + errorMsg;
            }
            
            return RedirectToAction("Index", new { id = kitapId });
        }
    }
}
