using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using YemekTarifleri.Data;
using YemekTarifleri.Models;
using YemekTarifleri.Services;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using YemekTarifleri.Yardımcıları;

namespace YemekTarifleri.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly MealDbApiService _mealDbApiService;
        private readonly TranslationService _translationService;

        public AdminController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            MealDbApiService mealDbApiService,
            TranslationService translationService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _mealDbApiService = mealDbApiService;
            _translationService = translationService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> KullaniciListesi()
        {
            var kullanicilar = _userManager.Users.ToList();
            return View(kullanicilar);
        }

        public async Task<IActionResult> AdminYap(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
            return RedirectToAction(nameof(KullaniciListesi));
        }

        public async Task<IActionResult> KullaniciSil(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(KullaniciListesi));
        }

        // 📌 Tarifleri Listeleme
        public async Task<IActionResult> TarifListesi()
{
    var lang = HttpContext.Session.GetString("lang") ?? "tr";
    var kullaniciTarifler = _context.Tarifler.ToList();
    var apiTarifler = new List<(string Id, string Ad, string Kategori, string Resim)>();

    var categoriesJson = await _mealDbApiService.GetCategoriesAsync();
    if (categoriesJson.RootElement.TryGetProperty("categories", out var categoryArray))
    {
        foreach (var kategori in categoryArray.EnumerateArray())
        {
            var orijinalKategori = kategori.GetProperty("strCategory").GetString();

            var mealsJson = await _mealDbApiService.GetMealsByCategoryAsync(orijinalKategori);
            if (!mealsJson.RootElement.TryGetProperty("meals", out var mealsArray))
                continue;

            foreach (var meal in mealsArray.EnumerateArray())
            {
                var id = meal.GetProperty("idMeal").GetString();
                var orijinalAd = meal.GetProperty("strMeal").GetString();
                var resim = meal.GetProperty("strMealThumb").GetString();

                string ad = orijinalAd;
                string cevrilenKategori = orijinalKategori;


                        if (lang == "tr")
                {
                    // 🍽️ ÇEVİRİ KONTROLÜ
                    var ceviri = await _context.CeviriliTarifler.FirstOrDefaultAsync(c => c.ApiTarifId == id && c.CeviriDil == "tr");

                    if (ceviri == null)
                    {
                        ceviri = new CeviriliTarif
                        {
                            ApiTarifId = id,
                            OrijinalAd = orijinalAd,
                            OrijinalTalimatlar = "",
                            CevirilenAd = _translationService.TranslateText(orijinalAd),
                            CevirilenTalimatlar = "",
                            CeviriDil = "tr",
                            CeviriTarihi = DateTime.Now
                        };
                        _context.CeviriliTarifler.Add(ceviri);
                        await _context.SaveChangesAsync();
                    }

                    ad = ceviri.CevirilenAd;
                    cevrilenKategori = KategoriMapper.ToTurkish(orijinalKategori); // ✅ kategori çevirisi de
                }

                apiTarifler.Add((id, ad, cevrilenKategori, resim));
            }
        }
    }

    return View((kullaniciTarifler, apiTarifler));
}



        public IActionResult TarifSil(int id)
        {
            var tarif = _context.Tarifler.Find(id);
            if (tarif != null)
            {
                _context.Tarifler.Remove(tarif);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(TarifListesi));
        }

        public async Task<IActionResult> AdminKaldir(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
            }
            return RedirectToAction(nameof(KullaniciListesi));
        }
    }
}
