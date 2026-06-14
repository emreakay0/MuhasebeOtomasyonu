using FinansYonetim.Core.Enums;

namespace FinansYonetim.Core.Entities;

/// <summary>Fatura onayı sonrası stok miktar değişimlerinin iz kaydı.</summary>
public class StokHareket : BaseEntity
{
    public int StokId { get; set; }

    public Stok Stok { get; set; } = null!;

    public int? FaturaId { get; set; }

    public Fatura? Fatura { get; set; }

    public decimal Miktar { get; set; }

    /// <summary>Pozitif: giriş, negatif: çıkış</summary>
    public decimal OncekiMiktar { get; set; }

    public decimal SonrakiMiktar { get; set; }

    public FaturaTip KaynakFaturaTip { get; set; }

    public string? Aciklama { get; set; }

    public int OlusturanKullaniciId { get; set; }

    public AppUser OlusturanKullanici { get; set; } = null!;
}
