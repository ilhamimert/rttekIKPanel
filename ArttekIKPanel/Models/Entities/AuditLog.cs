using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.Entities
{
    public class AuditLog
    {
        public long Id { get; set; }

        public string? KullaniciId { get; set; }

        [MaxLength(100)]
        public string? KullaniciAdi { get; set; }

        [MaxLength(100)]
        public string Tablo { get; set; } = string.Empty;

        public int? KayitId { get; set; }

        public IslemTuru IslemTuru { get; set; }

        [MaxLength(200)]
        public string? DegisenAlan { get; set; }

        public string? EskiDeger { get; set; }

        public string? YeniDeger { get; set; }

        [MaxLength(500)]
        public string? Aciklama { get; set; }

        public string? IpAdresi { get; set; }

        public DateTime IslemTarihi { get; set; } = DateTime.Now;
    }
}
