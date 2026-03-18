using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.Entities
{
    public class Personel
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Soyad { get; set; } = string.Empty;

        public string AdSoyad => $"{Ad} {Soyad}";

        [Required]
        public DateTime IseGirisTarihi { get; set; }

        public DateTime? IseCikisTarihi { get; set; }

        [MaxLength(100)]
        public string? Pozisyon { get; set; }

        [MaxLength(100)]
        public string? Departman { get; set; }

        public DateTime? DogumTarihi { get; set; }

        [MaxLength(20)]
        public string? Telefon { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? Adres { get; set; }

        public CinsiyetTuru Cinsiyet { get; set; }

        public bool DenemeSurecindeMi { get; set; } = true;

        public DateTime? DenemeSuresiBaslangic { get; set; }

        public DateTime? DenemeSuresiBitis { get; set; }

        public bool AktifMi { get; set; } = true;

        [MaxLength(500)]
        public string? Notlar { get; set; }

        public string? FotoUrl { get; set; }

        // Banka / Maaş Bilgileri
        [MaxLength(34)]
        public string? IBAN { get; set; }

        public BankaAdi? BankaAdi { get; set; }

        [MaxLength(100)]
        public string? HesapSahibiAdi { get; set; }

        public decimal BrutMaas { get; set; }

        public decimal NetMaas { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public ICollection<IzinTalep> IzinTalepler { get; set; } = new List<IzinTalep>();
        public ICollection<MasrafKaydi> MasrafKayitlari { get; set; } = new List<MasrafKaydi>();
        public ICollection<ZimmetKaydi> ZimmetKayitlari { get; set; } = new List<ZimmetKaydi>();
        public ICollection<GirisCikisTakip> GirisCikisTakipleri { get; set; } = new List<GirisCikisTakip>();
        public ApplicationUser? Kullanici { get; set; }
    }
}
