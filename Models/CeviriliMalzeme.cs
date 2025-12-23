namespace YemekTarifleri.Models
{
    public class CeviriliMalzeme
    {
        public int Id { get; set; }

        public string ApiTarifId { get; set; } = string.Empty; // Hangi tarife ait olduğunu tutuyor

        public string Malzeme { get; set; } = string.Empty;

        public string Olcu { get; set; } = string.Empty;

        public DateTime CeviriTarihi { get; set; } = DateTime.Now;
    }
}
