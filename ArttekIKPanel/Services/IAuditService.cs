using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public interface IAuditService
    {
        Task LogAsync(string tablo, int? kayitId, IslemTuru islemTuru, string? aciklama = null,
            string? eskiDeger = null, string? yeniDeger = null, string? degisenAlan = null);
    }
}
