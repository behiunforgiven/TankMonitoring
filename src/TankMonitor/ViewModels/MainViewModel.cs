using System.Collections.ObjectModel;
using System.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;
using TankMonitor.Data;
using TankMonitor.Licensing;

namespace TankMonitor.ViewModels;

public sealed record LogEntry(DateTime Time, string Message, bool IsError)
{
    public string ShamsiTime => Shamsi.DateTime(Time);
}

public partial class MainViewModel : ObservableObject
{
    private ITankConsole? _console;
    private Poller? _poller;
    private DateTime _lastForecastUpdate = DateTime.MinValue;
    private DateTime _lastBackupCheck = DateTime.MinValue;

    public Db Db { get; }
    public AppSettings Settings { get; private set; }
    public LicenseData LicenseInfo { get; }
    public string Customer => LicenseInfo.Customer;
    public string? LicenseExpiryLabel { get; }
    public bool HasLicenseExpiry => LicenseExpiryLabel is not null;
    public bool IsLicenseExpiringSoon { get; }
    public string LicenseTooltip { get; }
    public ObservableCollection<TankViewModel> Tanks { get; } = [];
    public ObservableCollection<LogEntry> Log { get; } = [];
    public DeliveriesViewModel Deliveries { get; }
    public ReportsViewModel Reports { get; }
    public ChartsViewModel Charts { get; }
    public ReconciliationViewModel Reconciliation { get; }
    public SettingsViewModel SettingsPage { get; }
    public SimulatorViewModel Simulator { get; }

    public event Action<string, string>? CriticalAlarmRaised;

    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(StartCommand), nameof(StopCommand))] private bool _isMonitoring;
    [ObservableProperty] private string _clock = "";
    [ObservableProperty] private string _today = "";

    // Dashboard KPI summaries
    [ObservableProperty] private double _totalVolume;
    [ObservableProperty] private double _totalCapacity;
    [ObservableProperty] private double _totalUllage;
    [ObservableProperty] private double _overallPercent;
    [ObservableProperty] private int _alertCount;

    public bool ShowSimulator =>
#if DEBUG
        true;
#else
        false;
