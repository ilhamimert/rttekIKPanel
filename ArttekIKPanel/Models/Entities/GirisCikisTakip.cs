using System.ComponentModel.DataAnnotations;

namespace ArttekIKPanel.Models.Entities
{
    public class GirisCikisTakip
    {
        public int Id { get; set; }

        public int PersonelId { get; set; }
        public Personel Personel { get; set; } = null!;

        public DateTime Tarih { get; set; }

        public TimeSpan? GirisSaati { get; set; }

        public TimeSpan? CikisSaati { get; set; }

        public double? CalisanSaat => GirisSaati.HasValue && CikisSaati.HasValue
            ? (CikisSaati.Value - GirisSaati.Value).TotalHours
            : null;

        public bool GecGeldiMi { get; set; } = false;

        public bool ErkenCiktiMi { get; set; } = false;

        public double? FazlaMesaiSaat { get; set; }

        [MaxLength(500)]
        public string? Notlar { get; set; }

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}
