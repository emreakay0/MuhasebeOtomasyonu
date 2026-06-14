using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Services;
using FinansYonetim.Core.Enums;
using FinansYonetim.UI.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace FinansYonetim.UI.ViewModels;

public partial class KasaViewModel : ObservableObject
{
    private readonly IKasaService _kasaService;
    private readonly ISessionService _sessionService;

    public ObservableCollection<KasaModel> Kasalar { get; } = new();
    public ObservableCollection<KasaHareketModel> Hareketler { get; } = new();

    [ObservableProperty] private KasaModel? _kaynakKasa;
    [ObservableProperty] private KasaModel? _hedefKasa;
    [ObservableProperty] private decimal _virmanTutar;
    [ObservableProperty] private string _virmanAciklama = string.Empty;
    [ObservableProperty] private int _selectedTab;

    public KasaViewModel(IKasaService kasaService, ISessionService sessionService)
    {
        _kasaService = kasaService;
        _sessionService = sessionService;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        Kasalar.Clear();
        Hareketler.Clear();
        foreach (var k in await _kasaService.GetAllAsync()) Kasalar.Add(k);
        foreach (var h in await _kasaService.GetHareketlerAsync()) Hareketler.Add(h);
        KaynakKasa ??= Kasalar.FirstOrDefault();
        HedefKasa ??= Kasalar.Skip(1).FirstOrDefault();
    }

    [RelayCommand]
    private async Task VirmanAsync()
    {
        if (KaynakKasa is null || HedefKasa is null)
        {
            MessageBox.Show("Kaynak ve hedef kasa secin.", "Virman", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            await _kasaService.VirmanAsync(new VirmanModel
            {
                KaynakKasaId = KaynakKasa.Id,
                HedefKasaId = HedefKasa.Id,
                Tutar = VirmanTutar,
                Aciklama = VirmanAciklama
            }, _sessionService.CurrentUser?.UserId ?? 1);

            MessageBox.Show("Virman basariyla tamamlandi.", "Basarili", MessageBoxButton.OK, MessageBoxImage.Information);
            VirmanTutar = 0;
            await LoadAsync();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Virman", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
