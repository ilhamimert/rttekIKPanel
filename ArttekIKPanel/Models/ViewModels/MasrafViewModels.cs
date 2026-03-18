using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.ViewModels
{
    public class MasrafFormVM
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Personel")]
        public int PersonelId { get; set; }

        [Required]
        [Display(Name = "Kategori")]
        public MasrafKategorisi Kategori { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Geçerli bir tutar giriniz.")]
        [Display(Name = "Tutar (TL)")]
        public decimal Tutar { get; set; }

        [Required]
        [Display(Name = "Masraf Tarihi")]
        [DataType(DataType.Date)]
        public DateTime MasrafTarihi { get; set; } = DateTime.Today;

        [Display(Name = "İşletme Adı")]
        public string? IsletmeAdi { get; set; }

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Display(Name = "Ödeme Türü")]
        public OdemeTuru OdemeTuru { get; set; }

        [Display(Name = "Fiş / Fatura Görseli")]
        public IFormFile? FisGorseli { get; set; }

        public string? FisGorselUrl { get; set; }
    }

    public class MasrafListeVM
    {
        public int Id { get; set; }
        public string PersonelAdSoyad { get; set; } = string.Empty;
        public MasrafKategorisi Kategori { get; set; }
        public decimal Tutar { get; set; }
        public DateTime MasrafTarihi { get; set; }
        public string? IsletmeAdi { get; set; }
        public bool OnaylandiMi { get; set; }
        public string? FisGorselUrl { get; set; }
    }

    public class MasrafRaporVM
    {
        public int Ay { get; set; }
        public int Yil { get; set; }
        public decimal ToplamTutar { get; set; }
        public decimal GecenAyToplam { get; set; }
        public Dictionary<string, decimal> KategoriBazli { get; set; } = new();
        public List<MasrafListeVM> Masraflar { get; set; } = new();
    }
}
