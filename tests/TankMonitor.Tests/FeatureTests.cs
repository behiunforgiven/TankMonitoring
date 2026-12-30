using System.Buffers.Binary;
using TankMonitor.Core;
using TankMonitor.Data;
using TankMonitor.ViewModels;
using TankMonitor.Views;

namespace TankMonitor.Tests;

public class FeatureTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), $"tm-feat-{Guid.NewGuid():N}");

    public FeatureTests() => Directory.CreateDirectory(_dir);

    [Fact]
    public void Modbus_protocol_crc_framing_and_tls_conversion()
    {
        var rtu = ModbusProtocol.BuildRtuReadRequest(1, inputRegisters: false, startRegister: 0, count: 10);
        Assert.Equal(8, rtu.Length);
        Assert.Equal(1, rtu[0]);
        Assert.Equal(0x03, rtu[1]);
        ushort crc = BinaryPrimitives.ReadUInt16LittleEndian(rtu.AsSpan(6, 2));
        Assert.Equal(ModbusProtocol.Crc16(rtu.AsSpan(0, 6)), crc);

        var tcp = ModbusProtocol.BuildTcpReadRequest(42, 1, inputRegisters: true, startRegister: 10, count: 10);
        Assert.Equal(12, tcp.Length);
        Assert.Equal(42, BinaryPrimitives.ReadUInt16BigEndian(tcp.AsSpan(0, 2)));
        Assert.Equal(0x04, tcp[7]);

        // Encode 5 big-endian IEEE-754 floats: Vol=12500, Tc=12400, Height=140.5, Water=2.5, Temp=23.5
        float[] src = [12500f, 12400f, 140.5f, 2.5f, 23.5f];
        var raw = new byte[20];
        for (int i = 0; i < 5; i++)
            BinaryPrimitives.WriteUInt32BigEndian(raw.AsSpan(i * 4, 4), BitConverter.SingleToUInt32Bits(src[i]));

        var decoded = ModbusProtocol.DecodeBigEndianFloats(raw);
        Assert.Equal(src, decoded);

        var tlsReply = ModbusProtocol.ToTlsInventoryReply(1, 20000, decoded, new DateTime(2026, 12, 30, 12, 0, 0));
        var parsed = TlsProtocol.ParseInventory(tlsReply, 1);
        Assert.Equal(12500f, parsed.Volume, 0.1f);
        Assert.Equal(7500f, parsed.Ullage, 0.1f);
        Assert.Equal(2.5f, parsed.Water, 0.1f);
        Assert.Equal(23.5f, parsed.Temp, 0.1f);
    }

    [Fact]
    public void Alarms_shifts_and_online_backup_work()
    {
        var dbPath = Path.Combine(_dir, "main.db");
        using var db = new Db(dbPath);

        var now = new DateTime(2026, 12, 30, 14, 0, 0);
        db.InsertAlarm(now, 1, "HighWater", "بحرانی", "آب بالا", 22.5);
        var alarms = db.Alarms(now.AddHours(-1), now.AddHours(1), 1);
        Assert.Single(alarms);
        Assert.Equal("HighWater", alarms[0].Type);

        db.AddShift(new ShiftRow
        {
            ShiftDate = now, ShiftName = "شیفت صبح", Tank = 1,
            OpeningVolume = 15000, DeliveriesVolume = 5000, ClosingVolume = 12000, DispenserSales = 7950,
            Notes = "تست",
        });
        var shifts = db.Shifts(now.AddDays(-1), now.AddDays(1), 1);
        Assert.Single(shifts);
        Assert.Equal(8000, shifts[0].TankSales);
        Assert.Equal(-50, shifts[0].Variance);

        var backupDir = Path.Combine(_dir, "backups");
        var backupFile = BackupService.RunBackup(db, backupDir, 30);
        Assert.True(File.Exists(backupFile));
        Assert.False(BackupService.NeedsDailyBackup(backupDir));
    }

    [Fact]
    public void TankViewModel_triggers_edge_alarms_and_forecast()
    {
        var cfg = new TankConfig { Number = 1, Name = "بنزین", Capacity = 20000, LowLevelPercent = 15, HighLevelPercent = 92, MaxWaterMm = 15 };
        var vm = new TankViewModel(cfg);

        var r1 = new TankReading(1, DateTime.Now, '1', 0x0001, 2000, 1990, 18000, 30, 20, 22, 160);
        var alarms1 = vm.Update(r1);
        Assert.True(vm.IsDeliveryInProgress);
        Assert.Contains(alarms1, a => a.Type == "HighWater");
        Assert.Contains(alarms1, a => a.Type == "LowLevel");

        // Second identical reading should NOT re-fire already active alarms
        var alarms2 = vm.Update(r1);
        Assert.Empty(alarms2);

        vm.UpdateForecast(100);
        Assert.NotEmpty(vm.ForecastText);
    }

    [Fact]
    public void Pin_hashing_and_verification()
    {
        var hash = StartupHelper.HashPin("1234");
        Assert.True(StartupHelper.VerifyPin("1234", hash));
        Assert.False(StartupHelper.VerifyPin("9999", hash));
        Assert.True(StartupHelper.VerifyPin("", ""));
    }

    [Fact]
    public void ReportExporter_generates_excel_and_csv()
    {
        var xlsx = Path.Combine(_dir, "report.xlsx");
        var csv = Path.Combine(_dir, "report.csv");
        string[] headers = ["مخزن", "حجم"];
        string[][] rows = [["مخزن بنزین", "15,000"]];

        ReportExporter.SaveExcelToFile(xlsx, "گزارش تست", "زیرعنوان", headers, rows);
        ReportExporter.SaveCsvToFile(csv, headers, rows);

        Assert.True(new FileInfo(xlsx).Length > 1000);
        Assert.Contains("مخزن بنزین", File.ReadAllText(csv));
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        try { Directory.Delete(_dir, recursive: true); } catch { }
    }
}
