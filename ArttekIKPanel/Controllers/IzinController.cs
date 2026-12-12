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
    public class IzinController : Controller
    {
        private readonly IIzinService _izinService;
        private readonly IPersonelService _personelService;
        private readonly IExcelService _excelService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public IzinController(IIzinService izinService, IPersonelService personelService,
            IExcelService excelService, UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env)
        {
            _izinService = izinService;
            _personelService = personelService;
            _excelService = excelService;
            _userManager = userManager;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            List<IzinTalep> liste;

            if (User.IsInRole("Admin") || User.IsInRole("Muhasebe"))
            {
                liste = await _izinService.GetAllAsync();
            }
            else
            {
                liste = user?.PersonelId != null
                    ? await _izinService.GetByPersonelAsync(user.PersonelId.Value)
                    : new List<IzinTalep>();
            }

            var vm = liste.Select(i => new IzinListeVM
            {
                Id = i.Id,
                PersonelAdSoyad = i.Personel?.AdSoyad ?? "-",
                IzinTuru = i.IzinTuru,
                BaslangicTarihi = i.BaslangicTarihi,
                BitisTarihi = i.BitisTarihi,
                GunSayisi = i.GunSayisi,
                Durum = i.Durum,
                TalepTarihi = i.TalepTarihi,
                OnaylayanNot = i.OnaylayanNot
            }).ToList();

            return View(vm);
        }

        public async Task<IActionResult> Ekle()
        {
            var user = await _userManager.GetUserAsync(User);
            var vm = new IzinTalepFormVM { BaslangicTarihi = DateTime.Today, BitisTarihi = DateTime.Today };

            if (User.IsInRole("Admin"))
            {
                var personeller = await _personelService.GetAllAsync();
                ViewBag.Personeller = new SelectList(personeller, "Id", "AdSoyad");
            }
            else
            {
                vm.PersonelId = user?.PersonelId ?? 0;
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(IzinTalepFormVM vm)
        {
            if (!ArttekIKPanel.Security.YuklemeGuvenligi.Gecerli(vm.DoktorRaporu))
                ModelState.AddModelError(nameof(vm.DoktorRaporu), ArttekIKPanel.Security.YuklemeGuvenligi.Aciklama);
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.GetUserAsync(User);
            if (!User.IsInRole("Admin"))
                vm.PersonelId = user?.PersonelId ?? 0;

            var talep = new IzinTalep
            {
                PersonelId = vm.PersonelId,
                IzinTuru = vm.IzinTuru,
                BaslangicTarihi = vm.BaslangicTarihi,
                BitisTarihi = vm.BitisTarihi,
                Aciklama = vm.Aciklama
            };

            if (vm.DoktorRaporu != null)
            {
                var dir = Path.Combine(_env.WebRootPath, "uploads", "izin");
                Directory.CreateDirectory(dir);
                var ad = $"{Guid.NewGuid()}{Path.GetExtension(vm.DoktorRaporu.FileName)}";
                using var s = new FileStream(Path.Combine(dir, ad), FileMode.Create);
                await vm.DoktorRaporu.CopyToAsync(s);
                talep.DoktorRaporuUrl = $"/uploads/izin/{ad}";
            }

            await _izinService.CreateAsync(talep);
            TempData["Basari"] = "İzin talebiniz başarıyla gönderildi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Onayla(IzinOnayVM vm)
        {
            var user = await _userManager.GetUserAsync(User);
            if (vm.Onayla)
                await _izinService.OnaylaAsync(vm.Id, user!.Id, vm.Not);
            else
                await _izinService.ReddetAsync(vm.Id, user!.Id, vm.Not ?? "Reddedildi.");

            TempData["Basari"] = vm.Onayla ? "İzin onaylandı." : "İzin reddedildi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Muhasebe")]
        public async Task<IActionResult> ExcelIndir()
        {
            var izinler = await _izinService.GetAllAsync();
            var bytes = await _excelService.IzinExcelOlusturAsync(izinler);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"IzinTalepler_{DateTime.Now:yyyyMMdd}.xlsx");
        }
    }
}
