using FinansYonetim.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinansYonetim.DataAccess.Configurations;

public class KasaConfiguration : IEntityTypeConfiguration<Kasa>
{
    public void Configure(EntityTypeBuilder<Kasa> builder)
    {
        builder.ToTable("Kasalar");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Kod).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Ad).HasMaxLength(150).IsRequired();
        builder.Property(x => x.BankaAdi).HasMaxLength(120);
        builder.Property(x => x.Iban).HasMaxLength(34);
        builder.Property(x => x.Sube).HasMaxLength(120);
        builder.Property(x => x.Bakiye).HasPrecision(18, 2);

        builder.HasIndex(x => x.Kod).IsUnique();
        builder.HasIndex(x => new { x.KasaTip, x.ParaBirimi, x.IsActive });
    }
}
