using System.ComponentModel.DataAnnotations;

namespace ArttekIKPanel.Models.Entities
{
    public class StokHareket
    {
        public int Id { get; set; }

        public int StokKalemId { get; set; }
        public StokKalem StokKalem { get; set; } = null!;

        public bool GirisMi { get; set; }

        public int Adet { get; set; }

        [MaxLength(500)]
        public string? Aciklama { get; set; }

        public string? IslemYapanKullaniciId { get; set; }

        public DateTime IslemTarihi { get; set; } = DateTime.Now;
    }
}
