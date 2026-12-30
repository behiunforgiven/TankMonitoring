using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;
using TankMonitor.Core;

namespace TankMonitor.Data;

public sealed record ReadingRow(long Id, DateTime Time, int Tank, double Volume, double TcVolume, double Ullage,
    double Height, double Water, double Temp, double WaterVolume)
{
    public string ShamsiTime => Shamsi.DateTime(Time);
}

public sealed class DeliveryRow : System.ComponentModel.INotifyPropertyChanged
{
    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

    private string _driver = "";
    private string _truckNo = "";
    private string _truckVolume = "";

    public long Id { get; init; }
    public int Tank { get; init; }
    public DateTime Start { get; init; }
    public DateTime End { get; init; }
    public double StartVolume { get; init; }
    public double EndVolume { get; init; }
    public double StartTcVolume { get; init; }
    public double EndTcVolume { get; init; }
    public double StartWater { get; init; }
    public double EndWater { get; init; }
    public double StartTemp { get; init; }
    public double EndTemp { get; init; }
    public double StartHeight { get; init; }
    public double EndHeight { get; init; }

    public string Driver
    {
        get => _driver;
        set { if (_driver != value) { _driver = value; OnChanged(nameof(Driver)); } }
    }

    public string TruckNo
    {
        get => _truckNo;
        set { if (_truckNo != value) { _truckNo = value; OnChanged(nameof(TruckNo)); } }
    }

    public string TruckVolume
    {
        get => _truckVolume;
        set
        {
            if (_truckVolume != value)
            {
                _truckVolume = value;
                OnChanged(nameof(TruckVolume));
                OnChanged(nameof(Variance));
            }
        }
    }

    public double Delivered => EndVolume - StartVolume;
    public double DeliveredTc => EndTcVolume - StartTcVolume;
    public double? Variance => double.TryParse(TruckVolume, NumberStyles.Float, CultureInfo.InvariantCulture, out var tv)
        ? Delivered - tv : null;
    public string ShamsiStart => Shamsi.DateTime(Start);
    public string ShamsiEnd => Shamsi.DateTime(End);

    private void OnChanged(string name) =>
        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
}

public sealed record AlarmRow(long Id, DateTime Time, int Tank, string Type, string Severity, string Message, double Value)
{
    public string ShamsiTime => Shamsi.DateTime(Time) + Time.ToString(":ss");
}

public sealed class ShiftRow
{
    public long Id { get; init; }
    public DateTime ShiftDate { get; init; }
    public string ShiftName { get; init; } = "";
    public int Tank { get; init; }
    public double OpeningVolume { get; init; }
    public double DeliveriesVolume { get; init; }
    public double ClosingVolume { get; init; }
    public double DispenserSales { get; init; }
    public string Notes { get; init; } = "";

    public double TankSales => OpeningVolume + DeliveriesVolume - ClosingVolume;
    public double Variance => DispenserSales - TankSales;
    public string ShamsiDate => Shamsi.Date(ShiftDate);
}

/// <summary>SQLite storage. Used from the UI thread only; all SQL is parameterized.</summary>
public sealed class Db : IDisposable
{
    private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";
    private readonly SqliteConnection _c;

