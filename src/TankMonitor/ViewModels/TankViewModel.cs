using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using TankMonitor.Core;

namespace TankMonitor.ViewModels;

public partial class TankViewModel(TankConfig config) : ObservableObject
{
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

    public double Fraction => Capacity > 0 ? Math.Clamp(Volume / Capacity, 0, 1) : 0;
    public double Percent => Fraction * 100;
    public bool HasError => Error != null;
    public string LastUpdate => LastTime is { } t ? Shamsi.DateTime(t) + t.ToString(":ss") : "بدون داده";

    public void Update(TankReading r)
    {
        Volume = r.Volume; TcVolume = r.TcVolume; Ullage = r.Ullage; Height = r.Height;
        Water = r.Water; WaterVolume = r.WaterVolume; Temp = r.Temp;
        LastTime = DateTime.Now;
        Error = null;
        IsStale = false;
    }

    public void Update(Data.ReadingRow r)
    {
        Volume = r.Volume; TcVolume = r.TcVolume; Ullage = r.Ullage; Height = r.Height;
        Water = r.Water; WaterVolume = r.WaterVolume; Temp = r.Temp;
        LastTime = r.Time;
    }
}
