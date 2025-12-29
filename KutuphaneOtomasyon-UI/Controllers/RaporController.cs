using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace KutuphaneOtomasyon_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RaporController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RaporController(IHttpClientFactory httpClientFactory)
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

            // R1: En Cok Okunanlar
            var topBooksResp = await client.GetAsync("https://localhost:7084/api/Odunc/EnCokOkunanlar");
            ViewBag.TopBooks = new List<dynamic>();
            if (topBooksResp.IsSuccessStatusCode)
            {
                ViewBag.TopBooks = JsonConvert.DeserializeObject<List<dynamic>>(await topBooksResp.Content.ReadAsStringAsync());
            }

            // R2: Aktif Oduncler
            var activeLoansResp = await client.GetAsync("https://localhost:7084/api/Odunc/AktifOduncler");
            ViewBag.ActiveLoans = new List<dynamic>();
            if (activeLoansResp.IsSuccessStatusCode)
            {
                ViewBag.ActiveLoans = JsonConvert.DeserializeObject<List<dynamic>>(await activeLoansResp.Content.ReadAsStringAsync());
            }

            // R3: Uye Bazinda Odunc
            var memberLoansResp = await client.GetAsync("https://localhost:7084/api/Odunc/UyeBazindaOdunc");
            ViewBag.MemberLoans = new List<dynamic>();
            if (memberLoansResp.IsSuccessStatusCode)
            {
                ViewBag.MemberLoans = JsonConvert.DeserializeObject<List<dynamic>>(await memberLoansResp.Content.ReadAsStringAsync());
            }

            // R4: Ceza İstatistikleri
            var cezaIstatResp = await client.GetAsync("https://localhost:7084/api/Ceza/Istatistikler");
            ViewBag.CezaIstatistik = null;
            if (cezaIstatResp.IsSuccessStatusCode)
            {
                ViewBag.CezaIstatistik = JsonConvert.DeserializeObject<dynamic>(await cezaIstatResp.Content.ReadAsStringAsync());
            }

            // R5: Puan Sıralaması
            var puanResp = await client.GetAsync("https://localhost:7084/api/Ceza/PuanSiralamasi");
            ViewBag.PuanSiralamasi = new List<dynamic>();
            if (puanResp.IsSuccessStatusCode)
            {
                ViewBag.PuanSiralamasi = JsonConvert.DeserializeObject<List<dynamic>>(await puanResp.Content.ReadAsStringAsync());
            }

            return View();
        }
    }
}
