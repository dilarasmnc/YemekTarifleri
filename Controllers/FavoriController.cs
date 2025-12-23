using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using YemekTarifleri.Data;
using YemekTarifleri.Models;
using System.Linq;
using System.Threading.Tasks;
using YemekTarifleri.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace YemekTarifleri.Controllers
{
    [Authorize] // Kullanıcının giriş yapmış olması gerekiyor
    public class FavoriController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly MealDbApiService _mealDbApiService;
        private readonly ILogger<FavoriController> _logger;
        private readonly TranslationService _translationService;
        public FavoriController(ApplicationDbContext context, UserManager<IdentityUser> userManager, MealDbApiService mealDbApiService, ILogger<FavoriController> logger, TranslationService translationService)
        {
            _context = context;
            _userManager = userManager;
            _mealDbApiService = mealDbApiService;
            _logger = logger;
            _translationService = translationService;
        }

        // 📌 Kullanıcının favori tariflerini listele
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var favoriTarifler = await _context.FavoriTarifler
                .Where(f => f.UserId == userId)
                .ToListAsync();

            var model = new List<(string Id, string Ad, string CevirilenAd, string Kategori, string CevirilenKategori, string ImageUrl, string OlusturanKullaniciAdi, bool IsApiTarifi)>();

            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            foreach (var favori in favoriTarifler)
            {
                if (favori.IsApiTarifi == true)

                {
                    var mealDetailJson = await _mealDbApiService.GetMealDetailsAsync(favori.ApiTarifId);

                    if (mealDetailJson.RootElement.TryGetProperty("meals", out var mealsArray) &&
                        mealsArray.ValueKind == JsonValueKind.Array && mealsArray.GetArrayLength() > 0)
                    {
                        var meal = mealsArray[0];

                        var id = meal.GetProperty("idMeal").GetString();
                        var ad = meal.GetProperty("strMeal").GetString();
                        var kategori = meal.GetProperty("strCategory").GetString();
                        var imageUrl = meal.GetProperty("strMealThumb").GetString();

                        // 🔥 Burada doğru dil kontrolü yapıyoruz
                        var cevirilenAd = _translationService.TranslateToTurkish(ad ?? "");
                        var cevirilenKategori = _translationService.TranslateToTurkish(kategori ?? "");


                        model.Add((
                            Id: id,
                            Ad: ad,
                            CevirilenAd: cevirilenAd,
                            Kategori: kategori,
                            CevirilenKategori: cevirilenKategori,
                            ImageUrl: imageUrl,
                            OlusturanKullaniciAdi: "TheMealDB",
                            IsApiTarifi: true
                        ));
                    }
                }
                else
                {
                    // Kullanıcı tarif favorisi
                    var tarif = await _context.Tarifler.FindAsync(favori.TarifId);
                    if (tarif != null)
                    {
                        model.Add((
                            Id: tarif.Id.ToString(),
                            Ad: tarif.Ad,
                            CevirilenAd: tarif.CevirilenAd,
                            Kategori: tarif.OrijinalKategori,
                            CevirilenKategori: tarif.CevirilenKategori,
                            ImageUrl: tarif.ResimURL,
                            OlusturanKullaniciAdi: tarif.OlusturanKullaniciAdi ?? "Kullanıcı",
                            IsApiTarifi: false
                        ));
                    }
                }
            }


            return View(model);
        }


        // 📌 Tarifleri favorilere ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToFavorites(string? apiTarifId, int? tarifId, bool isApiTarifi)
        {
            Console.WriteLine(">>> METODA GİRİLDİ <<<");
            Console.WriteLine($"apiTarifId = {apiTarifId}, tarifId = {tarifId}, isApiTarifi = {isApiTarifi}");



            var userId = _userManager.GetUserId(User); // Oturum açan kullanıcının ID'sini alıyoruz

            // Aynı tarif daha önce eklenmiş mi kontrolü
            bool alreadyFavorited = _context.FavoriTarifler.Any(f =>
                f.UserId == userId &&
                (isApiTarifi ? f.ApiTarifId == apiTarifId : f.TarifId == tarifId)
            );

            if (alreadyFavorited)
            {
                var referer = Request.Headers["Referer"].ToString();
                return Redirect(referer); // Favoride zaten varsa, geldiğin sayfaya dön
            }

            var favoriTarif = new FavoriTarif
            {
                UserId = userId,
                TarifId = tarifId,   // Kullanıcı tarifleri için TarifId
                ApiTarifId = apiTarifId, // API tarifleri için ApiTarifId
                IsApiTarifi = isApiTarifi // Tarifin API'den olup olmadığını belirtir
            };

            // API tarifinden mi, kullanıcı tarifinden mi olduğu kontrol edilir
            if (isApiTarifi)
            {
                if (apiTarifId == null)
                {
                    var referer = Request.Headers["Referer"].ToString();
                    return Redirect(referer);
                }

                _context.FavoriTarifler.Add(favoriTarif); // API tarifini favoriye ekle
                await _context.SaveChangesAsync();
            }
            else
            {
                if (tarifId == null)
                {
                    var referer = Request.Headers["Referer"].ToString();
                    return Redirect(referer);
                }

                _context.FavoriTarifler.Add(favoriTarif); // Kullanıcı tarifini favoriye ekle
                await _context.SaveChangesAsync();
            }

            var redirectUrl = Request.Headers["Referer"].ToString();
            return Redirect(redirectUrl);
        }




        
        [HttpPost]
        public async Task<IActionResult> RemoveFavorite(int? tarifId, string? apiTarifId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var favori = await _context.FavoriTarifler.FirstOrDefaultAsync(f =>
                f.UserId == user.Id &&
                ((tarifId != null && f.TarifId == tarifId) || (apiTarifId != null && f.ApiTarifId == apiTarifId))
            );

            if (favori != null)
            {
                _context.FavoriTarifler.Remove(favori);
                await _context.SaveChangesAsync();
            }

            var redirectUrl = Request.Headers["Referer"].ToString();
            return Redirect(redirectUrl);
        }


    }
}
