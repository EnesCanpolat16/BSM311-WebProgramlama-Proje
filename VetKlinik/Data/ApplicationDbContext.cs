using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Hizmet> Hizmetler { get; set; } = null!;
    public DbSet<Veteriner> Veterinerler { get; set; } = null!;
    public DbSet<Musaitlik> Musaitlikler { get; set; } = null!;
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; } = null!;
    public DbSet<AsiKaydi> AsiKayitlari { get; set; } = null!;
    public DbSet<Randevu> Randevular { get; set; } = null!;
}
