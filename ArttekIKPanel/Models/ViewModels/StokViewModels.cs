using System.ComponentModel.DataAnnotations;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.ViewModels
{
    public class StokFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [Display(Name = "Ürün Adı")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Required]
        [Display(Name = "Kategori")]
        public StokKategorisi Kategori { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        [Display(Name = "Mevcut Adet")]
        public int MevcutAdet { get; set; }

        [Required]
        [Display(Name = "Kritik Stok Seviyesi")]
        public int KritikStokSeviyesi { get; set; } = 5;

        [Display(Name = "Birim Fiyat (TL)")]
        public decimal? BirimFiyat { get; set; }

        [Display(Name = "Marka")]
        public string? Marka { get; set; }

        [Display(Name = "Model")]
        public string? Model { get; set; }

        [Display(Name = "Seri No")]
        public string? SeriNo { get; set; }

        public string? QrKodUrl { get; set; }
    }

    public class StokHareketVM
    {
        [Required]
        public int StokKalemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Adet en az 1 olmalıdır.")]
        [Display(Name = "Adet")]
        public int Adet { get; set; }

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        public bool GirisMi { get; set; }
    }

    public class ZimmetFormVM
    {
        [Required]
        public int StokKalemId { get; set; }

        [Required]
        [Display(Name = "Zimmet Edilecek Personel")]
        public int PersonelId { get; set; }

        [Display(Name = "Notlar")]
        public string? Notlar { get; set; }

        public string? StokAdi { get; set; }
    }
}
