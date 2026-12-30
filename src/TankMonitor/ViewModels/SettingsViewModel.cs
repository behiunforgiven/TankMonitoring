using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using TankMonitor.Core;

namespace TankMonitor.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    public static int[] BaudRates { get; } = [1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200];
    public static int[] DataBitOptions { get; } = [7, 8];
    public static Parity[] Parities { get; } = Enum.GetValues<Parity>();
    public static StopBits[] StopBitOptions { get; } = [StopBits.One, StopBits.OnePointFive, StopBits.Two];
    public static Handshake[] Handshakes { get; } = Enum.GetValues<Handshake>();
    public static Option<FuelType>[] Fuels => Labels.Fuels;
    public static Option<ConsoleModel>[] Consoles => Labels.Consoles;
    public static Option<ConnectionMode>[] Connections => Labels.Connections;

    public bool ShowSimulator => _main.ShowSimulator;

    [ObservableProperty] private AppSettings _edit = new();
    [ObservableProperty] private string[] _ports = [];
    [ObservableProperty] private string _newPin = "";
    [ObservableProperty] private string _unlockPin = "";
    [ObservableProperty] private string _pinError = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsLocked))] private bool _isUnlocked;
    [ObservableProperty] private string _backupStatus = "";

    public bool IsLocked => !string.IsNullOrEmpty(_main.Settings.SettingsPinHash) && !IsUnlocked;
    public bool HasPin => !string.IsNullOrEmpty(_main.Settings.SettingsPinHash);

    public bool ShowSerialSettings => Edit.Console != ConsoleModel.ModbusTcp && (Edit.Console == ConsoleModel.ModbusRtu || Edit.Connection == ConnectionMode.Serial);
    public bool ShowTcpSettings => Edit.Console == ConsoleModel.ModbusTcp || (Edit.Console != ConsoleModel.ModbusRtu && Edit.Connection == ConnectionMode.Tcp);
    public bool ShowModbusSettings => Edit.Console is ConsoleModel.ModbusRtu or ConsoleModel.ModbusTcp;
    public bool ShowTlsConnectionSelector => Edit.Console is not (ConsoleModel.ModbusRtu or ConsoleModel.ModbusTcp);

    public ObservableCollection<TankConfig> Tanks { get; } = [];

    public SettingsViewModel(MainViewModel main)
    {
        _main = main;
        IsUnlocked = string.IsNullOrEmpty(main.Settings.SettingsPinHash);
        Revert();
    }

    public void NotifyConnectionChanged()
    {
        OnPropertyChanged(nameof(ShowSerialSettings));
        OnPropertyChanged(nameof(ShowTcpSettings));
        OnPropertyChanged(nameof(ShowModbusSettings));
        OnPropertyChanged(nameof(ShowTlsConnectionSelector));
    }

    [RelayCommand]
    private void ApplyConsolePreset()
    {
        switch (Edit.Console)
        {
            case ConsoleModel.OpwITouch:
                Edit.BaudRate = 9600; Edit.DataBits = 8; Edit.Parity = Parity.None; Edit.StopBits = StopBits.One;
                break;
            case ConsoleModel.VeederRootTls:
            case ConsoleModel.FafnirVisy:
            case ConsoleModel.FranklinEvo:
                Edit.BaudRate = 9600; Edit.DataBits = 7; Edit.Parity = Parity.Odd; Edit.StopBits = StopBits.One;
                break;
            case ConsoleModel.ModbusRtu:
                Edit.Connection = ConnectionMode.Serial;
                Edit.BaudRate = 9600; Edit.DataBits = 8; Edit.Parity = Parity.None; Edit.StopBits = StopBits.One;
                break;
            case ConsoleModel.ModbusTcp:
                Edit.Connection = ConnectionMode.Tcp;
                Edit.TcpPort = 502;
                break;
        }
        OnPropertyChanged(nameof(Edit));
        NotifyConnectionChanged();
    }

    [RelayCommand]
    private void Unlock()
    {
        if (StartupHelper.VerifyPin(UnlockPin, _main.Settings.SettingsPinHash))
        {
            IsUnlocked = true;
            UnlockPin = "";
            PinError = "";
        }
        else
        {
            PinError = "رمز عبور نادرست است.";
        }
    }

    [RelayCommand]
    private void SetOrClearPin()
    {
        if (string.IsNullOrWhiteSpace(NewPin))
        {
            Edit.SettingsPinHash = "";
            BackupStatus = "قفل رمز عبور تنظیمات حذف شد (برای اعمال ذخیره کنید)";
        }
        else
        {
            Edit.SettingsPinHash = StartupHelper.HashPin(NewPin);
            NewPin = "";
            BackupStatus = "رمز عبور جدید تنظیم شد (برای اعمال ذخیره کنید)";
        }
        OnPropertyChanged(nameof(HasPin));
    }

    [RelayCommand]
    private void BrowseBackupFolder()
    {
        var dlg = new OpenFolderDialog { Title = "انتخاب پوشه پشتیبان‌گیری خودکار" };
        if (dlg.ShowDialog() == true)
        {
            Edit.BackupDirectory = dlg.FolderName;
            OnPropertyChanged(nameof(Edit));
        }
    }

    [RelayCommand]
    private void BackupNow()
    {
        if (string.IsNullOrWhiteSpace(Edit.BackupDirectory))
        {
            BackupStatus = "ابتدا پوشه پشتیبان‌گیری را انتخاب کنید.";
            return;
        }
        try
        {
            var file = BackupService.RunBackup(_main.Db, Edit.BackupDirectory, Edit.BackupRetentionDays);
            BackupStatus = $"پشتیبان‌گیری با موفقیت انجام شد: {System.IO.Path.GetFileName(file)}";
            _main.AddLog($"پشتیبان دستی ذخیره شد: {file}");
        }
        catch (Exception ex)
        {
            BackupStatus = $"خطا در پشتیبان‌گیری: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Revert()
    {
        Edit = _main.Settings.Clone();
        Tanks.Clear();
        foreach (var t in Edit.Tanks.OrderBy(t => t.Number)) Tanks.Add(t);
        RefreshPorts();
        NotifyConnectionChanged();
        OnPropertyChanged(nameof(HasPin));
        OnPropertyChanged(nameof(IsLocked));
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
        if (!Edit.UseSimulator)
        {
            if (ShowSerialSettings && string.IsNullOrWhiteSpace(Edit.PortName)) return "پورت سریال را انتخاب کنید.";
            if (ShowTcpSettings && (string.IsNullOrWhiteSpace(Edit.TcpHost) || Edit.TcpPort is < 1 or > 65535))
                return "آدرس IP و پورت شبکه را به درستی وارد کنید.";
        }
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
