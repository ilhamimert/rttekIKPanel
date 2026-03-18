using ExcelDataReader;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;
using ArttekIKPanel.Models.ViewModels;
using ArttekIKPanel.Services;

namespace ArttekIKPanel.Controllers
{
    [Authorize(Roles = "Admin,Muhasebe")]
    public class BankaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IGarantiImportService _importService;
        private readonly IPersonelService _personelService;

        public BankaController(AppDbContext context, IGarantiImportService importService, IPersonelService personelService)
        {
            _context = context;
            _importService = importService;
            _personelService = personelService;
        }

        // GET: /Banka
        public async Task<IActionResult> Index()
        {
            var hesaplar = await _context.BankaHesaplar
                .Where(h => h.AktifMi)
                .Include(h => h.Hareketler)
                .ToListAsync();

            var vm = new BankaHesapListeVM
            {
                Hesaplar = hesaplar.Select(h => new BankaHesapVM
                {
                    Id                 = h.Id,
                    HesapAdi           = h.HesapAdi,
                    IBAN               = h.IBAN,
                    BankaAdi           = h.BankaAdi,
                    ToplamHareket      = h.Hareketler.Count,
                    EslenmemisHareket  = h.Hareketler.Count(x => x.EslestirmeDurumu == EslestirmeDurumu.Eslenmedi),
                    SonBakiye          = h.Hareketler.OrderByDescending(x => x.IslemTarihi).FirstOrDefault()?.Bakiye ?? 0,
                    SonIslemTarihi     = h.Hareketler.OrderByDescending(x => x.IslemTarihi).FirstOrDefault()?.IslemTarihi
                }).ToList()
            };

            return View(vm);
        }

        // GET: /Banka/HesapEkle
        public IActionResult HesapEkle() => View(new BankaHesapFormVM());

