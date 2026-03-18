namespace ArttekIKPanel.Models.Entities
{
    public class IzinBakiye
    {
        public int Id { get; set; }

        public int PersonelId { get; set; }
        public Personel Personel { get; set; } = null!;

        public int Yil { get; set; }

        public decimal ToplamHak { get; set; } = 20;

        public decimal KullanilanGun { get; set; } = 0;

        public decimal KalanGun => ToplamHak - KullanilanGun;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellenmeTarihi { get; set; }
    }
}
