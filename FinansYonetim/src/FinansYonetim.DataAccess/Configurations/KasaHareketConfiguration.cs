using FinansYonetim.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinansYonetim.DataAccess.Configurations;

public class KasaHareketConfiguration : IEntityTypeConfiguration<KasaHareket>
{
    public void Configure(EntityTypeBuilder<KasaHareket> builder)
    {
        builder.ToTable("KasaHareketleri");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Tutar).HasPrecision(18, 2);
        builder.Property(x => x.DovizKuru).HasPrecision(18, 6);
        builder.Property(x => x.TutarTry).HasPrecision(18, 2);
        builder.Property(x => x.Aciklama).HasMaxLength(500);

        builder.HasIndex(x => x.IslemTarihi);
        builder.HasIndex(x => x.KasaId);
        builder.HasIndex(x => x.VirmanGrupId);
        builder.HasIndex(x => new { x.CariId, x.FaturaId });

        builder.HasOne(x => x.Kasa)
            .WithMany(x => x.Hareketler)
            .HasForeignKey(x => x.KasaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Cari)
            .WithMany(x => x.KasaHareketleri)
            .HasForeignKey(x => x.CariId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Fatura)
            .WithMany(x => x.KasaHareketleri)
            .HasForeignKey(x => x.FaturaId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.OlusturanKullanici)
            .WithMany(x => x.KasaHareketleri)
            .HasForeignKey(x => x.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
