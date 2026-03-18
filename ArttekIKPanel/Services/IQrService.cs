namespace ArttekIKPanel.Services
{
    public interface IQrService
    {
        Task<string> OlusturVeKaydetAsync(int stokId, string icerik);
        byte[] QrPngOlustur(string icerik);
    }
}
