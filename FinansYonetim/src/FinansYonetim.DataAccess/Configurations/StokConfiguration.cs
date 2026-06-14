using FinansYonetim.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinansYonetim.DataAccess.Configurations;

public class StokConfiguration : IEntityTypeConfiguration<Stok>
{
    public void Configure(EntityTypeBuilder<Stok> builder)
    {
        builder.ToTable("Stoklar");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Kod).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Ad).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Birim).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Barkod).HasMaxLength(64);

        builder.Property(x => x.MevcutMiktar).HasPrecision(18, 4);
        builder.Property(x => x.KritikStokSeviyesi).HasPrecision(18, 4);
        builder.Property(x => x.AlisFiyati).HasPrecision(18, 4);
        builder.Property(x => x.SatisFiyati).HasPrecision(18, 4);
        builder.Property(x => x.KdvOrani).HasPrecision(5, 2);

        builder.HasIndex(x => x.Kod).IsUnique();
        builder.HasIndex(x => x.Barkod);
        builder.HasIndex(x => x.MevcutMiktar);
    }
}
