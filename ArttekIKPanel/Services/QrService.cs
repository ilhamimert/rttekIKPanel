using QRCoder;

namespace ArttekIKPanel.Services
{
    public class QrService : IQrService
    {
        private readonly IWebHostEnvironment _env;

        public QrService(IWebHostEnvironment env) => _env = env;

        public byte[] QrPngOlustur(string icerik)
        {
            using var gen = new QRCodeGenerator();
            using var data = gen.CreateQrCode(icerik, QRCodeGenerator.ECCLevel.Q);
            using var qr = new PngByteQRCode(data);
            return qr.GetGraphic(10);
        }

        public async Task<string> OlusturVeKaydetAsync(int stokId, string icerik)
        {
            var bytes = QrPngOlustur(icerik);
            var dir = Path.Combine(_env.WebRootPath, "uploads", "qr");
            Directory.CreateDirectory(dir);
            var ad = $"stok_{stokId}.png";
            await File.WriteAllBytesAsync(Path.Combine(dir, ad), bytes);
            return $"/uploads/qr/{ad}";
        }
    }
}
