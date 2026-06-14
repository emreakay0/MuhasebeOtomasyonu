namespace FinansYonetim.Business.Models;

public class ChartPointModel
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class DashboardModel
{
    public int CariSayisi { get; set; }
    public int StokSayisi { get; set; }
    public int KritikStokSayisi { get; set; }
    public int FaturaSayisi { get; set; }
    public decimal ToplamKasaBakiye { get; set; }
    public decimal ToplamAlacak { get; set; }
    public decimal ToplamBorc { get; set; }
    public decimal AylikSatis { get; set; }
    public decimal AylikAlis { get; set; }
    public decimal NetKar { get; set; }
    public List<ChartPointModel> AylikSatisGrafik { get; set; } = new();
    public List<ChartPointModel> AylikAlisGrafik { get; set; } = new();
    public List<ChartPointModel> EnCokSatanCariler { get; set; } = new();
    public List<FaturaListModel> SonFaturalar { get; set; } = new();
    public List<StokModel> KritikStoklar { get; set; } = new();
}

public class UserSessionModel
{
    public int UserId { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}

public class VirmanModel
{
    public int KaynakKasaId { get; set; }
    public int HedefKasaId { get; set; }
    public decimal Tutar { get; set; }
    public string? Aciklama { get; set; }
}

public class KasaHareketModel
{
    public int Id { get; set; }
    public DateTime IslemTarihi { get; set; }
    public string KasaAd { get; set; } = string.Empty;
    public string? CariUnvan { get; set; }
    public string HareketTip { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public decimal TutarTry { get; set; }
    public string? Aciklama { get; set; }
}

public class CariEkstreSatirModel
{
    public DateTime Tarih { get; set; }
    public string Islem { get; set; } = string.Empty;
    public string Referans { get; set; } = string.Empty;
    public decimal Borc { get; set; }
    public decimal Alacak { get; set; }
    public decimal Bakiye { get; set; }
}
