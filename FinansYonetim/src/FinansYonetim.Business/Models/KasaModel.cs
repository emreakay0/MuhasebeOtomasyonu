using FinansYonetim.Core.Enums;

namespace FinansYonetim.Business.Models;

public class KasaModel
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public KasaTip KasaTip { get; set; }
    public ParaBirimi ParaBirimi { get; set; }
    public decimal Bakiye { get; set; }
    public string? BankaAdi { get; set; }
}
