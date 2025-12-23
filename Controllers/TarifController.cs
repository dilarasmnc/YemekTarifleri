using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using YemekTarifleri.Data;
using YemekTarifleri.Models;
using YemekTarifleri.Services;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Text.Json;
using YemekTarifleri.Yardımcıları;
using Microsoft.EntityFrameworkCore;
using YemekTarifleri.ViewModels;
namespace YemekTarifleri.Controllers
{
    [Authorize]
    public class TarifController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly MealDbApiService _mealDbApiService;
        private readonly TranslationService _translationService;
        private readonly ILogger<TarifController> _logger;
        public TarifController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            MealDbApiService mealDbApiService,
            TranslationService translationService,
            ILogger<TarifController> logger)

        {
            _context = context;
            _userManager = userManager;
            _mealDbApiService = mealDbApiService;
            _translationService = translationService;
            _logger = logger;
        }
        // ✅ AUTOCOMPLETE - SearchMeals API
        [AllowAnonymous]
        public IActionResult SearchMeals(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
                return Json(new List<object>());

            query = query.ToLower();

            var dil = HttpContext.Session.GetString("lang") ?? "tr";

            var apiSonuclar = _context.CeviriliTarifler
                .Where(c =>
                    (dil == "tr" && c.CevirilenAd.ToLower().Contains(query)) ||
                    (dil == "en" && c.OrijinalAd.ToLower().Contains(query)))
                .Select(c => new
                {
                    label = (dil == "tr") ? c.CevirilenAd : c.OrijinalAd,
                    value = c.ApiTarifId
                });

            var kullaniciTarifler = _context.Tarifler
                .Where(t =>
                    (dil == "tr" && t.Ad.ToLower().Contains(query)) ||
                    (dil == "en" && (t.CevirilenAd ?? "").ToLower().Contains(query)))
                .Select(t => new
                {
                    label = (dil == "tr") ? t.Ad : t.CevirilenAd ?? t.Ad,
                    value = t.Id.ToString()
                });

            var sonuc = apiSonuclar
                .Union(kullaniciTarifler)
                .Take(10)
                .ToList();

            return Json(sonuc);
        }




        // ✅ TheMealDB API - Kategorileri Listele
        [AllowAnonymous]
        public async Task<IActionResult> Kategoriler()
        {
            var kategoriListesiJson = await _mealDbApiService.GetCategoriesAsync();

            if (!kategoriListesiJson.RootElement.TryGetProperty("categories", out JsonElement kategoriArray) ||
                kategoriArray.ValueKind == JsonValueKind.Null || kategoriArray.GetArrayLength() == 0)
            {
                ViewBag.Uyari = "Kategoriler yüklenemedi.";
                return View(new List<(string Ad, string Resim, string OrijinalKategori, string Aciklama)>());
            }

            var cevirilenKategoriler = new List<(string Ad, string Resim, string OrijinalKategori, string Aciklama)>();

            foreach (var kategori in kategoriArray.EnumerateArray())
            {
                var orijinalAd = kategori.GetProperty("strCategory").GetString();
                var resim = kategori.GetProperty("strCategoryThumb").GetString();
                var aciklama = kategori.GetProperty("strCategoryDescription").GetString();

                var cevirilenAd = _translationService.TranslateText(orijinalAd);
                cevirilenKategoriler.Add((cevirilenAd, resim, orijinalAd, aciklama));
            }

            return View(cevirilenKategoriler);
        }


        // ✅ TheMealDB API - Kategoriye Göre Tarifleri Listele
        [AllowAnonymous]
        public async Task<IActionResult> KategoriTarifleri(string category)
        {
            if (string.IsNullOrEmpty(category))
            {
                return NotFound();
            }

            var mealsJson = await _mealDbApiService.GetMealsByCategoryAsync(category);
            var meals = mealsJson.RootElement.GetProperty("meals");

            ViewBag.CurrentCategory = category;

            return View(meals);
        }



        // ✅ TheMealDB API - Tarif Detayı ve Çeviri İşlemi
        [AllowAnonymous]
        public async Task<IActionResult> TarifDetay(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            // ✅ Kullanıcı tarifiyse (int ID olup veritabanında bulunuyorsa)
            if (int.TryParse(id, out int intId))
            {
                var userTarif = await _context.Tarifler.FindAsync(intId);
                if (userTarif != null)
                {
                    // Kullanıcı tarifini TarifController.cs içindeki Details(int id) ile göster
                    return await Details(intId);
                }
            }

            // ✅ API tabanlı tarif ise
            var mealDetailJson = await _mealDbApiService.GetMealDetailsAsync(id);
            if (!mealDetailJson.RootElement.TryGetProperty("meals", out var mealsArray) || mealsArray.ValueKind != JsonValueKind.Array || mealsArray.GetArrayLength() == 0)
                return NotFound();

            var meal = mealsArray[0];
            var orijinalAd = meal.GetProperty("strMeal").GetString();
            var orijinalTalimatlar = meal.GetProperty("strInstructions").GetString();
            var orijinalKategori = meal.GetProperty("strCategory").GetString();
            var orijinalBolge = meal.GetProperty("strArea").GetString();
            var resim = meal.GetProperty("strMealThumb").GetString();

            var ceviriliMalzemeler = await _context.CeviriliMalzemeler
                .Where(m => m.ApiTarifId == id)
                .ToListAsync();

            if (!ceviriliMalzemeler.Any())
            {
                for (int i = 1; i <= 20; i++)
                {
                    var ingKey = $"strIngredient{i}";
                    var measureKey = $"strMeasure{i}";

                    if (meal.TryGetProperty(ingKey, out var ingElem) &&
                        meal.TryGetProperty(measureKey, out var measureElem))
                    {
                        var ingredient = ingElem.GetString();
                        var measure = measureElem.GetString();

                        if (!string.IsNullOrWhiteSpace(ingredient) && ingredient.ToLower() != "null")
                        {
                            var cevrilmis = new CeviriliMalzeme
                            {
                                ApiTarifId = id,
                                Malzeme = _translationService.TranslateText(ingredient),
                                Olcu = _translationService.TranslateText(measure),
                                CeviriTarihi = DateTime.Now
                            };
                            _context.CeviriliMalzemeler.Add(cevrilmis);
                            ceviriliMalzemeler.Add(cevrilmis);
                        }
                    }
                }
                await _context.SaveChangesAsync();
            }

            if (lang == "tr")
            {
                var ceviri = await _context.CeviriliTarifler
                    .FirstOrDefaultAsync(c => c.ApiTarifId == id && c.CeviriDil == "tr");

                if (ceviri == null)
                {
                    ceviri = new CeviriliTarif
                    {
                        ApiTarifId = id,
                        OrijinalAd = orijinalAd,
                        OrijinalTalimatlar = orijinalTalimatlar,
                        CevirilenAd = _translationService.TranslateText(orijinalAd),
                        CevirilenTalimatlar = _translationService.TranslateText(orijinalTalimatlar),
                        CeviriDil = "tr",
                        CeviriTarihi = DateTime.Now
                    };
                    _context.CeviriliTarifler.Add(ceviri);
                    await _context.SaveChangesAsync();
                }
                else if (string.IsNullOrWhiteSpace(ceviri.CevirilenTalimatlar))
                {
                    ceviri.CevirilenTalimatlar = _translationService.TranslateText(orijinalTalimatlar);
                    ceviri.CeviriTarihi = DateTime.Now;
                    _context.CeviriliTarifler.Update(ceviri);
                    await _context.SaveChangesAsync();
                }

                ViewBag.Ad = ceviri.CevirilenAd;
                ViewBag.Talimatlar = ceviri.CevirilenTalimatlar;
                ViewBag.Kategori = _translationService.TranslateText(orijinalKategori);
                ViewBag.Bolge = _translationService.TranslateText(orijinalBolge);
                ViewBag.Malzemeler = ceviriliMalzemeler;
            }
            else
            {
                ViewBag.Ad = orijinalAd;
                ViewBag.Talimatlar = orijinalTalimatlar;
                ViewBag.Kategori = orijinalKategori;
                ViewBag.Bolge = orijinalBolge;

                var malzemeler = new List<CeviriliMalzeme>();
                for (int i = 1; i <= 20; i++)
                {
                    var ingKey = $"strIngredient{i}";
                    var measureKey = $"strMeasure{i}";

                    if (meal.TryGetProperty(ingKey, out var ingElem) &&
                        meal.TryGetProperty(measureKey, out var measureElem))
                    {
                        var ingredient = ingElem.GetString();
                        var measure = measureElem.GetString();

                        if (!string.IsNullOrWhiteSpace(ingredient) && ingredient.ToLower() != "null")
                        {
                            malzemeler.Add(new CeviriliMalzeme
                            {
                                Malzeme = ingredient,
                                Olcu = measure
                            });
                        }
                    }
                }

                ViewBag.Malzemeler = malzemeler;
            }


            ViewBag.Resim = resim;

            // 🔥 Favorilerde mi kontrolü
            var userId = _userManager.GetUserId(User); // Kullanıcı ID'sini al
            bool favorideMi = await _context.FavoriTarifler
                .AnyAsync(f => f.UserId == userId && f.ApiTarifId == id);

            ViewBag.IsFavori = favorideMi;

            return View(meal);
        }


        // ✅ TheMealDB API - Ana Sayfa (Kategoriye Göre Listeleme)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string category, string searchQuery)
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (string.IsNullOrEmpty(category))
                category = "Seafood"; // default kategori (EN)

            searchQuery = searchQuery?.ToLower();

            // ✅ Eğer kullanıcı giriş yaptıysa favorileri alalım
            var userId = _userManager.GetUserId(User);
            var favoriList = new List<string>();
            if (!string.IsNullOrEmpty(userId))
            {
                favoriList = await _context.FavoriTarifler
                    .Where(f => f.UserId == userId)
                    .Select(f => f.IsApiTarifi == true ? f.ApiTarifId : f.TarifId.ToString())
                    .ToListAsync();
            }

            // 1️⃣ Kategorileri al (API'den)
            var kategoriListesiJson = await _mealDbApiService.GetCategoriesAsync();
            var kategoriArray = kategoriListesiJson.RootElement.GetProperty("categories");

            var kategoriler = new List<(string Ad, string Resim, string OrijinalKategori, string Aciklama)>();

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

            ViewBag.CevirilenKategoriler = kategoriler;
            ViewBag.CurrentCategory = category;

            // 2️⃣ Tarifleri Getir
            var tarifler = new List<(string Id, string Ad, string Kategori, string ImageUrl, string OlusturanKullaniciAdi, bool IsApiTarifi, bool IsFavori)>();

            var mealListJson = await _mealDbApiService.GetMealsByCategoryAsync(category);

            if (mealListJson.RootElement.TryGetProperty("meals", out JsonElement mealsArray) &&
                mealsArray.ValueKind != JsonValueKind.Null && mealsArray.GetArrayLength() > 0)
            {
                var kategoriAd = kategoriler.FirstOrDefault(k => k.OrijinalKategori == category).Ad;

                foreach (var meal in mealsArray.EnumerateArray())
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
                                OrijinalTalimatlar = "",
                                OrijinalDil = "en",
                                CevirilenAd = _translationService.TranslateText(ad),
                                CevirilenTalimatlar = "",
                                CeviriDil = "tr",
                                CeviriTarihi = DateTime.Now
                            };
                            _context.CeviriliTarifler.Add(ceviri);
                            await _context.SaveChangesAsync();
                        }

                        ad = ceviri.CevirilenAd;
                    }

                    if (!string.IsNullOrEmpty(searchQuery) && !ad.ToLower().Contains(searchQuery))
                        continue;

                    tarifler.Add((
                        Id: id,
                        Ad: ad,
                        Kategori: kategoriAd,
                        ImageUrl: image,
                        OlusturanKullaniciAdi: "TheMealDB",
                        IsApiTarifi: true,
                        IsFavori: favoriList.Contains(id)
                    ));
                }
            }

            // ✅ Kullanıcı tarafından eklenen tarifler
            var userTarifler = await _context.Tarifler
                .Where(t => t.OrijinalKategori == category || t.CevirilenKategori == category)
                .ToListAsync();

            foreach (var tarif in userTarifler)
            {
                string ad = lang == "tr" ? tarif.Ad : tarif.CevirilenAd ?? tarif.Ad;
                string kategoriAd = lang == "tr" ? tarif.CevirilenKategori : tarif.OrijinalKategori;

                if (!string.IsNullOrEmpty(searchQuery) && !ad.ToLower().Contains(searchQuery))
                    continue;

                bool favorideMi = favoriList.Contains(tarif.Id.ToString());

                tarifler.Add((
                    Id: tarif.Id.ToString(),
                    Ad: ad,
                    Kategori: kategoriAd,
                    ImageUrl: tarif.ResimURL,
                    OlusturanKullaniciAdi: tarif.OlusturanKullaniciAdi ?? "Kullanıcı",
                    IsApiTarifi: false,
                    IsFavori: favorideMi
                ));
            }

            if (!tarifler.Any())
            {
                ViewBag.Uyari = lang == "tr"
                    ? "Bu kategoriye ait tarif bulunamadı."
                    : "No recipes found for this category.";
            }

            return View(tarifler);
        }




        // ✅ Kullanıcının Eklediği Tarifler
        public IActionResult BenimTariflerim(int page = 1)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index");
            }

            int pageSize = 10;

            var tariflerim = _context.Tarifler
                .Where(t => t.OlusturanKullaniciId == userId)
                .OrderByDescending(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalTarifler = _context.Tarifler.Count(t => t.OlusturanKullaniciId == userId);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalTarifler / pageSize);

            return View(tariflerim);
        }

        // GET: Tarif/Create
        public async Task<IActionResult> Create()
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";
            var kategoriListesiJson = await _mealDbApiService.GetCategoriesAsync();

            var kategoriler = new List<KategoriViewModel>();

            if (kategoriListesiJson.RootElement.TryGetProperty("categories", out var kategoriArray))
            {
                foreach (var kategori in kategoriArray.EnumerateArray())
                {
                    var orijinalAd = kategori.GetProperty("strCategory").GetString();
                    var resim = kategori.GetProperty("strCategoryThumb").GetString();
                    var aciklama = kategori.GetProperty("strCategoryDescription").GetString();

                    var ad = lang == "tr"
                        ? _translationService.TranslateToTurkish(orijinalAd)
                        : orijinalAd;

                    kategoriler.Add(new KategoriViewModel
                    {
                        Ad = ad,
                        Resim = resim,
                        OrijinalKategori = orijinalAd,
                        Aciklama = aciklama
                    });
                }
            }

            var model = new TarifEkleViewModel
            {
                Tarif = new Models.Tarif(),
                Kategoriler = kategoriler
            };

            return View(model);
        }



        // ✅ Tarif Ekleme POST
        // POST: Tarif/Create
        // POST: Tarif/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TarifEkleViewModel model)
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";
            if (string.IsNullOrWhiteSpace(model.Tarif.Ad))
                ModelState.AddModelError("Tarif.Ad", "");
            if (string.IsNullOrWhiteSpace(model.OrijinalMalzeme))
                ModelState.AddModelError("OrijinalMalzeme", "");
            if (string.IsNullOrWhiteSpace(model.OrijinalTalimat))
                ModelState.AddModelError("OrijinalTalimat", "");
            if (string.IsNullOrWhiteSpace(model.Tarif.ResimURL))
                ModelState.AddModelError("Tarif.ResimURL", "");
            if (string.IsNullOrWhiteSpace(model.SecilenKategori))
                ModelState.AddModelError("SecilenKategori", "");

            if (!ModelState.IsValid)
            {
                await YukleKategorileriAsync(model, lang); // Kategorileri yeniden yükle

                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            var tarif = model.Tarif;
            tarif.OlusturanKullaniciId = userId;
            tarif.OlusturanKullaniciAdi = user.UserName;

            // Kategori eşleşmesi
            var kategoriJson = await _mealDbApiService.GetCategoriesAsync();
            if (kategoriJson.RootElement.TryGetProperty("categories", out var kategoriArray))
            {
                foreach (var kategori in kategoriArray.EnumerateArray())
                {
                    var orijinal = kategori.GetProperty("strCategory").GetString();
                    if (orijinal == model.SecilenKategori)
                    {
                        tarif.OrijinalKategori = orijinal;
                        tarif.CevirilenKategori = _translationService.TranslateToTurkish(orijinal);
                        break;
                    }
                }
            }

            // 🧠 Malzemeleri ve Talimatları orijinal dile göre kaydet
            if (lang == "tr")
            {
                tarif.OrijinalTalimatlarTR = model.OrijinalTalimat;
                tarif.OrijinalMalzemelerTR = model.OrijinalMalzeme;
            }
            else
            {
                tarif.OrijinalTalimatlarEN = model.OrijinalTalimat;
                tarif.OrijinalMalzemelerEN = model.OrijinalMalzeme;
            }

            try
            {
                _context.Tarifler.Add(tarif);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = lang == "en"
                    ? "Recipe has been added successfully."
                    : "Tarif başarıyla eklendi.";

                return RedirectToAction(nameof(BenimTariflerim));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Tarif kaydedilirken bir hata oluştu: " + ex.Message);
                if (ex.InnerException != null)
                    ModelState.AddModelError(string.Empty, "Inner exception: " + ex.InnerException.Message);

                await YukleKategorileriAsync(model, lang);
                return View(model);
            }
        }

        // ✅ Yardımcı fonksiyon: Hatalı model durumunda kategori listesini tekrar yükle
        private async Task YukleKategorileriAsync(TarifEkleViewModel model, string lang)
        {
            var kategoriListesiJson = await _mealDbApiService.GetCategoriesAsync();
            var kategoriler = new List<KategoriViewModel>();

            if (kategoriListesiJson.RootElement.TryGetProperty("categories", out var kategoriArray))
            {
                foreach (var kategori in kategoriArray.EnumerateArray())
                {
                    var orijinal = kategori.GetProperty("strCategory").GetString();
                    var cevrilen = lang == "tr"
                        ? _translationService.TranslateToTurkish(orijinal)
                        : orijinal;

                    kategoriler.Add(new KategoriViewModel
                    {
                        OrijinalKategori = orijinal,
                        Ad = cevrilen,
                        Aciklama = kategori.GetProperty("strCategoryDescription").GetString(),
                        Resim = kategori.GetProperty("strCategoryThumb").GetString()
                    });
                }
            }

            model.Kategoriler = kategoriler;
        }





        // ✅ Tarif Düzenleme Sayfası
        public IActionResult Edit(int id)
        {
            var tarif = _context.Tarifler.Find(id);

            if (tarif == null)
                return NotFound();

            if (!UserYetkiliMi(tarif))
                return Forbid();

            return View(tarif);
        }

        // ✅ Tarif Düzenleme POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Tarif tarif)
        {
            if (id != tarif.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var mevcutTarif = _context.Tarifler.Find(id);

                if (mevcutTarif == null)
                    return NotFound();

                if (!UserYetkiliMi(mevcutTarif))
                    return Forbid();

                mevcutTarif.Ad = tarif.Ad;
                mevcutTarif.ResimURL = tarif.ResimURL;

                mevcutTarif.OrijinalTalimatlarTR = tarif.OrijinalTalimatlarTR;
                mevcutTarif.OrijinalTalimatlarEN = tarif.OrijinalTalimatlarEN;
                mevcutTarif.CevirilenTalimatlarTR = tarif.CevirilenTalimatlarTR;
                mevcutTarif.CevirilenTalimatlarEN = tarif.CevirilenTalimatlarEN;

                mevcutTarif.OrijinalMalzemelerTR = tarif.OrijinalMalzemelerTR;
                mevcutTarif.OrijinalMalzemelerEN = tarif.OrijinalMalzemelerEN;
                mevcutTarif.CevirilenMalzemelerTR = tarif.CevirilenMalzemelerTR;
                mevcutTarif.CevirilenMalzemelerEN = tarif.CevirilenMalzemelerEN;


                _context.SaveChanges();

                return RedirectToAction(nameof(BenimTariflerim));
            }

            return View(tarif);
        }

        // ✅ Tarif Silme Onay Sayfası
        public IActionResult Delete(int id)
        {
            var tarif = _context.Tarifler.Find(id);

            if (tarif == null)
                return NotFound();

            if (!UserYetkiliMi(tarif))
                return Forbid();

            return View(tarif);
        }

        // ✅ Tarif Silme POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var tarif = _context.Tarifler.Find(id);

            if (tarif == null)
                return NotFound();

            if (!UserYetkiliMi(tarif))
                return Forbid();

            _context.Tarifler.Remove(tarif);
            _context.SaveChanges();

            return RedirectToAction(nameof(BenimTariflerim));
        }

        // ✅ Kullanıcının Yetkisini Kontrol Et
        private bool UserYetkiliMi(Tarif tarif)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return User.IsInRole("Admin") || tarif.OlusturanKullaniciId == userId;
        }
        [HttpPost]
        [AllowAnonymous]
        public IActionResult SetLanguage(string lang)
        {
            if (lang != "tr" && lang != "en")
                lang = "tr"; // default

            HttpContext.Session.SetString("lang", lang);

            // Kullanıcı geldiği sayfaya geri yönlendirilir
            var referer = Request.Headers["Referer"].ToString();
            return Redirect(referer ?? "/");
        }
        [AllowAnonymous]
        public async Task<IActionResult> TarifAramaSonuclari(string kelime)
        {
            if (string.IsNullOrWhiteSpace(kelime))
                return RedirectToAction("Index");

            var lang = HttpContext.Session.GetString("lang") ?? "tr";
            kelime = kelime.ToLower();

            // ✅ Kategoriler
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

            // ✅ Kullanıcının favori tarifleri
            var userId = _userManager.GetUserId(User);
            var favoriler = await _context.FavoriTarifler
                .Where(f => f.UserId == userId)
                .ToListAsync();

            // ✅ Tarif listesi (API + kullanıcı tarifleri)
            var tarifler = new List<(string Id, string Ad, string Kategori, string ImageUrl, bool IsFromUser, string EkleyenKullaniciAdi, bool IsFavori)>();

            // 🔍 API tarifleri
            var ceviriler = await _context.CeviriliTarifler
                .Where(t =>
                    (lang == "tr" && t.CevirilenAd.ToLower().Contains(kelime)) ||
                    (lang == "en" && t.OrijinalAd.ToLower().Contains(kelime)))
                .ToListAsync();

            foreach (var t in ceviriler)
            {
                var detayJson = await _mealDbApiService.GetMealDetailsAsync(t.ApiTarifId);
                if (!detayJson.RootElement.TryGetProperty("meals", out var mealArr) || mealArr.GetArrayLength() == 0)
                    continue;

                var meal = mealArr[0];
                var image = meal.GetProperty("strMealThumb").GetString();
                var orijinalKategori = meal.GetProperty("strCategory").GetString();
                var kategoriAd = lang == "tr" ? _translationService.TranslateText(orijinalKategori) : orijinalKategori;

                bool isFavori = favoriler.Any(f => f.ApiTarifId == t.ApiTarifId);

                tarifler.Add((
                    Id: t.ApiTarifId,
                    Ad: lang == "tr" ? t.CevirilenAd : t.OrijinalAd,
                    Kategori: kategoriAd,
                    ImageUrl: image,
                    IsFromUser: false,
                    EkleyenKullaniciAdi: "TheMealDB API",
                    IsFavori: isFavori
                ));
            }

            // 👤 Kullanıcı tarifleri
            var userTarifler = await _context.Tarifler
                .Where(t =>
                    (lang == "tr" && t.Ad.ToLower().Contains(kelime)) ||
                    (lang == "en" && (t.CevirilenAd ?? "").ToLower().Contains(kelime)))
                .ToListAsync();

            foreach (var t in userTarifler)
            {
                bool isFavori = favoriler.Any(f => f.TarifId == t.Id);

                tarifler.Add((
                    Id: t.Id.ToString(),
                    Ad: lang == "tr" ? t.Ad : t.CevirilenAd ?? t.Ad,
                    Kategori: lang == "tr" ? t.CevirilenKategori : t.OrijinalKategori,
                    ImageUrl: t.ResimURL,
                    IsFromUser: true,
                    EkleyenKullaniciAdi: t.OlusturanKullaniciAdi ?? "",
                    IsFavori: isFavori
                ));
            }

            ViewBag.AramaKelimesi = kelime;

            return View(tarifler);
        }



        public async Task<IActionResult> Details(int id)
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";
            var tarif = await _context.Tarifler.FindAsync(id);
            if (tarif == null) return NotFound();

            // ✅ Ad
            if (lang == "tr")
            {
                ViewBag.Ad = tarif.Ad;
                if (string.IsNullOrWhiteSpace(tarif.CevirilenAd))
                    tarif.CevirilenAd = _translationService.TranslateToEnglish(tarif.Ad);
            }
            else // lang == "en"
            {
                ViewBag.CevirilenAd = tarif.CevirilenAd ?? tarif.Ad;
                if (string.IsNullOrWhiteSpace(tarif.Ad))
                    tarif.Ad = _translationService.TranslateToTurkish(tarif.CevirilenAd);
            }

            // ✅ Talimatlar (öncelik: Orijinal → Çevrilmiş)
            if (lang == "tr")
            {
                var talimat = !string.IsNullOrWhiteSpace(tarif.OrijinalTalimatlarTR)
                    ? tarif.OrijinalTalimatlarTR
                    : tarif.CevirilenTalimatlarTR;

                ViewBag.Talimatlar = talimat ?? "-";

                if (string.IsNullOrWhiteSpace(tarif.CevirilenTalimatlarEN) && !string.IsNullOrWhiteSpace(talimat))
                    tarif.CevirilenTalimatlarEN = _translationService.TranslateToEnglish(talimat);
            }
            else
            {
                var talimat = !string.IsNullOrWhiteSpace(tarif.OrijinalTalimatlarEN)
                    ? tarif.OrijinalTalimatlarEN
                    : tarif.CevirilenTalimatlarEN;

                ViewBag.Talimatlar = talimat ?? "-";

                if (string.IsNullOrWhiteSpace(tarif.CevirilenTalimatlarTR) && !string.IsNullOrWhiteSpace(talimat))
                    tarif.CevirilenTalimatlarTR = _translationService.TranslateToTurkish(talimat);
            }

            // ✅ Kategori & Kullanıcı
            ViewBag.Kategori = lang == "tr" ? tarif.CevirilenKategori : tarif.OrijinalKategori;
            ViewBag.Bolge = tarif.OlusturanKullaniciAdi ?? "-";
            ViewBag.Resim = tarif.ResimURL;

            // ✅ Malzemeler (öncelik: Orijinal → Çevrilmiş)
            string malzemeMetni = lang == "tr"
                ? !string.IsNullOrWhiteSpace(tarif.OrijinalMalzemelerTR)
                    ? tarif.OrijinalMalzemelerTR
                    : tarif.CevirilenMalzemelerTR
                : !string.IsNullOrWhiteSpace(tarif.OrijinalMalzemelerEN)
                    ? tarif.OrijinalMalzemelerEN
                    : tarif.CevirilenMalzemelerEN;

            if (!string.IsNullOrWhiteSpace(malzemeMetni))
            {
                var malzemeListesi = malzemeMetni
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Select(m =>
                    {
                        var parts = m.Split(':', 2);
                        return new CeviriliMalzeme
                        {
                            Malzeme = parts.Length > 0 ? parts[0].Trim() : "",
                            Olcu = parts.Length > 1 ? parts[1].Trim() : ""
                        };
                    }).ToList();

                ViewBag.Malzemeler = malzemeListesi;

                // 🔁 Eksik çeviriyi tamamla
                if (lang == "tr" && string.IsNullOrWhiteSpace(tarif.CevirilenMalzemelerEN))
                    tarif.CevirilenMalzemelerEN = _translationService.TranslateToEnglish(malzemeMetni);
                else if (lang == "en" && string.IsNullOrWhiteSpace(tarif.CevirilenMalzemelerTR))
                    tarif.CevirilenMalzemelerTR = _translationService.TranslateToTurkish(malzemeMetni);
            }
            else
            {
                ViewBag.Malzemeler = new List<CeviriliMalzeme>();
            }

            // ✅ Değişiklikleri kaydet
            _context.Tarifler.Update(tarif);
            await _context.SaveChangesAsync();

            return View("TarifDetay", new System.Text.Json.JsonElement());
        }






    }
}
