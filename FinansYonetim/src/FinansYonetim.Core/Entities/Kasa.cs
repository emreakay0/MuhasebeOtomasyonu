using FinansYonetim.Core.Enums;

namespace FinansYonetim.Core.Entities;

public class Kasa : BaseEntity
{
    public string Kod { get; set; } = string.Empty;

    public string Ad { get; set; } = string.Empty;

    public KasaTip KasaTip { get; set; } = KasaTip.Nakit;

    public ParaBirimi ParaBirimi { get; set; } = ParaBirimi.TRY;

    public decimal Bakiye { get; set; }

    public string? BankaAdi { get; set; }

    public string? Iban { get; set; }

    public string? Sube { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<KasaHareket> Hareketler { get; set; } = new List<KasaHareket>();

    public ICollection<Fatura> Faturalar { get; set; } = new List<Fatura>();
}
