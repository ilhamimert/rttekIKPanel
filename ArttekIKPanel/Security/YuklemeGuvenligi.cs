using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArttekIKPanel.Security
{
    /// <summary>Yüklenen belgelerin (fiş, doktor raporu) tür ve erişim kuralları.</summary>
    public static class YuklemeGuvenligi
    {
        public const long AzamiBoyut = 5 * 1024 * 1024;
        public const string Aciklama = "Yalnız PDF, JPG veya PNG (en fazla 5 MB) yüklenebilir.";

        private static readonly HashSet<string> IzinliUzantilar =
            new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".jpg", ".jpeg", ".png" };

        public static bool Gecerli(IFormFile? dosya) =>
            dosya == null
            || (dosya.Length <= AzamiBoyut && IzinliUzantilar.Contains(Path.GetExtension(dosya.FileName)));

        /// <summary>/uploads altındaki dosyalar: Admin/Muhasebe hepsini, personel yalnız kendisininkini görür.</summary>
        public static IApplicationBuilder UseKorumaliYuklemeler(this IApplicationBuilder app) =>
            app.Use(async (context, next) =>
            {
                if (!context.Request.Path.StartsWithSegments("/uploads"))
                {
                    await next();
                    return;
                }

                if (context.User.Identity?.IsAuthenticated != true)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                if (!await ErisebilirAsync(context))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return;
                }

                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                await next();
            });

        private static async Task<bool> ErisebilirAsync(HttpContext context)
        {
            if (context.User.IsInRole("Admin") || context.User.IsInRole("Muhasebe")) return true;

            var users = context.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
            var personelId = (await users.GetUserAsync(context.User))?.PersonelId;
            if (personelId == null) return false;

            var db = context.RequestServices.GetRequiredService<AppDbContext>();
            var url = context.Request.Path.Value;
            return await db.MasrafKayitlari.AnyAsync(m => m.PersonelId == personelId && m.FisGorselUrl == url)
                || await db.IzinTalepler.AnyAsync(i => i.PersonelId == personelId && i.DoktorRaporuUrl == url);
        }
    }
}
