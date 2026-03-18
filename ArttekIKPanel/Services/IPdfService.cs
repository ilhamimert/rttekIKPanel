using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public interface IPdfService
    {
        Task<byte[]> ZimmetFormOlusturAsync(ZimmetKaydi zimmet);
        Task<byte[]> MasrafRaporOlusturAsync(List<MasrafKaydi> masraflar, string baslik);
        Task<byte[]> PersonelListesiOlusturAsync(List<Personel> personeller);
    }
}
