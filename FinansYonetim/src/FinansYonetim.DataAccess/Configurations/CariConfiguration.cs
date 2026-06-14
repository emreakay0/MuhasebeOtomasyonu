using FinansYonetim.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinansYonetim.DataAccess.Configurations;

public class CariConfiguration : IEntityTypeConfiguration<Cari>
{
    public void Configure(EntityTypeBuilder<Cari> builder)
    {
        builder.ToTable("Cariler");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Kod).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Unvan).HasMaxLength(250).IsRequired();
        builder.Property(x => x.VergiNo).HasMaxLength(20);
        builder.Property(x => x.VergiDairesi).HasMaxLength(120);
        builder.Property(x => x.Telefon).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.Adres).HasMaxLength(500);

        builder.Property(x => x.RiskLimiti).HasPrecision(18, 2);
        builder.Property(x => x.BorcBakiye).HasPrecision(18, 2);
        builder.Property(x => x.AlacakBakiye).HasPrecision(18, 2);

        builder.HasIndex(x => x.Kod).IsUnique();
        builder.HasIndex(x => x.VergiNo);
        builder.HasIndex(x => new { x.CariTip, x.IsActive });
    }
}
