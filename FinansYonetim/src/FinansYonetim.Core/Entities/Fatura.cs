using FinansYonetim.Core.Enums;

namespace FinansYonetim.Core.Entities;

public class Fatura : BaseEntity
{
    public int CariId { get; set; }

    public Cari Cari { get; set; } = null!;

    public string FaturaNo { get; set; } = string.Empty;

    public FaturaTip FaturaTip { get; set; }

    public FaturaDurum Durum { get; set; } = FaturaDurum.Taslak;

    public DateTime FaturaTarihi { get; set; } = DateTime.UtcNow;

    public DateTime? VadeTarihi { get; set; }

    public ParaBirimi ParaBirimi { get; set; } = ParaBirimi.TRY;

    public decimal DovizKuru { get; set; } = 1m;

    public decimal AraToplam { get; set; }

    public decimal KdvToplam { get; set; }

    public decimal GenelToplam { get; set; }

    public decimal GenelToplamTry { get; set; }

    public string? Aciklama { get; set; }

    public int? KasaId { get; set; }

    public Kasa? Kasa { get; set; }

    public int OlusturanKullaniciId { get; set; }

    public AppUser OlusturanKullanici { get; set; } = null!;

    public ICollection<FaturaKalem> Kalemler { get; set; } = new List<FaturaKalem>();

    public ICollection<KasaHareket> KasaHareketleri { get; set; } = new List<KasaHareket>();
}
