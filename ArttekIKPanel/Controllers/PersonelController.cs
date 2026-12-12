using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.ViewModels;
using ArttekIKPanel.Services;

namespace ArttekIKPanel.Controllers
{
    [Authorize]
    public class PersonelController : Controller
    {
        private readonly IPersonelService _personelService;
        private readonly IIzinService _izinService;
        private readonly IStokService _stokService;
        private readonly IPdfService _pdfService;
        private readonly IExcelService _excelService;
        private readonly IWebHostEnvironment _env;

        public PersonelController(IPersonelService personelService, IIzinService izinService,
            IStokService stokService, IPdfService pdfService, IExcelService excelService,
            IWebHostEnvironment env)
        {
            _personelService = personelService;
            _izinService = izinService;
            _stokService = stokService;
            _pdfService = pdfService;
            _excelService = excelService;
            _env = env;
        }

        private bool TumPersoneliGorebilir => User.IsInRole("Admin") || User.IsInRole("Muhasebe");

        private async Task<int?> KendiPersonelIdAsync()
        {
            var users = HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
            return (await users.GetUserAsync(User))?.PersonelId;
        }

        public async Task<IActionResult> Index()
        {
            if (!TumPersoneliGorebilir)
            {
                var kendi = await KendiPersonelIdAsync();
                return kendi == null ? Forbid() : RedirectToAction(nameof(Detay), new { id = kendi.Value });
            }

            var personeller = await _personelService.GetAllAsync();
            var vm = personeller.Select(p => new PersonelListeVM
            {
                Id = p.Id,
                AdSoyad = p.AdSoyad,
                Departman = p.Departman,
                Pozisyon = p.Pozisyon,
                IseGirisTarihi = p.IseGirisTarihi,
                AktifMi = p.AktifMi,
                DenemeSurecindeMi = p.DenemeSurecindeMi,
                FotoUrl = p.FotoUrl
            }).ToList();
            return View(vm);
        }

