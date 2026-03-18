using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.Entities
{
    public class StokKalem
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Aciklama { get; set; }

        public StokKategorisi Kategori { get; set; }

        public int MevcutAdet { get; set; }

        public int KritikStokSeviyesi { get; set; } = 5;

        public bool KritikSeviyedeMi => MevcutAdet <= KritikStokSeviyesi;

        public decimal? BirimFiyat { get; set; }

        [MaxLength(100)]
        public string? Marka { get; set; }

        [MaxLength(100)]
        public string? Model { get; set; }

        [MaxLength(100)]
        public string? SeriNo { get; set; }

        public string? QrKodUrl { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public ICollection<StokHareket> Hareketler { get; set; } = new List<StokHareket>();
        public ICollection<ZimmetKaydi> ZimmetKayitlari { get; set; } = new List<ZimmetKaydi>();
    }
}
