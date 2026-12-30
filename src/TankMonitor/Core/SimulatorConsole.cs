namespace TankMonitor.Core;

public enum SimFault
{
    None,
    Timeout,
    CorruptChecksum,
    UnknownCommand,
}

public sealed record SimTankSnapshot(
    int Number, string Name, FuelType Fuel, double Capacity,
    double Volume, double Water, double Temp, SimFault Fault, int DeliveryCount)
{
    public double Percent => Capacity > 0 ? Math.Clamp(Volume / Capacity * 100.0, 0, 100) : 0;
}

public sealed record SimTrafficEntry(DateTime Time, string Request, string Response, bool IsError);

/// <summary>
/// Interactive fake TLS console for testing without hardware.
/// Produces protocol-correct replies and supports live control of levels, deliveries, and fault injection.
/// </summary>
public sealed class SimulatorConsole : ITankConsole
{
    private sealed class SimTank
    {
        public int Number;
        public string Name = "";
        public FuelType Fuel;
        public double Capacity, Volume, Temp, Water;
        public SimFault Fault = SimFault.None;
        public List<DeliveryRecord> Deliveries = [];
    }

    private readonly object _gate = new();
    private readonly Dictionary<int, SimTank> _tanks = [];
    private readonly Random _rnd = new();

    public bool AutoSales { get; set; } = true;
    public bool GlobalOffline { get; set; }
    public int LatencyMs { get; set; } = 120;

    public event Action<SimTrafficEntry>? Traffic;

    public SimulatorConsole(IEnumerable<TankConfig> tanks)
    {
        foreach (var t in tanks)
            _tanks[t.Number] = new SimTank
            {
                Number = t.Number,
                Name = t.Name,
                Fuel = t.Fuel,
                Capacity = t.Capacity,
                Volume = t.Capacity * (0.35 + _rnd.NextDouble() * 0.45),
                Temp = 20 + _rnd.NextDouble() * 6,
                Water = Math.Round(_rnd.NextDouble() * 2, 1),
            };
        foreach (var (n, t) in _tanks) // seed delivery history so the Deliveries screen has data
            for (int day = 3; day >= 1; day -= 2)
            {
                var end = DateTime.Today.AddDays(-day).AddHours(9 + n);
                double before = t.Capacity * 0.25, after = t.Capacity * 0.8;
                t.Deliveries.Add(new DeliveryRecord(n, end.AddMinutes(-35), end,
                    (float)before, (float)(before * 0.995), 1, 21, (float)after, (float)(after * 0.995), 1, 20,
                    (float)(before / t.Capacity * 250), (float)(after / t.Capacity * 250)));
            }
    }

    public List<SimTankSnapshot> GetSnapshots()
    {
        lock (_gate)
        {
            return _tanks.Values.OrderBy(t => t.Number)
                .Select(t => new SimTankSnapshot(t.Number, t.Name, t.Fuel, t.Capacity, t.Volume, t.Water, t.Temp, t.Fault, t.Deliveries.Count))
                .ToList();
        }
    }

    public void SetFillPercent(int tank, double percent)
    {
        lock (_gate)
        {
            if (_tanks.TryGetValue(tank, out var t))
                t.Volume = Math.Clamp(percent, 0, 100) / 100.0 * t.Capacity;
        }
    }

    public void SetWater(int tank, double waterMm)
    {
        lock (_gate)
        {
            if (_tanks.TryGetValue(tank, out var t))
                t.Water = Math.Clamp(waterMm, 0, 100);
        }
    }

    public void SetTemp(int tank, double tempC)
    {
        lock (_gate)
        {
            if (_tanks.TryGetValue(tank, out var t))
                t.Temp = Math.Clamp(tempC, -20, 70);
        }
    }

    public void SetFault(int tank, SimFault fault)
    {
        lock (_gate)
        {
            if (_tanks.TryGetValue(tank, out var t))
                t.Fault = fault;
        }
    }

    public DeliveryRecord? TriggerDelivery(int tank, double? addedFraction = null)
    {
        lock (_gate)
        {
            if (!_tanks.TryGetValue(tank, out var t)) return null;
            return Deliver(tank, t, addedFraction ?? 0.4);
        }
    }

