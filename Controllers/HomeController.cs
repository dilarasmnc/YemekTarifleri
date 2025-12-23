using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using YemekTarifleri.Data;
using YemekTarifleri.Models;
using YemekTarifleri.Services;
using YemekTarifleri.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace YemekTarifleri.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly MealDbApiService _mealDbApiService;
        private readonly TranslationService _translationService;
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, MealDbApiService mealDbApiService, TranslationService translationService)
        {
            _logger = logger;
            _context = context;
            _mealDbApiService = mealDbApiService;
            _translationService = translationService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            // 🔹 Kategorileri çek
            var kategoriListesiJson = await _mealDbApiService.GetCategoriesAsync();
            var kategoriler = new List<(string Ad, string Resim, string OrijinalKategori, string Aciklama)>();

            if (kategoriListesiJson.RootElement.TryGetProperty("categories", out var kategoriArray))
            {
                foreach (var kategori in kategoriArray.EnumerateArray())
                {
                    var orijinalAd = kategori.GetProperty("strCategory").GetString();
                    var resim = kategori.GetProperty("strCategoryThumb").GetString();
                    var aciklama = kategori.GetProperty("strCategoryDescription").GetString();

                    string ad = lang == "tr"
                        ? _translationService.TranslateText(orijinalAd)
                        : orijinalAd;

                    kategoriler.Add((ad, resim, orijinalAd, aciklama));
                }
            }

            ViewBag.CevirilenKategoriler = kategoriler;

            // 🔹 Rastgele bir kategori seç
            var random = new Random();
            var rastgeleKategori = kategoriler.OrderBy(x => random.Next()).FirstOrDefault();
            ViewBag.CurrentCategory = rastgeleKategori.OrijinalKategori;
            ViewBag.SelectedCategoryName = rastgeleKategori.Ad;

            // 🔹 Bu kategoriden 5 tarif çek
            var tarifler = new List<(string Id, string Ad, string Kategori, string ImageUrl, string OlusturanKullaniciAdi)>();
            var mealListJson = await _mealDbApiService.GetMealsByCategoryAsync(rastgeleKategori.OrijinalKategori);

            if (mealListJson.RootElement.TryGetProperty("meals", out var mealsArray))
            {
                var meals = mealsArray.EnumerateArray().OrderBy(x => random.Next()).Take(6);

                foreach (var meal in meals)
                {
                    var id = meal.GetProperty("idMeal").GetString();
                    var ad = meal.GetProperty("strMeal").GetString();
                    var image = meal.GetProperty("strMealThumb").GetString();

                    if (lang == "tr")
                    {
                        var ceviri = await _context.CeviriliTarifler.FirstOrDefaultAsync(c => c.ApiTarifId == id && c.CeviriDil == "tr");
                        if (ceviri == null)
                        {
                            ceviri = new CeviriliTarif
                            {
                                ApiTarifId = id,
                                OrijinalAd = ad,
                                CevirilenAd = _translationService.TranslateText(ad),
                                CeviriDil = "tr",
                                CeviriTarihi = DateTime.Now
                            };
                            _context.CeviriliTarifler.Add(ceviri);
                            await _context.SaveChangesAsync();
                        }

                        ad = ceviri.CevirilenAd;
                    }

                    tarifler.Add((id, ad, rastgeleKategori.Ad, image, "TheMealDB"));
                }
            }

            return View(tarifler);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // ?? Kullanıcının dil tercihini Session'a kaydeder
        [HttpPost]
        public IActionResult SetLanguage(string lang)
        {
            if (!string.IsNullOrEmpty(lang) && (lang == "tr" || lang == "en"))
            {
                HttpContext.Session.SetString("lang", lang);
            }

            // ?? Geldiği sayfaya yönlendir
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