    public Db(string path)
    {
        _c = new SqliteConnection($"Data Source={path}");
        _c.Open();
        Exec("""
            PRAGMA journal_mode=WAL;
            PRAGMA synchronous=NORMAL;
            PRAGMA busy_timeout=5000;
            PRAGMA temp_store=MEMORY;
            CREATE TABLE IF NOT EXISTS Readings(
                Id INTEGER PRIMARY KEY, Time TEXT NOT NULL, Tank INTEGER NOT NULL,
                Volume REAL, TcVolume REAL, Ullage REAL, Height REAL, Water REAL, Temp REAL, WaterVolume REAL);
            CREATE INDEX IF NOT EXISTS IX_Readings_Tank_Time ON Readings(Tank, Time);
            CREATE INDEX IF NOT EXISTS IX_Readings_Time ON Readings(Time);
            CREATE TABLE IF NOT EXISTS Deliveries(
                Id INTEGER PRIMARY KEY, Tank INTEGER NOT NULL, Start TEXT NOT NULL, End TEXT NOT NULL,
                StartVolume REAL, EndVolume REAL, StartTcVolume REAL, EndTcVolume REAL,
                StartWater REAL, EndWater REAL, StartTemp REAL, EndTemp REAL, StartHeight REAL, EndHeight REAL,
                Driver TEXT NOT NULL DEFAULT '', TruckNo TEXT NOT NULL DEFAULT '', TruckVolume TEXT NOT NULL DEFAULT '',
                UNIQUE(Tank, Start, End));
            CREATE TABLE IF NOT EXISTS Alarms(
                Id INTEGER PRIMARY KEY, Time TEXT NOT NULL, Tank INTEGER NOT NULL,
                Type TEXT NOT NULL, Severity TEXT NOT NULL, Message TEXT NOT NULL, Value REAL NOT NULL DEFAULT 0);
            CREATE INDEX IF NOT EXISTS IX_Alarms_Time ON Alarms(Time);
            CREATE TABLE IF NOT EXISTS Shifts(
                Id INTEGER PRIMARY KEY, ShiftDate TEXT NOT NULL, ShiftName TEXT NOT NULL, Tank INTEGER NOT NULL,
                OpeningVolume REAL NOT NULL, DeliveriesVolume REAL NOT NULL, ClosingVolume REAL NOT NULL,
                DispenserSales REAL NOT NULL, Notes TEXT NOT NULL DEFAULT '');
            CREATE INDEX IF NOT EXISTS IX_Shifts_Date ON Shifts(ShiftDate);
            """);
    }

    public void InsertReading(TankReading r, DateTime time) => Exec(
        "INSERT INTO Readings(Time,Tank,Volume,TcVolume,Ullage,Height,Water,Temp,WaterVolume) VALUES(@t,@k,@v,@tc,@u,@h,@w,@temp,@wv)",
        ("@t", Fmt(time)), ("@k", r.Tank), ("@v", r.Volume), ("@tc", r.TcVolume), ("@u", r.Ullage),
        ("@h", r.Height), ("@w", r.Water), ("@temp", r.Temp), ("@wv", r.WaterVolume));