        // POST: /Banka/HesapEkle
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> HesapEkle(BankaHesapFormVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            _context.BankaHesaplar.Add(new BankaHesap
            {
                HesapAdi = vm.HesapAdi,
                IBAN     = vm.IBAN,
                HesapNo  = vm.HesapNo,
                BankaAdi = vm.BankaAdi
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Banka hesabı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Banka/Hareketler/5
        public async Task<IActionResult> Hareketler(int id,
            string? ara, EslestirmeDurumu? durum, HareketTuru? tur,
            DateTime? baslangic, DateTime? bitis)
        {
            var hesap = await _context.BankaHesaplar.FindAsync(id);
            if (hesap == null) return NotFound();

            var query = _context.BankaHareketler
                .Include(h => h.Personel)
                .Where(h => h.BankaHesapId == id)
                .AsQueryable();

            if (!string.IsNullOrEmpty(ara))
                query = query.Where(h => h.Aciklama.Contains(ara));
            if (durum.HasValue)
                query = query.Where(h => h.EslestirmeDurumu == durum.Value);
            if (tur.HasValue)
                query = query.Where(h => h.HareketTuru == tur.Value);
            if (baslangic.HasValue)
                query = query.Where(h => h.IslemTarihi >= baslangic.Value);
            if (bitis.HasValue)
                query = query.Where(h => h.IslemTarihi <= bitis.Value);

            var hareketler = await query
                .OrderByDescending(h => h.IslemTarihi)
                .ToListAsync();

            var vm = new BankaHareketListeVM
            {
                HesapId        = id,
                HesapAdi       = hesap.HesapAdi,
                BankaAdi       = hesap.BankaAdi,
                AramaMetni     = ara,
                FiltreDurum    = durum,
                FiltreHareketTuru = tur,
                BaslangicTarihi = baslangic,
                BitisTarihi    = bitis,
                Hareketler     = hareketler.Select(h => new BankaHareketVM
                {
                    Id                 = h.Id,
                    IslemTarihi        = h.IslemTarihi,
                    Aciklama           = h.Aciklama,
                    Tutar              = h.Tutar,
                    HareketTuru        = h.HareketTuru,
                    Bakiye             = h.Bakiye,
                    EslestirmeDurumu   = h.EslestirmeDurumu,
                    PersonelId         = h.PersonelId,
                    PersonelAdSoyad    = h.Personel?.AdSoyad,
                    Notlar             = h.Notlar
                }).ToList()
            };

            var personeller = await _personelService.GetAllAsync();
            ViewBag.PersonelJson = System.Text.Json.JsonSerializer.Serialize(
                personeller.Select(p => new { id = p.Id, ad = p.AdSoyad }));

            return View(vm);
        }

        // POST: /Banka/ExcelYukle
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcelYukle(ExcelYukleVM vm)
        {
            if (vm.DosyaFile == null || vm.DosyaFile.Length == 0)
            {
                TempData["Error"] = "Lütfen bir Excel dosyası seçin.";
                return RedirectToAction(nameof(Hareketler), new { id = vm.HesapId });
            }

            var uzanti = Path.GetExtension(vm.DosyaFile.FileName).ToLowerInvariant();
            if (uzanti != ".xlsx" && uzanti != ".xls")
            {
                TempData["Error"] = "Sadece .xlsx veya .xls dosyası yükleyebilirsiniz.";
                return RedirectToAction(nameof(Hareketler), new { id = vm.HesapId });
            }

            using var stream = vm.DosyaFile.OpenReadStream();
            var sonuc = await _importService.ExcelImportAsync(stream, vm.HesapId);

            if (sonuc.Hatalar.Any())
                TempData["Error"] = string.Join(" | ", sonuc.Hatalar);
            else
                TempData["Success"] = $"{sonuc.YeniKayit} yeni işlem yüklendi. " +
                    $"{sonuc.OtomatikEslenen} tanesi otomatik eşleştirildi. " +
                    $"{sonuc.AtlananDuplicate} tekrar atlandı.";

            return RedirectToAction(nameof(Hareketler), new { id = vm.HesapId });
        }

        // POST: /Banka/OtomatikEslestir
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> OtomatikEslestir(int hesapId)
        {
            var adet = await _importService.OtomatikEslestirAsync(hesapId);
            TempData["Success"] = $"{adet} hareket otomatik olarak eşleştirildi.";
            return RedirectToAction(nameof(Hareketler), new { id = hesapId });
        }

        // POST: /Banka/ManuelEslestir
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ManuelEslestir(ManuelEslestirVM vm)
        {
            var hareket = await _context.BankaHareketler.FindAsync(vm.HareketId);
            if (hareket == null) return NotFound();

            hareket.EslestirmeDurumu = vm.EslestirmeDurumu;
            hareket.PersonelId       = vm.PersonelId;
            hareket.Notlar           = vm.Notlar;
            await _context.SaveChangesAsync();

            return Ok();
        }

        // POST: /Banka/Tani
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Tani(IFormFile? dosya)
        {
            if (dosya == null) return Content("Dosya seçilmedi.");

            using var ms = new MemoryStream();
            await dosya.CopyToAsync(ms);
            var bytes = ms.ToArray();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Dosya Adı  : {dosya.FileName}");
            sb.AppendLine($"Boyut      : {bytes.Length} byte");

            try
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                using var stream = new MemoryStream(bytes);
                using var reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream, new ExcelDataReader.ExcelReaderConfiguration
                {
                    FallbackEncoding = System.Text.Encoding.GetEncoding("windows-1254")
                });

                var dataSet = reader.AsDataSet(new ExcelDataReader.ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataReader.ExcelDataTableConfiguration { UseHeaderRow = false }
                });

                sb.AppendLine($"Sayfa Sayısı: {dataSet.Tables.Count}");

                foreach (System.Data.DataTable tablo in dataSet.Tables)
                {
                    sb.AppendLine($"\n=== Sayfa: '{tablo.TableName}' — {tablo.Rows.Count} satır, {tablo.Columns.Count} sütun ===");
                    // İlk 10 satırı göster
                    for (int i = 0; i < Math.Min(tablo.Rows.Count, 20); i++)
                    {
                        var hucreler = tablo.Columns.Cast<System.Data.DataColumn>()
                            .Select(c => $"[{tablo.Rows[i][c]?.ToString()?.Trim()}]");
                        sb.AppendLine($"Satır {i,2}: {string.Join(" | ", hucreler)}");
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"ExcelDataReader hatası: {ex.Message}");
            }

            var html = $"<html><head><meta charset='utf-8'><title>Tanı</title>" +
                       $"<style>body{{font-family:monospace;font-size:13px;padding:20px;white-space:pre}}</style></head>" +
                       $"<body>{System.Web.HttpUtility.HtmlEncode(sb.ToString())}</body></html>";
            return Content(html, "text/html; charset=utf-8");
        }

        // POST: /Banka/TumunuSil
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> TumunuSil(int hesapId)
        {
            var hareketler = _context.BankaHareketler.Where(h => h.BankaHesapId == hesapId);
            _context.BankaHareketler.RemoveRange(hareketler);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Tüm hareketler silindi.";
            return RedirectToAction(nameof(Hareketler), new { id = hesapId });
        }

        // POST: /Banka/HareketiSil
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> HareketiSil(int id, int hesapId)
        {
            var hareket = await _context.BankaHareketler.FindAsync(id);
            if (hareket != null)
            {
                _context.BankaHareketler.Remove(hareket);
                await _context.SaveChangesAsync();
                TempData["Success"] = "İşlem silindi.";
            }
            return RedirectToAction(nameof(Hareketler), new { id = hesapId });
        }
    }
}
