using FinansYonetim.Core.Enums;

namespace FinansYonetim.Core.Entities;

public class Cari : BaseEntity
{
    public string Kod { get; set; } = string.Empty;

    public string Unvan { get; set; } = string.Empty;

    public string? VergiNo { get; set; }

    public string? VergiDairesi { get; set; }

    public CariTip CariTip { get; set; } = CariTip.Musteri;

    public ParaBirimi ParaBirimi { get; set; } = ParaBirimi.TRY;

    public decimal RiskLimiti { get; set; }

    /// <summary>Onaylı faturalardan hesaplanan borç bakiyesi (TRY karşılığı).</summary>
    public decimal BorcBakiye { get; set; }

    /// <summary>Onaylı faturalardan hesaplanan alacak bakiyesi (TRY karşılığı).</summary>
    public decimal AlacakBakiye { get; set; }

    public string? Telefon { get; set; }

    public string? Email { get; set; }

    public string? Adres { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Fatura> Faturalar { get; set; } = new List<Fatura>();

    public ICollection<KasaHareket> KasaHareketleri { get; set; } = new List<KasaHareket>();
}
