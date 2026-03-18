using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public interface IPersonelService
    {
        Task<List<Personel>> GetAllAsync(bool sadecaAktif = true);
        Task<Personel?> GetByIdAsync(int id);
        Task<Personel> CreateAsync(Personel personel);
        Task UpdateAsync(Personel personel);
        Task DeleteAsync(int id);
        Task<List<Personel>> GetDogumGunuYaklasanlarAsync(int gunSayisi = 7);
        Task<List<Personel>> GetDenemeSuresiBiteceklerAsync(int gunSayisi = 7);
        Task<List<Personel>> GetIzindekilerAsync();
    }
}
