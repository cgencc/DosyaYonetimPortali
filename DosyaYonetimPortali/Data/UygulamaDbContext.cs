using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DosyaYonetimPortali.Models;

namespace DosyaYonetimPortali.Data
{
    // Identity için kendi model sınıflarımızı (Kullanici ve Rol) int PK ile kullanıyoruz.
    public class UygulamaDbContext : IdentityDbContext<Kullanici, Rol, int>
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options)
            : base(options)
        {
        }

        // Veritabanı tabloları (DbSet'ler)
        public DbSet<Dosya> Dosyalar { get; set; }
        public DbSet<Klasor> Klasorler { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity'den miras alınan tabloların yapılandırması için bu satır gereklidir.
            base.OnModelCreating(modelBuilder);

            // Veritabanında tablo isimlerinin tekil (singular) olmasını sağlar.
            // Örneğin: Dosyalar yerine Dosya, Klasorler yerine Klasor.
            modelBuilder.Entity<Dosya>().ToTable("Dosya");
            modelBuilder.Entity<Klasor>().ToTable("Klasor");

            // --- İlişki Yapılandırmaları ---

            // Hiyerarşik Klasör İlişkisi (Kendisine referans)
            modelBuilder.Entity<Klasor>()
                .HasOne(k => k.UstKlasor) // Bir üst klasöre sahip
                .WithMany(k => k.AltKlasorler) // Birçok alt klasör olabilir
                .HasForeignKey(k => k.UstKlasorId)
                .IsRequired(false) // Üst Klasör ID'si null olabilir (Root klasörler)
                .OnDelete(DeleteBehavior.Restrict); // Döngüsel silmeyi engeller (Kısıtlı silme)

            // Kullanıcı ile Dosya ilişkisi
            modelBuilder.Entity<Dosya>()
                .HasOne(d => d.YukleyenKullanici)
                .WithMany(u => u.YukledigiDosyalar)
                .HasForeignKey(d => d.YukleyenKullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}