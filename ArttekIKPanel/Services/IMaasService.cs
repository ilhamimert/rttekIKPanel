using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public interface IMaasService
    {
        Task<List<MaasOdeme>> GetListeAsync(int ay, int yil, OdemeKapsami? kapsam = null);
        Task<MaasOdeme?> GetByIdAsync(int id);
        Task<MaasOdeme> CreateAsync(MaasOdeme odeme);
        Task UpdateDurumAsync(int id, MaasOdemeDurumu durum, string? referansNo = null);
        Task DeleteAsync(int id);

        // Aylık maaş listesini tüm personelden otomatik oluştur
        Task<int> AylikListeOlusturAsync(int ay, int yil);

        // Masraf geri ödemesi: onaylanan masrafları ödeme listesine ekle
        Task<int> MasrafOdemeListesiOlusturAsync(int ay, int yil);
    }
}
