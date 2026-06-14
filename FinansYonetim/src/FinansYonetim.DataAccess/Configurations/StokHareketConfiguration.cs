using FinansYonetim.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinansYonetim.DataAccess.Configurations;

public class StokHareketConfiguration : IEntityTypeConfiguration<StokHareket>
{
    public void Configure(EntityTypeBuilder<StokHareket> builder)
    {
        builder.ToTable("StokHareketleri");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Miktar).HasPrecision(18, 4);
        builder.Property(x => x.OncekiMiktar).HasPrecision(18, 4);
        builder.Property(x => x.SonrakiMiktar).HasPrecision(18, 4);
        builder.Property(x => x.Aciklama).HasMaxLength(300);

        builder.HasIndex(x => x.StokId);
        builder.HasIndex(x => x.FaturaId);

        builder.HasOne(x => x.Stok)
            .WithMany(x => x.StokHareketleri)
            .HasForeignKey(x => x.StokId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Fatura)
            .WithMany()
            .HasForeignKey(x => x.FaturaId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(x => x.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
