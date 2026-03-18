using Microsoft.EntityFrameworkCore;
using QRCoder;
using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public class StokService : IStokService
    {
        private readonly AppDbContext _context;
        private readonly IAuditService _audit;
        private readonly IWebHostEnvironment _env;

        public StokService(AppDbContext context, IAuditService audit, IWebHostEnvironment env)
        {
            _context = context;
            _audit = audit;
            _env = env;
        }

        public async Task<List<StokKalem>> GetAllAsync(bool sadecaAktif = true)
        {
            var query = _context.StokKalemler.AsQueryable();
            if (sadecaAktif) query = query.Where(s => s.AktifMi);
            return await query.OrderBy(s => s.Ad).ToListAsync();
        }

        public async Task<StokKalem?> GetByIdAsync(int id)
            => await _context.StokKalemler
                .Include(s => s.Hareketler)
                .Include(s => s.ZimmetKayitlari).ThenInclude(z => z.Personel)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<StokKalem> CreateAsync(StokKalem kalem)
        {
            kalem.OlusturmaTarihi = DateTime.Now;
            _context.StokKalemler.Add(kalem);
            await _context.SaveChangesAsync();
            await _audit.LogAsync("StokKalemler", kalem.Id, IslemTuru.Ekleme, $"{kalem.Ad} stok kalemi eklendi.");
            return kalem;
        }

        public async Task UpdateAsync(StokKalem kalem)
        {
            _context.StokKalemler.Update(kalem);
            await _context.SaveChangesAsync();
            await _audit.LogAsync("StokKalemler", kalem.Id, IslemTuru.Guncelleme, $"{kalem.Ad} güncellendi.");
        }

        public async Task DeleteAsync(int id)
        {
            var kalem = await _context.StokKalemler.FindAsync(id);
            if (kalem != null)
            {
                kalem.AktifMi = false;
                await _context.SaveChangesAsync();
                await _audit.LogAsync("StokKalemler", id, IslemTuru.Silme, $"{kalem.Ad} pasife alındı.");
            }
        }

        public async Task StokGirisAsync(int kalemId, int adet, string? aciklama, string kullaniciId)
        {
            var kalem = await _context.StokKalemler.FindAsync(kalemId);
            if (kalem == null) return;
            kalem.MevcutAdet += adet;
            _context.StokHareketler.Add(new StokHareket
            {
                StokKalemId = kalemId,
                GirisMi = true,
                Adet = adet,
                Aciklama = aciklama,
                IslemYapanKullaniciId = kullaniciId,
                IslemTarihi = DateTime.Now
            });
            await _context.SaveChangesAsync();
            await _audit.LogAsync("StokHareketler", kalemId, IslemTuru.Giris, $"{kalem.Ad}: +{adet} adet giriş.");
        }

        public async Task StokCikisAsync(int kalemId, int adet, string? aciklama, string kullaniciId)
        {
            var kalem = await _context.StokKalemler.FindAsync(kalemId);
            if (kalem == null || kalem.MevcutAdet < adet) return;
            kalem.MevcutAdet -= adet;
            _context.StokHareketler.Add(new StokHareket
            {
                StokKalemId = kalemId,
                GirisMi = false,
                Adet = adet,
                Aciklama = aciklama,
                IslemYapanKullaniciId = kullaniciId,
                IslemTarihi = DateTime.Now
            });
            await _context.SaveChangesAsync();
            await _audit.LogAsync("StokHareketler", kalemId, IslemTuru.Cikis, $"{kalem.Ad}: -{adet} adet çıkış.");
        }

        public async Task<List<StokKalem>> GetKritikStoklarAsync()
            => await _context.StokKalemler
                .Where(s => s.AktifMi && s.MevcutAdet <= s.KritikStokSeviyesi)
                .OrderBy(s => s.MevcutAdet)
                .ToListAsync();

        public async Task<ZimmetKaydi> ZimmetEtAsync(int stokId, int personelId, string olusturanId, string? notlar = null)
        {
            var kalem = await _context.StokKalemler.FindAsync(stokId)
                ?? throw new Exception("Stok kalemi bulunamadı.");
            if (kalem.MevcutAdet < 1) throw new Exception("Stokta yeterli ürün yok.");

            kalem.MevcutAdet--;
            var zimmet = new ZimmetKaydi
            {
                PersonelId = personelId,
                StokKalemId = stokId,
                Adet = 1,
                TeslimTarihi = DateTime.Now,
                OlusturanKullaniciId = olusturanId,
                Notlar = notlar
            };
            _context.ZimmetKayitlari.Add(zimmet);
            await _context.SaveChangesAsync();
            await _audit.LogAsync("ZimmetKayitlari", zimmet.Id, IslemTuru.Ekleme,
                $"{kalem.Ad} zimmet edildi. Personel ID: {personelId}");
            return zimmet;
        }

        public async Task ZimmetIadeAsync(int zimmetId)
        {
            var zimmet = await _context.ZimmetKayitlari
                .Include(z => z.StokKalem)
                .FirstOrDefaultAsync(z => z.Id == zimmetId);
            if (zimmet == null) return;

            zimmet.IadeTarihi = DateTime.Now;
            zimmet.StokKalem.MevcutAdet += zimmet.Adet;
            await _context.SaveChangesAsync();
            await _audit.LogAsync("ZimmetKayitlari", zimmetId, IslemTuru.Guncelleme,
                $"{zimmet.StokKalem.Ad} iade edildi.");
        }

        public async Task<List<ZimmetKaydi>> GetPersonelZimmetleriAsync(int personelId)
            => await _context.ZimmetKayitlari
                .Include(z => z.StokKalem)
                .Where(z => z.PersonelId == personelId && z.IadeTarihi == null)
                .ToListAsync();

        public async Task<string> QrKodOlusturAsync(int stokId)
        {
            var kalem = await _context.StokKalemler.FindAsync(stokId);
            if (kalem == null) return string.Empty;

            var qrData = $"ARTTEK-STOK|ID:{stokId}|AD:{kalem.Ad}|SERI:{kalem.SeriNo ?? "N/A"}";
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            var bytes = qrCode.GetGraphic(10);

            var qrPath = Path.Combine(_env.WebRootPath, "uploads", "qr");
            Directory.CreateDirectory(qrPath);
            var dosyaAdi = $"stok_{stokId}.png";
            await File.WriteAllBytesAsync(Path.Combine(qrPath, dosyaAdi), bytes);

            var url = $"/uploads/qr/{dosyaAdi}";
            kalem.QrKodUrl = url;
            await _context.SaveChangesAsync();
            return url;
        }
    }
}