        public async Task<IActionResult> Detay(int id)
        {
            if (!TumPersoneliGorebilir && await KendiPersonelIdAsync() != id) return Forbid();

            var p = await _personelService.GetByIdAsync(id);
            if (p == null) return NotFound();

            var bakiye = await _izinService.GetBakiyeAsync(id, DateTime.Now.Year);
            var zimmetler = await _stokService.GetPersonelZimmetleriAsync(id);

            var vm = new PersonelDetayVM
            {
                Id = p.Id,
                AdSoyad = p.AdSoyad,
                Departman = p.Departman,
                Pozisyon = p.Pozisyon,
                IseGirisTarihi = p.IseGirisTarihi,
                DogumTarihi = p.DogumTarihi,
                Telefon = p.Telefon,
                Email = p.Email,
                AktifMi = p.AktifMi,
                DenemeSurecindeMi = p.DenemeSurecindeMi,
                DenemeSuresiBitis = p.DenemeSuresiBitis,
                FotoUrl = p.FotoUrl,
                IzinBakiye = bakiye?.KalanGun ?? 0,
                BekleyenIzinSayisi = p.IzinTalepler.Count(i => i.Durum == Models.Enums.IzinDurumu.Beklemede),
                AktifZimmetSayisi = zimmetler.Count
            };
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Ekle() => View(new PersonelFormVM { IseGirisTarihi = DateTime.Today });

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Ekle(PersonelFormVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var personel = new Personel
            {
                Ad = vm.Ad, Soyad = vm.Soyad, IseGirisTarihi = vm.IseGirisTarihi,
                Departman = vm.Departman, Pozisyon = vm.Pozisyon, DogumTarihi = vm.DogumTarihi,
                Telefon = vm.Telefon, Email = vm.Email, Adres = vm.Adres,
                Cinsiyet = vm.Cinsiyet, DenemeSurecindeMi = vm.DenemeSurecindeMi,
                DenemeSuresiBaslangic = vm.DenemeSuresiBaslangic,
                DenemeSuresiBitis = vm.DenemeSuresiBitis, Notlar = vm.Notlar,
                IBAN = vm.IBAN, BankaAdi = vm.BankaAdi,
                HesapSahibiAdi = vm.HesapSahibiAdi,
                BrutMaas = vm.BrutMaas, NetMaas = vm.NetMaas
            };

            if (vm.FotoFile != null)
            {
                var dir = Path.Combine(_env.WebRootPath, "uploads", "personel");
                Directory.CreateDirectory(dir);
                var ad = $"{Guid.NewGuid()}{Path.GetExtension(vm.FotoFile.FileName)}";
                using var s = new FileStream(Path.Combine(dir, ad), FileMode.Create);
                await vm.FotoFile.CopyToAsync(s);
                personel.FotoUrl = $"/uploads/personel/{ad}";
            }

            await _personelService.CreateAsync(personel);
            TempData["Basari"] = $"{personel.AdSoyad} başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Duzenle(int id)
        {
            var p = await _personelService.GetByIdAsync(id);
            if (p == null) return NotFound();

            return View(new PersonelFormVM
            {
                Id = p.Id, Ad = p.Ad, Soyad = p.Soyad, IseGirisTarihi = p.IseGirisTarihi,
                Departman = p.Departman, Pozisyon = p.Pozisyon, DogumTarihi = p.DogumTarihi,
                Telefon = p.Telefon, Email = p.Email, Adres = p.Adres, Cinsiyet = p.Cinsiyet,
                DenemeSurecindeMi = p.DenemeSurecindeMi, DenemeSuresiBaslangic = p.DenemeSuresiBaslangic,
                DenemeSuresiBitis = p.DenemeSuresiBitis, Notlar = p.Notlar, FotoUrl = p.FotoUrl,
                IBAN = p.IBAN, BankaAdi = p.BankaAdi,
                HesapSahibiAdi = p.HesapSahibiAdi,
                BrutMaas = p.BrutMaas, NetMaas = p.NetMaas
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Duzenle(PersonelFormVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var personel = await _personelService.GetByIdAsync(vm.Id);
            if (personel == null) return NotFound();

            personel.Ad = vm.Ad; personel.Soyad = vm.Soyad;
            personel.IseGirisTarihi = vm.IseGirisTarihi;
            personel.Departman = vm.Departman; personel.Pozisyon = vm.Pozisyon;
            personel.DogumTarihi = vm.DogumTarihi; personel.Telefon = vm.Telefon;
            personel.Email = vm.Email; personel.Adres = vm.Adres;
            personel.Cinsiyet = vm.Cinsiyet; personel.DenemeSurecindeMi = vm.DenemeSurecindeMi;
            personel.DenemeSuresiBaslangic = vm.DenemeSuresiBaslangic;
            personel.DenemeSuresiBitis = vm.DenemeSuresiBitis; personel.Notlar = vm.Notlar;
            personel.IBAN = vm.IBAN; personel.BankaAdi = vm.BankaAdi;
            personel.HesapSahibiAdi = vm.HesapSahibiAdi;
            personel.BrutMaas = vm.BrutMaas; personel.NetMaas = vm.NetMaas;

            if (vm.FotoFile != null)
            {
                var dir = Path.Combine(_env.WebRootPath, "uploads", "personel");
                Directory.CreateDirectory(dir);
                var ad = $"{Guid.NewGuid()}{Path.GetExtension(vm.FotoFile.FileName)}";
                using var s = new FileStream(Path.Combine(dir, ad), FileMode.Create);
                await vm.FotoFile.CopyToAsync(s);
                personel.FotoUrl = $"/uploads/personel/{ad}";
            }

            await _personelService.UpdateAsync(personel);
            TempData["Basari"] = "Personel bilgileri güncellendi.";
            return RedirectToAction(nameof(Detay), new { id = vm.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Sil(int id)
        {
            await _personelService.DeleteAsync(id);
            TempData["Basari"] = "Personel pasife alındı.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExcelIndir()
        {
            var personeller = await _personelService.GetAllAsync();
            var bytes = await _excelService.PersonelExcelOlusturAsync(personeller);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Personeller_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PdfIndir()
        {
            var personeller = await _personelService.GetAllAsync();
            var bytes = await _pdfService.PersonelListesiOlusturAsync(personeller);
            return File(bytes, "application/pdf", $"Personeller_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}
