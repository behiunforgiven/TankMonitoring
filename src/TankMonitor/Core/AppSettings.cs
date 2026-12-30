using System.IO;
using System.IO.Ports;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TankMonitor.Core;

public enum FuelType { Gasoline, Diesel, Super }
public enum ConsoleModel { VeederRootTls, OpwITouch }

public sealed class TankConfig
{
    public int Number { get; set; }
    public string Name { get; set; } = "";
    public FuelType Fuel { get; set; }
    public double Capacity { get; set; } = 20000;
}

public sealed class AppSettings
{
    public ConsoleModel Console { get; set; } = ConsoleModel.VeederRootTls;
    public bool UseSimulator { get; set; }
    public string PortName { get; set; } = "COM1";
    // Veeder-Root factory default: 9600 baud, 7 data bits, odd parity, 1 stop bit.
    public int BaudRate { get; set; } = 9600;
    public int DataBits { get; set; } = 7;
    public Parity Parity { get; set; } = Parity.Odd;
    public StopBits StopBits { get; set; } = StopBits.One;
    public Handshake Handshake { get; set; } = Handshake.None;
    public int TimeoutMs { get; set; } = 3000;
    /// <summary>How often tanks are read for the live display.</summary>
    public int PollSeconds { get; set; } = 10;
    /// <summary>How often a reading is stored in history, per tank (keeps the database small).</summary>
    public int SaveMinutes { get; set; } = 5;
    public List<TankConfig> Tanks { get; set; } =
    [
        new() { Number = 1, Name = "مخزن بنزین", Fuel = FuelType.Gasoline },
        new() { Number = 2, Name = "مخزن گازوئیل", Fuel = FuelType.Diesel },
    ];

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static AppSettings Load(string path)
    {
        if (!File.Exists(path)) return new AppSettings();
        return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), Json) ?? new AppSettings();
    }

    public void Save(string path)
    {
        var tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(this, Json));
        File.Move(tmp, path, overwrite: true); // atomic replace: a crash mid-save can't corrupt settings
    }

    public AppSettings Clone() => JsonSerializer.Deserialize<AppSettings>(JsonSerializer.Serialize(this, Json), Json)!;
}

public static class AppPaths
{
    public static readonly string DataDir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "TankMonitor");
    public static string Settings => Path.Combine(DataDir, "settings.json");
    public static string Database => Path.Combine(DataDir, "tankmonitor.db");
    public static string License => Path.Combine(DataDir, "license.key");
    public static string ErrorLog => Path.Combine(DataDir, "errors.log");
}
