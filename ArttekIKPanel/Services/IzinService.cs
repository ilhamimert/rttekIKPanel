using Microsoft.EntityFrameworkCore;
using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public class IzinService : IIzinService
    {
        private readonly AppDbContext _context;
        private readonly IAuditService _audit;

        public IzinService(AppDbContext context, IAuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        public async Task<List<IzinTalep>> GetAllAsync()
            => await _context.IzinTalepler
                .Include(i => i.Personel)
                .OrderByDescending(i => i.TalepTarihi)
                .ToListAsync();

        public async Task<List<IzinTalep>> GetByPersonelAsync(int personelId)
            => await _context.IzinTalepler
                .Where(i => i.PersonelId == personelId)
                .OrderByDescending(i => i.TalepTarihi)
                .ToListAsync();

        public async Task<IzinTalep?> GetByIdAsync(int id)
            => await _context.IzinTalepler
                .Include(i => i.Personel)
                .FirstOrDefaultAsync(i => i.Id == id);

        public async Task<IzinTalep> CreateAsync(IzinTalep talep)
        {
            talep.TalepTarihi = DateTime.Now;
            talep.Durum = IzinDurumu.Beklemede;
            _context.IzinTalepler.Add(talep);
            await _context.SaveChangesAsync();
            await _audit.LogAsync("IzinTalepler", talep.Id, IslemTuru.Ekleme,
                $"İzin talebi oluşturuldu. Tür: {talep.IzinTuru}, Süre: {talep.GunSayisi} gün");
            return talep;
        }

        public async Task OnaylaAsync(int id, string onaylayanId, string? not = null)
        {
            var talep = await _context.IzinTalepler.FindAsync(id);
            if (talep == null) return;

            var eskiDurum = talep.Durum.ToString();
            talep.Durum = IzinDurumu.Onaylandi;
            talep.OnaylayanKullaniciId = onaylayanId;
            talep.OnayTarihi = DateTime.Now;
            talep.OnaylayanNot = not;

            // Bakiye düş
            if (talep.IzinTuru == IzinTuru.YillikIzin)
            {
                var bakiye = await GetBakiyeAsync(talep.PersonelId, talep.BaslangicTarihi.Year);
                if (bakiye != null)
                {
                    bakiye.KullanilanGun += talep.GunSayisi;
                    bakiye.GuncellenmeTarihi = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            await _audit.LogAsync("IzinTalepler", id, IslemTuru.Guncelleme,
                "İzin talebi onaylandı.", eskiDurum, IzinDurumu.Onaylandi.ToString(), "Durum");
        }

        public async Task ReddetAsync(int id, string onaylayanId, string not)
        {
            var talep = await _context.IzinTalepler.FindAsync(id);
            if (talep == null) return;

            var eskiDurum = talep.Durum.ToString();
            talep.Durum = IzinDurumu.Reddedildi;
            talep.OnaylayanKullaniciId = onaylayanId;
            talep.OnayTarihi = DateTime.Now;
            talep.OnaylayanNot = not;

            await _context.SaveChangesAsync();
            await _audit.LogAsync("IzinTalepler", id, IslemTuru.Guncelleme,
                "İzin talebi reddedildi.", eskiDurum, IzinDurumu.Reddedildi.ToString(), "Durum");
        }

        public async Task<IzinBakiye?> GetBakiyeAsync(int personelId, int yil)
            => await _context.IzinBakiyeler
                .FirstOrDefaultAsync(b => b.PersonelId == personelId && b.Yil == yil);

        public async Task IzinHakEdisBakiyeOlusturAsync(int personelId, int yil, decimal gunSayisi = 20)
        {
            var mevcut = await GetBakiyeAsync(personelId, yil);
            if (mevcut == null)
            {
                _context.IzinBakiyeler.Add(new IzinBakiye
                {
                    PersonelId = personelId,
                    Yil = yil,
                    ToplamHak = gunSayisi,
                    KullanilanGun = 0,
                    OlusturmaTarihi = DateTime.Now
                });
                await _context.SaveChangesAsync();
                await _audit.LogAsync("IzinBakiyeler", personelId, IslemTuru.Ekleme,
                    $"{yil} yılı için {gunSayisi} günlük izin hakkı tanımlandı.");
            }
        }
    }
}
