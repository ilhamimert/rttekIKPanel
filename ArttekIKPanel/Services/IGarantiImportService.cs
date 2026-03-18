using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public class ImportSonucu
    {
        public int ToplamSatir { get; set; }
        public int YeniKayit { get; set; }
        public int AtlananDuplicate { get; set; }
        public int OtomatikEslenen { get; set; }
        public List<string> Hatalar { get; set; } = new();
    }

    public interface IGarantiImportService
    {
        Task<ImportSonucu> ExcelImportAsync(Stream dosya, int bankaHesapId);
        Task<int> OtomatikEslestirAsync(int bankaHesapId);
    }
}
