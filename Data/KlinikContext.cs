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
}
