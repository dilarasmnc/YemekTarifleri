using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YemekTarifleri.Models
{
    public class FavoriTarif
    {
        
        public int Id { get; set; }

        
        public string UserId { get; set; } // Kullanýcýyý belirlemek için

        
        public int? TarifId { get; set; }

        public Tarif Tarif { get; set; } // Kullanýcý tarifiyle iliþki

        public string? ApiTarifId { get; set; } // API'den gelen tarif ID'si
        public bool? IsApiTarifi { get; set; } // API tarif olup olmadýðýný belirtir
    }
}
