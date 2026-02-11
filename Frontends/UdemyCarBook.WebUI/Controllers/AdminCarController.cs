using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using UdemyCarBook.Dto.BrandDtos;
using UdemyCarBook.Dto.CarDtos;

namespace UdemyCarBook.WebUI.Controllers
{
    public class AdminCarController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        // IHttpClientFactory dependency injection ile alınıyor
        public AdminCarController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Araçların listelendiği sayfa
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

            // API'den marka bilgisiyle birlikte tüm araçları çeker
            var responseMessage = await client.GetAsync("https://localhost:7076/api/Cars/GetCarWithBrand\r\n");

            if (responseMessage.IsSuccessStatusCode)
            {
                // API'den gelen JSON veriyi string olarak alır
                var jsonData = await responseMessage.Content.ReadAsStringAsync();

                // JSON'u C# listesine çevirir
                var values = JsonConvert.DeserializeObject<List<ResultCarWithBrandsDtos>>(jsonData);

                // View'e model olarak gönderir
                return View(values);
            }

            return View();
        }

        // Araç ekleme sayfası (GET)
        [HttpGet]
        public async Task<IActionResult> CreateCar()
        {
            var client = _httpClientFactory.CreateClient();

            // Tüm markaları çeker
            var responseMessage = await client.GetAsync("https://localhost:7076/api/Brands");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();

            // Marka listesini deserialize eder .Dto lar istediğimiz verileri tutar
            var values = JsonConvert.DeserializeObject<List<ResultBrandDto>>(jsonData);

            // Marka listesini dropdown için SelectListItem'a dönüştürür
            List<SelectListItem> brandValues = (from x in values
                                                select new SelectListItem
                                                {
                                                    Text = x.name,
                                                    Value = x.brandID.ToString()
                                                }).ToList();

            // ViewBag ile View'e gönderilir
            ViewBag.BrandValues = brandValues;

            return View();
        }

        // Araç ekleme işlemi (POST)
        [HttpPost]
        public async Task<IActionResult> CreateCar(CreateCarDto createCarDto)
        {
            var client = _httpClientFactory.CreateClient();

            // Gönderilecek veriyi JSON'a çevirir
            var jsonData = JsonConvert.SerializeObject(createCarDto);

            // JSON'u HTTP isteğine içerik olarak ekler
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");

            // API'ye POST isteği gönderilir
            var responseMessage = await client.PostAsync("https://localhost:7076/api/Cars", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                // Başarılıysa liste sayfasına döner
                return RedirectToAction("Index");
            }

            return View();
        }

        // Araç silme işlemi
        public async Task<IActionResult> RemoveCar(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // API'ye id ile DELETE isteği gönderilir
            var responseMessage = await client.DeleteAsync($"https://localhost:7076/api/Cars/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // Araç güncelleme sayfası (GET)
        [HttpGet]
        public async Task<IActionResult> UpdateCar(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // Güncellenecek aracın mevcut bilgilerini çeker
            var responseMessage = await client.GetAsync($"https://localhost:7076/api/Cars/{id}");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();

            // JSON'u UpdateCarDto'ya çevirir
            var value = JsonConvert.DeserializeObject<UpdateCarDto>(jsonData);

            // Marka listesini almak için API çağırır
            var responseBrandMessage = await client.GetAsync("https://localhost:7076/api/Brands");
            var jsonBrandData = await responseBrandMessage.Content.ReadAsStringAsync();

            // Markaları deserialize eder
            var brandValuesList = JsonConvert.DeserializeObject<List<ResultBrandDto>>(jsonBrandData);

            // Dropdown için SelectListItem listesi oluşturulur
            List<SelectListItem> brandValues = (from x in brandValuesList
                                                select new SelectListItem
                                                {
                                                    Text = x.name,
                                                    Value = x.brandID.ToString()
                                                }).ToList();

            // Dropdown'u ViewBag ile gönderir
            ViewBag.BrandValues = brandValues;

            // Güncellenecek model View'e gönderilir
            return View(value);
        }

        // Araç güncelleme işlemi (POST)
        [HttpPost]
        public async Task<IActionResult> UpdateCar(UpdateCarDto updateCarDto)
        {
            var client = _httpClientFactory.CreateClient();

            // Veriyi JSON'a çevirir
            var jsonData = JsonConvert.SerializeObject(updateCarDto);

            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönderilir
            var responseMessage = await client.PutAsync("https://localhost:7076/api/Cars/", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }
    }
}
