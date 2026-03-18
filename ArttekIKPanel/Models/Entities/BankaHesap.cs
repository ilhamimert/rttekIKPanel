using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.Entities
{
    public class BankaHesap
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string HesapAdi { get; set; } = string.Empty;  // "Arttek Vadesiz TL"

        [MaxLength(34)]
        public string? IBAN { get; set; }

        [MaxLength(30)]
        public string? HesapNo { get; set; }

        public BankaAdi BankaAdi { get; set; } = BankaAdi.Garanti;

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public ICollection<BankaHareket> Hareketler { get; set; } = new List<BankaHareket>();
    }
}
