using Microsoft.EntityFrameworkCore;
using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context) => _context = context;

        public async Task<DashboardOzet> GetOzetAsync()
        {
            var bugun = DateTime.Now.Date;
            var buAy = DateTime.Now.Month;
            var buYil = DateTime.Now.Year;

            var ozet = new DashboardOzet
            {
                ToplamPersonel = await _context.Personeller.CountAsync(p => p.AktifMi),
                BekleyenIzinTalep = await _context.IzinTalepler.CountAsync(i => i.Durum == IzinDurumu.Beklemede),
                KritikStokSayisi = await _context.StokKalemler.CountAsync(s => s.AktifMi && s.MevcutAdet <= s.KritikStokSeviyesi),
                BugunIzindeki = await _context.IzinTalepler.CountAsync(i =>
                    i.Durum == IzinDurumu.Onaylandi &&
                    i.BaslangicTarihi.Date <= bugun && i.BitisTarihi.Date >= bugun),
                BuAyMasrafToplam = await _context.MasrafKayitlari
                    .Where(m => m.MasrafTarihi.Month == buAy && m.MasrafTarihi.Year == buYil)
                    .SumAsync(m => m.Tutar),
                GecenAyMasrafToplam = await _context.MasrafKayitlari
                    .Where(m => m.MasrafTarihi.Month == (buAy == 1 ? 12 : buAy - 1) &&
                                m.MasrafTarihi.Year == (buAy == 1 ? buYil - 1 : buYil))
                    .SumAsync(m => m.Tutar)
            };

            // Bildirimler
            await BildirimEkleAsync(ozet, bugun);

            // Son 6 ay masraf trendi
            for (int i = 5; i >= 0; i--)
            {
                var tarih = DateTime.Now.AddMonths(-i);
                var toplam = await _context.MasrafKayitlari
                    .Where(m => m.MasrafTarihi.Month == tarih.Month && m.MasrafTarihi.Year == tarih.Year)
                    .SumAsync(m => m.Tutar);
                ozet.AylikMasrafTrend[$"{tarih:MMM}"] = toplam;
            }

            // Bu ay kategori bazlı masraf
            var kategoriMasraf = await _context.MasrafKayitlari
                .Where(m => m.MasrafTarihi.Month == buAy && m.MasrafTarihi.Year == buYil)
                .GroupBy(m => m.Kategori)
                .Select(g => new { Kategori = g.Key.ToString(), Toplam = g.Sum(m => m.Tutar) })
                .ToListAsync();
            ozet.KategoriBazliMasraf = kategoriMasraf.ToDictionary(x => x.Kategori, x => x.Toplam);

            return ozet;
        }

        private async Task BildirimEkleAsync(DashboardOzet ozet, DateTime bugun)
        {
            // Bekleyen izin talepleri
            if (ozet.BekleyenIzinTalep > 0)
                ozet.Bildirimler.Add(new BildirimItem
                {
                    Tip = "izin",
                    Mesaj = $"{ozet.BekleyenIzinTalep} bekleyen izin talebi var",
                    Icon = "bi-calendar-check",
                    Renk = "warning",
                    Url = "/Izin"
                });

            // Kritik stok
            if (ozet.KritikStokSayisi > 0)
                ozet.Bildirimler.Add(new BildirimItem
                {
                    Tip = "stok",
                    Mesaj = $"{ozet.KritikStokSayisi} ürün kritik stok seviyesinde",
                    Icon = "bi-box-seam",
                    Renk = "danger",
                    Url = "/Stok?filtre=kritik"
                });

            // Doğum günü yaklaşanlar (7 gün içinde)
            var dogumGunuKisileri = await _context.Personeller
                .Where(p => p.AktifMi && p.DogumTarihi.HasValue)
                .ToListAsync();

            foreach (var p in dogumGunuKisileri)
            {
                var dogum = p.DogumTarihi!.Value;
                var buYilDogum = new DateTime(bugun.Year, dogum.Month, dogum.Day);
                if (buYilDogum < bugun) buYilDogum = buYilDogum.AddYears(1);
                var fark = (buYilDogum - bugun).TotalDays;
                if (fark <= 7)
                {
                    var mesaj = fark == 0
                        ? $"🎂 Bugün {p.AdSoyad}'ın doğum günü!"
                        : $"🎂 {p.AdSoyad}'ın doğum günü {(int)fark} gün sonra";
                    ozet.Bildirimler.Add(new BildirimItem
                    {
                        Tip = "dogumgunu",
                        Mesaj = mesaj,
                        Icon = "bi-gift",
                        Renk = "info",
                        Url = $"/Personel/Detay/{p.Id}"
                    });
                }
            }

            // Deneme süresi bitecekler (7 gün içinde)
            var denemeSurecindekiler = await _context.Personeller
                .Where(p => p.AktifMi && p.DenemeSurecindeMi && p.DenemeSuresiBitis.HasValue &&
                            p.DenemeSuresiBitis.Value <= bugun.AddDays(7) &&
                            p.DenemeSuresiBitis.Value >= bugun)
                .ToListAsync();

            foreach (var p in denemeSurecindekiler)
            {
                var fark = (p.DenemeSuresiBitis!.Value - bugun).TotalDays;
                ozet.Bildirimler.Add(new BildirimItem
                {
                    Tip = "deneme",
                    Mesaj = $"⏰ {p.AdSoyad}'ın deneme süresi {(int)fark} gün içinde bitiyor",
                    Icon = "bi-clock-history",
                    Renk = "warning",
                    Url = $"/Personel/Detay/{p.Id}"
                });
            }
        }
    }
}
