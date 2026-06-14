using FinansYonetim.Core.Enums;

namespace FinansYonetim.Business.Models;

public class FaturaListModel
{
    public int Id { get; set; }
    public string FaturaNo { get; set; } = string.Empty;
    public FaturaTip FaturaTip { get; set; }
    public FaturaDurum Durum { get; set; }
    public DateTime FaturaTarihi { get; set; }
    public string CariUnvan { get; set; } = string.Empty;
    public decimal GenelToplam { get; set; }
    public ParaBirimi ParaBirimi { get; set; }
}

public class FaturaKalemKayitModel
{
    public int StokId { get; set; }
    public decimal Miktar { get; set; }
    public decimal BirimFiyat { get; set; }
}

public class FaturaKayitModel
{
    public FaturaTip FaturaTip { get; set; } = FaturaTip.Satis;
    public int CariId { get; set; }
    public int? KasaId { get; set; }
    public ParaBirimi ParaBirimi { get; set; } = ParaBirimi.TRY;
    public decimal DovizKuru { get; set; } = 1m;
    public string? Aciklama { get; set; }
    public List<FaturaKalemKayitModel> Kalemler { get; set; } = new();
}
