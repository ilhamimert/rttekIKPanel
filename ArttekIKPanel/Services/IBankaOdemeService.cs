using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public record OdemeKalemi(
        string AdSoyad,
        string IBAN,
        decimal Tutar,
        string Aciklama
    );

    public interface IBankaOdemeService
    {
        (byte[] Icerik, string DosyaAdi, string ContentType) OdemeListesiOlustur(
            IEnumerable<OdemeKalemi> kalemler,
            BankaAdi banka,
            int ay,
            int yil);
    }
}
