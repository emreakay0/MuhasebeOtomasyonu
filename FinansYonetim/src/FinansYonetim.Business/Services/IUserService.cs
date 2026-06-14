using FinansYonetim.Business.Models;

namespace FinansYonetim.Business.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserModel> CreateAsync(UserKayitModel model, CancellationToken cancellationToken = default);
    Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