    /// <summary>High-throughput batched insert in a single transaction.</summary>
    public void InsertReadings(IEnumerable<(TankReading Reading, DateTime Time)> batch)
    {
        using var tx = _c.BeginTransaction();
        using var cmd = _c.CreateCommand();
        cmd.CommandText = "INSERT INTO Readings(Time,Tank,Volume,TcVolume,Ullage,Height,Water,Temp,WaterVolume) VALUES(@t,@k,@v,@tc,@u,@h,@w,@temp,@wv)";
        var pT = cmd.Parameters.Add("@t", SqliteType.Text);
        var pK = cmd.Parameters.Add("@k", SqliteType.Integer);
        var pV = cmd.Parameters.Add("@v", SqliteType.Real);
        var pTc = cmd.Parameters.Add("@tc", SqliteType.Real);
        var pU = cmd.Parameters.Add("@u", SqliteType.Real);
        var pH = cmd.Parameters.Add("@h", SqliteType.Real);
        var pW = cmd.Parameters.Add("@w", SqliteType.Real);
        var pTemp = cmd.Parameters.Add("@temp", SqliteType.Real);
        var pWv = cmd.Parameters.Add("@wv", SqliteType.Real);
        cmd.Prepare();
        foreach (var (r, time) in batch)
        {
            pT.Value = Fmt(time); pK.Value = r.Tank; pV.Value = r.Volume; pTc.Value = r.TcVolume;
            pU.Value = r.Ullage; pH.Value = r.Height; pW.Value = r.Water; pTemp.Value = r.Temp; pWv.Value = r.WaterVolume;
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }

    /// <summary>All readings in [from, to), optionally for one tank, oldest first.</summary>
    public List<ReadingRow> Readings(DateTime from, DateTime to, int? tank) => Query(
        "SELECT * FROM Readings WHERE Time >= @f AND Time < @to AND (@k IS NULL OR Tank = @k) ORDER BY Time, Tank",
        ReadReading, ("@f", Fmt(from)), ("@to", Fmt(to)), ("@k", tank));

    /// <summary>The last reading of each tank on each day in [from, to).</summary>
    public List<ReadingRow> DailyLast(DateTime from, DateTime to, int? tank) => Query("""
        SELECT r.* FROM Readings r JOIN (
            SELECT MAX(Id) AS Id FROM Readings
            WHERE Time >= @f AND Time < @to AND (@k IS NULL OR Tank = @k)
            GROUP BY Tank, substr(Time, 1, 10)) last ON r.Id = last.Id
        ORDER BY r.Time, r.Tank
        """, ReadReading, ("@f", Fmt(from)), ("@to", Fmt(to)), ("@k", tank));

    public List<ReadingRow> LatestPerTank() => Query(
        "SELECT r.* FROM Readings r JOIN (SELECT MAX(Id) AS Id FROM Readings GROUP BY Tank) last ON r.Id = last.Id",
        ReadReading);

    /// <summary>Stores deliveries the console reported; ones already stored are skipped. Returns how many were new.</summary>
    public int AddDeliveries(IEnumerable<DeliveryRecord> list)
    {
        using var tx = _c.BeginTransaction();
        int added = 0;
        foreach (var d in list)
            added += Exec("""
                INSERT OR IGNORE INTO Deliveries(Tank,Start,End,StartVolume,EndVolume,StartTcVolume,EndTcVolume,
                    StartWater,EndWater,StartTemp,EndTemp,StartHeight,EndHeight)
                VALUES(@k,@s,@e,@sv,@ev,@stc,@etc,@sw,@ew,@st,@et,@sh,@eh)
                """, ("@k", d.Tank), ("@s", Fmt(d.Start)), ("@e", Fmt(d.End)), ("@sv", d.StartVolume), ("@ev", d.EndVolume),
                ("@stc", d.StartTcVolume), ("@etc", d.EndTcVolume), ("@sw", d.StartWater), ("@ew", d.EndWater),
                ("@st", d.StartTemp), ("@et", d.EndTemp), ("@sh", d.StartHeight), ("@eh", d.EndHeight));
        tx.Commit();
        return added;
    }

    public List<DeliveryRow> Deliveries(DateTime from, int? tank) => Query(
        "SELECT * FROM Deliveries WHERE Start >= @f AND (@k IS NULL OR Tank = @k) ORDER BY Start DESC",
        ReadDelivery, ("@f", Fmt(from)), ("@k", tank));

    public List<DeliveryRow> DeliveriesInRange(DateTime from, DateTime to, int? tank) => Query(
        "SELECT * FROM Deliveries WHERE Start >= @f AND Start < @to AND (@k IS NULL OR Tank = @k) ORDER BY Start DESC",
        ReadDelivery, ("@f", Fmt(from)), ("@to", Fmt(to)), ("@k", tank));

    public void UpdateDeliveryInfo(DeliveryRow d) => Exec(
        "UPDATE Deliveries SET Driver=@d, TruckNo=@n, TruckVolume=@v WHERE Id=@id",
        ("@d", d.Driver ?? ""), ("@n", d.TruckNo ?? ""), ("@v", d.TruckVolume ?? ""), ("@id", d.Id));

    public void UpdateDeliveryInfos(IEnumerable<DeliveryRow> rows)
    {
        using var tx = _c.BeginTransaction();
        foreach (var d in rows) UpdateDeliveryInfo(d);
        tx.Commit();
    }

    public void InsertAlarm(DateTime time, int tank, string type, string severity, string message, double value = 0) => Exec(
        "INSERT INTO Alarms(Time,Tank,Type,Severity,Message,Value) VALUES(@t,@k,@tp,@sev,@msg,@val)",
        ("@t", Fmt(time)), ("@k", tank), ("@tp", type), ("@sev", severity), ("@msg", message), ("@val", value));

    public List<AlarmRow> Alarms(DateTime from, DateTime to, int? tank) => Query(
        "SELECT * FROM Alarms WHERE Time >= @f AND Time < @to AND (@k IS NULL OR Tank = @k) ORDER BY Time DESC",
        r => new AlarmRow(r.GetInt64(0), Parse(r.GetString(1)), r.GetInt32(2), r.GetString(3), r.GetString(4), r.GetString(5), r.GetDouble(6)),
        ("@f", Fmt(from)), ("@to", Fmt(to)), ("@k", tank));

    public void AddShift(ShiftRow s) => Exec("""
        INSERT INTO Shifts(ShiftDate,ShiftName,Tank,OpeningVolume,DeliveriesVolume,ClosingVolume,DispenserSales,Notes)
        VALUES(@d,@n,@k,@ov,@dv,@cv,@ds,@notes)
        """, ("@d", Fmt(s.ShiftDate)), ("@n", s.ShiftName), ("@k", s.Tank), ("@ov", s.OpeningVolume),
        ("@dv", s.DeliveriesVolume), ("@cv", s.ClosingVolume), ("@ds", s.DispenserSales), ("@notes", s.Notes ?? ""));

    public List<ShiftRow> Shifts(DateTime from, DateTime to, int? tank) => Query(
        "SELECT * FROM Shifts WHERE ShiftDate >= @f AND ShiftDate < @to AND (@k IS NULL OR Tank = @k) ORDER BY ShiftDate DESC, Id DESC",
        r => new ShiftRow
        {
            Id = r.GetInt64(0), ShiftDate = Parse(r.GetString(1)), ShiftName = r.GetString(2), Tank = r.GetInt32(3),
            OpeningVolume = r.GetDouble(4), DeliveriesVolume = r.GetDouble(5), ClosingVolume = r.GetDouble(6),
            DispenserSales = r.GetDouble(7), Notes = r.GetString(8),
        }, ("@f", Fmt(from)), ("@to", Fmt(to)), ("@k", tank));

    public void DeleteShift(long id) => Exec("DELETE FROM Shifts WHERE Id=@id", ("@id", id));

    /// <summary>Creates a consistent online SQLite backup while the database is open and in use.</summary>
    public void BackupTo(string destPath)
    {
        var dir = Path.GetDirectoryName(destPath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        using var dest = new SqliteConnection($"Data Source={destPath}");
        dest.Open();
        _c.BackupDatabase(dest);
    }

    private static ReadingRow ReadReading(SqliteDataReader r) => new(r.GetInt64(0), Parse(r.GetString(1)), r.GetInt32(2),
        r.GetDouble(3), r.GetDouble(4), r.GetDouble(5), r.GetDouble(6), r.GetDouble(7), r.GetDouble(8), r.GetDouble(9));

    private static DeliveryRow ReadDelivery(SqliteDataReader r) => new()
    {
        Id = r.GetInt64(0), Tank = r.GetInt32(1), Start = Parse(r.GetString(2)), End = Parse(r.GetString(3)),
        StartVolume = r.GetDouble(4), EndVolume = r.GetDouble(5), StartTcVolume = r.GetDouble(6), EndTcVolume = r.GetDouble(7),
        StartWater = r.GetDouble(8), EndWater = r.GetDouble(9), StartTemp = r.GetDouble(10), EndTemp = r.GetDouble(11),
        StartHeight = r.GetDouble(12), EndHeight = r.GetDouble(13),
        Driver = r.GetString(14), TruckNo = r.GetString(15), TruckVolume = r.GetString(16),
    };

    private static string Fmt(DateTime t) => t.ToString(TimeFormat, CultureInfo.InvariantCulture);
    private static DateTime Parse(string s) => DateTime.ParseExact(s, TimeFormat, CultureInfo.InvariantCulture);

    private SqliteCommand Cmd(string sql, (string, object?)[] args)
    {
        var cmd = _c.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    private int Exec(string sql, params (string, object?)[] args)
    {
        using var cmd = Cmd(sql, args);
        return cmd.ExecuteNonQuery();
    }

    private List<T> Query<T>(string sql, Func<SqliteDataReader, T> map, params (string, object?)[] args)
    {
        using var cmd = Cmd(sql, args);
        using var r = cmd.ExecuteReader();
        var list = new List<T>();
        while (r.Read()) list.Add(map(r));
        return list;
    }

    public void Dispose() => _c.Dispose();
}
