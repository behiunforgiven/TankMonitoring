using System.IO.Ports;
using System.Text;
using TankMonitor.Core;

// Standalone Veeder-Root TLS / OPW serial console emulator.
// Pair with a virtual COM port (e.g. com0com: COM2 <-> COM3) to test TankMonitor's real SerialConsole path.
if (args.Length == 0 || args[0] is "-h" or "--help")
{
    Console.WriteLine("""
        Veeder-Root TLS / OPW Serial Console Simulator

        Usage:
          dotnet run --project src/TlsSimulator -- <COM_PORT> [baud] [tanks]

        Examples:
          dotnet run --project src/TlsSimulator -- COM2
          dotnet run --project src/TlsSimulator -- COM2 9600 4

        Defaults: 9600 baud, 7 data bits, Odd parity, 1 stop bit (Veeder-Root factory default).
        Tip: Use com0com to create a virtual COM pair (e.g. COM2 <-> COM3), run this tool on COM2,
             and configure TankMonitor to connect to COM3.
        """);
    return 0;
}

string portName = args[0];
int baud = args.Length > 1 && int.TryParse(args[1], out var b) ? b : 9600;
int tankCount = args.Length > 2 && int.TryParse(args[2], out var tc) ? Math.Clamp(tc, 1, 16) : 4;

var configs = Enumerable.Range(1, tankCount).Select(i => new TankConfig
{
    Number = i,
    Name = $"Tank {i}",
    Fuel = (FuelType)((i - 1) % 3),
    Capacity = 20000 + (i - 1) * 5000,
}).ToList();

using var sim = new SimulatorConsole(configs) { LatencyMs = 40 };
using var port = new SerialPort(portName, baud, Parity.Odd, 7, StopBits.One)
{
    Encoding = Encoding.Latin1,
    ReadTimeout = 200,
    WriteTimeout = 2000,
};

try
{
    port.Open();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Failed to open {portName}: {ex.Message}");
    Console.Error.WriteLine($"Available ports: {string.Join(", ", SerialPort.GetPortNames().Order())}");
    return 1;
}

Console.WriteLine($"TLS Console Simulator listening on {portName} ({baud}, 7, Odd, 1) with {tankCount} tanks.");
Console.WriteLine("Commands: status | set <tank> <percent> | water <tank> <mm> | temp <tank> <C> | deliver <tank> | fault <tank> <none|timeout|checksum|unknown> | offline | sales | quit");

using var cts = new CancellationTokenSource();
var serialTask = Task.Run(async () =>
{
    var cmdBuf = new StringBuilder();
    bool inFrame = false;
    while (!cts.IsCancellationRequested)
    {
        try
        {
            int ch = port.ReadByte();
            if (ch == TlsProtocol.Soh)
            {
                inFrame = true;
                cmdBuf.Clear();
                continue;
            }
            if (!inFrame) continue;
            cmdBuf.Append((char)ch);
            if (cmdBuf.Length == 6)
            {
                var cmd = cmdBuf.ToString();
                inFrame = false;
                cmdBuf.Clear();
                try
                {
                    var reply = await sim.QueryAsync(cmd, cts.Token);
                    var frame = $"{(char)TlsProtocol.Soh}{reply}{(char)TlsProtocol.Etx}";
                    port.Write(frame);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] RX <SOH>{cmd} -> TX ({reply.Length} chars)");
                }
                catch (TimeoutException)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] RX <SOH>{cmd} -> (suppressed: simulated timeout)");
                }
            }
        }
        catch (TimeoutException) { }
        catch (OperationCanceledException) { break; }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Serial error: {ex.Message}");
            await Task.Delay(500, cts.Token);
        }
    }
}, cts.Token);

while (!cts.IsCancellationRequested)
{
    Console.Write("> ");
    var line = Console.ReadLine();
    if (line == null) break;
    var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 0) continue;

    switch (parts[0].ToLowerInvariant())
    {
        case "quit" or "exit":
            cts.Cancel();
            break;

        case "status":
            Console.WriteLine($"AutoSales={sim.AutoSales}, GlobalOffline={sim.GlobalOffline}, Latency={sim.LatencyMs}ms");
            foreach (var s in sim.GetSnapshots())
                Console.WriteLine($"  Tank {s.Number:D2}: {s.Volume:N0}/{s.Capacity:N0} L ({s.Percent:0.0}%), Water={s.Water:0.0}mm, Temp={s.Temp:0.0}C, Fault={s.Fault}, Deliveries={s.DeliveryCount}");
            break;

        case "set" when parts.Length == 3 && int.TryParse(parts[1], out var t1) && double.TryParse(parts[2], out var pct):
            sim.SetFillPercent(t1, pct);
            Console.WriteLine($"Tank {t1} set to {pct:0.#}%");
            break;

        case "water" when parts.Length == 3 && int.TryParse(parts[1], out var t2) && double.TryParse(parts[2], out var w):
            sim.SetWater(t2, w);
            Console.WriteLine($"Tank {t2} water set to {w:0.#} mm");
            break;

        case "temp" when parts.Length == 3 && int.TryParse(parts[1], out var t3) && double.TryParse(parts[2], out var tmp):
            sim.SetTemp(t3, tmp);
            Console.WriteLine($"Tank {t3} temp set to {tmp:0.#} C");
            break;

        case "deliver" when parts.Length == 2 && int.TryParse(parts[1], out var t4):
            var rec = sim.TriggerDelivery(t4);
            Console.WriteLine(rec != null ? $"Tank {t4} delivery recorded: +{rec.Delivered:N0} L" : $"Tank {t4} not found");
            break;

        case "fault" when parts.Length == 3 && int.TryParse(parts[1], out var t5):
            var fault = parts[2].ToLowerInvariant() switch
            {
                "timeout" => SimFault.Timeout,
                "checksum" => SimFault.CorruptChecksum,
                "unknown" => SimFault.UnknownCommand,
                _ => SimFault.None,
            };
            sim.SetFault(t5, fault);
            Console.WriteLine($"Tank {t5} fault = {fault}");
            break;

        case "offline":
            sim.GlobalOffline = !sim.GlobalOffline;
            Console.WriteLine($"GlobalOffline = {sim.GlobalOffline}");
            break;

        case "sales":
            sim.AutoSales = !sim.AutoSales;
            Console.WriteLine($"AutoSales = {sim.AutoSales}");
            break;

        default:
            Console.WriteLine("Unknown command. Try: status | set <tank> <pct> | water <tank> <mm> | temp <tank> <C> | deliver <tank> | fault <tank> <none|timeout|checksum|unknown> | offline | sales | quit");
            break;
    }
}

cts.Cancel();
try { await serialTask; } catch (OperationCanceledException) { }
return 0;
