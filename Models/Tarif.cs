using System.ComponentModel.DataAnnotations;

namespace YemekTarifleri.Models
{
    public class Tarif
    {
        [Key]
        public int Id { get; set; }
        
        
        public string Ad { get; set; } = string.Empty;
        public string? CevirilenAd { get; set; }       
        public string ResimURL { get; set; } = string.Empty;

   


        // 📌 Tarifi ekleyen kullanıcı bilgileri
        public string? OlusturanKullaniciId { get; set; }
        public string? OlusturanKullaniciAdi { get; set; }

        // 📌 Kategori
        public string? OrijinalKategori { get; set; }
        public string? CevirilenKategori { get; set; }

        // 📌 Talimatlar (TR/EN)
        public string? OrijinalTalimatlarTR { get; set; }
        public string? OrijinalTalimatlarEN { get; set; }
        public string? CevirilenTalimatlarTR { get; set; }
        public string? CevirilenTalimatlarEN { get; set; }

        // 📌 Malzemeler (TR/EN)
        public string? OrijinalMalzemelerTR { get; set; }
        public string? OrijinalMalzemelerEN { get; set; }
        public string? CevirilenMalzemelerTR { get; set; }
        public string? CevirilenMalzemelerEN { get; set; }
    }
}
