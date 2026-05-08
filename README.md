# Arttek İK Panel

Arttek şirketi için geliştirilmiş ASP.NET Core 9 tabanlı İnsan Kaynakları yönetim paneli. Personel, izin, maaş, masraf, stok ve banka ödemelerini tek arayüzden yönetir.

## Özellikler

- **Personel Yönetimi** — Personel ekleme, düzenleme, giriş/çıkış takibi, zimmet kayıtları
- **İzin Yönetimi** — İzin talep ve onay süreci, izin bakiye takibi
- **Maaş Yönetimi** — Maaş ödemeleri, bordro oluşturma
- **Masraf Yönetimi** — Masraf kaydı ve onay süreci
- **Stok Yönetimi** — Stok kalem ve hareket takibi, kritik stok uyarıları
- **Banka İşlemleri** — Banka hesap ve hareket yönetimi, Garanti Bankası entegrasyonu
- **Dashboard** — Anlık istatistikler, doğum günü uyarıları, deneme süresi bildirimleri
- **PDF / Excel / QR** — Belge oluşturma ve dışa aktarma
- **Audit Log** — Tüm işlemler kayıt altına alınır

## Teknik Stack

| Bileşen | Teknoloji |
|---------|-----------|
| Framework | ASP.NET Core 9 MVC |
| Veritabanı | SQL Server (Entity Framework Core 9) |
| Kimlik Doğrulama | ASP.NET Identity |
| PDF | iText7 |
| Excel | EPPlus, ExcelDataReader |
| QR Kod | QRCoder |
| Görüntü İşleme | SixLabors.ImageSharp |
| Banka Entegrasyonu | Garanti Import Service |

## Kurulum

### Gereksinimler

- .NET 9 SDK
- SQL Server (LocalDB yeterli)

### Adımlar

```bash
git clone https://github.com/ilhamimert/rttekIKPanel.git
cd rttekIKPanel
```

`appsettings.json` dosyasındaki bağlantı dizesini kendi veritabanınıza göre düzenleyin:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ArttekIK;..."
}
```

Uygulamayı başlatın — migration ve seed işlemleri otomatik çalışır:

```bash
dotnet run --project ArttekIKPanel
```

Tarayıcıda `https://localhost:5001` adresini açın.

## Yapılandırma

`appsettings.json` üzerinden şirket ayarları düzenlenebilir:

```json
{
  "CompanySettings": {
    "CompanyName": "Arttek",
    "WorkStartTime": "09:00",
    "WorkEndTime": "18:00",
    "AnnualLeaveDays": 20,
    "TrialPeriodDays": 90
  }
}
```

## Proje Yapısı

```
ArttekIKPanel/
├── Controllers/       ← MVC kontrolcüler
├── Models/
│   ├── Entities/      ← Veritabanı varlıkları
│   ├── Enums/
│   └── ViewModels/
├── Services/          ← İş mantığı servisleri
├── Data/              ← DbContext ve seed
├── Views/             ← Razor sayfaları
└── wwwroot/           ← Statik dosyalar
```