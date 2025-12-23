using System.Collections.Generic;

namespace YemekTarifleri.Yardımcıları
{
    public static class KategoriMapper
    {
        // Türkçe -> İngilizce eşleştirme
        private static readonly Dictionary<string, string> _trToEn = new()
        {
            { "Deniz Ürünleri", "Seafood" },
            { "Dana Eti", "Beef" },
            { "Tavuk", "Chicken" },
            { "Tatlı", "Dessert" },
            { "Keçi Eti", "Goat" },
            { "Kuzu", "Lamb" },
            { "Çeşitli", "Miscellaneous" },
            { "Makarna", "Pasta" },
            { "Domuz Eti", "Pork" },
            { "Yan Yemekler", "Side" },
            { "Atıştırmalık", "Starter" },
            { "Vejetaryen", "Vegetarian" },
            { "Vegan", "Vegan" },
            { "Kahvaltı", "Breakfast" }
        };

        // İngilizce -> Türkçe eşleştirme (isteğe bağlı kullanılabilir)
        private static readonly Dictionary<string, string> _enToTr = new();

        // Statik constructor: ters eşlemeyi otomatik hazırla
        static KategoriMapper()
        {
            foreach (var kvp in _trToEn)
            {
                if (!_enToTr.ContainsKey(kvp.Value))
                    _enToTr[kvp.Value] = kvp.Key;
            }
        }

        // Türkçe kategoriyi İngilizce'ye çevir (API için)
        public static string ToEnglish(string turkceKategori)
        {
            return _trToEn.TryGetValue(turkceKategori, out var en) ? en : "Seafood";
        }

        // İngilizce kategoriyi Türkçeye çevir (görüntü için)
        public static string ToTurkish(string ingilizceKategori)
        {
            return _enToTr.TryGetValue(ingilizceKategori, out var tr) ? tr : ingilizceKategori;
        }

        // Türkçe kategori listesini döndür (View'de gösterim için)
        public static IEnumerable<string> GetTurkceKategoriler()
        {
            return _trToEn.Keys;
        }

        // İngilizce kategori listesini döndür (isteğe bağlı)
        public static IEnumerable<string> GetIngilizceKategoriler()
        {
            return _trToEn.Values;
        }
    }
}
