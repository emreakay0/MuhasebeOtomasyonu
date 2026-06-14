using FinansYonetim.Core.Enums;

namespace FinansYonetim.Business.Models;

public class CariModel
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string? VergiNo { get; set; }
    public CariTip CariTip { get; set; }
    public ParaBirimi ParaBirimi { get; set; }
    public decimal BorcBakiye { get; set; }
    public decimal AlacakBakiye { get; set; }
    public decimal NetBakiye => BorcBakiye - AlacakBakiye;
    public decimal RiskLimiti { get; set; }
    public string? Telefon { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CariKayitModel
{
    public string Kod { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string? VergiNo { get; set; }
    public CariTip CariTip { get; set; } = CariTip.Musteri;
    public ParaBirimi ParaBirimi { get; set; } = ParaBirimi.TRY;
    public decimal RiskLimiti { get; set; }
    public string? Telefon { get; set; }
}
