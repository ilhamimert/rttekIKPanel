using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ExcelDataReader;
using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using ArttekIKPanel.Data;
using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public class GarantiImportService : IGarantiImportService
    {
        private readonly AppDbContext _context;

        private static readonly string[] MaasAnahtarlar =
            { "MAAS", "MAAŞ", "SALARY", "UCRET", "ÜCRET", "AYLIK" };

        private static readonly string[] MasrafAnahtarlar =
            { "MARKET", "PETROL", "AKARYAKIT", "FATURA", "ELEKTRIK", "DOĞALGAZ",
              "YEMEK", "RESTORAN", "KAFE", "KARGO", "PTT", "KIRTASİYE", "KIRTASIYE",
              "TEMIZLIK", "TEMİZLİK", "OFIS", "OFİS", "SUPERMARKET", "BİM", "A101",
              "MİGROS", "MIGROS", "CAREFOURSa", "TEKNOSA", "MEDIAMARKT" };

        public GarantiImportService(AppDbContext context) => _context = context;

        // ─── Ana Giriş: 3 Strateji Dener ────────────────────────────────────────
        public async Task<ImportSonucu> ExcelImportAsync(Stream dosya, int bankaHesapId)
        {
            // Stream'i memory'e kopyala (birden fazla deneme için)
            using var ms = new MemoryStream();
            await dosya.CopyToAsync(ms);
            var bytes = ms.ToArray();

            // İçerik türünü tespit et
            var icerik = Encoding.UTF8.GetString(bytes, 0, Math.Min(bytes.Length, 512));
            bool htmlMi = icerik.TrimStart().StartsWith("<", StringComparison.OrdinalIgnoreCase) ||
                          icerik.Contains("<html", StringComparison.OrdinalIgnoreCase) ||
                          icerik.Contains("<table", StringComparison.OrdinalIgnoreCase);

            List<SatirVerisi>? satirlar = null;
            string strateji = "";

            if (htmlMi)
            {
                // Strateji 1: HTML tablo (Garanti'nin .xls = HTML)
                satirlar = HtmldenOku(bytes);
                strateji = "HTML";
            }

            if (satirlar == null || satirlar.Count == 0)
            {
                // Strateji 2: Gerçek .xls (BIFF) veya .xlsx → ExcelDataReader
                satirlar = ExcelDataReaderileOku(bytes);
                strateji = "ExcelDataReader";
            }

            if (satirlar == null || satirlar.Count == 0)
            {
                // Strateji 3: EPPlus (.xlsx)
                satirlar = EpplusIleOku(bytes);
                strateji = "EPPlus";
            }

            if (satirlar == null || satirlar.Count == 0)
            {
                return new ImportSonucu
                {
                    Hatalar = { "Dosya okunamadı. Garanti İnternet Bankacılığı'ndan 'Excel' veya 'XLS' formatında indirdiğinizden emin olun." }
                };
            }

            return await KaydetVeEslestirAsync(satirlar, bankaHesapId);
        }

        // ─── Strateji 1: HTML Parse ──────────────────────────────────────────────
        private static List<SatirVerisi> HtmldenOku(byte[] bytes)
        {
            var sonuc = new List<SatirVerisi>();
            try
            {
                // Türkçe encoding dene (windows-1254 veya utf-8)
                string html;
                try { html = Encoding.GetEncoding("windows-1254").GetString(bytes); }
                catch { html = Encoding.UTF8.GetString(bytes); }

                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                var tablolar = doc.DocumentNode.SelectNodes("//table");
                if (tablolar == null) return sonuc;

                // En fazla satır içeren tabloyu bul (işlem geçmişi tablosu)
                HtmlNode? veriTablosu = tablolar
                    .OrderByDescending(t => t.SelectNodes(".//tr")?.Count ?? 0)
                    .FirstOrDefault();

                if (veriTablosu == null) return sonuc;

                var satirlar = veriTablosu.SelectNodes(".//tr");
                if (satirlar == null) return sonuc;

                // Başlık satırını bul
                int tarihKol = -1, aciklamaKol = -1, borcKol = -1, alacakKol = -1, bakiyeKol = -1;
                int baslikSatirIdx = -1;

                for (int i = 0; i < Math.Min(satirlar.Count, 10); i++)
                {
                    var hucreler = satirlar[i].SelectNodes(".//td|.//th");
                    if (hucreler == null) continue;
                    var metinler = hucreler.Select(h => h.InnerText.Trim().ToUpperInvariant()).ToList();

                    for (int j = 0; j < metinler.Count; j++)
                    {
                        var m = metinler[j];
                        if ((m.Contains("TARİH") || m.Contains("TARIH") || m == "TARİH") && tarihKol < 0) tarihKol = j;
                        else if ((m.Contains("AÇIKLAMA") || m.Contains("ACIKLAMA") || m.Contains("DESCRIPTION")) && aciklamaKol < 0) aciklamaKol = j;
                        else if ((m.Contains("BORÇ") || m.Contains("BORC") || m.Contains("ÇIKIŞ") || m.Contains("DEBIT")) && borcKol < 0) borcKol = j;
                        else if ((m.Contains("ALACAK") || m.Contains("GİRİŞ") || m.Contains("GIRIS") || m.Contains("CREDIT")) && alacakKol < 0) alacakKol = j;
                        else if ((m.Contains("BAKİYE") || m.Contains("BAKIYE") || m.Contains("BALANCE")) && bakiyeKol < 0) bakiyeKol = j;
                    }

                    if (tarihKol >= 0 && aciklamaKol >= 0) { baslikSatirIdx = i; break; }
                }

                if (baslikSatirIdx < 0) return sonuc;

                for (int i = baslikSatirIdx + 1; i < satirlar.Count; i++)
                {
                    var hucreler = satirlar[i].SelectNodes(".//td");
                    if (hucreler == null || hucreler.Count <= tarihKol) continue;

                    var tarihStr = hucreler[tarihKol].InnerText.Trim();
                    if (!TryParseTarih(tarihStr, out var tarih)) continue;

                    var aciklama = aciklamaKol >= 0 && hucreler.Count > aciklamaKol
                        ? HtmlEntity.DeEntitize(hucreler[aciklamaKol].InnerText).Trim() : "";
                    if (string.IsNullOrEmpty(aciklama)) continue;

                    decimal borc   = borcKol   >= 0 && hucreler.Count > borcKol   ? ParseTutar(hucreler[borcKol].InnerText)   : 0;
                    decimal alacak = alacakKol >= 0 && hucreler.Count > alacakKol ? ParseTutar(hucreler[alacakKol].InnerText) : 0;
                    decimal bakiye = bakiyeKol >= 0 && hucreler.Count > bakiyeKol ? ParseTutar(hucreler[bakiyeKol].InnerText) : 0;

                    if (borc == 0 && alacak == 0) continue;

                    sonuc.Add(new SatirVerisi(tarih, aciklama,
                        borc > 0 ? borc : alacak,
                        borc > 0 ? HareketTuru.Borc : HareketTuru.Alacak,
                        bakiye));
                }
            }
            catch { /* Strateji başarısız, bir sonraki denenecek */ }
            return sonuc;
        }

        // ─── Strateji 2: ExcelDataReader (.xls ve .xlsx) ─────────────────────────
        private static List<SatirVerisi> ExcelDataReaderileOku(byte[] bytes)
        {
            var sonuc = new List<SatirVerisi>();
            try
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                using var stream = new MemoryStream(bytes);
                using var reader = ExcelReaderFactory.CreateReader(stream, new ExcelReaderConfiguration
                {
                    FallbackEncoding = Encoding.GetEncoding("windows-1254")
                });

                var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = false }
                });

                if (dataSet.Tables.Count == 0) return sonuc;

                var tablo = dataSet.Tables.Cast<DataTable>()
                    .OrderByDescending(t => t.Rows.Count)
                    .First();

                // ── Sütun başlıklarını bul (ilk 25 satırda) ──────────────────
                // Garanti formatı: Tarih | Açıklama | Etiket | Tutar | Bakiye | Dekont No
                // Tutar TEK sütun: negatif = borç, pozitif = alacak
                int tarihKol = -1, aciklamaKol = -1, tutarKol = -1, bakiyeKol = -1;
                int borcKol = -1, alacakKol = -1; // eski format için
                int baslikSatirIdx = -1;

                for (int i = 0; i < Math.Min(tablo.Rows.Count, 25); i++)
                {
                    var row = tablo.Rows[i];
                    int tmpTarih = -1, tmpAciklama = -1, tmpTutar = -1, tmpBakiye = -1;
                    int tmpBorc = -1, tmpAlacak = -1;

                    for (int j = 0; j < tablo.Columns.Count; j++)
                    {
                        // Normalize: büyük harf + Türkçe karakterleri ASCII'ye indir
                        var raw = row[j]?.ToString()?.Trim() ?? "";
                        var m = NormalizeSutun(raw);

                        if ((m == "TARIH" || m.StartsWith("TARIH")) && tmpTarih < 0) tmpTarih = j;
                        else if ((m.Contains("ACIKLAMA") || m.Contains("DETAY") || m.Contains("ISLEM ACIKLAMA")) && tmpAciklama < 0) tmpAciklama = j;
                        else if (m == "TUTAR" && tmpTutar < 0) tmpTutar = j;
                        else if ((m.Contains("BAKIYE") || m == "BAKIYE") && tmpBakiye < 0) tmpBakiye = j;
                        else if ((m.Contains("BORC") || m.Contains("CIKIS")) && tmpBorc < 0) tmpBorc = j;
                        else if ((m.Contains("ALACAK") || m.Contains("GIRIS")) && tmpAlacak < 0) tmpAlacak = j;
                    }

                    // Tarih + Açıklama + (Tutar VEYA Borç/Alacak) bulundu mu?
                    bool tamBulundu = tmpTarih >= 0 && tmpAciklama >= 0 && (tmpTutar >= 0 || tmpBorc >= 0 || tmpAlacak >= 0);
                    // En az Tarih + Bakiye bile yeterli (minimum Garanti formatı)
                    bool minBulundu = tmpTarih >= 0 && tmpBakiye >= 0;

                    if (tamBulundu || minBulundu)
                    {
                        tarihKol = tmpTarih; aciklamaKol = tmpAciklama;
                        tutarKol = tmpTutar; bakiyeKol = tmpBakiye;
                        borcKol = tmpBorc; alacakKol = tmpAlacak;
                        baslikSatirIdx = i; break;
                    }
                }

                // ── Başlık bulunamadıysa: veri tabanlı tespit (satır 8'den itibaren tarih ara) ──
                if (baslikSatirIdx < 0)
                {
                    for (int i = 8; i < Math.Min(tablo.Rows.Count, 30); i++)
                    {
                        var cell0 = tablo.Rows[i][0]?.ToString()?.Trim() ?? "";
                        if (TryParseTarih(cell0, out _))
                        {
                            // Bu satır zaten veri satırı; kolon sıralaması Garanti varsayılanı
                            // Tarih=0, Açıklama=1, Etiket=2, Tutar=3, Bakiye=4, DekontNo=5
                            tarihKol = 0; aciklamaKol = 1; tutarKol = 3; bakiyeKol = 4;
                            baslikSatirIdx = i - 1; // bir öncesi başlık satırıymış gibi
                            break;
                        }
                    }
                }

                if (baslikSatirIdx < 0) return sonuc;

                // ── Veri satırlarını oku ──────────────────────────────────────
                for (int i = baslikSatirIdx + 1; i < tablo.Rows.Count; i++)
                {
                    var row = tablo.Rows[i];
                    var tarihStr = row[tarihKol]?.ToString()?.Trim() ?? "";
                    if (!TryParseTarih(tarihStr, out var tarih)) continue;

                    var aciklama = aciklamaKol >= 0 && aciklamaKol < tablo.Columns.Count
                        ? row[aciklamaKol]?.ToString()?.Trim() ?? "" : "";
                    if (string.IsNullOrEmpty(aciklama)) continue;

                    decimal tutar = 0;
                    HareketTuru tur;
                    decimal bakiye = bakiyeKol >= 0 && bakiyeKol < tablo.Columns.Count
                        ? ParseTutar(row[bakiyeKol]?.ToString()) : 0;

                    if (tutarKol >= 0 && tutarKol < tablo.Columns.Count)
                    {
                        // Garanti yeni format: tek Tutar sütunu, negatif = borç
                        tutar = ParseTutarIşaretli(row[tutarKol]?.ToString());
                        tur = tutar < 0 ? HareketTuru.Borc : HareketTuru.Alacak;
                        tutar = Math.Abs(tutar);
                    }
                    else
                    {
                        // Eski format: ayrı Borç/Alacak sütunları
                        decimal borc   = borcKol   >= 0 ? ParseTutar(row[borcKol]?.ToString())   : 0;
                        decimal alacak = alacakKol >= 0 ? ParseTutar(row[alacakKol]?.ToString()) : 0;
                        if (borc == 0 && alacak == 0) continue;
                        tutar = borc > 0 ? borc : alacak;
                        tur   = borc > 0 ? HareketTuru.Borc : HareketTuru.Alacak;
                    }

                    if (tutar == 0) continue;

                    sonuc.Add(new SatirVerisi(tarih, aciklama, tutar, tur, bakiye));
                }
            }
            catch { }
            return sonuc;
        }

        // Türkçe karakterleri normalize eder (encoding sorunlarına karşı)
        private static string NormalizeSutun(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.ToUpperInvariant();
            // Türkçe → ASCII
            s = s.Replace("İ", "I").Replace("Ğ", "G").Replace("Ü", "U")
                 .Replace("Ş", "S").Replace("Ö", "O").Replace("Ç", "C")
                 .Replace("ı", "I").Replace("ğ", "G").Replace("ü", "U")
                 .Replace("ş", "S").Replace("ö", "O").Replace("ç", "C");
            return s.Trim();
        }

        // İşaretli tutar parse (negatif değer korunur)
        private static decimal ParseTutarIşaretli(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            s = s.Trim();
            bool negatif = s.StartsWith("-");
            s = Regex.Replace(s, @"[^\d,\.\-]", "");
            if (string.IsNullOrWhiteSpace(s)) return 0;
            if (s.Contains(',') && s.Contains('.'))
                s = s.Replace(".", "").Replace(",", ".");
            else if (s.Contains(',') && !s.Contains('.'))
                s = s.Replace(",", ".");
            // ExcelDataReader double → "1234.56" veya "-1234.56"
            if (!decimal.TryParse(s, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var v)) return 0;
            return negatif && v > 0 ? -v : v;
        }

        // ─── Strateji 3: EPPlus (.xlsx) ──────────────────────────────────────────
        private static List<SatirVerisi> EpplusIleOku(byte[] bytes)
        {
            var sonuc = new List<SatirVerisi>();
            try
            {
                using var ms = new MemoryStream(bytes);
                using var package = new ExcelPackage(ms);
                var ws = package.Workbook.Worksheets[0];
                if (ws == null) return sonuc;

                int veriBaslangic = BulVeriBaslangicEpplus(ws);
                if (veriBaslangic < 0) return sonuc;

                int tarihKol   = BulSutunEpplus(ws, veriBaslangic, "Tarih", "TARİH");
                int aciklamaKol = BulSutunEpplus(ws, veriBaslangic, "Açıklama", "AÇIKLAMA", "Aciklama");
                int borcKol    = BulSutunEpplus(ws, veriBaslangic, "Borç", "BORÇ", "Çıkış");
                int alacakKol  = BulSutunEpplus(ws, veriBaslangic, "Alacak", "ALACAK", "Giriş");
                int bakiyeKol  = BulSutunEpplus(ws, veriBaslangic, "Bakiye", "BAKİYE");

                if (tarihKol < 0 || aciklamaKol < 0) return sonuc;

                for (int row = veriBaslangic + 1; row <= ws.Dimension.End.Row; row++)
                {
                    var tarihStr = ws.Cells[row, tarihKol].Text?.Trim();
                    if (string.IsNullOrEmpty(tarihStr)) continue;
                    if (!TryParseTarih(tarihStr, out var tarih)) continue;

                    var aciklama = ws.Cells[row, aciklamaKol].Text?.Trim() ?? "";
                    if (string.IsNullOrEmpty(aciklama)) continue;

                    decimal borc   = borcKol   > 0 ? ParseTutar(ws.Cells[row, borcKol].Text)   : 0;
                    decimal alacak = alacakKol > 0 ? ParseTutar(ws.Cells[row, alacakKol].Text) : 0;
                    decimal bakiye = bakiyeKol > 0 ? ParseTutar(ws.Cells[row, bakiyeKol].Text) : 0;

                    if (borc == 0 && alacak == 0) continue;

                    sonuc.Add(new SatirVerisi(tarih, aciklama,
                        borc > 0 ? borc : alacak,
                        borc > 0 ? HareketTuru.Borc : HareketTuru.Alacak,
                        bakiye));
                }
            }
            catch { }
            return sonuc;
        }

        // ─── Kaydet & Eşleştir ───────────────────────────────────────────────────
        private async Task<ImportSonucu> KaydetVeEslestirAsync(List<SatirVerisi> satirlar, int bankaHesapId)
        {
            var sonuc = new ImportSonucu { ToplamSatir = satirlar.Count };

            var mevcutHashler = await _context.BankaHareketler
                .Where(h => h.BankaHesapId == bankaHesapId && h.IslemHash != null)
                .Select(h => h.IslemHash!)
                .ToHashSetAsync();

            var yeniHareketler = new List<BankaHareket>();

            foreach (var s in satirlar)
            {
                var hash = HesaplaHash($"{s.Tarih:yyyyMMdd}|{s.Aciklama}|{s.Tutar}|{s.HareketTuru}");

                if (mevcutHashler.Contains(hash))
                {
                    sonuc.AtlananDuplicate++;
                    continue;
                }

                mevcutHashler.Add(hash);
                yeniHareketler.Add(new BankaHareket
                {
                    BankaHesapId     = bankaHesapId,
                    IslemTarihi      = s.Tarih,
                    Aciklama         = s.Aciklama,
                    Tutar            = s.Tutar,
                    HareketTuru      = s.HareketTuru,
                    Bakiye           = s.Bakiye,
                    IslemHash        = hash,
                    EslestirmeDurumu = EslestirmeDurumu.Eslenmedi,
                    ImportTarihi     = DateTime.Now
                });

                sonuc.YeniKayit++;
            }

            if (yeniHareketler.Any())
            {
                _context.BankaHareketler.AddRange(yeniHareketler);
                await _context.SaveChangesAsync();
                sonuc.OtomatikEslenen = await OtomatikEslestirAsync(bankaHesapId);
            }

            return sonuc;
        }

        // ─── Otomatik Eşleştirme ─────────────────────────────────────────────────
        public async Task<int> OtomatikEslestirAsync(int bankaHesapId)
        {
            var eslenmemisler = await _context.BankaHareketler
                .Where(h => h.BankaHesapId == bankaHesapId && h.EslestirmeDurumu == EslestirmeDurumu.Eslenmedi)
                .ToListAsync();

            var personeller = await _context.Personeller
                .Where(p => p.AktifMi)
                .ToListAsync();

            int eslenenSayisi = 0;

            foreach (var h in eslenmemisler)
            {
                var ust = h.Aciklama.ToUpperInvariant();

                if (MaasAnahtarlar.Any(k => ust.Contains(k)))
                {
                    h.EslestirmeDurumu = EslestirmeDurumu.Maas;
                    var p = personeller.FirstOrDefault(p =>
                        ust.Contains(p.Ad.ToUpperInvariant()) ||
                        ust.Contains(p.Soyad.ToUpperInvariant()));
                    if (p != null) h.PersonelId = p.Id;
                    eslenenSayisi++;
                    continue;
                }

                var adEslesen = personeller.FirstOrDefault(p =>
                    ust.Contains(p.AdSoyad.ToUpperInvariant()));
                if (adEslesen != null)
                {
                    h.PersonelId = adEslesen.Id;
                    h.EslestirmeDurumu = EslestirmeDurumu.MasrafGeriBodeme;
                    eslenenSayisi++;
                    continue;
                }

                if (MasrafAnahtarlar.Any(k => ust.Contains(k)))
                {
                    h.EslestirmeDurumu = EslestirmeDurumu.Masraf;
                    eslenenSayisi++;
                }
            }

            if (eslenenSayisi > 0)
                await _context.SaveChangesAsync();

            return eslenenSayisi;
        }

        // ─── Yardımcılar ─────────────────────────────────────────────────────────
        private record SatirVerisi(DateTime Tarih, string Aciklama, decimal Tutar, HareketTuru HareketTuru, decimal Bakiye);

        private static int BulVeriBaslangicEpplus(ExcelWorksheet ws)
        {
            for (int row = 1; row <= Math.Min(ws.Dimension.End.Row, 15); row++)
            {
                var satirMetin = string.Join(" ", Enumerable.Range(1, ws.Dimension.End.Column)
                    .Select(c => ws.Cells[row, c].Text?.ToUpperInvariant() ?? ""));
                if (satirMetin.Contains("TARİH") || satirMetin.Contains("TARIH") ||
                    satirMetin.Contains("AÇIKLAMA") || satirMetin.Contains("ACIKLAMA"))
                    return row;
            }
            return -1;
        }

        private static int BulSutunEpplus(ExcelWorksheet ws, int baslikSatir, params string[] isimler)
        {
            for (int col = 1; col <= ws.Dimension.End.Column; col++)
            {
                var hucre = ws.Cells[baslikSatir, col].Text?.Trim() ?? "";
                if (isimler.Any(n => hucre.Equals(n, StringComparison.OrdinalIgnoreCase) ||
                                     hucre.Contains(n, StringComparison.OrdinalIgnoreCase)))
                    return col;
            }
            return -1;
        }

        private static bool TryParseTarih(string s, out DateTime tarih)
        {
            s = s.Trim();
            var formatlar = new[] { "dd.MM.yyyy", "d.M.yyyy", "d.MM.yyyy", "dd.M.yyyy",
                                    "yyyy-MM-dd", "dd/MM/yyyy", "M/d/yyyy" };
            foreach (var f in formatlar)
                if (DateTime.TryParseExact(s, f, null,
                    System.Globalization.DateTimeStyles.None, out tarih))
                    return true;
            tarih = default;
            return false;
        }

        private static decimal ParseTutar(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            s = s.Trim();
            // Boş veya sadece tire/sıfır
            if (s == "-" || s == "0" || s == "0,00" || s == "0.00") return 0;
            s = Regex.Replace(s, @"[^\d,\.\-]", "");
            if (string.IsNullOrWhiteSpace(s)) return 0;
            // Türk formatı: 1.234,56 → binlik nokta, ondalık virgül
            if (s.Contains(',') && s.Contains('.'))
                s = s.Replace(".", "").Replace(",", ".");
            else if (s.Contains(',') && !s.Contains('.'))
                s = s.Replace(",", ".");
            // Invariant parse (ExcelDataReader double → string: "1234.56")
            return decimal.TryParse(s, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var v) ? Math.Abs(v) : 0;
        }

        private static string HesaplaHash(string girdi)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(girdi));
            return Convert.ToHexString(bytes)[..16];
        }
    }
}
