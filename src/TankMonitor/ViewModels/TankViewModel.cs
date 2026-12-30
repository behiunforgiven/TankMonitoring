using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using TankMonitor.Core;

namespace TankMonitor.ViewModels;

public sealed record TankAlarmEvent(string Type, string Severity, string Message, double Value);

public partial class TankViewModel(TankConfig config) : ObservableObject
{
    public TankConfig Config => config;
    public int Number => config.Number;
    public string Name => config.Name;
    public double Capacity => config.Capacity;
    public string FuelLabel => Labels.Fuel(config.Fuel);
    public Brush FuelBrush => Labels.FuelBrush(config.Fuel);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Fraction), nameof(Percent))] private double _volume;
    [ObservableProperty] private double _tcVolume;
    [ObservableProperty] private double _ullage;
    [ObservableProperty] private double _height;
    [ObservableProperty] private double _water;
    [ObservableProperty] private double _waterVolume;
    [ObservableProperty] private double _temp;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(LastUpdate))] private DateTime? _lastTime;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasError))] private string? _error;
    [ObservableProperty] private bool _isStale;

    // Console status flags (i201 ssss)
    [ObservableProperty] private bool _isDeliveryInProgress;
    [ObservableProperty] private bool _isLeakTestInProgress;
    [ObservableProperty] private bool _isInvalidFuelHeight;

    // Smart alarm state
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasAlarm))] private string _activeAlarmText = "";
    [ObservableProperty] private string _forecastText = "";

    private readonly HashSet<string> _activeAlarmKeys = [];
    private double? _prevVolume;
    private DateTime? _prevTime;

    public double Fraction => Capacity > 0 ? Math.Clamp(Volume / Capacity, 0, 1) : 0;
    public double Percent => Fraction * 100;
    public bool HasError => Error != null;
    public bool HasAlarm => !string.IsNullOrEmpty(ActiveAlarmText);
    public string LastUpdate => LastTime is { } t ? Shamsi.DateTime(t) + t.ToString(":ss") : "بدون داده";

    /// <summary>Updates tank state and returns any newly-triggered alarms (edge-triggered, not repeated every poll).</summary>
    public List<TankAlarmEvent> Update(TankReading r)
    {
        var now = DateTime.Now;
        var prevVol = _prevVolume;
        var prevTime = _prevTime;

        Volume = r.Volume; TcVolume = r.TcVolume; Ullage = r.Ullage; Height = r.Height;
        Water = r.Water; WaterVolume = r.WaterVolume; Temp = r.Temp;
        IsDeliveryInProgress = r.IsDeliveryInProgress;
        IsLeakTestInProgress = r.IsLeakTestInProgress;
        IsInvalidFuelHeight = r.IsInvalidFuelHeight;
        LastTime = now;
        Error = null;
        IsStale = false;

        var currentAlarms = new List<TankAlarmEvent>();

        if (IsInvalidFuelHeight)
            currentAlarms.Add(new("ProbeFault", "بحرانی", "خطای پراب (ارتفاع سوخت نامعتبر)", Height));

        if (config.MaxWaterMm > 0 && Water >= config.MaxWaterMm)
            currentAlarms.Add(new("HighWater", "بحرانی", $"آب ته مخزن بالا ({Water:N1} mm)", Water));

        if (config.LowLevelPercent > 0 && Percent <= config.LowLevelPercent)
            currentAlarms.Add(new("LowLevel", "هشدار", $"موجودی پایین ({Percent:0.#}٪)", Percent));

        if (config.HighLevelPercent > 0 && Percent >= config.HighLevelPercent)
            currentAlarms.Add(new("HighLevel", "بحرانی", $"هشدار سرریز ({Percent:0.#}٪)", Percent));

        if (prevVol.HasValue && prevTime.HasValue && config.SuddenDropLiters > 0 && !IsDeliveryInProgress)
        {
            double drop = prevVol.Value - Volume;
            double mins = (now - prevTime.Value).TotalMinutes;
            if (drop >= config.SuddenDropLiters && mins <= 15)
                currentAlarms.Add(new("SuddenDrop", "بحرانی", $"افت ناگهانی موجودی ({drop:N0} لیتر)", drop));
        }

        _prevVolume = Volume;
        _prevTime = now;

        ActiveAlarmText = string.Join(" • ", currentAlarms.Select(a => a.Message));

        var newlyTriggered = new List<TankAlarmEvent>();
        var currentKeys = currentAlarms.Select(a => a.Type).ToHashSet();
        foreach (var a in currentAlarms)
        {
            if (_activeAlarmKeys.Add(a.Type))
                newlyTriggered.Add(a);
        }
        _activeAlarmKeys.IntersectWith(currentKeys);
        return newlyTriggered;
    }

    public void Update(Data.ReadingRow r)
    {
        Volume = r.Volume; TcVolume = r.TcVolume; Ullage = r.Ullage; Height = r.Height;
        Water = r.Water; WaterVolume = r.WaterVolume; Temp = r.Temp;
        LastTime = r.Time;
        _prevVolume = r.Volume;
        _prevTime = r.Time;
    }

    public void UpdateForecast(double burnLitersPerHour)
    {
        if (burnLitersPerHour <= 5 || Capacity <= 0)
        {
            ForecastText = "";
            return;
        }
        double floorVol = Capacity * (Math.Clamp(config.LowLevelPercent, 0, 90) / 100.0);
        double usable = Math.Max(0, Volume - floorVol);
        double hours = usable / burnLitersPerHour;

        // Only show "urgent tanker order" when the tank is actually near its low threshold
        if (Percent <= Math.Max(config.LowLevelPercent + 5, 20) && hours < 12)
        {
            ForecastText = "نیاز به سفارش نفتکش";
            return;
        }
        if (hours < 1 || hours > 24 * 60)
        {
            ForecastText = "";
            return;
        }
        ForecastText = hours < 48
            ? $"ذخیره: حدود {hours:0} ساعت"
            : $"ذخیره: حدود {hours / 24.0:0.#} روز";
    }
}
