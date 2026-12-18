using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PatiKlinik.Models;

namespace PatiKlinik.Data;

// IdentityDbContext: kullanici ve rol tablolarini da bizim veritabanina ekler
public class KlinikContext : IdentityDbContext<IdentityUser>
{
    public KlinikContext(DbContextOptions<KlinikContext> options) : base(options) { }

    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<Randevu> Randevular { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // klinik ilk acildiginda hazir gelen hizmetler
        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, Ad = "Muayene", SureDakika = 20, Ucret = 500 },
            new Hizmet { Id = 2, Ad = "Aşı", SureDakika = 15, Ucret = 400 },
            new Hizmet { Id = 3, Ad = "Kısırlaştırma", SureDakika = 90, Ucret = 3000 },
            new Hizmet { Id = 4, Ad = "Diş Temizliği", SureDakika = 45, Ucret = 1500 },
            new Hizmet { Id = 5, Ad = "Tıraş ve Bakım", SureDakika = 60, Ucret = 800 }
        );

        modelBuilder.Entity<Veteriner>().HasData(
            new Veteriner { Id = 1, AdSoyad = "Baha Atasoy", Uzmanlik = "Küçük Hayvan", BaslamaSaati = 9, BitisSaati = 17, Eposta = "baha@patiklinik.com" },
            new Veteriner { Id = 2, AdSoyad = "Talha Sefer", Uzmanlik = "Cerrahi", BaslamaSaati = 10, BitisSaati = 19, Eposta = "talha@patiklinik.com" },
            new Veteriner { Id = 3, AdSoyad = "Eren Aktaş", Uzmanlik = "Egzotik", BaslamaSaati = 9, BitisSaati = 14, Eposta = "eren@patiklinik.com" },
            new Veteriner { Id = 4, AdSoyad = "Egemen Çeliker", Uzmanlik = "Dermatoloji", BaslamaSaati = 11, BitisSaati = 18, Eposta = "egemen@patiklinik.com" }
        );

        // hangi veteriner hangi hizmeti veriyor (coka-cok ara tablo)
        modelBuilder.Entity<Veteriner>()
            .HasMany(v => v.Hizmetler)
            .WithMany(h => h.Veterinerler)
            .UsingEntity(t => t.HasData(
                new { VeterinerlerId = 1, HizmetlerId = 1 },
                new { VeterinerlerId = 1, HizmetlerId = 2 },
                new { VeterinerlerId = 1, HizmetlerId = 5 },
                new { VeterinerlerId = 2, HizmetlerId = 1 },
                new { VeterinerlerId = 2, HizmetlerId = 3 },
                new { VeterinerlerId = 2, HizmetlerId = 4 },
                new { VeterinerlerId = 3, HizmetlerId = 1 },
                new { VeterinerlerId = 3, HizmetlerId = 2 },
                new { VeterinerlerId = 4, HizmetlerId = 1 },
                new { VeterinerlerId = 4, HizmetlerId = 5 }
            ));
    }
}
