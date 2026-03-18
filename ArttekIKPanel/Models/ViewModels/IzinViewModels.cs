using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;
using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Models.ViewModels
{
    public class IzinTalepFormVM
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Personel")]
        public int PersonelId { get; set; }

        [Required]
        [Display(Name = "İzin Türü")]
        public IzinTuru IzinTuru { get; set; }

        [Required]
        [Display(Name = "Başlangıç Tarihi")]
        [DataType(DataType.Date)]
        public DateTime BaslangicTarihi { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "Bitiş Tarihi")]
        [DataType(DataType.Date)]
        public DateTime BitisTarihi { get; set; } = DateTime.Today;

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        public IFormFile? DoktorRaporu { get; set; }
        public string? DoktorRaporuUrl { get; set; }
    }

    public class IzinListeVM
    {
        public int Id { get; set; }
        public string PersonelAdSoyad { get; set; } = string.Empty;
        public IzinTuru IzinTuru { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public int GunSayisi { get; set; }
        public IzinDurumu Durum { get; set; }
        public DateTime TalepTarihi { get; set; }
        public string? OnaylayanNot { get; set; }
    }

    public class IzinOnayVM
    {
        public int Id { get; set; }
        public bool Onayla { get; set; }
        [Display(Name = "Not")]
        public string? Not { get; set; }
    }
}
