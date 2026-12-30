using TankMonitor.Core;
using TankMonitor.Data;

namespace TankMonitor.Tests;

public class DataTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"tm-{Guid.NewGuid():N}.db");
    private readonly Db _db;

    public DataTests() => _db = new Db(_path);

    private static TankReading R(int tank, float vol) => new(tank, DateTime.Now, '1', 0, vol, vol, 0, 0, 0, 20, 0);

    [Fact]
    public void Daily_last_returns_last_reading_per_tank_per_day()
    {
        var d = new DateTime(2025, 1, 1);
        _db.InsertReading(R(1, 100), d.AddHours(8));
        _db.InsertReading(R(1, 90), d.AddHours(20));
        _db.InsertReading(R(2, 500), d.AddHours(9));
        _db.InsertReading(R(1, 80), d.AddDays(1).AddHours(8));

        var rows = _db.DailyLast(d, d.AddDays(2), null); // ordered by time: tank 2 @09:00, tank 1 @20:00, tank 1 next day
        Assert.Equal([500.0, 90.0, 80.0], rows.Select(r => r.Volume));
        Assert.Single(_db.DailyLast(d, d.AddDays(1), 2));
    }

    [Fact]
    public void Deliveries_are_not_duplicated_and_keep_driver_info()
    {
        var s = new DateTime(2025, 1, 1, 8, 0, 0);
        var del = new DeliveryRecord(1, s, s.AddMinutes(30), 1000, 995, 1, 20, 6000, 5970, 1, 20, 40, 160);
        Assert.Equal(1, _db.AddDeliveries([del]));
        var row = _db.Deliveries(s.AddDays(-1), 1).Single();
        row.Driver = "علی";
        _db.UpdateDeliveryInfo(row);

        Assert.Equal(0, _db.AddDeliveries([del])); // console reports it again
        var again = _db.Deliveries(s.AddDays(-1), null).Single();
        Assert.Equal("علی", again.Driver);
        Assert.Equal(5000, again.Delivered);
    }

    [Fact]
    public async Task Simulator_replies_parse()
    {
        using var sim = new SimulatorConsole([new TankConfig { Number = 3, Capacity = 30000 }]);
        var r = TlsProtocol.ParseInventory(await sim.QueryAsync(TlsProtocol.InventoryCommand(3)), 3);
        Assert.InRange(r.Volume, 0, 30000);
        TlsProtocol.ParseDeliveries(await sim.QueryAsync(TlsProtocol.DeliveryCommand(3)), 3);
        Assert.Throws<TlsException>(() => TlsProtocol.ParseInventory("9999FF1B", 4));
        Assert.Equal("9999FF1B", await sim.QueryAsync(TlsProtocol.InventoryCommand(4)));
    }

    public void Dispose()
    {
        _db.Dispose();
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        foreach (var f in Directory.GetFiles(Path.GetTempPath(), Path.GetFileName(_path) + "*")) File.Delete(f);
    }
}
