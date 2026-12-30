using System.Globalization;

namespace TankMonitor.Core;

public sealed record TankReading(
    int Tank, DateTime ConsoleTime, char Product, int Status,
    float Volume, float TcVolume, float Ullage, float Height,
    float Water, float Temp, float WaterVolume)
{
    public bool IsDeliveryInProgress => (Status & 0x0001) != 0;
    public bool IsLeakTestInProgress => (Status & 0x0002) != 0;
    public bool IsInvalidFuelHeight => (Status & 0x0004) != 0;
}

public sealed record DeliveryRecord(
    int Tank, DateTime Start, DateTime End,
    float StartVolume, float StartTcVolume, float StartWater, float StartTemp,
    float EndVolume, float EndTcVolume, float EndWater, float EndTemp,
    float StartHeight, float EndHeight)
{
    public float Delivered => EndVolume - StartVolume;
    public float DeliveredTc => EndTcVolume - StartTcVolume;
}

public sealed class TlsException(string message) : Exception(message);

/// <summary>
/// Veeder-Root TLS serial "computer format" (also spoken by OPW consoles).
/// Request: SOH + command. Reply: SOH + body [+ "&&" + 4-hex checksum] + ETX.
/// Bodies passed in/out here exclude SOH and ETX.
/// </summary>
public static class TlsProtocol
{
    public const byte Soh = 0x01, Etx = 0x03;

    public static string InventoryCommand(int tank) => $"i201{tank:D2}";
    public static string DeliveryCommand(int tank) => $"i202{tank:D2}";

    public static TankReading ParseInventory(string reply, int tank)
    {
        var body = StripChecksum(reply);
        var head = InventoryCommand(tank);
        if (!body.StartsWith(head, StringComparison.Ordinal))
            throw new TlsException($"Unexpected reply for {head}: {Shorten(body)}");

        var r = new Reader(body, 6);
        var time = r.Time();
        var tt = r.Int(2);
        if (tt != tank) throw new TlsException($"Reply is for tank {tt}, expected {tank}");
        var product = r.Char();
        var status = r.Hex(4);
        var n = r.Hex(2);
        if (n < 6) throw new TlsException($"Only {n} inventory fields");
        var f = r.Floats(n);
        return new TankReading(tank, time, product, status,
            f[0], f[1], f[2], f[3], f[4], f[5], n >= 7 ? f[6] : 0);
    }

    public static List<DeliveryRecord> ParseDeliveries(string reply, int tank)
    {
        var body = StripChecksum(reply);
        var head = DeliveryCommand(tank);
        if (!body.StartsWith(head, StringComparison.Ordinal))
            throw new TlsException($"Unexpected reply for {head}: {Shorten(body)}");

        var r = new Reader(body, 6);
        r.Time();
        var tt = r.Int(2);
        if (tt != tank) throw new TlsException($"Reply is for tank {tt}, expected {tank}");
        r.Char();
        var count = r.Int(2);
        var list = new List<DeliveryRecord>(count);
        for (int i = 0; i < count; i++)
        {
            var start = r.Time();
            var end = r.Time();
            var rawN = r.TakeString(2);
            // Veeder-Root TLS manual (576013-635) encodes NN in ASCII hex (e.g. "0A" = 10, "0C" = 12).
            // Some third-party emulators send decimal "10" for 10 fields; handle both unambiguously.
            int n = int.TryParse(rawN, NumberStyles.AllowHexSpecifier, null, out var hexN)
                ? hexN : throw new TlsException("Bad number in reply");
            if (rawN == "10" && r.Remaining < 16 * 8 + (count - i - 1) * 102 && r.Remaining >= 10 * 8)
                n = 10;
            if (n < 10) throw new TlsException($"Only {n} delivery fields");
            var f = r.Floats(n);
            list.Add(new DeliveryRecord(tank, start, end, f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7], f[8], f[9]));
        }
        return list;
    }

    /// <summary>Removes and verifies a trailing "&&CCCC" checksum when present.</summary>
    public static string StripChecksum(string reply)
    {
        int amp = reply.LastIndexOf("&&", StringComparison.Ordinal);
        if (amp < 0 || amp + 6 != reply.Length) return reply;
        if (!ushort.TryParse(reply.AsSpan(amp + 2, 4), NumberStyles.AllowHexSpecifier, null, out var cs))
            throw new TlsException("Malformed checksum");
        if ((ushort)(Sum(reply.AsSpan(0, amp + 2)) + cs) != 0)
            throw new TlsException("Checksum mismatch");
        return reply[..amp];
    }

    /// <summary>Appends "&&" + checksum, as a console would (used by the simulator and tests).</summary>
    public static string AddChecksum(string body)
    {
        body += "&&";
        return body + ((ushort)-Sum(body)).ToString("X4");
    }

    // Sum includes the leading SOH, which callers have already stripped.
    private static ushort Sum(ReadOnlySpan<char> s)
    {
        int sum = Soh;
        foreach (var c in s) sum += c;
        return (ushort)sum;
    }

    public static string Hex(float value) => BitConverter.SingleToUInt32Bits(value).ToString("X8");

    public static string Time(DateTime t) => t.ToString("yyMMddHHmm", CultureInfo.InvariantCulture);

    private static string Shorten(string s) => s.Length > 40 ? s[..40] + "…" : s;

    private ref struct Reader(string s, int pos)
    {
        private readonly string _s = s;
        private int _pos = pos;

        private ReadOnlySpan<char> Take(int n)
        {
            if (_pos + n > _s.Length) throw new TlsException("Reply too short");
            var span = _s.AsSpan(_pos, n);
            _pos += n;
            return span;
        }

        public int Remaining => _s.Length - _pos;
        public string TakeString(int n) => Take(n).ToString();

        public char Char() => Take(1)[0];

        public int Int(int n) => int.TryParse(Take(n), NumberStyles.None, null, out var v)
            ? v : throw new TlsException("Bad number in reply");

        public int Hex(int n) => int.TryParse(Take(n), NumberStyles.AllowHexSpecifier, null, out var v)
            ? v : throw new TlsException("Bad hex in reply");

        public DateTime Time() => DateTime.TryParseExact(Take(10), "yyMMddHHmm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var t)
            ? t : throw new TlsException("Bad date in reply");

        public float[] Floats(int n)
        {
            var f = new float[n];
            for (int i = 0; i < n; i++)
            {
                var hex = Take(8);
                if (!uint.TryParse(hex, NumberStyles.AllowHexSpecifier, null, out var bits))
                    throw new TlsException("Bad float in reply");
                f[i] = BitConverter.UInt32BitsToSingle(bits);
            }
            return f;
        }
    }
}
