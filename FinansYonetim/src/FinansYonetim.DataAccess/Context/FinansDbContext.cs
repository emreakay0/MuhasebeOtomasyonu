using FinansYonetim.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.DataAccess.Context;

public class FinansDbContext : DbContext
{
    public FinansDbContext(DbContextOptions<FinansDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Cari> Cariler => Set<Cari>();
    public DbSet<Stok> Stoklar => Set<Stok>();
    public DbSet<Fatura> Faturalar => Set<Fatura>();
    public DbSet<FaturaKalem> FaturaKalemleri => Set<FaturaKalem>();
    public DbSet<Kasa> Kasalar => Set<Kasa>();
    public DbSet<KasaHareket> KasaHareketleri => Set<KasaHareket>();
    public DbSet<StokHareket> StokHareketleri => Set<StokHareket>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinansDbContext).Assembly);

        // Soft delete global filter
        modelBuilder.Entity<Cari>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Stok>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Fatura>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<FaturaKalem>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Kasa>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<KasaHareket>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<StokHareket>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<AppUser>().HasQueryFilter(x => !x.IsDeleted);
    }
}
