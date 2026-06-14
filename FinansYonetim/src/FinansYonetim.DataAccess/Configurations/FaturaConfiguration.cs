using FinansYonetim.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinansYonetim.DataAccess.Configurations;

public class FaturaConfiguration : IEntityTypeConfiguration<Fatura>
{
    public void Configure(EntityTypeBuilder<Fatura> builder)
    {
        builder.ToTable("Faturalar");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FaturaNo).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Aciklama).HasMaxLength(500);
        builder.Property(x => x.DovizKuru).HasPrecision(18, 6);
        builder.Property(x => x.AraToplam).HasPrecision(18, 2);
        builder.Property(x => x.KdvToplam).HasPrecision(18, 2);
        builder.Property(x => x.GenelToplam).HasPrecision(18, 2);
        builder.Property(x => x.GenelToplamTry).HasPrecision(18, 2);

        builder.HasIndex(x => x.FaturaNo).IsUnique();
        builder.HasIndex(x => new { x.FaturaTarihi, x.Durum });
        builder.HasIndex(x => x.CariId);

        builder.HasOne(x => x.Cari)
            .WithMany(x => x.Faturalar)
            .HasForeignKey(x => x.CariId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Kasa)
            .WithMany(x => x.Faturalar)
            .HasForeignKey(x => x.KasaId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.OlusturanKullanici)
            .WithMany(x => x.OlusturduguFaturalar)
            .HasForeignKey(x => x.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
