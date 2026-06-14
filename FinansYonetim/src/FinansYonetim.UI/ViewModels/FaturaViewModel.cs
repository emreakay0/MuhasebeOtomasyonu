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

public partial class FaturaViewModel : ObservableObject
{
    private readonly IFaturaService _faturaService;
    private readonly ICariService _cariService;
    private readonly IStokService _stokService;
    private readonly IKasaService _kasaService;
    private readonly ISessionService _sessionService;

    public ObservableCollection<FaturaListModel> Faturalar { get; } = new();
    public ObservableCollection<CariModel> Cariler { get; } = new();
    public ObservableCollection<StokModel> Stoklar { get; } = new();
    public ObservableCollection<KasaModel> Kasalar { get; } = new();
    public ObservableCollection<FaturaKalemSatirViewModel> Kalemler { get; } = new();

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private FaturaTip _faturaTip = FaturaTip.Satis;
    [ObservableProperty] private CariModel? _seciliCari;
    [ObservableProperty] private KasaModel? _seciliKasa;
    [ObservableProperty] private StokModel? _seciliStok;
    [ObservableProperty] private decimal _miktar = 1;
    [ObservableProperty] private decimal _birimFiyat;
    [ObservableProperty] private decimal _araToplam;
    [ObservableProperty] private decimal _kdvToplam;
    [ObservableProperty] private decimal _genelToplam;

    public Array FaturaTipleri => Enum.GetValues(typeof(FaturaTip));

    public FaturaViewModel(IFaturaService faturaService, ICariService cariService, IStokService stokService,
        IKasaService kasaService, ISessionService sessionService)
    {
        _faturaService = faturaService;
        _cariService = cariService;
        _stokService = stokService;
        _kasaService = kasaService;
        _sessionService = sessionService;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        Faturalar.Clear();
        foreach (var f in await _faturaService.GetAllAsync(SearchText)) Faturalar.Add(f);
        if (Cariler.Count == 0)
        {
            foreach (var c in await _cariService.GetAllAsync()) Cariler.Add(c);
            foreach (var s in await _stokService.GetAllAsync()) Stoklar.Add(s);
            foreach (var k in await _kasaService.GetAllAsync()) Kasalar.Add(k);
            SeciliCari = Cariler.FirstOrDefault();
            SeciliKasa = Kasalar.FirstOrDefault();
        }
    }

    partial void OnSeciliStokChanged(StokModel? value)
    {
        if (value is not null)
            BirimFiyat = FaturaTip == FaturaTip.Satis ? value.SatisFiyati : value.AlisFiyati;
    }

    partial void OnFaturaTipChanged(FaturaTip value)
    {
        if (SeciliStok is not null)
            BirimFiyat = value == FaturaTip.Satis ? SeciliStok.SatisFiyati : SeciliStok.AlisFiyati;
    }

    [RelayCommand]
    private void KalemEkle()
    {
        if (SeciliStok is null) return;
        Kalemler.Add(new FaturaKalemSatirViewModel
        {
            StokId = SeciliStok.Id, StokAd = SeciliStok.Ad, KdvOrani = SeciliStok.KdvOrani,
            Miktar = Miktar, BirimFiyat = BirimFiyat
        });
        RecalcTotals();
        Miktar = 1;
    }

    [RelayCommand]
    private void KalemSil(FaturaKalemSatirViewModel? satir)
    {
        if (satir is not null) { Kalemler.Remove(satir); RecalcTotals(); }
    }

    private void RecalcTotals()
    {
        AraToplam = Kalemler.Sum(x => x.Miktar * x.BirimFiyat);
        KdvToplam = Kalemler.Sum(x => Math.Round(x.Miktar * x.BirimFiyat * x.KdvOrani / 100m, 2));
        GenelToplam = AraToplam + KdvToplam;
    }

    [RelayCommand]
    private async Task KaydetAsync()
    {
        if (SeciliCari is null || Kalemler.Count == 0) return;

        try
        {
            var result = await _faturaService.CreateAsync(new FaturaKayitModel
            {
                FaturaTip = FaturaTip, CariId = SeciliCari.Id, KasaId = SeciliKasa?.Id,
                Kalemler = Kalemler.Select(x => new FaturaKalemKayitModel
                {
                    StokId = x.StokId, Miktar = x.Miktar, BirimFiyat = x.BirimFiyat
                }).ToList()
            }, _sessionService.CurrentUser?.UserId ?? 1);

            Faturalar.Insert(0, result);
            Kalemler.Clear();
            RecalcTotals();
            MessageBox.Show($"Fatura kaydedildi: {result.FaturaNo}\nTutar: {result.GenelToplam:N2} TL", "Basarili",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Fatura", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}

public partial class FaturaKalemSatirViewModel : ObservableObject
{
    public int StokId { get; set; }
    public string StokAd { get; set; } = string.Empty;
    public decimal KdvOrani { get; set; }

    [ObservableProperty] private decimal _miktar;
    [ObservableProperty] private decimal _birimFiyat;

    public decimal SatirNet => Miktar * BirimFiyat;
    public decimal KdvTutar => Math.Round(SatirNet * KdvOrani / 100m, 2);
    public decimal SatirToplam => SatirNet + KdvTutar;
}
