using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Google.Cloud.Translation.V2;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using YemekTarifleri.Models;

namespace YemekTarifleri.ViewModels
{
    public class TarifEkleViewModel
    {
      

        public Tarif Tarif { get; set; }

        
        public string SecilenKategori { get; set; }

        [ValidateNever] // ❌ Gereksiz validasyon hatalarını engeller
        public List<KategoriViewModel> Kategoriler { get; set; }
        // ✅ Kullanıcının yazdığı "yapılış" metni (form'dan gelir)
        
        public string OrijinalTalimat { get; set; }

        // ✅ Kullanıcının yazdığı "malzeme" metni (form'dan gelir)
        
        public string OrijinalMalzeme { get; set; }
    }
}
