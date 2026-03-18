using System.Text;
using System.Xml.Linq;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Services
{
    public class BankaOdemeService : IBankaOdemeService
    {
        public (byte[] Icerik, string DosyaAdi, string ContentType) OdemeListesiOlustur(
            IEnumerable<OdemeKalemi> kalemler,
            BankaAdi banka,
            int ay,
            int yil)
        {
            var liste = kalemler.ToList();
            var donem = $"{yil}{ay:D2}";

            return banka switch
            {
                BankaAdi.Garanti      => Garanti(liste, donem),
                BankaAdi.IsBankasi    => IsBankasi(liste, donem),
                BankaAdi.Akbank       => Akbank(liste, donem),
                BankaAdi.Ziraat       => Ziraat(liste, donem),
                BankaAdi.QNBFinansbank => QNB(liste, donem),
                BankaAdi.ISO20022     => ISO20022(liste, donem),
                _                     => ISO20022(liste, donem)
            };
        }

        // ─── Garanti BBVA XML ────────────────────────────────────────────────
        private static (byte[], string, string) Garanti(List<OdemeKalemi> liste, string donem)
        {
            var xml = new XElement("MusteriTopluOdeme",
                new XElement("IslemTarihi", DateTime.Now.ToString("yyyyMMdd")),
                new XElement("Donem", donem),
                new XElement("ToplamKayit", liste.Count),
                new XElement("ToplamTutar", liste.Sum(k => k.Tutar).ToString("F2")),
                new XElement("Kayitlar",
                    liste.Select(k => new XElement("Kayit",
                        new XElement("AliciAd", k.AdSoyad),
                        new XElement("AliciIBAN", k.IBAN),
                        new XElement("Tutar", k.Tutar.ToString("F2")),
                        new XElement("ParaBirimi", "TRY"),
                        new XElement("Aciklama", k.Aciklama),
                        new XElement("OdemeKanali", "EFT")
                    ))
                )
            );
            var bytes = Encoding.UTF8.GetBytes("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + xml.ToString());
            return (bytes, $"Garanti_TopluOdeme_{donem}.xml", "application/xml");
        }

        // ─── İş Bankası TXT (sabit kolon genişliği) ──────────────────────────
        private static (byte[], string, string) IsBankasi(List<OdemeKalemi> liste, string donem)
        {
            var sb = new StringBuilder();
            // Başlık satırı
            sb.AppendLine($"H|{DateTime.Now:yyyyMMdd}|{liste.Count:D6}|{liste.Sum(k => k.Tutar):F2}|TRY");
            foreach (var k in liste)
            {
                // Format: IBAN(26) | AdSoyad(30) | Tutar(15) | Aciklama(40)
                var iban  = k.IBAN.PadRight(26)[..26];
                var ad    = k.AdSoyad.PadRight(30)[..30];
                var tutar = k.Tutar.ToString("F2").PadLeft(15);
                var acik  = k.Aciklama.PadRight(40)[..40];
                sb.AppendLine($"D|{iban}|{ad}|{tutar}|{acik}|TRY");
            }
            sb.AppendLine($"T|{liste.Count:D6}|{liste.Sum(k => k.Tutar):F2}");
            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return (bytes, $"IsBankasi_TopluOdeme_{donem}.txt", "text/plain");
        }

        // ─── Akbank CSV ────────────────────────────────────────────────────────
        private static (byte[], string, string) Akbank(List<OdemeKalemi> liste, string donem)
        {
            var sb = new StringBuilder();
            sb.AppendLine("AliciAd;AliciIBAN;Tutar;ParaBirimi;Aciklama;IslemTarihi");
            foreach (var k in liste)
                sb.AppendLine($"{k.AdSoyad};{k.IBAN};{k.Tutar.ToString("F2")};TRY;{k.Aciklama};{DateTime.Now:dd.MM.yyyy}");
            // BOM ekle → Excel Türkçe karakterleri doğru okusun
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return (bytes, $"Akbank_TopluOdeme_{donem}.csv", "text/csv");
        }

        // ─── Ziraat Bankası XML ────────────────────────────────────────────────
        private static (byte[], string, string) Ziraat(List<OdemeKalemi> liste, string donem)
        {
            var xml = new XElement("ZiraatTopluOdeme",
                new XAttribute("Versiyon", "1.0"),
                new XElement("BaslikBilgisi",
                    new XElement("IslemTarihi", DateTime.Now.ToString("dd.MM.yyyy")),
                    new XElement("Donem", donem),
                    new XElement("KayitSayisi", liste.Count),
                    new XElement("ToplamTutar", liste.Sum(k => k.Tutar).ToString("F2")),
                    new XElement("ParaBirimi", "TRY")
                ),
                new XElement("OdemeBilgileri",
                    liste.Select((k, i) => new XElement("OdemeKaydi",
                        new XAttribute("SiraNo", i + 1),
                        new XElement("AliciUnvan", k.AdSoyad),
                        new XElement("IBAN", k.IBAN),
                        new XElement("Tutar", k.Tutar.ToString("F2")),
                        new XElement("Aciklama", k.Aciklama),
                        new XElement("OdemeKanali", "HAVALE")
                    ))
                )
            );
            var bytes = Encoding.UTF8.GetBytes("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + xml.ToString());
            return (bytes, $"Ziraat_TopluOdeme_{donem}.xml", "application/xml");
        }

        // ─── QNB Finansbank XML ────────────────────────────────────────────────
        private static (byte[], string, string) QNB(List<OdemeKalemi> liste, string donem)
        {
            var xml = new XElement("QNBFinansbankTopluOdeme",
                new XElement("DosyaBilgisi",
                    new XElement("OluşturmaTarihi", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")),
                    new XElement("Donem", donem),
                    new XElement("ToplamAdet", liste.Count),
                    new XElement("ToplamTutar", liste.Sum(k => k.Tutar).ToString("F2")),
                    new XElement("DovizKodu", "TRY"),
                    new XElement("OdemeYontemi", "EFT_HAVALE")
                ),
                new XElement("Alicilar",
                    liste.Select((k, i) => new XElement("Alici",
                        new XAttribute("id", i + 1),
                        new XElement("Ad", k.AdSoyad),
                        new XElement("IBAN", k.IBAN),
                        new XElement("Tutar", k.Tutar.ToString("F2")),
                        new XElement("DovizKodu", "TRY"),
                        new XElement("OdemeAciklamasi", k.Aciklama),
                        new XElement("MusteriReferansNo", $"REF{donem}{i + 1:D4}")
                    ))
                )
            );
            var bytes = Encoding.UTF8.GetBytes("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + xml.ToString());
            return (bytes, $"QNB_TopluOdeme_{donem}.xml", "application/xml");
        }

        // ─── ISO 20022 pain.001 (evrensel standart) ────────────────────────────
        private static (byte[], string, string) ISO20022(List<OdemeKalemi> liste, string donem)
        {
            XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.03";
            var msgId = $"ARTTEK{donem}{DateTime.Now:HHmmss}";

            var xml = new XElement(ns + "Document",
                new XElement(ns + "CstmrCdtTrfInitn",
                    new XElement(ns + "GrpHdr",
                        new XElement(ns + "MsgId", msgId),
                        new XElement(ns + "CreDtTm", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")),
                        new XElement(ns + "NbOfTxs", liste.Count),
                        new XElement(ns + "CtrlSum", liste.Sum(k => k.Tutar).ToString("F2")),
                        new XElement(ns + "InitgPty",
                            new XElement(ns + "Nm", "ARTTEK")
                        )
                    ),
                    new XElement(ns + "PmtInf",
                        new XElement(ns + "PmtInfId", $"PMT{msgId}"),
                        new XElement(ns + "PmtMtd", "TRF"),
                        new XElement(ns + "NbOfTxs", liste.Count),
                        new XElement(ns + "CtrlSum", liste.Sum(k => k.Tutar).ToString("F2")),
                        new XElement(ns + "PmtTpInf",
                            new XElement(ns + "SvcLvl",
                                new XElement(ns + "Cd", "SEPA")
                            )
                        ),
                        new XElement(ns + "ReqdExctnDt", DateTime.Now.ToString("yyyy-MM-dd")),
                        new XElement(ns + "Dbtr",
                            new XElement(ns + "Nm", "ARTTEK")
                        ),
                        liste.Select((k, i) => new XElement(ns + "CdtTrfTxInf",
                            new XElement(ns + "PmtId",
                                new XElement(ns + "EndToEndId", $"E2E{donem}{i + 1:D4}")
                            ),
                            new XElement(ns + "Amt",
                                new XElement(ns + "InstdAmt",
                                    new XAttribute("Ccy", "TRY"),
                                    k.Tutar.ToString("F2")
                                )
                            ),
                            new XElement(ns + "CdtrAgt",
                                new XElement(ns + "FinInstnId",
                                    new XElement(ns + "Othr",
                                        new XElement(ns + "Id", "NOTPROVIDED")
                                    )
                                )
                            ),
                            new XElement(ns + "Cdtr",
                                new XElement(ns + "Nm", k.AdSoyad)
                            ),
                            new XElement(ns + "CdtrAcct",
                                new XElement(ns + "Id",
                                    new XElement(ns + "IBAN", k.IBAN)
                                )
                            ),
                            new XElement(ns + "RmtInf",
                                new XElement(ns + "Ustrd", k.Aciklama)
                            )
                        ))
                    )
                )
            );

            var bytes = Encoding.UTF8.GetBytes("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + xml.ToString());
            return (bytes, $"ISO20022_pain001_{donem}.xml", "application/xml");
        }
    }
}
