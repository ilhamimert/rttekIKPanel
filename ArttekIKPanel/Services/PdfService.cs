using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Services
{
    public class PdfService : IPdfService
    {
        public async Task<byte[]> ZimmetFormOlusturAsync(ZimmetKaydi zimmet)
        {
            using var ms = new MemoryStream();
            using var writer = new PdfWriter(ms);
            using var pdf = new PdfDocument(writer);
            using var doc = new Document(pdf);

            var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Başlık
            doc.Add(new Paragraph("ARTTEK")
                .SetFont(boldFont).SetFontSize(20)
                .SetTextAlignment(TextAlignment.CENTER));

            doc.Add(new Paragraph("ZİMMET TESLİM TUTANAĞI")
                .SetFont(boldFont).SetFontSize(16)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(20));

            // Çizgi
            doc.Add(new LineSeparator(new iText.Kernel.Pdf.Canvas.Draw.SolidLine()));

            // Tablo
            var table = new Table(2).UseAllAvailableWidth().SetMarginTop(15);

            void SatirEkle(string etiket, string deger)
            {
                table.AddCell(new Cell().Add(new Paragraph(etiket).SetFont(boldFont).SetFontSize(11))
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(8));
                table.AddCell(new Cell().Add(new Paragraph(deger).SetFont(normalFont).SetFontSize(11))
                    .SetPadding(8));
            }

            SatirEkle("Ürün Adı:", zimmet.StokKalem?.Ad ?? "-");
            SatirEkle("Marka / Model:", $"{zimmet.StokKalem?.Marka ?? "-"} / {zimmet.StokKalem?.Model ?? "-"}");
            SatirEkle("Seri No:", zimmet.StokKalem?.SeriNo ?? "-");
            SatirEkle("Adet:", zimmet.Adet.ToString());
            SatirEkle("Teslim Alan:", zimmet.Personel?.AdSoyad ?? "-");
            SatirEkle("Teslim Tarihi:", zimmet.TeslimTarihi.ToString("dd.MM.yyyy"));
            SatirEkle("Notlar:", zimmet.Notlar ?? "-");

            doc.Add(table);

            // İmza alanı
            doc.Add(new Paragraph("\n\n").SetMarginTop(30));

            var imzaTable = new Table(2).UseAllAvailableWidth().SetMarginTop(40);
            imzaTable.AddCell(new Cell().Add(
                new Paragraph("Teslim Eden\n\n\nİmza: ___________________")
                    .SetFont(normalFont).SetFontSize(11).SetTextAlignment(TextAlignment.CENTER))
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            imzaTable.AddCell(new Cell().Add(
                new Paragraph("Teslim Alan\n\n\nİmza: ___________________")
                    .SetFont(normalFont).SetFontSize(11).SetTextAlignment(TextAlignment.CENTER))
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            doc.Add(imzaTable);

            doc.Add(new Paragraph($"\nBu belge {DateTime.Now:dd.MM.yyyy HH:mm} tarihinde sistem tarafından otomatik oluşturulmuştur.")
                .SetFont(normalFont).SetFontSize(8).SetFontColor(ColorConstants.GRAY)
                .SetTextAlignment(TextAlignment.CENTER).SetMarginTop(20));

            doc.Close();
            return await Task.FromResult(ms.ToArray());
        }

        public async Task<byte[]> MasrafRaporOlusturAsync(List<MasrafKaydi> masraflar, string baslik)
        {
            using var ms = new MemoryStream();
            using var writer = new PdfWriter(ms);
            using var pdf = new PdfDocument(writer);
            using var doc = new Document(pdf);

            var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            doc.Add(new Paragraph("ARTTEK - MASRAF RAPORU")
                .SetFont(boldFont).SetFontSize(16).SetTextAlignment(TextAlignment.CENTER));
            doc.Add(new Paragraph(baslik)
                .SetFont(normalFont).SetFontSize(12).SetTextAlignment(TextAlignment.CENTER).SetMarginBottom(15));

            var table = new Table(new float[] { 2, 3, 2, 3, 2 }).UseAllAvailableWidth();

            // Başlık satırı
            foreach (var h in new[] { "Tarih", "Personel", "Kategori", "Açıklama", "Tutar (TL)" })
                table.AddHeaderCell(new Cell().Add(new Paragraph(h).SetFont(boldFont).SetFontSize(10))
                    .SetBackgroundColor(new DeviceRgb(41, 128, 185)).SetFontColor(ColorConstants.WHITE).SetPadding(6));

            foreach (var m in masraflar)
            {
                table.AddCell(new Cell().Add(new Paragraph(m.MasrafTarihi.ToString("dd.MM.yyyy")).SetFont(normalFont).SetFontSize(9)).SetPadding(5));
                table.AddCell(new Cell().Add(new Paragraph(m.Personel?.AdSoyad ?? "-").SetFont(normalFont).SetFontSize(9)).SetPadding(5));
                table.AddCell(new Cell().Add(new Paragraph(m.Kategori.ToString()).SetFont(normalFont).SetFontSize(9)).SetPadding(5));
                table.AddCell(new Cell().Add(new Paragraph(m.Aciklama ?? "-").SetFont(normalFont).SetFontSize(9)).SetPadding(5));
                table.AddCell(new Cell().Add(new Paragraph(m.Tutar.ToString("N2")).SetFont(normalFont).SetFontSize(9))
                    .SetTextAlignment(TextAlignment.RIGHT).SetPadding(5));
            }

            doc.Add(table);

            var toplam = masraflar.Sum(m => m.Tutar);
            doc.Add(new Paragraph($"\nToplam: {toplam:N2} TL")
                .SetFont(boldFont).SetFontSize(13).SetTextAlignment(TextAlignment.RIGHT).SetMarginTop(10));

            doc.Close();
            return await Task.FromResult(ms.ToArray());
        }

        public async Task<byte[]> PersonelListesiOlusturAsync(List<Personel> personeller)
        {
            using var ms = new MemoryStream();
            using var writer = new PdfWriter(ms);
            using var pdf = new PdfDocument(writer);
            using var doc = new Document(pdf, iText.Kernel.Geom.PageSize.A4.Rotate());

            var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            doc.Add(new Paragraph("ARTTEK - PERSONEL LİSTESİ")
                .SetFont(boldFont).SetFontSize(16).SetTextAlignment(TextAlignment.CENTER).SetMarginBottom(15));

            var table = new Table(new float[] { 1, 3, 3, 2, 2, 2 }).UseAllAvailableWidth();
            foreach (var h in new[] { "#", "Ad Soyad", "Departman", "Pozisyon", "İşe Giriş", "Durum" })
                table.AddHeaderCell(new Cell().Add(new Paragraph(h).SetFont(boldFont).SetFontSize(9))
                    .SetBackgroundColor(new DeviceRgb(41, 128, 185)).SetFontColor(ColorConstants.WHITE).SetPadding(5));

            int i = 1;
            foreach (var p in personeller)
            {
                var bg = i % 2 == 0 ? new DeviceRgb(235, 245, 255) : ColorConstants.WHITE;
                table.AddCell(new Cell().Add(new Paragraph(i.ToString()).SetFont(normalFont).SetFontSize(9)).SetBackgroundColor(bg).SetPadding(4));
                table.AddCell(new Cell().Add(new Paragraph(p.AdSoyad).SetFont(normalFont).SetFontSize(9)).SetBackgroundColor(bg).SetPadding(4));
                table.AddCell(new Cell().Add(new Paragraph(p.Departman ?? "-").SetFont(normalFont).SetFontSize(9)).SetBackgroundColor(bg).SetPadding(4));
                table.AddCell(new Cell().Add(new Paragraph(p.Pozisyon ?? "-").SetFont(normalFont).SetFontSize(9)).SetBackgroundColor(bg).SetPadding(4));
                table.AddCell(new Cell().Add(new Paragraph(p.IseGirisTarihi.ToString("dd.MM.yyyy")).SetFont(normalFont).SetFontSize(9)).SetBackgroundColor(bg).SetPadding(4));
                table.AddCell(new Cell().Add(new Paragraph(p.AktifMi ? "Aktif" : "Pasif").SetFont(normalFont).SetFontSize(9)).SetBackgroundColor(bg).SetPadding(4));
                i++;
            }

            doc.Add(table);
            doc.Add(new Paragraph($"\nOluşturma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm} | Toplam: {personeller.Count} personel")
                .SetFont(normalFont).SetFontSize(8).SetFontColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.RIGHT));

            doc.Close();
            return await Task.FromResult(ms.ToArray());
        }
    }
}
