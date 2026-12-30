using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TankMonitor.Core;

namespace TankMonitor.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    public static int[] BaudRates { get; } = [1200, 2400, 4800, 9600, 19200, 38400];
    public static int[] DataBitOptions { get; } = [7, 8];
    public static Parity[] Parities { get; } = Enum.GetValues<Parity>();
    public static StopBits[] StopBitOptions { get; } = [StopBits.One, StopBits.OnePointFive, StopBits.Two];
    public static Handshake[] Handshakes { get; } = Enum.GetValues<Handshake>();
    public static Option<FuelType>[] Fuels => Labels.Fuels;
    public static Option<ConsoleModel>[] Consoles => Labels.Consoles;

    public bool ShowSimulator => _main.ShowSimulator;

    [ObservableProperty] private AppSettings _edit = new();
    [ObservableProperty] private string[] _ports = [];
    public ObservableCollection<TankConfig> Tanks { get; } = [];

    public SettingsViewModel(MainViewModel main)
    {
        _main = main;
        Revert();
    }

    [RelayCommand]
    private void Revert()
    {
        Edit = _main.Settings.Clone();
        Tanks.Clear();
        foreach (var t in Edit.Tanks.OrderBy(t => t.Number)) Tanks.Add(t);
        RefreshPorts();
    }

    [RelayCommand]
    private void RefreshPorts() => Ports = SerialPort.GetPortNames().Order().ToArray();

    [RelayCommand]
    private void AddTank() => Tanks.Add(new TankConfig
    {
        Number = Tanks.Count == 0 ? 1 : Tanks.Max(t => t.Number) + 1,
        Name = "مخزن جدید",
    });

    [RelayCommand]
    private void RemoveTank(TankConfig? t)
    {
        if (t != null) Tanks.Remove(t);
    }

    [RelayCommand]
    private void Save()
    {
        var error = Validate();
        if (error != null)
        {
            MessageBox.Show(error, "تنظیمات", MessageBoxButton.OK, MessageBoxImage.Warning,
                MessageBoxResult.OK, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            return;
        }
        Edit.Tanks = Tanks.OrderBy(t => t.Number).ToList();
        _main.ApplySettings(Edit);
        Revert();
    }

    private string? Validate()
    {
        if (Tanks.Count == 0) return "حداقل یک مخزن تعریف کنید.";
        if (Tanks.Any(t => t.Number is < 1 or > 99)) return "شماره مخزن باید بین ۱ تا ۹۹ باشد.";
        if (Tanks.GroupBy(t => t.Number).Any(g => g.Count() > 1)) return "شماره مخزن تکراری است.";
        if (Tanks.Any(t => t.Capacity <= 0)) return "ظرفیت مخزن باید بیشتر از صفر باشد.";
        if (Tanks.Any(t => string.IsNullOrWhiteSpace(t.Name))) return "نام مخزن را وارد کنید.";
        if (!Edit.UseSimulator && string.IsNullOrWhiteSpace(Edit.PortName)) return "پورت سریال را انتخاب کنید.";
        if (Edit.PollSeconds is < 1 or > 3600) return "فاصله خواندن باید بین ۱ تا ۳۶۰۰ ثانیه باشد.";
        if (Edit.SaveMinutes is < 1 or > 1440) return "فاصله ذخیره باید بین ۱ تا ۱۴۴۰ دقیقه باشد.";
        if (Edit.TimeoutMs is < 200 or > 30000) return "مهلت پاسخ باید بین ۲۰۰ تا ۳۰۰۰۰ میلی‌ثانیه باشد.";
        return null;
    }

    /// <summary>OPW iTouch needs this init string before it answers (from the old app).</summary>
    [RelayCommand]
    private async Task OpwSync()
    {
        try
        {
            await _main.Console.SendRawAsync("PETROLp533000200000");
            _main.AddLog("فرمان همگام‌سازی OPW ارسال شد");
        }
        catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            _main.AddLog($"همگام‌سازی OPW: {e.Message}", true);
        }
    }
}
