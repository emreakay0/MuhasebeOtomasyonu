using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace FinansYonetim.UI.ViewModels;

public partial class StokViewModel : ObservableObject
{
    private readonly IStokService _stokService;

    public ObservableCollection<StokModel> Stoklar { get; } = new();

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private int _editId;
    [ObservableProperty] private string _kod = string.Empty;
    [ObservableProperty] private string _ad = string.Empty;
    [ObservableProperty] private string _birim = "Adet";
    [ObservableProperty] private decimal _mevcutMiktar;
    [ObservableProperty] private decimal _kritikSeviye = 5;
    [ObservableProperty] private decimal _alisFiyati;
    [ObservableProperty] private decimal _satisFiyati;
    [ObservableProperty] private decimal _kdvOrani = 20;

    public StokViewModel(IStokService stokService)
    {
        _stokService = stokService;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        Stoklar.Clear();
        foreach (var s in await _stokService.GetAllAsync(SearchText)) Stoklar.Add(s);
    }

    [RelayCommand]
    private void NewStok()
    {
        IsEditing = true; EditId = 0;
        Kod = Ad = string.Empty; Birim = "Adet";
        MevcutMiktar = AlisFiyati = SatisFiyati = 0; KritikSeviye = 5; KdvOrani = 20;
    }

    [RelayCommand]
    private void EditStok(StokModel? stok)
    {
        if (stok is null) return;
        IsEditing = true; EditId = stok.Id;
        Kod = stok.Kod; Ad = stok.Ad; Birim = stok.Birim;
        MevcutMiktar = stok.MevcutMiktar; KritikSeviye = stok.KritikStokSeviyesi;
        AlisFiyati = stok.AlisFiyati; SatisFiyati = stok.SatisFiyati; KdvOrani = stok.KdvOrani;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            var model = new StokKayitModel
            {
                Kod = Kod, Ad = Ad, Birim = Birim, MevcutMiktar = MevcutMiktar,
                KritikStokSeviyesi = KritikSeviye, AlisFiyati = AlisFiyati,
                SatisFiyati = SatisFiyati, KdvOrani = KdvOrani
            };

            if (EditId == 0)
            {
                var created = await _stokService.CreateAsync(model);
                Stoklar.Insert(0, created);
            }
            else
            {
                var updated = await _stokService.UpdateAsync(EditId, model);
                var idx = Stoklar.ToList().FindIndex(x => x.Id == EditId);
                if (idx >= 0) Stoklar[idx] = updated;
            }

            IsEditing = false;
            await LoadAsync();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Stok", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
