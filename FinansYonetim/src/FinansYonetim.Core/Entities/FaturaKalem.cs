namespace FinansYonetim.Core.Entities;

public class FaturaKalem : BaseEntity
{
    public int FaturaId { get; set; }

    public Fatura Fatura { get; set; } = null!;

    public int StokId { get; set; }

    public Stok Stok { get; set; } = null!;

    public int SiraNo { get; set; }

    public decimal Miktar { get; set; }

    public decimal BirimFiyat { get; set; }

    public decimal KdvOrani { get; set; }

    public decimal KdvTutari { get; set; }

    public decimal SatirToplami { get; set; }

    public string? Aciklama { get; set; }
}
