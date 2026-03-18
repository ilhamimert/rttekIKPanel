using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace ArttekIKPanel.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuditService(AppDbContext context, IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        public async Task LogAsync(string tablo, int? kayitId, IslemTuru islemTuru,
            string? aciklama = null, string? eskiDeger = null, string? yeniDeger = null, string? degisenAlan = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            string? kullaniciId = null;
            string? kullaniciAdi = null;
            string? ipAdresi = null;

            if (httpContext != null)
            {
                var user = await _userManager.GetUserAsync(httpContext.User);
                kullaniciId = user?.Id;
                kullaniciAdi = user?.AdSoyad ?? user?.UserName;
                ipAdresi = httpContext.Connection.RemoteIpAddress?.ToString();
            }

            _context.AuditLoglar.Add(new AuditLog
            {
                KullaniciId = kullaniciId,
                KullaniciAdi = kullaniciAdi,
                Tablo = tablo,
                KayitId = kayitId,
                IslemTuru = islemTuru,
                Aciklama = aciklama,
                EskiDeger = eskiDeger,
                YeniDeger = yeniDeger,
                DegisenAlan = degisenAlan,
                IpAdresi = ipAdresi,
                IslemTarihi = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }
    }
}
