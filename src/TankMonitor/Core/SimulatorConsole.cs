namespace TankMonitor.Core;

/// <summary>Fake TLS console for testing without hardware. Produces protocol-correct replies.</summary>
public sealed class SimulatorConsole : ITankConsole
{
    private sealed class SimTank
    {
        public double Capacity, Volume, Temp, Water;
        public List<DeliveryRecord> Deliveries = [];
    }

    private readonly Dictionary<int, SimTank> _tanks = [];
    private readonly Random _rnd = new();

    public SimulatorConsole(IEnumerable<TankConfig> tanks)
    {
        foreach (var t in tanks)
            _tanks[t.Number] = new SimTank
            {
                Capacity = t.Capacity,
                Volume = t.Capacity * (0.3 + _rnd.NextDouble() * 0.5),
                Temp = 20 + _rnd.NextDouble() * 6,
                Water = _rnd.NextDouble() * 2,
            };
        foreach (var (n, t) in _tanks) // some delivery history so the Deliveries screen has data
            for (int day = 3; day >= 1; day -= 2)
            {
                var end = DateTime.Today.AddDays(-day).AddHours(9 + n);
                double before = t.Capacity * 0.25, after = t.Capacity * 0.8;
                t.Deliveries.Add(new DeliveryRecord(n, end.AddMinutes(-35), end,
                    (float)before, (float)(before * 0.995), 1, 21, (float)after, (float)(after * 0.995), 1, 20,
                    (float)(before / t.Capacity * 250), (float)(after / t.Capacity * 250)));
            }
    }

    public async Task<string> QueryAsync(string command, CancellationToken ct = default)
    {
        await Task.Delay(150, ct);
        if (command.Length != 6 || !int.TryParse(command.AsSpan(4), out var n) || !_tanks.TryGetValue(n, out var t))
            return "9999FF1B"; // what a real console answers to an unknown command
        return command[..4] switch
        {
            "i201" => Inventory(n, t),
            "i202" => DeliveryReport(n, t),
            _ => "9999FF1B",
        };
    }

    public Task SendRawAsync(string text) => Task.CompletedTask;

    private string Inventory(int n, SimTank t)
    {
        t.Volume = Math.Max(0, t.Volume - _rnd.NextDouble() * t.Capacity * 0.002); // sales
        t.Temp += (_rnd.NextDouble() - 0.5) * 0.1;
        if (t.Volume < t.Capacity * 0.2 || _rnd.Next(200) == 0) Deliver(n, t);

        double fill = t.Volume / t.Capacity, height = fill * 250; // assume 250 cm tank
        float[] f = [(float)t.Volume, (float)(t.Volume * 0.995), (float)(t.Capacity - t.Volume), (float)height,
                     (float)t.Water, (float)t.Temp, (float)(t.Water * 8)];
        var now = DateTime.Now;
        return TlsProtocol.AddChecksum(
            $"i201{n:D2}{TlsProtocol.Time(now)}{n:D2}10000{f.Length:D2}{string.Concat(f.Select(TlsProtocol.Hex))}");
    }

    private void Deliver(int n, SimTank t)
    {
        var now = DateTime.Now;
        var end = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0); // console times have minute precision
        var start = end.AddMinutes(-40);
        double before = t.Volume, after = Math.Min(t.Capacity * 0.95, before + t.Capacity * 0.5);
        t.Volume = after;
        float h(double v) => (float)(v / t.Capacity * 250);
        t.Deliveries.Add(new DeliveryRecord(n, start, end,
            (float)before, (float)(before * 0.995), (float)t.Water, (float)t.Temp,
            (float)after, (float)(after * 0.995), (float)t.Water, (float)t.Temp, h(before), h(after)));
        if (t.Deliveries.Count > 10) t.Deliveries.RemoveAt(0); // real consoles keep only recent deliveries
    }

    private static string DeliveryReport(int n, SimTank t)
    {
        var body = $"i202{n:D2}{TlsProtocol.Time(DateTime.Now)}{n:D2}1{t.Deliveries.Count:D2}";
        foreach (var d in t.Deliveries)
        {
            float[] f = [d.StartVolume, d.StartTcVolume, d.StartWater, d.StartTemp, d.EndVolume, d.EndTcVolume,
                         d.EndWater, d.EndTemp, d.StartHeight, d.EndHeight];
            body += $"{TlsProtocol.Time(d.Start)}{TlsProtocol.Time(d.End)}10{string.Concat(f.Select(TlsProtocol.Hex))}";
        }
        return TlsProtocol.AddChecksum(body);
    }

    public void Dispose() { }
}
