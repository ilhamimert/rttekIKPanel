using Microsoft.AspNetCore.Identity;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<AppDbContext>();

            // Rolleri oluştur
            string[] roles = { "Admin", "Personel", "Muhasebe" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Parolalar koda yazılmaz: ortam değişkeni ya da user-secrets ile verilir.
            var config = serviceProvider.GetRequiredService<IConfiguration>();
            var ortam = serviceProvider.GetRequiredService<IHostEnvironment>();
            var adminParola = config["Seed:AdminParola"];
            var demoParola = config["Seed:DemoParola"];
            var adminYok = await userManager.FindByEmailAsync("admin@arttek.com") == null;

            if (adminYok && string.IsNullOrWhiteSpace(adminParola))
            {
                serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder").LogWarning(
                    "Yönetici hesabı oluşturulmadı: Seed:AdminParola tanımlı değil.");
            }

            // Admin kullanıcısı oluştur (Banu Hanım)
            if (adminYok && !string.IsNullOrWhiteSpace(adminParola))
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@arttek.com",
                    Email = "admin@arttek.com",
                    AdSoyad = "Banu Hanım",
                    Rol = KullaniciRolu.Admin,
                    EmailConfirmed = true,
                    AktifMi = true
                };
                var result = await userManager.CreateAsync(adminUser, adminParola);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Demo personel ve kullanıcı
            // Demo veriler yalnız geliştirme ortamında.
            if (ortam.IsDevelopment() && !string.IsNullOrWhiteSpace(demoParola)
                && await userManager.FindByEmailAsync("demo@arttek.com") == null)
            {
                // Önce personel kaydı
                var personel = new Personel
                {
                    Ad = "Demo",
                    Soyad = "Personel",
                    IseGirisTarihi = new DateTime(2023, 1, 15),
                    Pozisyon = "Yazılım Geliştirici",
                    Departman = "Bilgi Teknolojileri",
                    DogumTarihi = new DateTime(1995, 6, 20),
                    Telefon = "05001234567",
                    Email = "demo@arttek.com",
                    DenemeSurecindeMi = false
                };
                context.Personeller.Add(personel);
                await context.SaveChangesAsync();

                // İzin bakiyesi
                context.IzinBakiyeler.Add(new IzinBakiye
                {
                    PersonelId = personel.Id,
                    Yil = DateTime.Now.Year,
                    ToplamHak = 20,
                    KullanilanGun = 3
                });

                var demoUser = new ApplicationUser
                {
                    UserName = "demo@arttek.com",
                    Email = "demo@arttek.com",
                    AdSoyad = "Demo Personel",
                    Rol = KullaniciRolu.Personel,
                    EmailConfirmed = true,
                    AktifMi = true,
                    PersonelId = personel.Id
                };
                var result = await userManager.CreateAsync(demoUser, demoParola);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(demoUser, "Personel");

                // Demo stok kalemleri
                if (!context.StokKalemler.Any())
                {
                    context.StokKalemler.AddRange(
                        new StokKalem { Ad = "A4 Kağıt Rimi", Kategori = StokKategorisi.KiratyeyeVeBuro, MevcutAdet = 5, KritikStokSeviyesi = 10, BirimFiyat = 120, Marka = "Navigator" },
                        new StokKalem { Ad = "Toner Kartuş (HP)", Kategori = StokKategorisi.ITEkipmanlari, MevcutAdet = 0, KritikStokSeviyesi = 3, BirimFiyat = 450, Marka = "HP" },
                        new StokKalem { Ad = "Kahve (1kg)", Kategori = StokKategorisi.Temizlik, MevcutAdet = 2, KritikStokSeviyesi = 5, BirimFiyat = 200, Marka = "Jacobs" },
                        new StokKalem { Ad = "USB Kablo", Kategori = StokKategorisi.ITEkipmanlari, MevcutAdet = 15, KritikStokSeviyesi = 5, BirimFiyat = 50 },
                        new StokKalem { Ad = "Dell Latitude 5540 Laptop", Kategori = StokKategorisi.ITEkipmanlari, MevcutAdet = 3, KritikStokSeviyesi = 1, BirimFiyat = 25000, Marka = "Dell", Model = "Latitude 5540", SeriNo = "DL-001-2024" }
                    );
                }

                await context.SaveChangesAsync();
            }
        }
    }
}
