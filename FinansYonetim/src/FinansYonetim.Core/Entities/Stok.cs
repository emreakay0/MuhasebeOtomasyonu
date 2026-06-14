namespace FinansYonetim.Core.Entities;

public class Stok : BaseEntity
{
    public string Kod { get; set; } = string.Empty;

    public string Ad { get; set; } = string.Empty;

    public string Birim { get; set; } = "Adet";

    public decimal MevcutMiktar { get; set; }

    public decimal KritikStokSeviyesi { get; set; }

    public decimal AlisFiyati { get; set; }

    public decimal SatisFiyati { get; set; }

    public decimal KdvOrani { get; set; } = 20m;

    public string? Barkod { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<FaturaKalem> FaturaKalemleri { get; set; } = new List<FaturaKalem>();

    public ICollection<StokHareket> StokHareketleri { get; set; } = new List<StokHareket>();
}
