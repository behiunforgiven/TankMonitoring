using System.Collections.ObjectModel;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;
using TankMonitor.Data;

namespace TankMonitor.ViewModels;

public sealed record LogEntry(DateTime Time, string Message, bool IsError)
{
    public string ShamsiTime => Shamsi.DateTime(Time) + Time.ToString(":ss");
}

public partial class MainViewModel : ObservableObject
{
    private ITankConsole? _console;
    private Poller? _poller;

    public Db Db { get; }
    public AppSettings Settings { get; private set; }
    public string Customer { get; }
    public ObservableCollection<TankViewModel> Tanks { get; } = [];
    public ObservableCollection<LogEntry> Log { get; } = [];
    public DeliveriesViewModel Deliveries { get; }
    public ReportsViewModel Reports { get; }
    public SettingsViewModel SettingsPage { get; }

    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(StartCommand), nameof(StopCommand))] private bool _isMonitoring;
    [ObservableProperty] private string _clock = "";
    [ObservableProperty] private string _today = "";

    public string ConsoleLabel => Settings.UseSimulator ? "شبیه‌ساز" : $"{Settings.PortName} | {Settings.BaudRate}";

    public MainViewModel(Db db, AppSettings settings, string customer)
    {
        Db = db;
        Settings = settings;
        Customer = customer;
        Deliveries = new DeliveriesViewModel(this);
        Reports = new ReportsViewModel(this);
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
    }

    private void Tick()
    {
        var now = DateTime.Now;
        Clock = now.ToString("HH:mm:ss");
        Today = $"{Shamsi.DayName(now)} {Shamsi.Date(now)}";
        var staleAfter = TimeSpan.FromSeconds(Settings.PollSeconds * 3 + 30);
        foreach (var t in Tanks) t.IsStale = t.LastTime is not { } last || now - last > staleAfter;
    }

    /// <summary>The console connection, opened on demand (deliveries can be fetched while monitoring is stopped).</summary>
    public ITankConsole Console => _console ??= Settings.UseSimulator
        ? new SimulatorConsole(Settings.Tanks)
        : new SerialConsole(Settings);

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
            t.Update(r);
        };
        _poller.Failed += (tank, msg) =>
        {
            var t = Tanks.FirstOrDefault(x => x.Number == tank);
            if (t == null) return;
            if (t.Error != msg) AddLog($"{t.Name}: {msg}", true); // log only changes, not every retry
            t.Error = msg;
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
        _console?.Dispose();
        _console = null;
        IsMonitoring = false;
        AddLog("پایش متوقف شد");
    }

    public void ApplySettings(AppSettings s)
    {
        bool wasMonitoring = IsMonitoring;
        Stop();
        _console?.Dispose();
        _console = null;
        s.Save(AppPaths.Settings);
        Settings = s;
        BuildTanks();
        OnPropertyChanged(nameof(ConsoleLabel));
        Deliveries.RefreshTankOptions();
        Reports.RefreshTankOptions();
        AddLog("تنظیمات ذخیره شد");
        if (wasMonitoring) Start();
    }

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
        _console?.Dispose();
        Db.Dispose();
    }
}
