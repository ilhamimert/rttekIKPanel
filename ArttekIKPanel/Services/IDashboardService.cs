namespace ArttekIKPanel.Services
{
    public class DashboardOzet
    {
        public int ToplamPersonel { get; set; }
        public int BekleyenIzinTalep { get; set; }
        public int BugunIzindeki { get; set; }
        public int KritikStokSayisi { get; set; }
        public decimal BuAyMasrafToplam { get; set; }
        public decimal GecenAyMasrafToplam { get; set; }
        public List<BildirimItem> Bildirimler { get; set; } = new();
        public Dictionary<string, decimal> AylikMasrafTrend { get; set; } = new();
        public Dictionary<string, decimal> KategoriBazliMasraf { get; set; } = new();
    }

    public class BildirimItem
    {
        public string Tip { get; set; } = string.Empty;
        public string Mesaj { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Renk { get; set; } = string.Empty;
        public string Url { get; set; } = "#";
    }

    public interface IDashboardService
    {
        Task<DashboardOzet> GetOzetAsync();
    }
}
