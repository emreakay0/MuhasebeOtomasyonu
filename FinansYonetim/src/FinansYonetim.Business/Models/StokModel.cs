namespace FinansYonetim.Business.Models;

public class StokModel
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Birim { get; set; } = "Adet";
    public decimal MevcutMiktar { get; set; }
    public decimal KritikStokSeviyesi { get; set; }
    public decimal AlisFiyati { get; set; }
    public decimal SatisFiyati { get; set; }
    public decimal KdvOrani { get; set; }
    public bool Kritik => MevcutMiktar <= KritikStokSeviyesi;
}

public class StokKayitModel
{
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Birim { get; set; } = "Adet";
    public decimal MevcutMiktar { get; set; }
    public decimal KritikStokSeviyesi { get; set; } = 5;
    public decimal AlisFiyati { get; set; }
    public decimal SatisFiyati { get; set; }
    public decimal KdvOrani { get; set; } = 20;
}
