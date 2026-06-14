using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinansYonetim.Business.Services;
using FinansYonetim.UI.Services;

namespace FinansYonetim.UI.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private string _kullaniciAdi = "admin";
    [ObservableProperty] private string _password = "demo";
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _isBusy;

    public event EventHandler? LoginSucceeded;

    public LoginViewModel(IAuthService authService, ISessionService sessionService)
    {
        _authService = authService;
        _sessionService = sessionService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        IsBusy = true;
        try
        {
            var user = await _authService.LoginAsync(KullaniciAdi, Password);
            if (user is null)
            {
                ErrorMessage = "Kullanici adi veya sifre hatali.";
                return;
            }
            _sessionService.SetUser(user);
            LoginSucceeded?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
