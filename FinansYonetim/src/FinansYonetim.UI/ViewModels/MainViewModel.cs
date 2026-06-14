using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinansYonetim.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows.Threading;

namespace FinansYonetim.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ISessionService _sessionService;
    private readonly DispatcherTimer _clockTimer;

    [ObservableProperty] private object? _currentView;
    [ObservableProperty] private string _pageTitle = "Dashboard";
    [ObservableProperty] private string _pageSubtitle = "Finansal ozet ve performans";
    [ObservableProperty] private string _activeMenu = "Dashboard";
    [ObservableProperty] private string _currentTime = DateTime.Now.ToString("dd MMM yyyy, HH:mm");

    public string UserDisplayName => _sessionService.CurrentUser?.AdSoyad ?? "Kullanici";
    public string UserRole => _sessionService.CurrentUser?.Rol ?? "";
    public string UserInitials => GetInitials(UserDisplayName);
    public bool IsAdmin => string.Equals(_sessionService.CurrentUser?.Rol, "Admin", StringComparison.OrdinalIgnoreCase);

    public ObservableCollection<NavItemModel> MenuItems { get; } = new();

    public MainViewModel(IServiceProvider serviceProvider, ISessionService sessionService, DashboardViewModel dashboard)
    {
        _serviceProvider = serviceProvider;
        _sessionService = sessionService;
        _currentView = dashboard;
        BuildMenu();

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
        _clockTimer.Tick += (_, _) => CurrentTime = DateTime.Now.ToString("dd MMM yyyy, HH:mm");
        _clockTimer.Start();
    }

    private void BuildMenu()
    {
        MenuItems.Clear();
        MenuItems.Add(new("Dashboard", "Dashboard", "Ozet ve grafikler", "\uE9D9"));
        MenuItems.Add(new("Cari", "Cari Hesaplar", "Musteri / tedarikci", "\uE716"));
        MenuItems.Add(new("Stok", "Stok", "Urun kartlari", "\uE7BF"));
        MenuItems.Add(new("Kasa", "Kasa & Banka", "Nakit ve virman", "\uE825"));
        MenuItems.Add(new("Fatura", "Faturalar", "Satis ve alis", "\uE8A5"));
        MenuItems.Add(new("Rapor", "Raporlar", "Excel export", "\uE9F9"));
        if (IsAdmin)
            MenuItems.Add(new("Kullanicilar", "Kullanicilar", "Yetki yonetimi", "\uE77B"));
    }

    [RelayCommand]
    private void Navigate(string page)
    {
        ActiveMenu = page;
        CurrentView = page switch
        {
            "Dashboard" => _serviceProvider.GetRequiredService<DashboardViewModel>(),
            "Cari" => _serviceProvider.GetRequiredService<CariViewModel>(),
            "Stok" => _serviceProvider.GetRequiredService<StokViewModel>(),
            "Kasa" => _serviceProvider.GetRequiredService<KasaViewModel>(),
            "Fatura" => _serviceProvider.GetRequiredService<FaturaViewModel>(),
            "Rapor" => _serviceProvider.GetRequiredService<RaporViewModel>(),
            "Kullanicilar" => _serviceProvider.GetRequiredService<UserViewModel>(),
            _ => _serviceProvider.GetRequiredService<DashboardViewModel>()
        };

        var nav = MenuItems.FirstOrDefault(x => x.Key == page);
        PageTitle = nav?.Title ?? page;
        PageSubtitle = nav?.Subtitle ?? string.Empty;
    }

    private static string GetInitials(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return "U";
        if (parts.Length == 1) return parts[0][..1].ToUpperInvariant();
        return $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant();
    }
}

public class NavItemModel
{
    public NavItemModel(string key, string title, string subtitle, string icon)
    {
        Key = key;
        Title = title;
        Subtitle = subtitle;
        Icon = icon;
    }

    public string Key { get; }
    public string Title { get; }
    public string Subtitle { get; }
    public string Icon { get; }
}
