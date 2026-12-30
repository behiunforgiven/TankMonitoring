using TankMonitor.Core;

namespace TankMonitor.Tests;

public class SimulatorTests
{
    private static SimulatorConsole MakeSim() => new([
        new TankConfig { Number = 1, Name = "بنزین", Fuel = FuelType.Gasoline, Capacity = 20000 },
        new TankConfig { Number = 2, Name = "گازوئیل", Fuel = FuelType.Diesel, Capacity = 30000 },
    ]) { LatencyMs = 0, AutoSales = false };

    [Fact]
    public async Task Interactive_controls_reflect_in_inventory_reply()
    {
        using var sim = MakeSim();
        sim.SetFillPercent(1, 50);
        sim.SetWater(1, 4.5);
        sim.SetTemp(1, 28.5);

        var reply = await sim.QueryAsync(TlsProtocol.InventoryCommand(1));
        var reading = TlsProtocol.ParseInventory(reply, 1);

        Assert.Equal(10000f, reading.Volume, 1f);
        Assert.Equal(10000f, reading.Ullage, 1f);
        Assert.Equal(4.5f, reading.Water, 0.1f);
        Assert.Equal(28.5f, reading.Temp, 0.1f);
    }

    [Fact]
    public async Task TriggerDelivery_increases_volume_and_adds_delivery_record()
    {
        using var sim = MakeSim();
        sim.SetFillPercent(1, 30);

        var rec = sim.TriggerDelivery(1, 0.4);
        Assert.NotNull(rec);
        Assert.True(rec!.Delivered > 0);

        var reply = await sim.QueryAsync(TlsProtocol.DeliveryCommand(1));
        var deliveries = TlsProtocol.ParseDeliveries(reply, 1);
        Assert.True(deliveries.Count >= 3); // 2 seeded + 1 triggered
    }

    [Fact]
    public async Task Fault_injection_produces_expected_failures()
    {
        using var sim = MakeSim();

        sim.SetFault(1, SimFault.Timeout);
        await Assert.ThrowsAsync<TimeoutException>(() => sim.QueryAsync(TlsProtocol.InventoryCommand(1)));

        sim.SetFault(1, SimFault.CorruptChecksum);
        var badCs = await sim.QueryAsync(TlsProtocol.InventoryCommand(1));
        Assert.Throws<TlsException>(() => TlsProtocol.ParseInventory(badCs, 1));

        sim.SetFault(1, SimFault.UnknownCommand);
        var err = await sim.QueryAsync(TlsProtocol.InventoryCommand(1));
        Assert.Equal("9999FF1B", err);

        sim.SetFault(1, SimFault.None);
        sim.GlobalOffline = true;
        await Assert.ThrowsAsync<TimeoutException>(() => sim.QueryAsync(TlsProtocol.InventoryCommand(1)));
    }
}
