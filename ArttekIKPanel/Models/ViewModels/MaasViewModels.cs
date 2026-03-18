using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.ViewModels
{
    public class MaasListeVM
    {
        public int Ay { get; set; }
        public int Yil { get; set; }
        public OdemeKapsami Kapsam { get; set; } = OdemeKapsami.Maas;
        public List<MaasOdemeVM> Odemeler { get; set; } = new();

        public decimal ToplamBrut => Odemeler.Sum(o => o.BrutMaas);
        public decimal ToplamNet  => Odemeler.Sum(o => o.NetMaas);
        public int BekleyenSayisi => Odemeler.Count(o => o.Durum == MaasOdemeDurumu.Bekliyor);
        public int OdenenSayisi   => Odemeler.Count(o => o.Durum == MaasOdemeDurumu.Odendi);
    }

    public class MaasOdemeVM
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public string PersonelAdSoyad { get; set; } = "";
        public string? IBAN { get; set; }
        public string? BankaAdi { get; set; }
        public decimal BrutMaas { get; set; }
        public decimal NetMaas { get; set; }
        public decimal Kesintiler { get; set; }
        public OdemeKapsami OdemeKapsami { get; set; }
        public MaasOdemeDurumu Durum { get; set; }
        public string? OdemeReferansNo { get; set; }
        public DateTime? OdemeTarihi { get; set; }
        public int Ay { get; set; }
        public int Yil { get; set; }
    }

    public class MaasEkleVM
    {
        [Required]
        public int PersonelId { get; set; }

        [Required, Range(1, 12)]
        public int Ay { get; set; } = DateTime.Now.Month;

        [Required, Range(2020, 2100)]
        public int Yil { get; set; } = DateTime.Now.Year;

        [Required, Range(0, 9999999)]
        public decimal BrutMaas { get; set; }

        [Required, Range(0, 9999999)]
        public decimal NetMaas { get; set; }

        public decimal Kesintiler => BrutMaas - NetMaas;

        public OdemeKapsami OdemeKapsami { get; set; } = OdemeKapsami.Maas;

        [MaxLength(500)]
        public string? Notlar { get; set; }
    }

    public class OdemeDosyasiVM
    {
        public int Ay { get; set; }
        public int Yil { get; set; }
        public OdemeKapsami Kapsam { get; set; } = OdemeKapsami.Maas;
        public BankaAdi BankaAdi { get; set; } = BankaAdi.ISO20022;
        public List<int> SeciliIds { get; set; } = new();
    }
}
