namespace FinansYonetim.Core.Entities;

public class AppUser : BaseEntity
{
    public string KullaniciAdi { get; set; } = string.Empty;

    public string AdSoyad { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Rol { get; set; } = "Kullanici";

    public bool IsActive { get; set; } = true;

    public DateTime? LastLoginAt { get; set; }

    public ICollection<Fatura> OlusturduguFaturalar { get; set; } = new List<Fatura>();

    public ICollection<KasaHareket> KasaHareketleri { get; set; } = new List<KasaHareket>();

    public ICollection<AuditLog> AuditKayitlari { get; set; } = new List<AuditLog>();
}
