using System.ComponentModel.DataAnnotations;

namespace ArttekIKPanel.Models.Entities
{
    public enum HareketTuru { Borc, Alacak }

    public enum EslestirmeDurumu
    {
        Eslenmedi,
        Maas,
        MasrafGeriBodeme,
        Masraf,
        Diger,
        Atlandi
    }

    public class BankaHareket
    {
        public int Id { get; set; }

        public int BankaHesapId { get; set; }
        public BankaHesap BankaHesap { get; set; } = null!;

        public DateTime IslemTarihi { get; set; }

        [MaxLength(500)]
        public string Aciklama { get; set; } = string.Empty;

        public decimal Tutar { get; set; }          // Her zaman pozitif
        public HareketTuru HareketTuru { get; set; }
        public decimal Bakiye { get; set; }

        // Eşleştirme
        public EslestirmeDurumu EslestirmeDurumu { get; set; } = EslestirmeDurumu.Eslenmedi;

        public int? PersonelId { get; set; }
        public Personel? Personel { get; set; }

        public int? MaasOdemeId { get; set; }
        public MaasOdeme? MaasOdeme { get; set; }

        public int? MasrafKaydiId { get; set; }
        public MasrafKaydi? MasrafKaydi { get; set; }

        [MaxLength(200)]
        public string? Notlar { get; set; }

        // Duplicate kontrolü için hash
        [MaxLength(64)]
        public string? IslemHash { get; set; }

        public DateTime ImportTarihi { get; set; } = DateTime.Now;
    }
}
