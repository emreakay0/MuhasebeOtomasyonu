using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace FinansYonetim.UI.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    [ObservableProperty] private DashboardModel? _data;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private ISeries[] _salesSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _gelirGiderSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _cariSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _salesXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _gelirGiderXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _gelirGiderYAxes = Array.Empty<Axis>();
    [ObservableProperty] private string _gelirTrendText = string.Empty;
    [ObservableProperty] private string _giderTrendText = string.Empty;
    [ObservableProperty] private string _karTrendText = string.Empty;

    public DashboardViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            Data = await _dashboardService.GetAsync();
            BuildCharts(Data);
            BuildTrends(Data);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void BuildCharts(DashboardModel data)
    {
        var labels = data.AylikSatisGrafik.Select(x => x.Label).ToArray();

        SalesSeries = new ISeries[]
        {
            new LineSeries<decimal>
            {
                Values = data.AylikSatisGrafik.Select(x => x.Value).ToArray(),
                Fill = new SolidColorPaint(SKColor.Parse("#3B82F6").WithAlpha(40)),
                Stroke = new SolidColorPaint(SKColor.Parse("#60A5FA"), 3),
                GeometryFill = new SolidColorPaint(SKColor.Parse("#3B82F6")),
                GeometryStroke = new SolidColorPaint(SKColor.Parse("#F8FAFC"), 2),
                LineSmoothness = 0.35,
                Name = "Satis"
            }
        };

        GelirGiderSeries = new ISeries[]
        {
            new ColumnSeries<decimal>
            {
                Name = "Gelir",
                Values = data.AylikSatisGrafik.Select(x => x.Value).ToArray(),
                Fill = new SolidColorPaint(SKColor.Parse("#22C55E")),
                MaxBarWidth = 32
            },
            new ColumnSeries<decimal>
            {
                Name = "Gider",
                Values = data.AylikAlisGrafik.Select(x => x.Value).ToArray(),
                Fill = new SolidColorPaint(SKColor.Parse("#EF4444")),
                MaxBarWidth = 32
            }
        };

        var pieColors = new[] { "#3B82F6", "#22C55E", "#F59E0B", "#8B5CF6", "#EC4899" };
        CariSeries = data.EnCokSatanCariler.Select((x, i) => (ISeries)new PieSeries<decimal>
        {
            Values = new[] { x.Value },
            Name = x.Label,
            Fill = new SolidColorPaint(SKColor.Parse(pieColors[i % pieColors.Length])),
            DataLabelsPaint = new SolidColorPaint(SKColor.Parse("#F8FAFC")),
            DataLabelsSize = 11
        }).ToArray();

        var axisStyle = new SolidColorPaint(SKColor.Parse("#94A3B8"));
        var gridStyle = new SolidColorPaint(SKColor.Parse("#334155"));

        SalesXAxes = new[] { new Axis { Labels = labels, LabelsPaint = axisStyle, SeparatorsPaint = gridStyle } };
        GelirGiderXAxes = new[] { new Axis { Labels = labels, LabelsPaint = axisStyle } };
        GelirGiderYAxes = new[] { new Axis { LabelsPaint = axisStyle, SeparatorsPaint = gridStyle } };
    }

    private void BuildTrends(DashboardModel data)
    {
        GelirTrendText = FormatTrend(data.AylikSatisGrafik);
        GiderTrendText = FormatTrend(data.AylikAlisGrafik);

        if (data.AylikSatisGrafik.Count >= 2 && data.AylikAlisGrafik.Count >= 2)
        {
            var lastKar = data.AylikSatisGrafik[^1].Value - data.AylikAlisGrafik[^1].Value;
            var prevKar = data.AylikSatisGrafik[^2].Value - data.AylikAlisGrafik[^2].Value;
            KarTrendText = FormatTrendValue(lastKar, prevKar);
        }
    }

    private static string FormatTrend(IReadOnlyList<ChartPointModel> points)
    {
        if (points.Count < 2) return string.Empty;
        return FormatTrendValue(points[^1].Value, points[^2].Value);
    }

    private static string FormatTrendValue(decimal current, decimal previous)
    {
        if (previous == 0) return current > 0 ? "Yeni donem" : string.Empty;
        var pct = (current - previous) / previous * 100;
        return pct >= 0 ? $"+{pct:N1}% onceki aya gore" : $"{pct:N1}% onceki aya gore";
    }
}
