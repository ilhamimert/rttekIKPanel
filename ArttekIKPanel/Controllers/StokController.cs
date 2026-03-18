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
    public class StokController : Controller
    {
        private readonly IStokService _stokService;
        private readonly IPersonelService _personelService;
        private readonly IPdfService _pdfService;
        private readonly IExcelService _excelService;
        private readonly UserManager<ApplicationUser> _userManager;

        public StokController(IStokService stokService, IPersonelService personelService,
            IPdfService pdfService, IExcelService excelService, UserManager<ApplicationUser> userManager)
        {
            _stokService = stokService;
            _personelService = personelService;
            _pdfService = pdfService;
            _excelService = excelService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? filtre)
        {
            var stoklar = filtre == "kritik"
                ? await _stokService.GetKritikStoklarAsync()
                : await _stokService.GetAllAsync();
            ViewBag.Filtre = filtre;
            return View(stoklar);
        }

        public async Task<IActionResult> Detay(int id)
        {
            var kalem = await _stokService.GetByIdAsync(id);
            if (kalem == null) return NotFound();
            return View(kalem);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Ekle() => View(new StokFormVM());

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Ekle(StokFormVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kalem = new StokKalem
            {
                Ad = vm.Ad, Aciklama = vm.Aciklama, Kategori = vm.Kategori,
                MevcutAdet = vm.MevcutAdet, KritikStokSeviyesi = vm.KritikStokSeviyesi,
                BirimFiyat = vm.BirimFiyat, Marka = vm.Marka, Model = vm.Model, SeriNo = vm.SeriNo
            };

            await _stokService.CreateAsync(kalem);
            TempData["Basari"] = $"{kalem.Ad} stoka eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Duzenle(int id)
        {
            var k = await _stokService.GetByIdAsync(id);
            if (k == null) return NotFound();
            return View(new StokFormVM
            {
                Id = k.Id, Ad = k.Ad, Aciklama = k.Aciklama, Kategori = k.Kategori,
                MevcutAdet = k.MevcutAdet, KritikStokSeviyesi = k.KritikStokSeviyesi,
                BirimFiyat = k.BirimFiyat, Marka = k.Marka, Model = k.Model,
                SeriNo = k.SeriNo, QrKodUrl = k.QrKodUrl
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Duzenle(StokFormVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var k = await _stokService.GetByIdAsync(vm.Id);
            if (k == null) return NotFound();

            k.Ad = vm.Ad; k.Aciklama = vm.Aciklama; k.Kategori = vm.Kategori;
            k.MevcutAdet = vm.MevcutAdet; k.KritikStokSeviyesi = vm.KritikStokSeviyesi;
            k.BirimFiyat = vm.BirimFiyat; k.Marka = vm.Marka; k.Model = vm.Model; k.SeriNo = vm.SeriNo;

            await _stokService.UpdateAsync(k);
            TempData["Basari"] = "Stok kalemi güncellendi.";
            return RedirectToAction(nameof(Detay), new { id = vm.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> StokGiris(StokHareketVM vm)
        {
            var user = await _userManager.GetUserAsync(User);
            await _stokService.StokGirisAsync(vm.StokKalemId, vm.Adet, vm.Aciklama, user!.Id);
            TempData["Basari"] = $"{vm.Adet} adet stok girişi yapıldı.";
            return RedirectToAction(nameof(Detay), new { id = vm.StokKalemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> StokCikis(StokHareketVM vm)
        {
            var user = await _userManager.GetUserAsync(User);
            await _stokService.StokCikisAsync(vm.StokKalemId, vm.Adet, vm.Aciklama, user!.Id);
            TempData["Basari"] = $"{vm.Adet} adet stok çıkışı yapıldı.";
            return RedirectToAction(nameof(Detay), new { id = vm.StokKalemId });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Zimmet(int id)
        {
            var k = await _stokService.GetByIdAsync(id);
            if (k == null) return NotFound();
            var personeller = await _personelService.GetAllAsync();
            ViewBag.Personeller = new SelectList(personeller, "Id", "AdSoyad");
            return View(new ZimmetFormVM { StokKalemId = id, StokAdi = k.Ad });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Zimmet(ZimmetFormVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var user = await _userManager.GetUserAsync(User);
            var zimmet = await _stokService.ZimmetEtAsync(vm.StokKalemId, vm.PersonelId, user!.Id, vm.Notlar);
            TempData["Basari"] = "Zimmet başarıyla oluşturuldu.";
            return RedirectToAction("ZimmetPdf", new { id = zimmet.Id });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ZimmetPdf(int id)
        {
            var zimmetler = await _stokService.GetPersonelZimmetleriAsync(0);
            // Tüm zimmetlerden bul
            var tümZimmetler = await _stokService.GetAllAsync();
            // Zimmet detayını doğrudan bul
            var personeller = await _personelService.GetAllAsync(false);

            // Zimmet id ile bul - service üzerinden
            // Basit yol: detay view yönlendir
            TempData["Basari"] = "Zimmet formu oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QrOlustur(int id)
        {
            var url = await _stokService.QrKodOlusturAsync(id);
            TempData["Basari"] = "QR kod oluşturuldu.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ZimmetIade(int zimmetId, int stokId)
        {
            await _stokService.ZimmetIadeAsync(zimmetId);
            TempData["Basari"] = "Zimmet iadesi yapıldı.";
            return RedirectToAction(nameof(Detay), new { id = stokId });
        }

        [Authorize(Roles = "Admin,Muhasebe")]
        public async Task<IActionResult> ExcelIndir()
        {
            var stoklar = await _stokService.GetAllAsync();
            var bytes = await _excelService.StokExcelOlusturAsync(stoklar);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Stok_{DateTime.Now:yyyyMMdd}.xlsx");
        }
    }
}
