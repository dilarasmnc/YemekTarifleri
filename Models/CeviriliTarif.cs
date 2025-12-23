namespace YemekTarifleri.Models
{
    public class CeviriliTarif
    {
        public int Id { get; set; }

        // API'den gelen orijinal ID
        public string ApiTarifId { get; set; } = string.Empty;

        // Orijinal (çevirilmemiş) bilgiler
        public string OrijinalAd { get; set; } = string.Empty;
        public string OrijinalTalimatlar { get; set; } = string.Empty;
        public string OrijinalDil { get; set; } = "en";

        // Çevrilmiş bilgiler
        public string CevirilenAd { get; set; } = string.Empty;
        public string CevirilenTalimatlar { get; set; } = string.Empty;
        public string CeviriDil { get; set; } = "tr";

        // Ek bilgiler
        public DateTime CeviriTarihi { get; set; } = DateTime.Now;
    }
}
