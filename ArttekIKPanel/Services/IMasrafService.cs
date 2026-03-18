using ArttekIKPanel.Models.Entities;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public interface IMasrafService
    {
        Task<List<MasrafKaydi>> GetAllAsync(DateTime? baslangic = null, DateTime? bitis = null);
        Task<List<MasrafKaydi>> GetByPersonelAsync(int personelId);
        Task<MasrafKaydi?> GetByIdAsync(int id);
        Task<MasrafKaydi> CreateAsync(MasrafKaydi kayit, IFormFile? fisGorseli = null);
        Task UpdateAsync(MasrafKaydi kayit);
        Task DeleteAsync(int id);
        Task<Dictionary<MasrafKategorisi, decimal>> GetKategoriBazliToplam(int? ay = null, int? yil = null);
        Task<decimal> GetAylikToplam(int ay, int yil);
    }
}
