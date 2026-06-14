using FinansYonetim.Business.Models;

namespace FinansYonetim.UI.Services;

public interface ISessionService
{
    UserSessionModel? CurrentUser { get; }
    void SetUser(UserSessionModel user);
    void Clear();
}

public class SessionService : ISessionService
{
    public UserSessionModel? CurrentUser { get; private set; }

    public void SetUser(UserSessionModel user) => CurrentUser = user;

    public void Clear() => CurrentUser = null;
}
