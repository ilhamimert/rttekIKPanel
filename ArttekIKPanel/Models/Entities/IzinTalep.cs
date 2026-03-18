using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.Entities
{
    public class IzinTalep
    {
        public int Id { get; set; }

        public int PersonelId { get; set; }
        public Personel Personel { get; set; } = null!;

        public IzinTuru IzinTuru { get; set; }
        public IzinDurumu Durum { get; set; } = IzinDurumu.Beklemede;

        [Required]
        public DateTime BaslangicTarihi { get; set; }

        [Required]
        public DateTime BitisTarihi { get; set; }

        public int GunSayisi => (BitisTarihi - BaslangicTarihi).Days + 1;

        [MaxLength(500)]
        public string? Aciklama { get; set; }

        [MaxLength(500)]
        public string? OnaylayanNot { get; set; }

        public string? OnaylayanKullaniciId { get; set; }
        public DateTime? OnayTarihi { get; set; }

        public DateTime TalepTarihi { get; set; } = DateTime.Now;

        public string? DoktorRaporuUrl { get; set; }
    }
}
