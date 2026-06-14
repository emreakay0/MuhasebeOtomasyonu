using FinansYonetim.Business.Models;

namespace FinansYonetim.Business.Services;

public interface IAuthService
{
    Task<UserSessionModel?> LoginAsync(string kullaniciAdi, string password, CancellationToken cancellationToken = default);
}

public interface ICariService
{
    Task<IReadOnlyList<CariModel>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<CariModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CariModel> CreateAsync(CariKayitModel model, CancellationToken cancellationToken = default);
    Task<CariModel> UpdateAsync(int id, CariKayitModel model, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CariEkstreSatirModel>> GetEkstreAsync(int cariId, CancellationToken cancellationToken = default);
}

public interface IStokService
{
    Task<IReadOnlyList<StokModel>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<StokModel> CreateAsync(StokKayitModel model, CancellationToken cancellationToken = default);
    Task<StokModel> UpdateAsync(int id, StokKayitModel model, CancellationToken cancellationToken = default);
}

public interface IKasaService
{
    Task<IReadOnlyList<KasaModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KasaHareketModel>> GetHareketlerAsync(CancellationToken cancellationToken = default);
    Task VirmanAsync(VirmanModel model, int userId, CancellationToken cancellationToken = default);
}

public interface IFaturaService
{
    Task<IReadOnlyList<FaturaListModel>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<FaturaListModel> CreateAsync(FaturaKayitModel model, int userId, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<DashboardModel> GetAsync(CancellationToken cancellationToken = default);
}

public interface IReportService
{
    Task<string> ExportCarilerExcelAsync(CancellationToken cancellationToken = default);
    Task<string> ExportFaturalarExcelAsync(CancellationToken cancellationToken = default);
}

public interface IDbInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    int DefaultUserId { get; }
}
