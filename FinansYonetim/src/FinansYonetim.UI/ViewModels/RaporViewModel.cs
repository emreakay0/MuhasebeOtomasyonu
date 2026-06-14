using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Services;
using FinansYonetim.Core.Enums;
using System.Collections.ObjectModel;
using System.Windows;

namespace FinansYonetim.UI.ViewModels;

public partial class RaporViewModel : ObservableObject
{
    private readonly IReportService _reportService;

    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isBusy;

    public RaporViewModel(IReportService reportService)
    {
        _reportService = reportService;
    }

    [RelayCommand]
    private async Task ExportCarilerAsync()
    {
        await ExportAsync(() => _reportService.ExportCarilerExcelAsync());
    }

    [RelayCommand]
    private async Task ExportFaturalarAsync()
    {
        await ExportAsync(() => _reportService.ExportFaturalarExcelAsync());
    }

    private async Task ExportAsync(Func<Task<string>> exportFunc)
    {
        IsBusy = true;
        try
        {
            var path = await exportFunc();
            StatusMessage = $"Rapor kaydedildi: {path}";
            MessageBox.Show($"Excel raporu olusturuldu.\n\n{path}", "Rapor", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Rapor Hatasi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
