using Google.Cloud.Translation.V2;

namespace YemekTarifleri.Services
{
    public class TranslationService
    {
        private readonly TranslationClient _client;

        public TranslationService(IConfiguration configuration)
        {
            var apiKey = configuration["GoogleApiKey"];

            if (string.IsNullOrEmpty(apiKey))
                throw new Exception("GoogleApiKey bulunamadı!");

            _client = TranslationClient.CreateFromApiKey(apiKey);
        }

        // ✅ Genel metin çeviri metodu
        public string TranslateText(string text, string targetLanguage = "tr")
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var response = _client.TranslateText(text, targetLanguage);
            return response.TranslatedText;
        }

        // ✅ İngilizce'ye çevir
        public string TranslateToEnglish(string text)
        {
            return TranslateText(text, "en");
        }

        // ✅ Türkçe'ye çevir
        public string TranslateToTurkish(string text)
        {
            return TranslateText(text, "tr");
        }
    }
}

