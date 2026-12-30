using System.Globalization;

namespace TankMonitor.Core;

/// <summary>Persian (Solar Hijri) date formatting.</summary>
public static class Shamsi
{
    private static readonly PersianCalendar Pc = new();

    public static string Date(DateTime t) => $"{Pc.GetYear(t):0000}/{Pc.GetMonth(t):00}/{Pc.GetDayOfMonth(t):00}";
    public static string DateTime(DateTime t) => $"{Date(t)} - {t:HH:mm:ss}";

    public static string DayName(DateTime t) => t.DayOfWeek switch
    {
        DayOfWeek.Saturday => "شنبه",
        DayOfWeek.Sunday => "یکشنبه",
        DayOfWeek.Monday => "دوشنبه",
        DayOfWeek.Tuesday => "سه‌شنبه",
        DayOfWeek.Wednesday => "چهارشنبه",
        DayOfWeek.Thursday => "پنجشنبه",
        _ => "جمعه",
    };
}