#endif

    public bool IsSimulatorMode => ShowSimulator && Settings.UseSimulator;

    public string ConsoleLabel
    {
        get
        {
            if (IsSimulatorMode) return "حالت شبیه‌ساز";
            if (Settings.Console == ConsoleModel.ModbusTcp || (Settings.Console != ConsoleModel.ModbusRtu && Settings.Connection == ConnectionMode.Tcp))
                return $"TCP | {Settings.TcpHost}:{Settings.TcpPort}";
            return $"{Settings.PortName} | {Settings.BaudRate}";
        }
    }

    public MainViewModel(Db db, AppSettings settings, LicenseData license)
    {
        Db = db;
        Settings = settings;
        LicenseInfo = license;
        if (license.ExpiresDate is { } exp)
        {
            var days = license.DaysRemaining() ?? 0;
            var expShamsi = Shamsi.Date(exp.ToDateTime(TimeOnly.MinValue));
            LicenseExpiryLabel = days <= 30 ? $"انقضا: {days} روز دیگر" : $"اعتبار تا {expShamsi}";
            IsLicenseExpiringSoon = days <= 30;
        }
        var tooltipParts = new List<string> { $"شناسه مجوز: {license.Id}" };
        if (!string.IsNullOrWhiteSpace(license.StationCode)) tooltipParts.Add($"کد جایگاه: {license.StationCode}");
        if (!string.IsNullOrWhiteSpace(license.Phone)) tooltipParts.Add($"تلفن: {license.Phone}");
        tooltipParts.Add(license.ExpiresDate is { } e
            ? $"تاریخ انقضا: {Shamsi.Date(e.ToDateTime(TimeOnly.MinValue))}"
            : "نوع مجوز: دائمی");
        LicenseTooltip = string.Join('\n', tooltipParts);
        Simulator = new SimulatorViewModel(this);
        Deliveries = new DeliveriesViewModel(this);
        Reports = new ReportsViewModel(this);
        Charts = new ChartsViewModel(this);
        Reconciliation = new ReconciliationViewModel(this);
        SettingsPage = new SettingsViewModel(this);
        BuildTanks();

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) => Tick();
        timer.Start();
        Tick();

        AddLog("برنامه اجرا شد");
        Start();
    }

    private void BuildTanks()
    {
        Tanks.Clear();
        var latest = Db.LatestPerTank().ToDictionary(r => r.Tank);
        foreach (var t in Settings.Tanks.OrderBy(t => t.Number))
        {
            var vm = new TankViewModel(t);
            if (latest.TryGetValue(t.Number, out var r)) { vm.Update(r); vm.IsStale = true; }
            Tanks.Add(vm);
        }
        UpdateForecasts();
        UpdateKpis();
    }

    private void UpdateKpis()
    {
        TotalVolume = Tanks.Sum(t => t.Volume);
        TotalCapacity = Tanks.Sum(t => t.Capacity);
        TotalUllage = Tanks.Sum(t => t.Ullage);
        OverallPercent = TotalCapacity > 0 ? Math.Clamp(TotalVolume / TotalCapacity * 100.0, 0, 100) : 0;
        AlertCount = Tanks.Count(t => t.HasError || t.IsStale || t.HasAlarm);
    }

    private void UpdateForecasts()
    {
        var from = DateTime.Now.AddHours(-48);
        var to = DateTime.Now.AddMinutes(1);
        foreach (var t in Tanks)
        {
            var rows = Db.Readings(from, to, t.Number);
            // Require at least 2 hours of history and 6 readings so simulator/short bursts never produce bogus forecasts
            if (rows.Count < 6 || (rows[^1].Time - rows[0].Time).TotalHours < 2.0)
            {
                t.UpdateForecast(0);
                continue;
            }
            double consumed = 0, hours = 0;
            for (int i = 1; i < rows.Count; i++)
            {
                double dv = rows[i - 1].Volume - rows[i].Volume;
                double dt = (rows[i].Time - rows[i - 1].Time).TotalHours;
                if (dv > 0 && dv < t.Capacity * 0.15 && dt > 0 && dt < 12) { consumed += dv; hours += dt; }
            }
            t.UpdateForecast(hours >= 1.0 ? consumed / hours : 0);
        }
        _lastForecastUpdate = DateTime.Now;
    }

    private void Tick()
    {
        var now = DateTime.Now;
        Clock = now.ToString("HH:mm:ss");
        Today = $"{Shamsi.DayName(now)} {Shamsi.Date(now)}";
        var staleAfter = TimeSpan.FromSeconds(Settings.PollSeconds * 3 + 30);
        foreach (var t in Tanks) t.IsStale = t.LastTime is not { } last || now - last > staleAfter;
        AlertCount = Tanks.Count(t => t.HasError || t.IsStale || t.HasAlarm);

        if ((now - _lastForecastUpdate).TotalMinutes >= 15)
            UpdateForecasts();

        if (Settings.BackupEnabled && (now - _lastBackupCheck).TotalMinutes >= 30)
        {
            _lastBackupCheck = now;
            if (BackupService.NeedsDailyBackup(Settings.BackupDirectory))
            {
                try
                {
                    var file = BackupService.RunBackup(Db, Settings.BackupDirectory, Settings.BackupRetentionDays);
                    AddLog($"پشتیبان خودکار ذخیره شد: {System.IO.Path.GetFileName(file)}");
                }
                catch (Exception ex)
                {
                    AddLog($"خطا در پشتیبان‌گیری خودکار: {ex.Message}", true);
                }
            }
        }
    }

    /// <summary>The console connection, opened on demand (deliveries can be fetched while monitoring is stopped).</summary>
    public ITankConsole Console
    {
        get
        {
            if (_console == null)
            {
                _console = ConsoleFactory.Create(Settings, IsSimulatorMode);
                Simulator.Attach(_console as SimulatorConsole);
            }
            return _console;
        }
    }

    private bool CanStart() => !IsMonitoring;
    private bool CanStop() => IsMonitoring;

    [RelayCommand(CanExecute = nameof(CanStart))]
    private void Start()
    {
        if (_poller != null) return;
        _poller = new Poller(Settings, Console, r => Db.InsertReading(r, DateTime.Now));
        _poller.Reading += r =>
        {
            var t = Tanks.FirstOrDefault(x => x.Number == r.Tank);
            if (t == null) return;
            if (t.HasError) AddLog($"ارتباط با {t.Name} برقرار شد");
            var alarms = t.Update(r);
            foreach (var a in alarms)
            {
                Db.InsertAlarm(DateTime.Now, t.Number, a.Type, a.Severity, a.Message, a.Value);
                AddLog($"[{a.Severity}] {t.Name}: {a.Message}", isError: true);
                if (Settings.AudibleAlarms) SystemSounds.Exclamation.Play();
                if (a.Severity == "بحرانی") CriticalAlarmRaised?.Invoke(t.Name, a.Message);
            }
            UpdateKpis();
            if (IsSimulatorMode) Simulator.SyncSnapshots();
        };
        _poller.Failed += (tank, msg) =>
        {
            var t = Tanks.FirstOrDefault(x => x.Number == tank);
            if (t == null) return;
            if (t.Error != msg) AddLog($"{t.Name}: {msg}", true);
            t.Error = msg;
            UpdateKpis();
        };
        _poller.Start();
        IsMonitoring = true;
        AddLog($"شروع پایش ({ConsoleLabel})");
    }

    [RelayCommand(CanExecute = nameof(CanStop))]
    private void Stop()
    {
        if (_poller == null) return;
        _poller.Stop();
        _poller = null;
        Simulator.Attach(null);
        _console?.Dispose();
        _console = null;
        IsMonitoring = false;
        AddLog("پایش متوقف شد");
    }

    public void PollNow() => _poller?.PollNow();

    public void EnableSimulatorMode()
    {
        if (!ShowSimulator) return;
        var updated = Settings.Clone();
        updated.UseSimulator = true;
        updated.PollSeconds = Math.Min(updated.PollSeconds, 3);
        ApplySettings(updated);
        SettingsPage.RevertCommand.Execute(null);
        if (!IsMonitoring) Start();
    }

    public void ApplySettings(AppSettings s)
    {
        bool wasMonitoring = IsMonitoring;
        Stop();
        Simulator.Attach(null);
        _console?.Dispose();
        _console = null;
        s.Save(AppPaths.Settings);
        Settings = s;
        StartupHelper.SetStartWithWindows(s.StartWithWindows);
        BuildTanks();
        OnPropertyChanged(nameof(ConsoleLabel));
        OnPropertyChanged(nameof(IsSimulatorMode));
        Deliveries.RefreshTankOptions();
        Reports.RefreshTankOptions();
        Charts.RefreshTankOptions();
        Reconciliation.RefreshTankOptions();
        AddLog("تنظیمات ذخیره شد");
        if (wasMonitoring) Start();
    }

    [RelayCommand]
    private void ClearLog() => Log.Clear();

    public void AddLog(string message, bool isError = false)
    {
        Log.Insert(0, new LogEntry(DateTime.Now, message, isError));
        if (Log.Count > 1000) Log.RemoveAt(Log.Count - 1);
    }

    public List<Option<int?>> TankOptions() =>
        [new(null, "همه مخزن‌ها"), .. Settings.Tanks.OrderBy(t => t.Number).Select(t => new Option<int?>(t.Number, $"{t.Number} - {t.Name}"))];

    public string TankName(int number) => Settings.Tanks.FirstOrDefault(t => t.Number == number)?.Name ?? $"مخزن {number}";

    public void Shutdown()
    {
        Stop();
        Simulator.Attach(null);
        _console?.Dispose();
        Db.Dispose();
    }
}
