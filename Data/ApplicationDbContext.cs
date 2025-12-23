using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YemekTarifleri.Models;

namespace YemekTarifleri.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // 📌 Tarifler tablosu
        public DbSet<Tarif> Tarifler { get; set; }

        // 📌 Favori tarifler tablosu
        public DbSet<FavoriTarif> FavoriTarifler { get; set; }

        // 📌 Çevrilmiş tarifler tablosu (TheMealDB API çevirilerini saklamak için)
        public DbSet<CeviriliTarif> CeviriliTarifler { get; set; }
        public DbSet<CeviriliMalzeme> CeviriliMalzemeler { get; set; }

    }
}
