using FinansYonetim.Core.Enums;

namespace FinansYonetim.Core.Entities;

public class KasaHareket : BaseEntity
{
    public int KasaId { get; set; }

    public Kasa Kasa { get; set; } = null!;

    public int? CariId { get; set; }

    public Cari? Cari { get; set; }

    public int? FaturaId { get; set; }

    public Fatura? Fatura { get; set; }

    public KasaHareketTip HareketTip { get; set; }

    public decimal Tutar { get; set; }

    public ParaBirimi ParaBirimi { get; set; } = ParaBirimi.TRY;

    public decimal DovizKuru { get; set; } = 1m;

    public decimal TutarTry { get; set; }

    public string? Aciklama { get; set; }

    public DateTime IslemTarihi { get; set; } = DateTime.UtcNow;

    /// <summary>Kasalar arası virman işlemlerini eşleştirmek için.</summary>
    public Guid? VirmanGrupId { get; set; }

    public int OlusturanKullaniciId { get; set; }

    public AppUser OlusturanKullanici { get; set; } = null!;
}
