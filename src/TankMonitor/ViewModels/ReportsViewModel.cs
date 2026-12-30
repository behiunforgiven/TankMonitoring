using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;
using TankMonitor.Data;
using TankMonitor.Views;

namespace TankMonitor.ViewModels;

public enum ReportKind
{
    DailySummary,
    AllReadings,
    DeliveryVarianceSummary,
    AlarmHistory,
}

public sealed record DeliveryVarianceRow(
    string TankName, string FuelLabel, int DeliveryCount,
    double TotalGross, double TotalTc, double TotalManifest, double TotalVariance);

public partial class ReportsViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    public static Option<ReportKind>[] Kinds { get; } =
    [
        new(ReportKind.DailySummary, "خلاصه روزانه (آخرین موجودی هر روز)"),
        new(ReportKind.AllReadings, "همه داده‌های ثبت‌شده"),
        new(ReportKind.DeliveryVarianceSummary, "خلاصه کسری / اضافه‌بار بارنامه‌ها"),
        new(ReportKind.AlarmHistory, "تاریخچه هشدارها و آلارم‌ها"),
    ];

    [ObservableProperty] private List<Option<int?>> _tankOptions = [];
    [ObservableProperty] private int? _selectedTank;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsReadingReport), nameof(IsVarianceReport), nameof(IsAlarmReport))]
    private ReportKind _kind = ReportKind.DailySummary;
    [ObservableProperty] private int _days = 7;
    [ObservableProperty] private string _status = "";

    public bool IsReadingReport => Kind is ReportKind.DailySummary or ReportKind.AllReadings;
    public bool IsVarianceReport => Kind == ReportKind.DeliveryVarianceSummary;
    public bool IsAlarmReport => Kind == ReportKind.AlarmHistory;

    public ObservableCollection<ReadingRow> Rows { get; } = [];
    public ObservableCollection<DeliveryVarianceRow> VarianceRows { get; } = [];
    public ObservableCollection<AlarmRow> AlarmRows { get; } = [];

    public ReportsViewModel(MainViewModel main)
    {
        _main = main;
        RefreshTankOptions();
        Show();
    }

    public void RefreshTankOptions()
    {
        TankOptions = _main.TankOptions();
        SelectedTank = null;
    }

    partial void OnSelectedTankChanged(int? value) => Show();
    partial void OnKindChanged(ReportKind value) => Show();
    partial void OnDaysChanged(int value) => Show();

    [RelayCommand]
    private void Show()
    {
        var from = DateTime.Today.AddDays(1 - Math.Max(1, Days));
        var to = DateTime.Today.AddDays(1);

        Rows.Clear();
        VarianceRows.Clear();
        AlarmRows.Clear();

        switch (Kind)
        {
            case ReportKind.DailySummary:
            case ReportKind.AllReadings:
                var rows = Kind == ReportKind.DailySummary
                    ? _main.Db.DailyLast(from, to, SelectedTank)
                    : _main.Db.Readings(from, to, SelectedTank);
                foreach (var r in rows) Rows.Add(r);
                Status = Rows.Count == 0 ? "داده‌ای برای این بازه ثبت نشده است" : $"{Rows.Count:N0} ردیف نمایش داده شد";
                break;

            case ReportKind.DeliveryVarianceSummary:
                var deliveries = _main.Db.DeliveriesInRange(from, to, SelectedTank);
                foreach (var g in deliveries.GroupBy(d => d.Tank).OrderBy(g => g.Key))
                {
                    var cfg = _main.Settings.Tanks.FirstOrDefault(t => t.Number == g.Key);
                    double gross = g.Sum(d => d.Delivered);
                    double tc = g.Sum(d => d.DeliveredTc);
                    double manifest = g.Sum(d => double.TryParse(d.TruckVolume, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var mv) ? mv : 0);
                    double variance = manifest > 0 ? gross - manifest : 0;
                    VarianceRows.Add(new DeliveryVarianceRow(
                        cfg?.Name ?? $"مخزن {g.Key}",
                        cfg != null ? Labels.Fuel(cfg.Fuel) : "-",
                        g.Count(), gross, tc, manifest, variance));
                }
                Status = VarianceRows.Count == 0 ? "تحویلی در این بازه ثبت نشده است" : $"{VarianceRows.Count} مخزن خلاصه‌سازی شد";
                break;

            case ReportKind.AlarmHistory:
                var alarms = _main.Db.Alarms(from, to, SelectedTank);
                foreach (var a in alarms) AlarmRows.Add(a);
                Status = AlarmRows.Count == 0 ? "هشداری در این بازه ثبت نشده است" : $"{AlarmRows.Count:N0} هشدار ثبت شده است";
                break;
        }
    }

    private (string Title, string Subtitle, string[] Headers, IEnumerable<string[]> Data) BuildReport()
    {
        Show();
        var subtitle = $"{Days} روز گذشته — {_main.Customer}";
        return Kind switch
        {
            ReportKind.DeliveryVarianceSummary => (
                "گزارش خلاصه کسری و اضافه‌بار بارنامه‌ها", subtitle,
                ["مخزن", "نوع سوخت", "تعداد تحویل", "مجموع تحویل ظاهری", "مجموع تحویل استاندارد (TC)", "مجموع بارنامه", "مغایرت کل (لیتر)"],
                VarianceRows.Select(v => new[]
                {
                    v.TankName, v.FuelLabel, v.DeliveryCount.ToString(),
                    v.TotalGross.ToString("N0"), v.TotalTc.ToString("N0"), v.TotalManifest.ToString("N0"),
                    v.TotalVariance.ToString("+#,0;-#,0;0"),
                })),

            ReportKind.AlarmHistory => (
                "گزارش تاریخچه هشدارها و آلارم‌ها", subtitle,
                ["زمان", "مخزن", "نوع", "شدت", "شرح هشدار"],
                AlarmRows.Select(a => new[] { a.ShamsiTime, _main.TankName(a.Tank), a.Type, a.Severity, a.Message })),

            _ => (
                Kind == ReportKind.DailySummary ? "گزارش موجودی روزانه مخازن" : "گزارش داده‌های مخازن", subtitle,
                ["زمان", "مخزن", "حجم (لیتر)", "حجم استاندارد", "فضای خالی", "ارتفاع سوخت", "ارتفاع آب", "حجم آب", "دما °C"],
                Rows.Select(r => new[]
                {
                    r.ShamsiTime, _main.TankName(r.Tank), r.Volume.ToString("N0"), r.TcVolume.ToString("N0"), r.Ullage.ToString("N0"),
                    r.Height.ToString("N1"), r.Water.ToString("N1"), r.WaterVolume.ToString("N0"), r.Temp.ToString("N1"),
                })),
        };
    }

    [RelayCommand]
    private void Print()
    {
        var (title, subtitle, headers, data) = BuildReport();
        ReportPrinter.Print(title, subtitle, headers, data);
    }

    [RelayCommand]
    private void ExportPdf()
    {
        var (title, subtitle, headers, data) = BuildReport();
        ReportPrinter.ExportPdf(title, subtitle, headers, data);
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var (title, subtitle, headers, data) = BuildReport();
        ReportExporter.ExportExcel(title, subtitle, headers, data);
    }
}
