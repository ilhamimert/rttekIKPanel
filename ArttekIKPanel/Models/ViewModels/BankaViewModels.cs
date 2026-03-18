using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.ViewModels
{
    public class BankaHesapListeVM
    {
        public List<BankaHesapVM> Hesaplar { get; set; } = new();
    }

    public class BankaHesapVM
    {
        public int Id { get; set; }
        public string HesapAdi { get; set; } = "";
        public string? IBAN { get; set; }
        public BankaAdi BankaAdi { get; set; }
        public int ToplamHareket { get; set; }
        public int EslenmemisHareket { get; set; }
        public decimal SonBakiye { get; set; }
        public DateTime? SonIslemTarihi { get; set; }
    }

    public class BankaHesapFormVM
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string HesapAdi { get; set; } = "";

        [MaxLength(34)]
        public string? IBAN { get; set; }

        [MaxLength(30)]
        public string? HesapNo { get; set; }

        public BankaAdi BankaAdi { get; set; } = BankaAdi.Garanti;
    }

    public class BankaHareketListeVM
    {
        public int HesapId { get; set; }
        public string HesapAdi { get; set; } = "";
        public BankaAdi BankaAdi { get; set; }
        public List<BankaHareketVM> Hareketler { get; set; } = new();

        public decimal ToplamGiris  => Hareketler.Where(h => h.HareketTuru == HareketTuru.Alacak).Sum(h => h.Tutar);
        public decimal ToplamCikis  => Hareketler.Where(h => h.HareketTuru == HareketTuru.Borc).Sum(h => h.Tutar);
        public int EslenmemisCount  => Hareketler.Count(h => h.EslestirmeDurumu == EslestirmeDurumu.Eslenmedi);

        // Filtreler
        public string? AramaMetni { get; set; }
        public EslestirmeDurumu? FiltreDurum { get; set; }
        public HareketTuru? FiltreHareketTuru { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
    }

    public class BankaHareketVM
    {
        public int Id { get; set; }
        public DateTime IslemTarihi { get; set; }
        public string Aciklama { get; set; } = "";
        public decimal Tutar { get; set; }
        public HareketTuru HareketTuru { get; set; }
        public decimal Bakiye { get; set; }
        public EslestirmeDurumu EslestirmeDurumu { get; set; }
        public int? PersonelId { get; set; }
        public string? PersonelAdSoyad { get; set; }
        public string? Notlar { get; set; }
    }

    public class ExcelYukleVM
    {
        [Required]
        public int HesapId { get; set; }

        [Required]
        public IFormFile? DosyaFile { get; set; }
    }

    public class ManuelEslestirVM
    {
        public int HareketId { get; set; }
        public EslestirmeDurumu EslestirmeDurumu { get; set; }
        public int? PersonelId { get; set; }
        public string? Notlar { get; set; }
    }
}
