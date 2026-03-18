using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.Entities
{
    public class MaasOdeme
    {
        public int Id { get; set; }

        public int PersonelId { get; set; }
        public Personel Personel { get; set; } = null!;

        public int Ay { get; set; }
        public int Yil { get; set; }

        public decimal BrutMaas { get; set; }
        public decimal NetMaas { get; set; }
        public decimal Kesintiler { get; set; }

        public OdemeKapsami OdemeKapsami { get; set; } = OdemeKapsami.Maas;
        public MaasOdemeDurumu Durum { get; set; } = MaasOdemeDurumu.Bekliyor;

        [MaxLength(50)]
        public string? OdemeReferansNo { get; set; }

        public DateTime? OdemeTarihi { get; set; }

        [MaxLength(500)]
        public string? Notlar { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Snapshot: ödeme anındaki IBAN (personel sonradan değiştirirse kayıt bozulmasın)
        [MaxLength(34)]
        public string? IBAN { get; set; }

        [MaxLength(100)]
        public string? HesapSahibiAdi { get; set; }

        public BankaAdi? BankaAdi { get; set; }
    }
}
