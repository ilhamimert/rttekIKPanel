using Microsoft.EntityFrameworkCore;
using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public class MaasService : IMaasService
    {
        private readonly AppDbContext _context;

        public MaasService(AppDbContext context) => _context = context;

        public async Task<List<MaasOdeme>> GetListeAsync(int ay, int yil, OdemeKapsami? kapsam = null)
        {
            var query = _context.MaasOdemeler
                .Include(m => m.Personel)
                .Where(m => m.Ay == ay && m.Yil == yil);

            if (kapsam.HasValue)
                query = query.Where(m => m.OdemeKapsami == kapsam.Value);

            return await query.OrderBy(m => m.Personel.Ad).ThenBy(m => m.Personel.Soyad).ToListAsync();
        }

        public async Task<MaasOdeme?> GetByIdAsync(int id)
            => await _context.MaasOdemeler.Include(m => m.Personel).FirstOrDefaultAsync(m => m.Id == id);

        public async Task<MaasOdeme> CreateAsync(MaasOdeme odeme)
        {
            odeme.OlusturmaTarihi = DateTime.Now;
            _context.MaasOdemeler.Add(odeme);
            await _context.SaveChangesAsync();
            return odeme;
        }

        public async Task UpdateDurumAsync(int id, MaasOdemeDurumu durum, string? referansNo = null)
        {
            var odeme = await _context.MaasOdemeler.FindAsync(id);
            if (odeme == null) return;

            odeme.Durum = durum;
            if (durum == MaasOdemeDurumu.Odendi)
                odeme.OdemeTarihi = DateTime.Now;
            if (!string.IsNullOrEmpty(referansNo))
                odeme.OdemeReferansNo = referansNo;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var odeme = await _context.MaasOdemeler.FindAsync(id);
            if (odeme != null)
            {
                _context.MaasOdemeler.Remove(odeme);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> AylikListeOlusturAsync(int ay, int yil)
        {
            // Zaten oluşturulmuş kayıtları atla
            var mevcutlar = await _context.MaasOdemeler
                .Where(m => m.Ay == ay && m.Yil == yil && m.OdemeKapsami == OdemeKapsami.Maas)
                .Select(m => m.PersonelId)
                .ToListAsync();

            var personeller = await _context.Personeller
                .Where(p => p.AktifMi && !mevcutlar.Contains(p.Id) && p.NetMaas > 0)
                .ToListAsync();

            foreach (var p in personeller)
            {
                _context.MaasOdemeler.Add(new MaasOdeme
                {
                    PersonelId = p.Id,
                    Ay = ay,
                    Yil = yil,
                    BrutMaas = p.BrutMaas,
                    NetMaas = p.NetMaas,
                    Kesintiler = p.BrutMaas - p.NetMaas,
                    OdemeKapsami = OdemeKapsami.Maas,
                    Durum = MaasOdemeDurumu.Bekliyor,
                    IBAN = p.IBAN,
                    HesapSahibiAdi = p.HesapSahibiAdi ?? p.AdSoyad,
                    BankaAdi = p.BankaAdi,
                    OlusturmaTarihi = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return personeller.Count;
        }

        public async Task<int> MasrafOdemeListesiOlusturAsync(int ay, int yil)
        {
            // Zaten oluşturulmuş masraf geri ödemelerini atla
            var mevcutlar = await _context.MaasOdemeler
                .Where(m => m.Ay == ay && m.Yil == yil && m.OdemeKapsami == OdemeKapsami.MasrafGeriBodeme)
                .Select(m => m.PersonelId)
                .ToListAsync();

            // Onaylı masrafları kişi bazlı topla
            var masraflar = await _context.MasrafKayitlari
                .Include(m => m.Personel)
                .Where(m => m.MasrafTarihi.Month == ay &&
                            m.MasrafTarihi.Year == yil &&
                            !mevcutlar.Contains(m.PersonelId))
                .GroupBy(m => m.PersonelId)
                .Select(g => new
                {
                    PersonelId = g.Key,
                    Toplam = g.Sum(m => m.Tutar)
                })
                .ToListAsync();

            var personelIds = masraflar.Select(m => m.PersonelId).ToList();
            var personeller = await _context.Personeller
                .Where(p => personelIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            foreach (var m in masraflar)
            {
                if (!personeller.TryGetValue(m.PersonelId, out var p)) continue;
                _context.MaasOdemeler.Add(new MaasOdeme
                {
                    PersonelId = m.PersonelId,
                    Ay = ay,
                    Yil = yil,
                    BrutMaas = m.Toplam,
                    NetMaas = m.Toplam,
                    Kesintiler = 0,
                    OdemeKapsami = OdemeKapsami.MasrafGeriBodeme,
                    Durum = MaasOdemeDurumu.Bekliyor,
                    IBAN = p.IBAN,
                    HesapSahibiAdi = p.HesapSahibiAdi ?? p.AdSoyad,
                    BankaAdi = p.BankaAdi,
                    OlusturmaTarihi = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return masraflar.Count;
        }
    }
}
