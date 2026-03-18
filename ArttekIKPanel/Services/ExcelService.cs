using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public class ExcelService : IExcelService
    {
        private static void BaslikSatirEkle(ExcelWorksheet ws, string[] basliklar, Color renk)
        {
            for (int i = 0; i < basliklar.Length; i++)
            {
                var cell = ws.Cells[1, i + 1];
                cell.Value = basliklar[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.Color.SetColor(Color.White);
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(renk);
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }
        }

        public async Task<byte[]> MasrafExcelOlusturAsync(List<MasrafKaydi> masraflar, string baslik)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Masraflar");

            ws.Cells["A1:F1"].Merge = true;
            ws.Cells["A1"].Value = baslik;
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            var basliklar = new[] { "Tarih", "Personel", "Kategori", "İşletme", "Açıklama", "Tutar (TL)" };
            var renk = Color.FromArgb(41, 128, 185);

            for (int i = 0; i < basliklar.Length; i++)
            {
                var cell = ws.Cells[2, i + 1];
                cell.Value = basliklar[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.Color.SetColor(Color.White);
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(renk);
            }

            int satir = 3;
            foreach (var m in masraflar)
            {
                ws.Cells[satir, 1].Value = m.MasrafTarihi.ToString("dd.MM.yyyy");
                ws.Cells[satir, 2].Value = m.Personel?.AdSoyad ?? "-";
                ws.Cells[satir, 3].Value = m.Kategori.ToString();
                ws.Cells[satir, 4].Value = m.IsletmeAdi ?? "-";
                ws.Cells[satir, 5].Value = m.Aciklama ?? "-";
                ws.Cells[satir, 6].Value = m.Tutar;
                ws.Cells[satir, 6].Style.Numberformat.Format = "#,##0.00";

                if (satir % 2 == 0)
                {
                    ws.Cells[satir, 1, satir, 6].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[satir, 1, satir, 6].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(235, 245, 255));
                }
                satir++;
            }

            // Toplam satırı
            ws.Cells[satir, 5].Value = "TOPLAM:";
            ws.Cells[satir, 5].Style.Font.Bold = true;
            ws.Cells[satir, 6].Formula = $"SUM(F3:F{satir - 1})";
            ws.Cells[satir, 6].Style.Numberformat.Format = "#,##0.00";
            ws.Cells[satir, 6].Style.Font.Bold = true;

            ws.Cells.AutoFitColumns();
            return await Task.FromResult(package.GetAsByteArray());
        }

        public async Task<byte[]> PersonelExcelOlusturAsync(List<Personel> personeller)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Personeller");

            var basliklar = new[] { "#", "Ad", "Soyad", "Departman", "Pozisyon", "İşe Giriş", "Telefon", "Email", "Durum" };
            for (int i = 0; i < basliklar.Length; i++)
            {
                var cell = ws.Cells[1, i + 1];
                cell.Value = basliklar[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.Color.SetColor(Color.White);
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(39, 174, 96));
            }

            int satir = 2;
            foreach (var p in personeller)
            {
                ws.Cells[satir, 1].Value = satir - 1;
                ws.Cells[satir, 2].Value = p.Ad;
                ws.Cells[satir, 3].Value = p.Soyad;
                ws.Cells[satir, 4].Value = p.Departman ?? "-";
                ws.Cells[satir, 5].Value = p.Pozisyon ?? "-";
                ws.Cells[satir, 6].Value = p.IseGirisTarihi.ToString("dd.MM.yyyy");
                ws.Cells[satir, 7].Value = p.Telefon ?? "-";
                ws.Cells[satir, 8].Value = p.Email ?? "-";
                ws.Cells[satir, 9].Value = p.AktifMi ? "Aktif" : "Pasif";
                satir++;
            }

            ws.Cells.AutoFitColumns();
            return await Task.FromResult(package.GetAsByteArray());
        }

        public async Task<byte[]> IzinExcelOlusturAsync(List<IzinTalep> izinler)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("İzin Talepleri");

            var basliklar = new[] { "Personel", "İzin Türü", "Başlangıç", "Bitiş", "Gün", "Durum", "Talep Tarihi" };
            for (int i = 0; i < basliklar.Length; i++)
            {
                var cell = ws.Cells[1, i + 1];
                cell.Value = basliklar[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.Color.SetColor(Color.White);
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(142, 68, 173));
            }

            int satir = 2;
            foreach (var iz in izinler)
            {
                ws.Cells[satir, 1].Value = iz.Personel?.AdSoyad ?? "-";
                ws.Cells[satir, 2].Value = iz.IzinTuru.ToString();
                ws.Cells[satir, 3].Value = iz.BaslangicTarihi.ToString("dd.MM.yyyy");
                ws.Cells[satir, 4].Value = iz.BitisTarihi.ToString("dd.MM.yyyy");
                ws.Cells[satir, 5].Value = iz.GunSayisi;
                ws.Cells[satir, 6].Value = iz.Durum.ToString();
                ws.Cells[satir, 7].Value = iz.TalepTarihi.ToString("dd.MM.yyyy");
                satir++;
            }

            ws.Cells.AutoFitColumns();
            return await Task.FromResult(package.GetAsByteArray());
        }

        public async Task<byte[]> StokExcelOlusturAsync(List<StokKalem> stoklar)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Stok");

            var basliklar = new[] { "Ürün Adı", "Kategori", "Marka", "Model", "Seri No", "Mevcut", "Kritik Seviye", "Durum", "Birim Fiyat" };
            for (int i = 0; i < basliklar.Length; i++)
            {
                var cell = ws.Cells[1, i + 1];
                cell.Value = basliklar[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.Color.SetColor(Color.White);
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(231, 76, 60));
            }

            int satir = 2;
            foreach (var s in stoklar)
            {
                ws.Cells[satir, 1].Value = s.Ad;
                ws.Cells[satir, 2].Value = s.Kategori.ToString();
                ws.Cells[satir, 3].Value = s.Marka ?? "-";
                ws.Cells[satir, 4].Value = s.Model ?? "-";
                ws.Cells[satir, 5].Value = s.SeriNo ?? "-";
                ws.Cells[satir, 6].Value = s.MevcutAdet;
                ws.Cells[satir, 7].Value = s.KritikStokSeviyesi;
                ws.Cells[satir, 8].Value = s.MevcutAdet <= s.KritikStokSeviyesi ? "KRİTİK" : "Normal";
                ws.Cells[satir, 9].Value = s.BirimFiyat ?? 0;
                ws.Cells[satir, 9].Style.Numberformat.Format = "#,##0.00";

                if (s.MevcutAdet <= s.KritikStokSeviyesi)
                {
                    ws.Cells[satir, 1, satir, 9].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[satir, 1, satir, 9].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 235));
                }
                satir++;
            }

            ws.Cells.AutoFitColumns();
            return await Task.FromResult(package.GetAsByteArray());
        }
    }
}
