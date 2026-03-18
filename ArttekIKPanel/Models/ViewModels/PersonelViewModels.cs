using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.ViewModels
{
    public class PersonelListeVM
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string? Departman { get; set; }
        public string? Pozisyon { get; set; }
        public DateTime IseGirisTarihi { get; set; }
        public bool AktifMi { get; set; }
        public bool DenemeSurecindeMi { get; set; }
        public string? FotoUrl { get; set; }
    }

    public class PersonelFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "İşe giriş tarihi zorunludur.")]
        [Display(Name = "İşe Giriş Tarihi")]
        [DataType(DataType.Date)]
        public DateTime IseGirisTarihi { get; set; } = DateTime.Today;

        [Display(Name = "Departman")]
        public string? Departman { get; set; }

        [Display(Name = "Pozisyon")]
        public string? Pozisyon { get; set; }

        [Display(Name = "Doğum Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? DogumTarihi { get; set; }

        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        [Display(Name = "E-posta")]
        [EmailAddress(ErrorMessage = "Geçerli e-posta giriniz.")]
        public string? Email { get; set; }

        [Display(Name = "Adres")]
        public string? Adres { get; set; }

        [Display(Name = "Cinsiyet")]
        public CinsiyetTuru Cinsiyet { get; set; }

        [Display(Name = "Deneme Sürecinde mi?")]
        public bool DenemeSurecindeMi { get; set; } = true;

        [Display(Name = "Deneme Süresi Başlangıç")]
        [DataType(DataType.Date)]
        public DateTime? DenemeSuresiBaslangic { get; set; }

        [Display(Name = "Deneme Süresi Bitiş")]
        [DataType(DataType.Date)]
        public DateTime? DenemeSuresiBitis { get; set; }

        [Display(Name = "Notlar")]
        public string? Notlar { get; set; }

        public IFormFile? FotoFile { get; set; }
        public string? FotoUrl { get; set; }

        // Banka / Maaş Bilgileri
        [Display(Name = "IBAN")]
        [MaxLength(34)]
        [RegularExpression(@"^TR\d{24}$", ErrorMessage = "Geçerli bir Türkiye IBAN giriniz (TR + 24 rakam).")]
        public string? IBAN { get; set; }

        [Display(Name = "Banka")]
        public BankaAdi? BankaAdi { get; set; }

        [Display(Name = "Hesap Sahibi Adı")]
        [MaxLength(100)]
        public string? HesapSahibiAdi { get; set; }

        [Display(Name = "Brüt Maaş (₺)")]
        [Range(0, 9999999)]
        public decimal BrutMaas { get; set; }

        [Display(Name = "Net Maaş (₺)")]
        [Range(0, 9999999)]
        public decimal NetMaas { get; set; }
    }

    public class PersonelDetayVM
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string? Departman { get; set; }
        public string? Pozisyon { get; set; }
        public DateTime IseGirisTarihi { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public bool AktifMi { get; set; }
        public bool DenemeSurecindeMi { get; set; }
        public DateTime? DenemeSuresiBitis { get; set; }
        public string? FotoUrl { get; set; }
        public decimal IzinBakiye { get; set; }
        public int BekleyenIzinSayisi { get; set; }
        public int AktifZimmetSayisi { get; set; }
    }
}
