using System.ComponentModel.DataAnnotations;

namespace ArttekIKPanel.Models.Entities
{
    public class ZimmetKaydi
    {
        public int Id { get; set; }

        public int PersonelId { get; set; }
        public Personel Personel { get; set; } = null!;

        public int StokKalemId { get; set; }
        public StokKalem StokKalem { get; set; } = null!;

        public int Adet { get; set; } = 1;

        public DateTime TeslimTarihi { get; set; } = DateTime.Now;

        public DateTime? IadeTarihi { get; set; }

        public bool AktifMi => IadeTarihi == null;

        [MaxLength(500)]
        public string? Notlar { get; set; }

        public string? OlusturanKullaniciId { get; set; }
    }
}
