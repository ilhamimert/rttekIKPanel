using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;
using ArttekIKPanel.Models.ViewModels;
using ArttekIKPanel.Services;

namespace ArttekIKPanel.Controllers
{
    [Authorize(Roles = "Admin,Muhasebe")]
    public class MaasController : Controller
    {
        private readonly IMaasService _maasService;
        private readonly IPersonelService _personelService;
        private readonly IBankaOdemeService _bankaService;

        public MaasController(IMaasService maasService, IPersonelService personelService, IBankaOdemeService bankaService)
        {
            _maasService = maasService;
            _personelService = personelService;
            _bankaService = bankaService;
        }

        // GET: /Maas?ay=3&yil=2026&kapsam=Maas
        public async Task<IActionResult> Index(int? ay, int? yil, OdemeKapsami kapsam = OdemeKapsami.Maas)
        {
            ay  ??= DateTime.Now.Month;
            yil ??= DateTime.Now.Year;

            var odemeler = await _maasService.GetListeAsync(ay.Value, yil.Value, kapsam);

            var vm = new MaasListeVM
            {
                Ay      = ay.Value,
                Yil     = yil.Value,
                Kapsam  = kapsam,
                Odemeler = odemeler.Select(o => new MaasOdemeVM
                {
                    Id               = o.Id,
                    PersonelId       = o.PersonelId,
                    PersonelAdSoyad  = o.Personel.AdSoyad,
                    IBAN             = o.IBAN,
                    BankaAdi         = o.BankaAdi?.ToString(),
                    BrutMaas         = o.BrutMaas,
                    NetMaas          = o.NetMaas,
                    Kesintiler       = o.Kesintiler,
                    OdemeKapsami     = o.OdemeKapsami,
                    Durum            = o.Durum,
                    OdemeReferansNo  = o.OdemeReferansNo,
                    OdemeTarihi      = o.OdemeTarihi,
                    Ay               = o.Ay,
                    Yil              = o.Yil
                }).ToList()
            };

            ViewBag.Ay  = ay.Value;
            ViewBag.Yil = yil.Value;
            return View(vm);
        }

        // POST: /Maas/AylikListeOlustur
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AylikListeOlustur(int ay, int yil)
        {
            var adet = await _maasService.AylikListeOlusturAsync(ay, yil);
            TempData["Success"] = adet > 0
                ? $"{adet} personel için maaş listesi oluşturuldu."
                : "Tüm personeller zaten listede mevcut.";
            return RedirectToAction(nameof(Index), new { ay, yil });
        }

        // POST: /Maas/MasrafListesiOlustur
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MasrafListesiOlustur(int ay, int yil)
        {
            var adet = await _maasService.MasrafOdemeListesiOlusturAsync(ay, yil);
            TempData["Success"] = adet > 0
                ? $"{adet} personel için masraf geri ödeme listesi oluşturuldu."
                : "Bu dönem için masraf geri ödeme kaydı bulunamadı.";
            return RedirectToAction(nameof(Index), new { ay, yil, kapsam = OdemeKapsami.MasrafGeriBodeme });
        }

        // GET: /Maas/Ekle
        public async Task<IActionResult> Ekle()
        {
            var personeller = await _personelService.GetAllAsync();
            ViewBag.PersonelList = new SelectList(personeller, "Id", "AdSoyad");
            return View(new MaasEkleVM());
        }

        // POST: /Maas/Ekle
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(MaasEkleVM vm)
        {
            if (!ModelState.IsValid)
            {
                var personeller = await _personelService.GetAllAsync();
                ViewBag.PersonelList = new SelectList(personeller, "Id", "AdSoyad");
                return View(vm);
            }

            await _maasService.CreateAsync(new MaasOdeme
            {
                PersonelId   = vm.PersonelId,
                Ay           = vm.Ay,
                Yil          = vm.Yil,
                BrutMaas     = vm.BrutMaas,
                NetMaas      = vm.NetMaas,
                Kesintiler   = vm.BrutMaas - vm.NetMaas,
                OdemeKapsami = vm.OdemeKapsami,
                Notlar       = vm.Notlar,
                Durum        = MaasOdemeDurumu.Bekliyor
            });

            TempData["Success"] = "Ödeme kaydı eklendi.";
            return RedirectToAction(nameof(Index), new { ay = vm.Ay, yil = vm.Yil });
        }

        // POST: /Maas/DurumGuncelle
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, MaasOdemeDurumu durum, string? referansNo, int ay, int yil)
        {
            await _maasService.UpdateDurumAsync(id, durum, referansNo);
            TempData["Success"] = "Ödeme durumu güncellendi.";
            return RedirectToAction(nameof(Index), new { ay, yil });
        }

        // POST: /Maas/Sil
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id, int ay, int yil)
        {
            await _maasService.DeleteAsync(id);
            TempData["Success"] = "Ödeme kaydı silindi.";
            return RedirectToAction(nameof(Index), new { ay, yil });
        }

        // POST: /Maas/OdemeDosyasiIndir
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> OdemeDosyasiIndir(OdemeDosyasiVM vm)
        {
            var odemeler = await _maasService.GetListeAsync(vm.Ay, vm.Yil, vm.Kapsam);

            // Seçili ID varsa sadece onları al, yoksa tüm bekleyenleri
            var filtreli = vm.SeciliIds.Any()
                ? odemeler.Where(o => vm.SeciliIds.Contains(o.Id)).ToList()
                : odemeler.Where(o => o.Durum == MaasOdemeDurumu.Bekliyor).ToList();

            if (!filtreli.Any())
            {
                TempData["Error"] = "İndirilecek ödeme bulunamadı.";
                return RedirectToAction(nameof(Index), new { ay = vm.Ay, yil = vm.Yil });
            }

            var kalemler = filtreli.Select(o => new OdemeKalemi(
                o.HesapSahibiAdi ?? o.Personel.AdSoyad,
                o.IBAN ?? "",
                o.NetMaas,
                $"{o.OdemeKapsami} {new DateTime(o.Yil, o.Ay, 1):MMMM yyyy}"
            ));

            var (bytes, dosyaAdi, contentType) = _bankaService.OdemeListesiOlustur(kalemler, vm.BankaAdi, vm.Ay, vm.Yil);
            return File(bytes, contentType, dosyaAdi);
        }
    }
}
