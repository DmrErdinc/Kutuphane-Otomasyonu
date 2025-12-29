using KutuphaneOtomasyon_Dto.Dtos.OduncDtos;
using KutuphaneOtomasyon_Dto.Dtos.KitapDtos;
using KutuphaneOtomasyon_Dto.Dtos.UyeDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace KutuphaneOtomasyon_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OduncController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OduncController(IHttpClientFactory httpClientFactory)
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
            var response = await client.GetAsync("https://localhost:7084/api/Odunc");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<OduncListeleDto>>(jsonData);
                return View(values);
            }
            return View(new List<OduncListeleDto>());
        }

        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> OduncVer(int? selectedMemberId = null)
        {
            var client = CreateClientWithToken();
            
            // Get Members
            var memberResp = await client.GetAsync("https://localhost:7084/api/Uye");
            var members = new List<UyeListeleDto>();
            if (memberResp.IsSuccessStatusCode)
            {
                members = JsonConvert.DeserializeObject<List<UyeListeleDto>>(await memberResp.Content.ReadAsStringAsync());
            }

            // Get Available Copies
            var copyResp = await client.GetAsync("https://localhost:7084/api/Odunc/MevcutKopyalar");
            var copies = new List<KutuphaneOtomasyon_Dto.Dtos.KitapDtos.KopyaListeleDto>();
            if (copyResp.IsSuccessStatusCode)
            {
                var copyData = await copyResp.Content.ReadAsStringAsync();
                copies = JsonConvert.DeserializeObject<List<KutuphaneOtomasyon_Dto.Dtos.KitapDtos.KopyaListeleDto>>(copyData) ?? new List<KutuphaneOtomasyon_Dto.Dtos.KitapDtos.KopyaListeleDto>();
            }
            
            ViewBag.Members = members;
            ViewBag.Copies = copies;
            
            if (selectedMemberId.HasValue)
            {
                var model = new OduncAlDto { UyeId = selectedMemberId.Value };
                return View(model);
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> OduncVer(OduncAlDto dto)
        {
            var client = CreateClientWithToken();
            var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7084/api/Odunc/OduncVer", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);

            if (error.Contains("ödenmemiş cezası var"))
            {
                ViewBag.ShowPayButton = true;
                ViewBag.PenaltyMemberId = dto.UyeId;
            }
            
            // Re-populate members and copies
            var memberResp = await client.GetAsync("https://localhost:7084/api/Uye");
            if (memberResp.IsSuccessStatusCode)
            {
                ViewBag.Members = JsonConvert.DeserializeObject<List<UyeListeleDto>>(await memberResp.Content.ReadAsStringAsync());
            }
            
            var copyResp = await client.GetAsync("https://localhost:7084/api/Odunc/MevcutKopyalar");
            if (copyResp.IsSuccessStatusCode)
            {
                ViewBag.Copies = JsonConvert.DeserializeObject<List<KutuphaneOtomasyon_Dto.Dtos.KitapDtos.KopyaListeleDto>>(await copyResp.Content.ReadAsStringAsync()) ?? new List<KutuphaneOtomasyon_Dto.Dtos.KitapDtos.KopyaListeleDto>();
            }
            
            return View(dto);
        }

        public async Task<IActionResult> IadeAl(int id)
        {
            var client = CreateClientWithToken();
            var response = await client.PostAsync($"https://localhost:7084/api/Odunc/IadeAl/{id}", null);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UyeCezasiOde(int uyeId)
        {
            var client = CreateClientWithToken();
            var response = await client.PostAsync($"https://localhost:7084/api/Odunc/UyeCezasiOde/{uyeId}", null);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Ceza başarıyla ödendi! Artık ödünç verme işlemi yapabilirsiniz.";
            }
            else 
            {
                TempData["ErrorMessage"] = "Ceza ödenirken bir hata oluştu: " + await response.Content.ReadAsStringAsync();
            }

            return RedirectToAction("OduncVer", new { selectedMemberId = uyeId });
        }
    }
}
