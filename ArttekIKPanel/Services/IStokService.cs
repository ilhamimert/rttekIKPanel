using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public interface IStokService
    {
        Task<List<StokKalem>> GetAllAsync(bool sadecaAktif = true);
        Task<StokKalem?> GetByIdAsync(int id);
        Task<StokKalem> CreateAsync(StokKalem kalem);
        Task UpdateAsync(StokKalem kalem);
        Task DeleteAsync(int id);
        Task StokGirisAsync(int kalemId, int adet, string? aciklama, string kullaniciId);
        Task StokCikisAsync(int kalemId, int adet, string? aciklama, string kullaniciId);
        Task<List<StokKalem>> GetKritikStoklarAsync();
        Task<ZimmetKaydi> ZimmetEtAsync(int stokId, int personelId, string olusturanId, string? notlar = null);
        Task ZimmetIadeAsync(int zimmetId);
        Task<List<ZimmetKaydi>> GetPersonelZimmetleriAsync(int personelId);
        Task<string> QrKodOlusturAsync(int stokId);
    }
}
