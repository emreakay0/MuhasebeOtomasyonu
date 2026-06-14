using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Services;
using FinansYonetim.Core.Enums;
using System.Collections.ObjectModel;
using System.Windows;

namespace FinansYonetim.UI.ViewModels;

public partial class CariViewModel : ObservableObject
{
    private readonly ICariService _cariService;

    public ObservableCollection<CariModel> Cariler { get; } = new();
    public ObservableCollection<CariEkstreSatirModel> Ekstre { get; } = new();

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private CariModel? _selectedCari;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private int _editId;
    [ObservableProperty] private string _kod = string.Empty;
    [ObservableProperty] private string _unvan = string.Empty;
    [ObservableProperty] private string _vergiNo = string.Empty;
    [ObservableProperty] private string _telefon = string.Empty;
    [ObservableProperty] private CariTip _cariTip = CariTip.Musteri;
    [ObservableProperty] private ParaBirimi _paraBirimi = ParaBirimi.TRY;
    [ObservableProperty] private decimal _riskLimiti;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public Array CariTipleri => Enum.GetValues(typeof(CariTip));
    public Array ParaBirimleri => Enum.GetValues(typeof(ParaBirimi));

    public CariViewModel(ICariService cariService)
    {
        _cariService = cariService;
        _ = LoadAsync();
    }

    partial void OnSelectedCariChanged(CariModel? value)
    {
        if (value is null) return;
        _ = LoadEkstreAsync(value.Id);
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        Cariler.Clear();
        foreach (var item in await _cariService.GetAllAsync(SearchText))
            Cariler.Add(item);
    }

    [RelayCommand]
    private async Task SearchAsync() => await LoadAsync();

    [RelayCommand]
    private void NewCari()
    {
        IsEditing = true;
        EditId = 0;
        Kod = Unvan = VergiNo = Telefon = string.Empty;
        RiskLimiti = 0;
        CariTip = CariTip.Musteri;
    }

    [RelayCommand]
    private void EditCari(CariModel? cari)
    {
        if (cari is null) return;
        IsEditing = true;
        EditId = cari.Id;
        Kod = cari.Kod;
        Unvan = cari.Unvan;
        VergiNo = cari.VergiNo ?? string.Empty;
        Telefon = cari.Telefon ?? string.Empty;
        CariTip = cari.CariTip;
        ParaBirimi = cari.ParaBirimi;
        RiskLimiti = cari.RiskLimiti;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            var model = new CariKayitModel
            {
                Kod = Kod, Unvan = Unvan,
                VergiNo = string.IsNullOrWhiteSpace(VergiNo) ? null : VergiNo,
                Telefon = string.IsNullOrWhiteSpace(Telefon) ? null : Telefon,
                CariTip = CariTip, ParaBirimi = ParaBirimi, RiskLimiti = RiskLimiti
            };

            if (EditId == 0)
            {
                var created = await _cariService.CreateAsync(model);
                Cariler.Insert(0, created);
                StatusMessage = "Cari olusturuldu.";
            }
            else
            {
                var updated = await _cariService.UpdateAsync(EditId, model);
                var idx = Cariler.ToList().FindIndex(x => x.Id == EditId);
                if (idx >= 0) Cariler[idx] = updated;
                StatusMessage = "Cari guncellendi.";
            }

            IsEditing = false;
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Cari", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(CariModel? cari)
    {
        if (cari is null) return;
        if (MessageBox.Show($"{cari.Unvan} silinsin mi?", "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        try
        {
            await _cariService.DeleteAsync(cari.Id);
            Cariler.Remove(cari);
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Cari", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async Task LoadEkstreAsync(int cariId)
    {
        Ekstre.Clear();
        foreach (var s in await _cariService.GetEkstreAsync(cariId))
            Ekstre.Add(s);
    }
}
