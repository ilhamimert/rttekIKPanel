using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public interface IIzinService
    {
        Task<List<IzinTalep>> GetAllAsync();
        Task<List<IzinTalep>> GetByPersonelAsync(int personelId);
        Task<IzinTalep?> GetByIdAsync(int id);
        Task<IzinTalep> CreateAsync(IzinTalep talep);
        Task OnaylaAsync(int id, string onaylayanId, string? not = null);
        Task ReddetAsync(int id, string onaylayanId, string not);
        Task<IzinBakiye?> GetBakiyeAsync(int personelId, int yil);
        Task IzinHakEdisBakiyeOlusturAsync(int personelId, int yil, decimal gunSayisi = 20);
    }
}
