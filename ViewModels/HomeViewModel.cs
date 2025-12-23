using System.Collections.Generic;

namespace YemekTarifleri.ViewModels
{
    public class HomeViewModel
    {
        public List<(string Ad, string Resim, string OrijinalKategori, string Aciklama)> Kategoriler { get; set; }
        public string OnerilenKategoriAdi { get; set; }
        public List<(string Id, string Ad, string Kategori, string ImageUrl, string OlusturanKullaniciAdi)> OnerilenTarifler { get; set; }
    }

}
