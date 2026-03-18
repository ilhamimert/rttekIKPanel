using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public interface IExcelService
    {
        Task<byte[]> MasrafExcelOlusturAsync(List<MasrafKaydi> masraflar, string baslik);
        Task<byte[]> PersonelExcelOlusturAsync(List<Personel> personeller);
        Task<byte[]> IzinExcelOlusturAsync(List<IzinTalep> izinler);
        Task<byte[]> StokExcelOlusturAsync(List<StokKalem> stoklar);
    }
}
