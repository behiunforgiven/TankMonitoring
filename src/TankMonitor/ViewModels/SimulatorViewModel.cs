using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;

namespace TankMonitor.ViewModels;

public partial class SimTankControlViewModel : ObservableObject
{
    private readonly SimulatorViewModel _parent;
    private bool _syncing;

    public int Number { get; }
    public string Name { get; }
    public double Capacity { get; }
    public string FuelLabel { get; }
    public Brush FuelBrush { get; }

    [ObservableProperty] private double _percent;
    [ObservableProperty] private double _volume;
    [ObservableProperty] private double _water;
    [ObservableProperty] private double _temp;
    [ObservableProperty] private SimFault _fault;
    [ObservableProperty] private int _deliveryCount;

    public SimTankControlViewModel(SimulatorViewModel parent, SimTankSnapshot s)
    {
        _parent = parent;
        Number = s.Number;
        Name = s.Name;
        Capacity = s.Capacity;
        FuelLabel = Labels.Fuel(s.Fuel);
        FuelBrush = Labels.FuelBrush(s.Fuel);
        SyncFrom(s);
    }

    public void SyncFrom(SimTankSnapshot s)
    {
        _syncing = true;
        Percent = Math.Round(s.Percent, 1);
        Volume = Math.Round(s.Volume, 0);
        Water = Math.Round(s.Water, 1);
        Temp = Math.Round(s.Temp, 1);
        Fault = s.Fault;
        DeliveryCount = s.DeliveryCount;
        _syncing = false;
    }

    partial void OnPercentChanged(double value)
    {
        if (_syncing) return;
        Volume = Math.Round(Capacity * Math.Clamp(value, 0, 100) / 100.0, 0);
        _parent.ApplyPercent(Number, value);
    }

    partial void OnWaterChanged(double value)
    {
        if (_syncing) return;
        _parent.ApplyWater(Number, value);
    }

    partial void OnTempChanged(double value)
    {
        if (_syncing) return;
        _parent.ApplyTemp(Number, value);
    }

    partial void OnFaultChanged(SimFault value)
    {
        if (_syncing) return;
        _parent.ApplyFault(Number, value);
    }

    [RelayCommand]
    private void TriggerDelivery() => _parent.TriggerDelivery(Number);
}

public sealed record SimTrafficRow(string Time, string Request, string Response, bool IsError);

public partial class SimulatorViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private SimulatorConsole? _sim;

    public static Option<SimFault>[] FaultOptions { get; } =
    [
        new(SimFault.None, "عادی (بدون خطا)"),
        new(SimFault.Timeout, "قطع ارتباط (Timeout)"),
        new(SimFault.CorruptChecksum, "خطای Checksum"),
        new(SimFault.UnknownCommand, "پاسخ نامعتبر (9999FF1B)"),
    ];

    public ObservableCollection<SimTankControlViewModel> Tanks { get; } = [];
    public ObservableCollection<SimTrafficRow> Traffic { get; } = [];

    [ObservableProperty] private bool _isActive;
    [ObservableProperty] private bool _autoSales = true;
    [ObservableProperty] private bool _globalOffline;
    [ObservableProperty] private int _latencyMs = 120;
    [ObservableProperty] private string _statusMessage = "";

    public SimulatorViewModel(MainViewModel main)
    {
        _main = main;
    }

    public void Attach(SimulatorConsole? sim)
    {
        if (_sim != null) _sim.Traffic -= OnTraffic;
        _sim = sim;
        IsActive = sim != null;
        Tanks.Clear();
        StatusMessage = "";
        if (_sim == null) return;

        _sim.AutoSales = AutoSales;
        _sim.GlobalOffline = GlobalOffline;
        _sim.LatencyMs = LatencyMs;
        _sim.Traffic += OnTraffic;
        SyncSnapshots();
    }

    public void SyncSnapshots()
    {
        if (_sim == null) return;
        var snaps = _sim.GetSnapshots();
        if (Tanks.Count != snaps.Count)
        {
            Tanks.Clear();
            foreach (var s in snaps) Tanks.Add(new SimTankControlViewModel(this, s));
        }
        else
        {
            for (int i = 0; i < snaps.Count; i++)
                Tanks[i].SyncFrom(snaps[i]);
        }
    }

    private void OnTraffic(SimTrafficEntry e)
    {
        var row = new SimTrafficRow(e.Time.ToString("HH:mm:ss.fff"), e.Request, e.Response, e.IsError);
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher != null && !dispatcher.CheckAccess())
            dispatcher.BeginInvoke(() => AddTraffic(row));
        else
            AddTraffic(row);
    }

    private void AddTraffic(SimTrafficRow row)
    {
        Traffic.Insert(0, row);
        if (Traffic.Count > 150) Traffic.RemoveAt(Traffic.Count - 1);
    }

    partial void OnAutoSalesChanged(bool value)
    {
        if (_sim != null) _sim.AutoSales = value;
    }

    partial void OnGlobalOfflineChanged(bool value)
    {
        if (_sim != null) _sim.GlobalOffline = value;
        if (value) _main.PollNow();
    }

    partial void OnLatencyMsChanged(int value)
    {
        if (_sim != null) _sim.LatencyMs = value;
    }

    internal void ApplyPercent(int tank, double percent)
    {
        _sim?.SetFillPercent(tank, percent);
        _main.PollNow();
    }

    internal void ApplyWater(int tank, double water)
    {
        _sim?.SetWater(tank, water);
        _main.PollNow();
    }

    internal void ApplyTemp(int tank, double temp)
    {
        _sim?.SetTemp(tank, temp);
        _main.PollNow();
    }

    internal void ApplyFault(int tank, SimFault fault)
    {
        _sim?.SetFault(tank, fault);
        _main.PollNow();
    }

    internal void TriggerDelivery(int tank)
    {
        if (_sim == null) return;
        var rec = _sim.TriggerDelivery(tank);
        if (rec != null)
        {
            SyncSnapshots();
            StatusMessage = $"تحویل {rec.Delivered:N0} لیتر برای {_main.TankName(tank)} شبیه‌سازی شد (از تب تحویل سوخت دریافت کنید)";
            _main.AddLog($"شبیه‌ساز: تحویل {rec.Delivered:N0} لیتر در {_main.TankName(tank)}");
            _main.PollNow();
        }
    }

    [RelayCommand]
    private void EnableSimulator() => _main.EnableSimulatorMode();

    [RelayCommand]
    private void PollNow()
    {
        _main.PollNow();
        StatusMessage = "درخواست خوانش فوری به کنسول ارسال شد";
    }

    [RelayCommand]
    private void DeliverAll()
    {
        if (_sim == null) return;
        foreach (var t in Tanks) _sim.TriggerDelivery(t.Number);
        SyncSnapshots();
        StatusMessage = "تحویل سوخت برای همه مخازن شبیه‌سازی شد";
        _main.AddLog("شبیه‌ساز: تحویل سوخت برای همه مخازن ثبت شد");
        _main.PollNow();
    }

    [RelayCommand]
    private void ResetFaults()
    {
        if (_sim == null) return;
        GlobalOffline = false;
        foreach (var t in Tanks) t.Fault = SimFault.None;
        StatusMessage = "همه خطاهای شبیه‌سازی برطرف شدند";
        _main.PollNow();
    }

    [RelayCommand]
    private void ClearTraffic() => Traffic.Clear();
}
