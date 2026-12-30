using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;
using TankMonitor.Data;
using TankMonitor.Views;

namespace TankMonitor.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    public static Option<bool>[] Kinds { get; } = [new(true, "خلاصه روزانه (آخرین موجودی هر روز)"), new(false, "همه داده‌های ثبت‌شده")];

    [ObservableProperty] private List<Option<int?>> _tankOptions = [];
    [ObservableProperty] private int? _selectedTank;
    [ObservableProperty] private bool _dailySummary = true;
    [ObservableProperty] private int _days = 7;

    public ObservableCollection<ReadingRow> Rows { get; } = [];

    public ReportsViewModel(MainViewModel main)
    {
        _main = main;
        RefreshTankOptions();
    }

    public void RefreshTankOptions()
    {
        TankOptions = _main.TankOptions();
        SelectedTank = null;
    }

    partial void OnSelectedTankChanged(int? value) => Show();
    partial void OnDailySummaryChanged(bool value) => Show();
    partial void OnDaysChanged(int value) => Show();

    [RelayCommand]
    private void Show()
    {
        var from = DateTime.Today.AddDays(1 - Math.Max(1, Days));
        var to = DateTime.Today.AddDays(1);
        Rows.Clear();
        var rows = DailySummary ? _main.Db.DailyLast(from, to, SelectedTank) : _main.Db.Readings(from, to, SelectedTank);
        foreach (var r in rows) Rows.Add(r);
    }

    [RelayCommand]
    private void Print()
    {
        Show();
        var title = DailySummary ? "گزارش موجودی روزانه مخازن" : "گزارش داده‌های مخازن";
        ReportPrinter.Print(title, $"{Days} روز گذشته - {_main.Customer}",
            ["زمان", "مخزن", "حجم (لیتر)", "حجم استاندارد", "فضای خالی", "ارتفاع سوخت", "ارتفاع آب", "حجم آب", "دما °C"],
            Rows.Select(r => new[]
            {
                r.ShamsiTime, _main.TankName(r.Tank), r.Volume.ToString("N0"), r.TcVolume.ToString("N0"), r.Ullage.ToString("N0"),
                r.Height.ToString("N1"), r.Water.ToString("N1"), r.WaterVolume.ToString("N0"), r.Temp.ToString("N1"),
            }));
    }
}
