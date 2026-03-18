namespace ArttekIKPanel.Models.Enums
{
    public enum KullaniciRolu
    {
        Admin,
        Personel,
        Muhasebe
    }

    public enum IzinTuru
    {
        YillikIzin,
        HastalikIzni,
        AileIzni,
        UcretsiziIzin,
        Diger
    }

    public enum IzinDurumu
    {
        Beklemede,
        Onaylandi,
        Reddedildi,
        Iptal
    }

    public enum MasrafKategorisi
    {
        Yemek,
        Ulasim,
        Kirtasiye,
        BakimOnarim,
        Iletisim,
        Egitim,
        Saglik,
        Diger
    }

    public enum OdemeTuru
    {
        Nakit,
        KrediKarti,
        HavaleEFT,
        Diger
    }

    public enum StokKategorisi
    {
        ITEkipmanlari,
        OfisMobilya,
        Telekomunikasyon,
        ElektrikEkipmani,
        KiratyeyeVeBuro,
        Temizlik,
        Diger
    }

    public enum IslemTuru
    {
        Ekleme,
        Guncelleme,
        Silme,
        Giris,
        Cikis
    }

    public enum CinsiyetTuru
    {
        Erkek,
        Kadin,
        Belirtilmemistir
    }

    public enum BankaAdi
    {
        Garanti,
        IsBankasi,
        Akbank,
        Ziraat,
        QNBFinansbank,
        ISO20022,
        Diger
    }

    public enum MaasOdemeDurumu
    {
        Bekliyor,
        Odendi,
        Iptal
    }

    public enum OdemeKapsami
    {
        Maas,
        MasrafGeriBodeme,
        Avans,
        Ikramiye,
        Diger
    }
}
