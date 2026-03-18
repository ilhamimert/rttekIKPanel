using Microsoft.AspNetCore.Identity;
using ArttekIKPanel.Models.Enums;

namespace ArttekIKPanel.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string AdSoyad { get; set; } = string.Empty;
        public KullaniciRolu Rol { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public bool AktifMi { get; set; } = true;
        public int? PersonelId { get; set; }
        public Personel? Personel { get; set; }
    }
}
