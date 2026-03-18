using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ArttekIKPanel.Models.Entities;

namespace ArttekIKPanel.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Personel> Personeller { get; set; }
        public DbSet<IzinTalep> IzinTalepler { get; set; }
        public DbSet<IzinBakiye> IzinBakiyeler { get; set; }
        public DbSet<MasrafKaydi> MasrafKayitlari { get; set; }
        public DbSet<StokKalem> StokKalemler { get; set; }
        public DbSet<StokHareket> StokHareketler { get; set; }
        public DbSet<ZimmetKaydi> ZimmetKayitlari { get; set; }
        public DbSet<GirisCikisTakip> GirisCikisTakipler { get; set; }
        public DbSet<AuditLog> AuditLoglar { get; set; }
        public DbSet<MaasOdeme> MaasOdemeler { get; set; }
        public DbSet<BankaHesap> BankaHesaplar { get; set; }
        public DbSet<BankaHareket> BankaHareketler { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(e =>
            {
                e.ToTable("Kullanicilar");
                e.HasOne(u => u.Personel)
                 .WithOne(p => p.Kullanici)
                 .HasForeignKey<ApplicationUser>(u => u.PersonelId)
                 .IsRequired(false);
            });

            builder.Entity<Personel>(e =>
            {
                e.ToTable("Personeller");
                e.Ignore(p => p.AdSoyad);
                e.HasMany(p => p.IzinTalepler)
                 .WithOne(i => i.Personel)
                 .HasForeignKey(i => i.PersonelId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasMany(p => p.MasrafKayitlari)
                 .WithOne(m => m.Personel)
                 .HasForeignKey(m => m.PersonelId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasMany(p => p.ZimmetKayitlari)
                 .WithOne(z => z.Personel)
                 .HasForeignKey(z => z.PersonelId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasMany(p => p.GirisCikisTakipleri)
                 .WithOne(g => g.Personel)
                 .HasForeignKey(g => g.PersonelId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<IzinBakiye>(e =>
            {
                e.ToTable("IzinBakiyeler");
                e.Ignore(b => b.KalanGun);
                e.HasIndex(b => new { b.PersonelId, b.Yil }).IsUnique();
                e.Property(b => b.ToplamHak).HasPrecision(6, 1);
                e.Property(b => b.KullanilanGun).HasPrecision(6, 1);
            });

            builder.Entity<StokKalem>(e =>
            {
                e.ToTable("StokKalemler");
                e.Ignore(s => s.KritikSeviyedeMi);
            });

            builder.Entity<ZimmetKaydi>(e =>
            {
                e.ToTable("ZimmetKayitlari");
                e.Ignore(z => z.AktifMi);
            });

            builder.Entity<GirisCikisTakip>(e =>
            {
                e.ToTable("GirisCikisTakipler");
                e.Ignore(g => g.CalisanSaat);
            });

            builder.Entity<AuditLog>(e =>
            {
                e.ToTable("AuditLoglar");
                e.Property(a => a.EskiDeger).HasColumnType("nvarchar(max)");
                e.Property(a => a.YeniDeger).HasColumnType("nvarchar(max)");
            });

            builder.Entity<MasrafKaydi>(e =>
            {
                e.ToTable("MasrafKayitlari");
                e.Property(m => m.Tutar).HasPrecision(18, 2);
            });

            builder.Entity<StokKalem>(e =>
            {
                e.Property(s => s.BirimFiyat).HasPrecision(18, 2);
            });

            builder.Entity<Personel>(e =>
            {
                e.Property(p => p.BrutMaas).HasPrecision(18, 2);
                e.Property(p => p.NetMaas).HasPrecision(18, 2);
            });

            builder.Entity<BankaHesap>(e =>
            {
                e.ToTable("BankaHesaplar");
            });

            builder.Entity<BankaHareket>(e =>
            {
                e.ToTable("BankaHareketler");
                e.HasOne(h => h.BankaHesap)
                 .WithMany(a => a.Hareketler)
                 .HasForeignKey(h => h.BankaHesapId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(h => h.Personel)
                 .WithMany()
                 .HasForeignKey(h => h.PersonelId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.SetNull);
                e.HasOne(h => h.MaasOdeme)
                 .WithMany()
                 .HasForeignKey(h => h.MaasOdemeId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.SetNull);
                e.HasOne(h => h.MasrafKaydi)
                 .WithMany()
                 .HasForeignKey(h => h.MasrafKaydiId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.SetNull);
                e.Property(h => h.Tutar).HasPrecision(18, 2);
                e.Property(h => h.Bakiye).HasPrecision(18, 2);
                e.HasIndex(h => h.IslemHash);
            });

            builder.Entity<MaasOdeme>(e =>
            {
                e.ToTable("MaasOdemeler");
                e.HasOne(m => m.Personel)
                 .WithMany()
                 .HasForeignKey(m => m.PersonelId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.Property(m => m.BrutMaas).HasPrecision(18, 2);
                e.Property(m => m.NetMaas).HasPrecision(18, 2);
                e.Property(m => m.Kesintiler).HasPrecision(18, 2);
                e.HasIndex(m => new { m.PersonelId, m.Ay, m.Yil, m.OdemeKapsami }).IsUnique();
            });
        }
    }
}
