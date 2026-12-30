using TankMonitor.Core;

namespace TankMonitor.Tests;

public class TlsProtocolTests
{
    // Reference replies encoded independently (Python struct + checksum per the Veeder-Root manual).
    const string Inventory =
        "i201012412301030011000007447A00004478E000457A000042F080003FC0000041CC000041400000&&EF3C";

    const string Deliveries =
        "i202022412301030022022412290800241229084510447A0000447780003F80000041C0000045BB800045B9F0003F80000041B800004248000043340000" +
        "241230090024123009301044FA000044F780000000000041B00000458CA000458BB0000000000041A80000428C0000430C0000&&D242";

    [Fact]
    public void Commands_match_old_app()
    {
        Assert.Equal("i20103", TlsProtocol.InventoryCommand(3));
        Assert.Equal("i20201", TlsProtocol.DeliveryCommand(1));
    }

    [Fact]
    public void Parses_inventory()
    {
        var r = TlsProtocol.ParseInventory(Inventory, 1);
        Assert.Equal(new DateTime(2024, 12, 30, 10, 30, 0), r.ConsoleTime);
        Assert.Equal('1', r.Product);
        Assert.Equal(1000f, r.Volume);
        Assert.Equal(995.5f, r.TcVolume);
        Assert.Equal(4000f, r.Ullage);
        Assert.Equal(120.25f, r.Height);
        Assert.Equal(1.5f, r.Water);
        Assert.Equal(25.5f, r.Temp);
        Assert.Equal(12f, r.WaterVolume);
    }

    [Fact]
    public void Rejects_reply_for_other_tank() =>
        Assert.Throws<TlsException>(() => TlsProtocol.ParseInventory(Inventory, 2));

    [Fact]
    public void Rejects_bad_checksum() =>
        Assert.Throws<TlsException>(() => TlsProtocol.ParseInventory(Inventory.Replace("447A0000", "447B0000"), 1));

    [Fact]
    public void Rejects_console_error_reply() =>
        Assert.Throws<TlsException>(() => TlsProtocol.ParseInventory("9999FF1B", 1));

    [Fact]
    public void Rejects_truncated_reply() =>
        Assert.Throws<TlsException>(() => TlsProtocol.ParseInventory(Inventory[..60], 1));

    [Fact]
    public void Accepts_reply_without_checksum() =>
        Assert.Equal(1000f, TlsProtocol.ParseInventory(Inventory[..^6], 1).Volume);

    [Fact]
    public void Parses_deliveries()
    {
        var d = TlsProtocol.ParseDeliveries(Deliveries, 2);
        Assert.Equal(2, d.Count);
        Assert.Equal(new DateTime(2024, 12, 29, 8, 0, 0), d[0].Start);
        Assert.Equal(new DateTime(2024, 12, 29, 8, 45, 0), d[0].End);
        Assert.Equal(5000f, d[0].Delivered);
        Assert.Equal(180f, d[0].EndHeight);
        Assert.Equal(2500f, d[1].Delivered);
        Assert.Equal(21f, d[1].EndTemp);
    }

    [Fact]
    public void Checksum_round_trip()
    {
        var framed = TlsProtocol.AddChecksum(Inventory[..^6]);
        Assert.Equal(Inventory, framed);
    }

    [Fact]
    public void Parses_deliveries_with_standard_veeder_root_hex_0A_field_count()
    {
        // Standard Veeder-Root TLS-350/450 manual (576013-635) encodes NN=10 as hex "0A"
        var body = Deliveries[..^6].Replace("241229084510", "24122908450A").Replace("241230093010", "24123009300A");
        var framed = TlsProtocol.AddChecksum(body);
        var d = TlsProtocol.ParseDeliveries(framed, 2);
        Assert.Equal(2, d.Count);
        Assert.Equal(5000f, d[0].Delivered);
        Assert.Equal(d[0].EndTcVolume - d[0].StartTcVolume, d[0].DeliveredTc);
        Assert.Equal(2500f, d[1].Delivered);
    }

    [Fact]
    public void Decodes_tank_status_flags()
    {
        // Status = 0x0005 -> Delivery in progress (0x0001) + Invalid fuel height (0x0004)
        var body = Inventory[..^6].Replace("011000007", "011000507");
        var r = TlsProtocol.ParseInventory(TlsProtocol.AddChecksum(body), 1);
        Assert.True(r.IsDeliveryInProgress);
        Assert.False(r.IsLeakTestInProgress);
        Assert.True(r.IsInvalidFuelHeight);
    }
}
