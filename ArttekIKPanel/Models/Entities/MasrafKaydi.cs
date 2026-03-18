using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.Entities
{
    public class MasrafKaydi
    {
        public int Id { get; set; }

        public int PersonelId { get; set; }
        public Personel Personel { get; set; } = null!;

        [Required]
        public MasrafKategorisi Kategori { get; set; }

        [Required]
        public decimal Tutar { get; set; }

        [Required]
        public DateTime MasrafTarihi { get; set; }

        [MaxLength(200)]
        public string? IsletmeAdi { get; set; }

        [MaxLength(500)]
        public string? Aciklama { get; set; }

        public OdemeTuru OdemeTuru { get; set; }

        public string? FisGorselUrl { get; set; }

        public bool OcrIslendiMi { get; set; } = false;

        public bool OnaylandiMi { get; set; } = false;

        public string? OnaylayanKullaniciId { get; set; }

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}
