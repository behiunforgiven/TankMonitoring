using System.Windows.Media;

namespace TankMonitor.Core;

public sealed record Option<T>(T Value, string Label);

/// <summary>Persian display names and colours.</summary>
public static class Labels
{
    public static readonly Option<FuelType>[] Fuels =
    [
        new(FuelType.Gasoline, "بنزین"),
        new(FuelType.Diesel, "گازوئیل"),
        new(FuelType.Super, "بنزین سوپر"),
    ];

    public static readonly Option<ConsoleModel>[] Consoles =
    [
        new(ConsoleModel.VeederRootTls, "Veeder-Root TLS"),
        new(ConsoleModel.OpwITouch, "OPW iTouch"),
    ];

    public static string Fuel(FuelType f) => Fuels.First(o => o.Value == f).Label;

    // Same colour meaning as the old app: gasoline red, diesel yellow, super green.
    public static Brush FuelBrush(FuelType f) => f switch
    {
        FuelType.Gasoline => Frozen("#E0533D"),
        FuelType.Diesel => Frozen("#E8B21E"),
        _ => Frozen("#2E9E5B"),
    };

    private static Brush Frozen(string hex)
    {
        var b = (Brush)new BrushConverter().ConvertFromString(hex)!;
        b.Freeze();
        return b;
    }
}
