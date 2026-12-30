using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;
using TankMonitor.Data;
using TankMonitor.Views;

namespace TankMonitor.ViewModels;

public partial class ReconciliationViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    [ObservableProperty] private List<Option<int>> _tankOptions = [];
    [ObservableProperty] private int _selectedTank;
    [ObservableProperty] private string _shiftName = "شیفت روزانه";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(TankSales), nameof(Variance))] private double _openingVolume;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(TankSales), nameof(Variance))] private double _deliveriesVolume;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(TankSales), nameof(Variance))] private double _closingVolume;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Variance))] private double _dispenserSales;
    [ObservableProperty] private string _notes = "";
    [ObservableProperty] private int _days = 30;
    [ObservableProperty] private string _status = "";

    public double TankSales => OpeningVolume + DeliveriesVolume - ClosingVolume;
    public double Variance => DispenserSales - TankSales;

    public ObservableCollection<ShiftRow> History { get; } = [];

    public ReconciliationViewModel(MainViewModel main)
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
        AutoFillToday();
        RefreshHistory();
    }

    partial void OnSelectedTankChanged(int value)
    {
        AutoFillToday();
        RefreshHistory();
    }

    partial void OnDaysChanged(int value) => RefreshHistory();

    [RelayCommand]
    private void AutoFillToday()
    {
        if (SelectedTank <= 0) return;
        var from = DateTime.Today;
        var to = DateTime.Today.AddDays(1);
        var readings = _main.Db.Readings(from, to, SelectedTank);
        var deliveries = _main.Db.DeliveriesInRange(from, to, SelectedTank);

        OpeningVolume = readings.Count > 0 ? Math.Round(readings[0].Volume, 0) : 0;
        ClosingVolume = readings.Count > 0 ? Math.Round(readings[^1].Volume, 0) : 0;
        DeliveriesVolume = Math.Round(deliveries.Sum(d => d.Delivered), 0);
        Status = readings.Count > 0
            ? $"مقادیر امروز ({readings.Count} قرائت) به صورت خودکار بارگذاری شد"
            : "قرائتی برای امروز یافت نشد؛ می‌توانید مقادیر را دستی وارد کنید";
    }

    [RelayCommand]
    private void SaveShift()
    {
        if (SelectedTank <= 0) return;
        var row = new ShiftRow
        {
            ShiftDate = DateTime.Now,
            ShiftName = string.IsNullOrWhiteSpace(ShiftName) ? "شیفت روزانه" : ShiftName.Trim(),
            Tank = SelectedTank,
            OpeningVolume = OpeningVolume,
            DeliveriesVolume = DeliveriesVolume,
            ClosingVolume = ClosingVolume,
            DispenserSales = DispenserSales,
            Notes = Notes?.Trim() ?? "",
        };
        _main.Db.AddShift(row);
        Notes = "";
        Status = $"گزارش مغایرت ثبت شد (اختلاف: {row.Variance:+#,0;-#,0;0} لیتر)";
        RefreshHistory();
    }

    [RelayCommand]
    private void DeleteShift(ShiftRow? row)
    {
        if (row == null) return;
        _main.Db.DeleteShift(row.Id);
        RefreshHistory();
    }

    [RelayCommand]
    private void RefreshHistory()
    {
        History.Clear();
        var from = DateTime.Today.AddDays(-Math.Max(1, Days));
        var to = DateTime.Today.AddDays(1);
        foreach (var s in _main.Db.Shifts(from, to, null))
            History.Add(s);
    }

    private (string Title, string Subtitle, string[] Headers, IEnumerable<string[]> Data) BuildReport()
    {
        RefreshHistory();
        string[] headers = ["تاریخ", "شیفت", "مخزن", "موجودی اول دوره", "تحویل‌ها", "موجودی پایان دوره", "فروش مخزن", "فروش نازل‌ها", "مغایرت (لیتر)", "توضیحات"];
        var data = History.Select(s => new[]
        {
            s.ShamsiDate, s.ShiftName, _main.TankName(s.Tank),
            s.OpeningVolume.ToString("N0"), s.DeliveriesVolume.ToString("N0"), s.ClosingVolume.ToString("N0"),
            s.TankSales.ToString("N0"), s.DispenserSales.ToString("N0"), s.Variance.ToString("+#,0;-#,0;0"), s.Notes,
        });
        return ("گزارش مغایرت‌گیری شیفتی و روزانه", $"{Days} روز گذشته — {_main.Customer}", headers, data);
    }

    [RelayCommand]
    private void ExportPdf()
    {
        var (t, s, h, d) = BuildReport();
        ReportPrinter.ExportPdf(t, s, h, d);
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var (t, s, h, d) = BuildReport();
        ReportExporter.ExportExcel(t, s, h, d);
    }

    [RelayCommand]
    private void Print()
    {
        var (t, s, h, d) = BuildReport();
        ReportPrinter.Print(t, s, h, d);
    }
}
