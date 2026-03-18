using Microsoft.EntityFrameworkCore;
using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public class PersonelService : IPersonelService
    {
        private readonly AppDbContext _context;
        private readonly IAuditService _audit;

        public PersonelService(AppDbContext context, IAuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        public async Task<List<Personel>> GetAllAsync(bool sadecaAktif = true)
        {
            var query = _context.Personeller.AsQueryable();
            if (sadecaAktif) query = query.Where(p => p.AktifMi);
            return await query.OrderBy(p => p.Ad).ThenBy(p => p.Soyad).ToListAsync();
        }

        public async Task<Personel?> GetByIdAsync(int id)
            => await _context.Personeller
                .Include(p => p.IzinTalepler)
                .Include(p => p.ZimmetKayitlari).ThenInclude(z => z.StokKalem)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<Personel> CreateAsync(Personel personel)
        {
            personel.OlusturmaTarihi = DateTime.Now;
            _context.Personeller.Add(personel);
            await _context.SaveChangesAsync();

            // İlk yıl için izin bakiyesi oluştur (1 yıldan sonra)
            await _audit.LogAsync("Personeller", personel.Id, IslemTuru.Ekleme,
                $"{personel.AdSoyad} personel olarak eklendi.");
            return personel;
        }

        public async Task UpdateAsync(Personel personel)
        {
            personel.OlusturmaTarihi = _context.Personeller.AsNoTracking()
                .FirstOrDefault(p => p.Id == personel.Id)?.OlusturmaTarihi ?? DateTime.Now;
            _context.Personeller.Update(personel);
            await _context.SaveChangesAsync();
            await _audit.LogAsync("Personeller", personel.Id, IslemTuru.Guncelleme,
                $"{personel.AdSoyad} bilgileri güncellendi.");
        }

        public async Task DeleteAsync(int id)
        {
            var personel = await _context.Personeller.FindAsync(id);
            if (personel != null)
            {
                personel.AktifMi = false;
                personel.IseCikisTarihi = DateTime.Now;
                await _context.SaveChangesAsync();
                await _audit.LogAsync("Personeller", id, IslemTuru.Silme,
                    $"{personel.AdSoyad} pasife alındı.");
            }
        }

        public async Task<List<Personel>> GetDogumGunuYaklasanlarAsync(int gunSayisi = 7)
        {
            var bugun = DateTime.Now;
            var liste = await _context.Personeller
                .Where(p => p.AktifMi && p.DogumTarihi.HasValue)
                .ToListAsync();

            return liste.Where(p =>
            {
                var dogum = p.DogumTarihi!.Value;
                var buYilDogum = new DateTime(bugun.Year, dogum.Month, dogum.Day);
                if (buYilDogum < bugun)
                    buYilDogum = buYilDogum.AddYears(1);
                return (buYilDogum - bugun).TotalDays <= gunSayisi;
            }).ToList();
        }

        public async Task<List<Personel>> GetDenemeSuresiBiteceklerAsync(int gunSayisi = 7)
        {
            var sinir = DateTime.Now.AddDays(gunSayisi);
            return await _context.Personeller
                .Where(p => p.AktifMi && p.DenemeSurecindeMi &&
                            p.DenemeSuresiBitis.HasValue &&
                            p.DenemeSuresiBitis.Value <= sinir &&
                            p.DenemeSuresiBitis.Value >= DateTime.Now)
                .ToListAsync();
        }

        public async Task<List<Personel>> GetIzindekilerAsync()
        {
            var bugun = DateTime.Now.Date;
            return await _context.Personeller
                .Where(p => p.AktifMi && p.IzinTalepler.Any(i =>
                    i.Durum == Models.Enums.IzinDurumu.Onaylandi &&
                    i.BaslangicTarihi.Date <= bugun &&
                    i.BitisTarihi.Date >= bugun))
                .ToListAsync();
        }
    }
}
