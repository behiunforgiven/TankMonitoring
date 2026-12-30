using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;
using TankMonitor.Data;
using TankMonitor.Views;

namespace TankMonitor.ViewModels;

public partial class DeliveriesViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    [ObservableProperty] private List<Option<int?>> _tankOptions = [];
    [ObservableProperty] private int? _selectedTank;
    [ObservableProperty] private int _days = 30;
    [ObservableProperty] private string _status = "";
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(FetchCommand))] private bool _busy;

    public ObservableCollection<DeliveryRow> Rows { get; } = [];

    public DeliveriesViewModel(MainViewModel main)
    {
        _main = main;
        RefreshTankOptions();
        Refresh();
    }

    public void RefreshTankOptions()
    {
        TankOptions = _main.TankOptions();
        SelectedTank = null;
    }

    partial void OnSelectedTankChanged(int? value) => Refresh();
    partial void OnDaysChanged(int value) => Refresh();

    [RelayCommand]
    private void Refresh()
    {
        Rows.Clear();
        foreach (var r in _main.Db.Deliveries(DateTime.Today.AddDays(-Math.Max(0, Days)), SelectedTank)) Rows.Add(r);
    }

    /// <summary>Reads the delivery list from the console (i202) and stores new ones.</summary>
    [RelayCommand(CanExecute = nameof(CanFetch))]
    private async Task Fetch()
    {
        Busy = true;
        int added = 0, failed = 0;
        try
        {
            var tanks = SelectedTank is { } one ? [one] : _main.Settings.Tanks.Select(t => t.Number).ToList();
            foreach (var n in tanks)
            {
                Status = $"دریافت از {_main.TankName(n)}...";
                try
                {
                    var reply = await _main.Console.QueryAsync(TlsProtocol.DeliveryCommand(n));
                    added += _main.Db.AddDeliveries(TlsProtocol.ParseDeliveries(reply, n));
                }
                catch (Exception e) when (e is TlsException or TimeoutException or System.IO.IOException or UnauthorizedAccessException)
                {
                    failed++;
                    _main.AddLog($"دریافت تحویل {_main.TankName(n)}: {e.Message}", true);
                }
            }
            Status = failed == 0 ? $"{added} تحویل جدید ثبت شد" : $"{added} تحویل جدید، {failed} مخزن پاسخ نداد (رویدادها را ببینید)";
            Refresh();
        }
        finally { Busy = false; }
    }

    private bool CanFetch() => !Busy;

    [RelayCommand]
    private void Save()
    {
        _main.Db.UpdateDeliveryInfos(Rows);
        Status = "اطلاعات راننده و نفتکش ذخیره شد";
    }

    public void SaveRow(DeliveryRow row)
    {
        _main.Db.UpdateDeliveryInfo(row);
        Status = $"تغییرات مخزن {row.Tank} به‌صورت خودکار ذخیره شد";
    }

    private (string Title, string Subtitle, string[] Headers, IEnumerable<string[]> Data) BuildReport()
    {
        Save();
        string[] headers = ["مخزن", "شروع", "پایان", "حجم اولیه", "حجم نهایی", "تحویل ظاهری", "تحویل استاندارد (TC)", "دما", "راننده", "شماره نفتکش", "حجم بارنامه"];
        var data = Rows.Select(r => new[]
        {
            _main.TankName(r.Tank), r.ShamsiStart, r.ShamsiEnd, r.StartVolume.ToString("N0"), r.EndVolume.ToString("N0"),
            r.Delivered.ToString("N0"), r.DeliveredTc.ToString("N0"), r.EndTemp.ToString("N1"), r.Driver, r.TruckNo, r.TruckVolume,
        });
        return ("گزارش تحویل سوخت", $"{Days} روز گذشته — {_main.Customer}", headers, data);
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
