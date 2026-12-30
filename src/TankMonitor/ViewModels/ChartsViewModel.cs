using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;
using TankMonitor.Views;

namespace TankMonitor.ViewModels;

public enum ChartMetric { Volume, Water, Temp }

public partial class ChartsViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    public static Option<int>[] RangeOptions { get; } =
    [
        new(1, "۲۴ ساعت گذشته"),
        new(7, "۷ روز گذشته"),
        new(30, "۳۰ روز گذشته"),
    ];

    public static Option<ChartMetric>[] MetricOptions { get; } =
    [
        new(ChartMetric.Volume, "موجودی سوخت (لیتر)"),
        new(ChartMetric.Water, "ارتفاع آب (mm)"),
        new(ChartMetric.Temp, "دمای سوخت (°C)"),
    ];

    [ObservableProperty] private List<Option<int>> _tankOptions = [];
    [ObservableProperty] private int _selectedTank;
    [ObservableProperty] private int _days = 7;
    [ObservableProperty] private ChartMetric _metric = ChartMetric.Volume;

    [ObservableProperty] private IReadOnlyList<ChartPoint> _points = [];
    [ObservableProperty] private Brush _strokeBrush = Brushes.RoyalBlue;
    [ObservableProperty] private string _unit = "لیتر";
    [ObservableProperty] private string _minText = "-";
    [ObservableProperty] private string _maxText = "-";
    [ObservableProperty] private string _avgText = "-";
    [ObservableProperty] private string _burnRateText = "-";
    [ObservableProperty] private string _forecastText = "-";

    public ChartsViewModel(MainViewModel main)
    {
        _main = main;
        RefreshTankOptions();
    }

    public void RefreshTankOptions()
    {
        TankOptions = _main.Settings.Tanks.OrderBy(t => t.Number)
            .Select(t => new Option<int>(t.Number, $"{t.Number} - {t.Name}")).ToList();
        if (TankOptions.Count > 0 && TankOptions.All(o => o.Value != SelectedTank))
            SelectedTank = TankOptions[0].Value;
        Refresh();
    }

    partial void OnSelectedTankChanged(int value) => Refresh();
    partial void OnDaysChanged(int value) => Refresh();
    partial void OnMetricChanged(ChartMetric value) => Refresh();

    [RelayCommand]
    private void Refresh()
    {
        if (SelectedTank <= 0) { Points = []; return; }

        var to = DateTime.Now.AddMinutes(1);
        var from = Days <= 1 ? DateTime.Now.AddHours(-24) : DateTime.Today.AddDays(1 - Days);
        var rows = _main.Db.Readings(from, to, SelectedTank);

        var tankCfg = _main.Settings.Tanks.FirstOrDefault(t => t.Number == SelectedTank);
        (Unit, StrokeBrush) = Metric switch
        {
            ChartMetric.Water => ("mm", new SolidColorBrush(Color.FromRgb(0x02, 0x84, 0xC7))),
            ChartMetric.Temp => ("°C", new SolidColorBrush(Color.FromRgb(0xD9, 0x77, 0x06))),
            _ => ("لیتر", tankCfg != null ? Labels.FuelBrush(tankCfg.Fuel) : new SolidColorBrush(Color.FromRgb(0x25, 0x63, 0xEB))),
        };

        // Downsample smoothly if > 500 points so rendering stays instantaneous
        var list = new List<ChartPoint>(Math.Min(rows.Count, 500));
        int step = Math.Max(1, rows.Count / 500);
        for (int i = 0; i < rows.Count; i += step)
        {
            var r = rows[i];
            double val = Metric switch
            {
                ChartMetric.Water => r.Water,
                ChartMetric.Temp => r.Temp,
                _ => r.Volume,
            };
            list.Add(new ChartPoint(r.Time, val));
        }
        Points = list;

        if (list.Count == 0)
        {
            MinText = MaxText = AvgText = BurnRateText = ForecastText = "بدون داده";
            return;
        }

        string fmt = Metric == ChartMetric.Volume ? "N0" : "N1";
        MinText = $"{list.Min(p => p.Value).ToString(fmt)} {Unit}";
        MaxText = $"{list.Max(p => p.Value).ToString(fmt)} {Unit}";
        AvgText = $"{list.Average(p => p.Value).ToString(fmt)} {Unit}";

        // Estimate hourly consumption from negative deltas (ignoring tanker delivery spikes)
        double consumed = 0;
        double hours = 0;
        for (int i = 1; i < rows.Count; i++)
        {
            double dv = rows[i - 1].Volume - rows[i].Volume;
            double dt = (rows[i].Time - rows[i - 1].Time).TotalHours;
            if (dv > 0 && dt > 0 && dt < 12)
            {
                consumed += dv;
                hours += dt;
            }
        }
        double burnPerHour = hours > 0.05 ? consumed / hours : 0;
        BurnRateText = burnPerHour > 1 ? $"{burnPerHour:N0} لیتر/ساعت" : "کم / ناچیز";

        if (burnPerHour > 5 && tankCfg != null)
        {
            double floorVol = tankCfg.Capacity * (Math.Clamp(tankCfg.LowLevelPercent, 0, 90) / 100.0);
            double usable = Math.Max(0, rows[^1].Volume - floorVol);
            double hrsLeft = usable / burnPerHour;
            ForecastText = hrsLeft < 48 ? $"{hrsLeft:0} ساعت تا حداقل مجاز" : $"{hrsLeft / 24.0:0.#} روز تا حداقل مجاز";
        }
        else
        {
            ForecastText = "پایدار";
        }
    }
}