    public async Task<string> QueryAsync(string command, CancellationToken ct = default)
    {
        int delay = Math.Clamp(LatencyMs, 0, 5000);
        if (delay > 0) await Task.Delay(delay, ct);

        if (GlobalOffline)
        {
            EmitTraffic(command, "TIMEOUT (شبیه‌سازی قطع ارتباط)", true);
            throw new TimeoutException("کنسول پاسخ نداد (شبیه‌سازی قطع ارتباط)");
        }

        string reply;
        bool isError = false;
        lock (_gate)
        {
            if (command.Length != 6 || !int.TryParse(command.AsSpan(4), out var n) || !_tanks.TryGetValue(n, out var t))
            {
                reply = "9999FF1B";
                isError = true;
            }
            else if (t.Fault == SimFault.Timeout)
            {
                EmitTraffic(command, $"TIMEOUT (مخزن {n})", true);
                throw new TimeoutException($"کنسول برای مخزن {n} پاسخ نداد (شبیه‌سازی خطا)");
            }
            else if (t.Fault == SimFault.UnknownCommand)
            {
                reply = "9999FF1B";
                isError = true;
            }
            else
            {
                reply = command[..4] switch
                {
                    "i201" => Inventory(n, t),
                    "i202" => DeliveryReport(n, t),
                    _ => "9999FF1B",
                };
                if (t.Fault == SimFault.CorruptChecksum && reply.Length > 4)
                {
                    reply = reply[..^4] + "BEEF";
                    isError = true;
                }
            }
        }

        EmitTraffic(command, reply, isError);
        return reply;
    }

    public Task SendRawAsync(string text)
    {
        EmitTraffic(text, "OK (Raw Sent)", false);
        return Task.CompletedTask;
    }

    private void EmitTraffic(string req, string res, bool err) =>
        Traffic?.Invoke(new SimTrafficEntry(DateTime.Now, $"<SOH>{req}", err ? res : $"<SOH>{res}<ETX>", err));

    private string Inventory(int n, SimTank t)
    {
        if (AutoSales)
        {
            t.Volume = Math.Max(0, t.Volume - _rnd.NextDouble() * t.Capacity * 0.002); // sales
            t.Temp += (_rnd.NextDouble() - 0.5) * 0.1;
            if (t.Volume < t.Capacity * 0.18 || _rnd.Next(200) == 0) Deliver(n, t, 0.5);
        }

        double fill = t.Capacity > 0 ? t.Volume / t.Capacity : 0;
        double height = fill * 250; // assume 250 cm tank
        float[] f = [(float)t.Volume, (float)(t.Volume * 0.995), (float)Math.Max(0, t.Capacity - t.Volume), (float)height,
                     (float)t.Water, (float)t.Temp, (float)(t.Water * 8)];
        var now = DateTime.Now;
        return TlsProtocol.AddChecksum(
            $"i201{n:D2}{TlsProtocol.Time(now)}{n:D2}10000{f.Length:X2}{string.Concat(f.Select(TlsProtocol.Hex))}");
    }

    private DeliveryRecord Deliver(int n, SimTank t, double addedFraction)
    {
        var now = DateTime.Now;
        var end = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0); // console times have minute precision
        var start = end.AddMinutes(-35);
        double before = t.Volume;
        double after = Math.Min(t.Capacity * 0.96, before + t.Capacity * addedFraction);
        if (after <= before + 10)
        {
            before = t.Capacity * 0.35;
            after = t.Capacity * 0.85;
        }
        t.Volume = after;
        float h(double v) => (float)(v / t.Capacity * 250);
        var rec = new DeliveryRecord(n, start, end,
            (float)before, (float)(before * 0.995), (float)t.Water, (float)t.Temp,
            (float)after, (float)(after * 0.995), (float)t.Water, (float)t.Temp, h(before), h(after));
        t.Deliveries.Add(rec);
        if (t.Deliveries.Count > 10) t.Deliveries.RemoveAt(0); // real consoles keep only recent deliveries
        return rec;
    }

    private static string DeliveryReport(int n, SimTank t)
    {
        var body = $"i202{n:D2}{TlsProtocol.Time(DateTime.Now)}{n:D2}1{t.Deliveries.Count:D2}";
        foreach (var d in t.Deliveries)
        {
            float[] f = [d.StartVolume, d.StartTcVolume, d.StartWater, d.StartTemp, d.EndVolume, d.EndTcVolume,
                         d.EndWater, d.EndTemp, d.StartHeight, d.EndHeight];
            body += $"{TlsProtocol.Time(d.Start)}{TlsProtocol.Time(d.End)}{f.Length:X2}{string.Concat(f.Select(TlsProtocol.Hex))}";
        }
        return TlsProtocol.AddChecksum(body);
    }

    public void Dispose() { }
}
