using Microsoft.EntityFrameworkCore;
using PatiKlinik.Models;

namespace PatiKlinik.Data;

public class KlinikContext : DbContext
{
    public KlinikContext(DbContextOptions<KlinikContext> options) : base(options) { }

    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<Randevu> Randevular { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // klinik ilk acildiginda hazir gelen hizmetler
        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, Ad = "Muayene", SureDakika = 20, Ucret = 500 },
            new Hizmet { Id = 2, Ad = "Aşı", SureDakika = 15, Ucret = 400 },
            new Hizmet { Id = 3, Ad = "Kısırlaştırma", SureDakika = 90, Ucret = 3000 },
            new Hizmet { Id = 4, Ad = "Diş Temizliği", SureDakika = 45, Ucret = 1500 },
            new Hizmet { Id = 5, Ad = "Tıraş ve Bakım", SureDakika = 60, Ucret = 800 }
        );
    }
}
