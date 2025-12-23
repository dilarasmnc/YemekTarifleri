using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace YemekTarifleri.Services
{
    public class MealDbApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://www.themealdb.com/api/json/v1/1/";

        public MealDbApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<JsonDocument> GetCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}categories.php");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonDocument.Parse(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetCategoriesAsync Error] {ex.Message}");
                throw new ApplicationException("Kategoriler alınırken hata oluştu.");
            }
        }

        public async Task<JsonDocument> GetMealsByCategoryAsync(string category)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}filter.php?c={category}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonDocument.Parse(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetMealsByCategoryAsync Error] {ex.Message}");
                throw new ApplicationException("Kategoriye ait yemekler alınırken hata oluştu.");
            }
        }

        public async Task<JsonDocument> GetMealDetailsAsync(string mealId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}lookup.php?i={mealId}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonDocument.Parse(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetMealDetailsAsync Error] {ex.Message}");
                throw new ApplicationException("Tarif detayları alınırken hata oluştu.");
            }
        }

        public async Task<JsonDocument> SearchMealsByNameAsync(string query)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}search.php?s={query}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonDocument.Parse(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SearchMealsByNameAsync Error] {ex.Message}");
                throw new ApplicationException("Yemek araması yapılırken hata oluştu.");
            }
        }

        // ✅ Daha sade bilgi listesi dönen (id, ad) çifti listesi
        public async Task<List<(string Id, string Ad)>> GetAllApiTariflerAsync()
        {
            var result = new List<(string Id, string Ad)>();

            var categoriesJson = await GetCategoriesAsync();
            if (!categoriesJson.RootElement.TryGetProperty("categories", out var categoryArray))
                return result;

            foreach (var kategori in categoryArray.EnumerateArray())
            {
                var kategoriAdi = kategori.GetProperty("strCategory").GetString();

                var mealsJson = await GetMealsByCategoryAsync(kategoriAdi);
                if (!mealsJson.RootElement.TryGetProperty("meals", out var mealsArray))
                    continue;

                foreach (var meal in mealsArray.EnumerateArray())
                {
                    var id = meal.GetProperty("idMeal").GetString();
                    var ad = meal.GetProperty("strMeal").GetString();

                    result.Add((id, ad));
                }
            }

            return result;
        }

        // ✅ Yönetim Paneli için tüm tarifleri detaylı (id, ad, kategori, resim) getir
        public async Task<List<(string Id, string Ad, string Kategori, string Resim)>> GetAllMealsAsync()
        {
            var allMeals = new List<(string Id, string Ad, string Kategori, string Resim)>();

            var categoriesJson = await GetCategoriesAsync();
            if (!categoriesJson.RootElement.TryGetProperty("categories", out var categoryArray))
                return allMeals;

            foreach (var category in categoryArray.EnumerateArray())
            {
                var categoryName = category.GetProperty("strCategory").GetString();
                var mealsJson = await GetMealsByCategoryAsync(categoryName);

                if (!mealsJson.RootElement.TryGetProperty("meals", out var mealsArray))
                    continue;

                foreach (var meal in mealsArray.EnumerateArray())
                {
                    var id = meal.GetProperty("idMeal").GetString();
                    var ad = meal.GetProperty("strMeal").GetString();
                    var resim = meal.GetProperty("strMealThumb").GetString();

                    allMeals.Add((id, ad, categoryName, resim));
                }
            }

            return allMeals;
        }
    }
}
