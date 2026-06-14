using FinansYonetim.Business;
using FinansYonetim.Business.Services;
using FinansYonetim.DataAccess;
using FinansYonetim.UI.Services;
using FinansYonetim.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using System.Windows.Threading;

namespace FinansYonetim.UI;

public partial class App : Application
{
    private IHost? _host;
    private IServiceScope? _scope;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show(args.Exception.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        try
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices(services =>
                {
                    services.AddDataAccess();
                    services.AddBusiness();
                    services.AddSingleton<ISessionService, SessionService>();

                    services.AddTransient<LoginViewModel>();
                    services.AddTransient<LoginWindow>();
                    services.AddTransient<MainViewModel>();
                    services.AddTransient<MainWindow>();
                    services.AddTransient<DashboardViewModel>();
                    services.AddTransient<CariViewModel>();
                    services.AddTransient<StokViewModel>();
                    services.AddTransient<KasaViewModel>();
                    services.AddTransient<FaturaViewModel>();
                    services.AddTransient<RaporViewModel>();
                    services.AddTransient<UserViewModel>();
                })
                .Build();

            await _host.StartAsync();

            _scope = _host.Services.CreateScope();
            var sp = _scope.ServiceProvider;

            await sp.GetRequiredService<IDbInitializer>().InitializeAsync();

            // Login ilk acilan pencere oldugu icin MainWindow sayilir;
            // OnMainWindowClose modunda giris kapaninca uygulama da kapanir.
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var login = sp.GetRequiredService<LoginWindow>();
            if (login.ShowDialog() != true)
            {
                Shutdown();
                return;
            }

            var mainWindow = sp.GetRequiredService<MainWindow>();
            mainWindow.DataContext = sp.GetRequiredService<MainViewModel>();
            MainWindow = mainWindow;
            mainWindow.Show();
            mainWindow.Activate();

            ShutdownMode = ShutdownMode.OnMainWindowClose;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Baslatma Hatasi", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        _scope?.Dispose();
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
        base.OnExit(e);
    }
}
