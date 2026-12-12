using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.ViewModels;
using ArttekIKPanel.Services;

namespace ArttekIKPanel.Controllers
{
    [Authorize]
    public class MasrafController : Controller
    {
        private readonly IMasrafService _masrafService;
        private readonly IPersonelService _personelService;
        private readonly IPdfService _pdfService;
        private readonly IExcelService _excelService;
        private readonly UserManager<ApplicationUser> _userManager;

        public MasrafController(IMasrafService masrafService, IPersonelService personelService,
            IPdfService pdfService, IExcelService excelService, UserManager<ApplicationUser> userManager)
        {
            _masrafService = masrafService;
            _personelService = personelService;
            _pdfService = pdfService;
            _excelService = excelService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? ay, int? yil)
        {
            var secAy = ay ?? DateTime.Now.Month;
            var secYil = yil ?? DateTime.Now.Year;

            var baslangic = new DateTime(secYil, secAy, 1);
            var bitis = baslangic.AddMonths(1).AddDays(-1);

            var user = await _userManager.GetUserAsync(User);
            List<MasrafKaydi> masraflar;

            if (User.IsInRole("Admin") || User.IsInRole("Muhasebe"))
                masraflar = await _masrafService.GetAllAsync(baslangic, bitis);
            else
                masraflar = user?.PersonelId != null
                    ? (await _masrafService.GetByPersonelAsync(user.PersonelId.Value))
                        .Where(m => m.MasrafTarihi >= baslangic && m.MasrafTarihi <= bitis).ToList()
                    : new List<MasrafKaydi>();

            var kategoriToplam = await _masrafService.GetKategoriBazliToplam(secAy, secYil);
            var gecenAy = await _masrafService.GetAylikToplam(secAy == 1 ? 12 : secAy - 1, secAy == 1 ? secYil - 1 : secYil);

            var vm = new MasrafRaporVM
            {
                Ay = secAy, Yil = secYil,
                ToplamTutar = masraflar.Sum(m => m.Tutar),
                GecenAyToplam = gecenAy,
                KategoriBazli = kategoriToplam.ToDictionary(k => k.Key.ToString(), k => k.Value),
                Masraflar = masraflar.Select(m => new MasrafListeVM
                {
                    Id = m.Id, PersonelAdSoyad = m.Personel?.AdSoyad ?? "-",
                    Kategori = m.Kategori, Tutar = m.Tutar, MasrafTarihi = m.MasrafTarihi,
                    IsletmeAdi = m.IsletmeAdi, OnaylandiMi = m.OnaylandiMi, FisGorselUrl = m.FisGorselUrl
                }).ToList()
            };

            ViewBag.Ay = secAy;
            ViewBag.Yil = secYil;
            return View(vm);
        }

        public async Task<IActionResult> Ekle()
        {
            if (User.IsInRole("Admin") || User.IsInRole("Muhasebe"))
            {
                var personeller = await _personelService.GetAllAsync();
                ViewBag.Personeller = new SelectList(personeller, "Id", "AdSoyad");
            }
            return View(new MasrafFormVM { MasrafTarihi = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(MasrafFormVM vm)
        {
            if (!ArttekIKPanel.Security.YuklemeGuvenligi.Gecerli(vm.FisGorseli))
                ModelState.AddModelError(nameof(vm.FisGorseli), ArttekIKPanel.Security.YuklemeGuvenligi.Aciklama);
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.GetUserAsync(User);
            if (!User.IsInRole("Admin") && !User.IsInRole("Muhasebe"))
                vm.PersonelId = user?.PersonelId ?? 0;

            var kayit = new MasrafKaydi
            {
                PersonelId = vm.PersonelId, Kategori = vm.Kategori, Tutar = vm.Tutar,
                MasrafTarihi = vm.MasrafTarihi, IsletmeAdi = vm.IsletmeAdi,
                Aciklama = vm.Aciklama, OdemeTuru = vm.OdemeTuru
            };

            await _masrafService.CreateAsync(kayit, vm.FisGorseli);
            TempData["Basari"] = "Masraf kaydı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Muhasebe")]
        public async Task<IActionResult> Sil(int id)
        {
            await _masrafService.DeleteAsync(id);
            TempData["Basari"] = "Masraf kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Muhasebe")]
        public async Task<IActionResult> PdfIndir(int ay, int yil)
        {
            var baslangic = new DateTime(yil, ay, 1);
            var bitis = baslangic.AddMonths(1).AddDays(-1);
            var masraflar = await _masrafService.GetAllAsync(baslangic, bitis);
            var bytes = await _pdfService.MasrafRaporOlusturAsync(masraflar,
                $"{ay}/{yil} Masraf Raporu");
            return File(bytes, "application/pdf", $"Masraf_{ay}_{yil}.pdf");
        }

        [Authorize(Roles = "Admin,Muhasebe")]
        public async Task<IActionResult> ExcelIndir(int ay, int yil)
        {
            var baslangic = new DateTime(yil, ay, 1);
            var bitis = baslangic.AddMonths(1).AddDays(-1);
            var masraflar = await _masrafService.GetAllAsync(baslangic, bitis);
            var bytes = await _excelService.MasrafExcelOlusturAsync(masraflar, $"{ay}/{yil} Masraf Raporu");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Masraf_{ay}_{yil}.xlsx");
        }
    }
}
