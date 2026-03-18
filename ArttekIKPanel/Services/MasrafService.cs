using Microsoft.EntityFrameworkCore;
using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public class MasrafService : IMasrafService
    {
        private readonly AppDbContext _context;
        private readonly IAuditService _audit;
        private readonly IWebHostEnvironment _env;

        public MasrafService(AppDbContext context, IAuditService audit, IWebHostEnvironment env)
        {
            _context = context;
            _audit = audit;
            _env = env;
        }

        public async Task<List<MasrafKaydi>> GetAllAsync(DateTime? baslangic = null, DateTime? bitis = null)
        {
            var query = _context.MasrafKayitlari.Include(m => m.Personel).AsQueryable();
            if (baslangic.HasValue) query = query.Where(m => m.MasrafTarihi >= baslangic.Value);
            if (bitis.HasValue) query = query.Where(m => m.MasrafTarihi <= bitis.Value);
            return await query.OrderByDescending(m => m.MasrafTarihi).ToListAsync();
        }

        public async Task<List<MasrafKaydi>> GetByPersonelAsync(int personelId)
            => await _context.MasrafKayitlari
                .Where(m => m.PersonelId == personelId)
                .OrderByDescending(m => m.MasrafTarihi)
                .ToListAsync();

        public async Task<MasrafKaydi?> GetByIdAsync(int id)
            => await _context.MasrafKayitlari
                .Include(m => m.Personel)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<MasrafKaydi> CreateAsync(MasrafKaydi kayit, IFormFile? fisGorseli = null)
        {
            if (fisGorseli != null && fisGorseli.Length > 0)
            {
                var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "fis");
                Directory.CreateDirectory(uploadPath);
                var dosyaAdi = $"{Guid.NewGuid()}{Path.GetExtension(fisGorseli.FileName)}";
                var fullPath = Path.Combine(uploadPath, dosyaAdi);
                using var stream = new FileStream(fullPath, FileMode.Create);
                await fisGorseli.CopyToAsync(stream);
                kayit.FisGorselUrl = $"/uploads/fis/{dosyaAdi}";
            }

            kayit.KayitTarihi = DateTime.Now;
            _context.MasrafKayitlari.Add(kayit);
            await _context.SaveChangesAsync();
            await _audit.LogAsync("MasrafKayitlari", kayit.Id, IslemTuru.Ekleme,
                $"{kayit.Tutar:C} tutarında {kayit.Kategori} masrafı eklendi.");
            return kayit;
        }

        public async Task UpdateAsync(MasrafKaydi kayit)
        {
            _context.MasrafKayitlari.Update(kayit);
            await _context.SaveChangesAsync();
            await _audit.LogAsync("MasrafKayitlari", kayit.Id, IslemTuru.Guncelleme, "Masraf kaydı güncellendi.");
        }

        public async Task DeleteAsync(int id)
        {
            var kayit = await _context.MasrafKayitlari.FindAsync(id);
            if (kayit != null)
            {
                _context.MasrafKayitlari.Remove(kayit);
                await _context.SaveChangesAsync();
                await _audit.LogAsync("MasrafKayitlari", id, IslemTuru.Silme, "Masraf kaydı silindi.");
            }
        }

        public async Task<Dictionary<MasrafKategorisi, decimal>> GetKategoriBazliToplam(int? ay = null, int? yil = null)
        {
            var query = _context.MasrafKayitlari.AsQueryable();
            var buAy = ay ?? DateTime.Now.Month;
            var buYil = yil ?? DateTime.Now.Year;
            query = query.Where(m => m.MasrafTarihi.Month == buAy && m.MasrafTarihi.Year == buYil);

            return await query
                .GroupBy(m => m.Kategori)
                .Select(g => new { Kategori = g.Key, Toplam = g.Sum(m => m.Tutar) })
                .ToDictionaryAsync(x => x.Kategori, x => x.Toplam);
        }

        public async Task<decimal> GetAylikToplam(int ay, int yil)
            => await _context.MasrafKayitlari
                .Where(m => m.MasrafTarihi.Month == ay && m.MasrafTarihi.Year == yil)
                .SumAsync(m => m.Tutar);
    }
}
