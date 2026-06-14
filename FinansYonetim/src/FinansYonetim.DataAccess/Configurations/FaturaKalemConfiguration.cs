using FinansYonetim.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinansYonetim.DataAccess.Configurations;

public class FaturaKalemConfiguration : IEntityTypeConfiguration<FaturaKalem>
{
    public void Configure(EntityTypeBuilder<FaturaKalem> builder)
    {
        builder.ToTable("FaturaKalemleri");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Miktar).HasPrecision(18, 4);
        builder.Property(x => x.BirimFiyat).HasPrecision(18, 4);
        builder.Property(x => x.KdvOrani).HasPrecision(5, 2);
        builder.Property(x => x.KdvTutari).HasPrecision(18, 2);
        builder.Property(x => x.SatirToplami).HasPrecision(18, 2);
        builder.Property(x => x.Aciklama).HasMaxLength(250);

        builder.HasIndex(x => new { x.FaturaId, x.SiraNo }).IsUnique();

        builder.HasOne(x => x.Fatura)
            .WithMany(x => x.Kalemler)
            .HasForeignKey(x => x.FaturaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Stok)
            .WithMany(x => x.FaturaKalemleri)
            .HasForeignKey(x => x.StokId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
