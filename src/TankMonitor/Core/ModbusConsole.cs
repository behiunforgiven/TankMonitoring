using System.Buffers.Binary;
using System.IO;
using System.IO.Ports;
using System.Net.Sockets;

namespace TankMonitor.Core;

/// <summary>Pure Modbus RTU / TCP frame helpers (Function 03 Holding / 04 Input Registers).</summary>
public static class ModbusProtocol
{
    public static ushort Crc16(ReadOnlySpan<byte> data)
    {
        ushort crc = 0xFFFF;
        foreach (byte b in data)
        {
            crc ^= b;
            for (int i = 0; i < 8; i++)
                crc = (crc & 1) != 0 ? (ushort)((crc >> 1) ^ 0xA001) : (ushort)(crc >> 1);
        }
        return crc;
    }

    public static byte[] BuildRtuReadRequest(byte unitId, bool inputRegisters, ushort startRegister, ushort count)
    {
        var frame = new byte[8];
        frame[0] = unitId;
        frame[1] = (byte)(inputRegisters ? 0x04 : 0x03);
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(2, 2), startRegister);
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(4, 2), count);
        ushort crc = Crc16(frame.AsSpan(0, 6));
        BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(6, 2), crc);
        return frame;
    }

    public static byte[] BuildTcpReadRequest(ushort txId, byte unitId, bool inputRegisters, ushort startRegister, ushort count)
    {
        var frame = new byte[12];
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(0, 2), txId);
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(2, 2), 0); // Protocol ID = 0
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(4, 2), 6); // Remaining length
        frame[6] = unitId;
        frame[7] = (byte)(inputRegisters ? 0x04 : 0x03);
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(8, 2), startRegister);
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(10, 2), count);
        return frame;
    }

    public static float[] DecodeBigEndianFloats(ReadOnlySpan<byte> registerBytes)
    {
        int count = registerBytes.Length / 4;
        var result = new float[count];
        for (int i = 0; i < count; i++)
        {
            uint bits = BinaryPrimitives.ReadUInt32BigEndian(registerBytes.Slice(i * 4, 4));
            result[i] = BitConverter.UInt32BitsToSingle(bits);
        }
        return result;
    }

    /// <summary>Converts 5 Modbus IEEE-754 floats (Volume, TcVolume, Height, Water, Temp) into a standard TLS i201 reply.</summary>
    public static string ToTlsInventoryReply(int tankNumber, double capacity, ReadOnlySpan<float> values, DateTime now)
    {
        float vol = values.Length > 0 ? values[0] : 0;
        float tcVol = values.Length > 1 && values[1] > 0 ? values[1] : vol;
        float height = values.Length > 2 ? values[2] : 0;
        float water = values.Length > 3 ? values[3] : 0;
        float temp = values.Length > 4 ? values[4] : 0;
        float ullage = (float)Math.Max(0, capacity - vol);
        float waterVol = water * 8f;

        float[] f = [vol, tcVol, ullage, height, water, temp, waterVol];
        return TlsProtocol.AddChecksum(
            $"i201{tankNumber:D2}{TlsProtocol.Time(now)}{tankNumber:D2}10000{f.Length:X2}{string.Concat(f.Select(TlsProtocol.Hex))}");
    }
}

/// <summary>
/// Reads tank inventory from Modbus RTU (RS-485/RS-232) or Modbus TCP consoles/PLCs
/// and synthesizes TLS i201 responses so the rest of the application works identically.
/// Register layout per tank (10 registers = 5 big-endian IEEE-754 floats):
///   +0: Volume (L), +2: TC Volume (L), +4: Product Height (mm), +6: Water Height (mm), +8: Temperature (°C)
/// </summary>
public sealed class ModbusConsole(AppSettings s, bool isTcp) : ITankConsole
{
    private readonly SemaphoreSlim _lock = new(1, 1);
    private SerialPort? _port;
    private TcpClient? _client;
    private NetworkStream? _stream;
    private ushort _txId;

    public async Task<string> QueryAsync(string command, CancellationToken ct = default)
    {
        if (command.Length != 6 || !int.TryParse(command.AsSpan(4), out var tank))
            return "9999FF1B";

        if (command.StartsWith("i202", StringComparison.Ordinal))
        {
            // Modbus consoles do not expose Veeder-Root i202 delivery logs; return 0 deliveries cleanly.
            return TlsProtocol.AddChecksum($"i202{tank:D2}{TlsProtocol.Time(DateTime.Now)}{tank:D2}100");
        }

        if (!command.StartsWith("i201", StringComparison.Ordinal))
            return "9999FF1B";

        var cfg = s.Tanks.FirstOrDefault(t => t.Number == tank);
        double capacity = cfg?.Capacity ?? 20000;
        ushort startReg = (ushort)(s.ModbusBaseRegister + (tank - 1) * Math.Max((ushort)10, s.ModbusTankStride));

        await _lock.WaitAsync(ct);
        try
        {
            byte[] data = isTcp
                ? await ReadTcpAsync(startReg, 10, ct)
                : await Task.Run(() => ReadRtu(startReg, 10), ct);
            var floats = ModbusProtocol.DecodeBigEndianFloats(data);
            return ModbusProtocol.ToTlsInventoryReply(tank, capacity, floats, DateTime.Now);
        }
        finally
        {
            _lock.Release();
        }
    }

    public Task SendRawAsync(string text) => Task.CompletedTask;

    private byte[] ReadRtu(ushort startReg, ushort regCount)
    {
        try
        {
            _port ??= new SerialPort(s.PortName, s.BaudRate, s.Parity, s.DataBits, s.StopBits)
            {
                Handshake = s.Handshake,
                ReadTimeout = s.TimeoutMs,
                WriteTimeout = s.TimeoutMs,
            };
            if (!_port.IsOpen) _port.Open();
            _port.DiscardInBuffer();

            var req = ModbusProtocol.BuildRtuReadRequest(s.ModbusUnitId, s.ModbusUseInputRegisters, startReg, regCount);
            _port.Write(req, 0, req.Length);

            int expectedData = regCount * 2;
            var resp = new byte[3 + expectedData + 2];
            int read = 0;
            while (read < resp.Length)
            {
                int n = _port.Read(resp, read, resp.Length - read);
                if (n <= 0) throw new TimeoutException("پاسخ Modbus RTU کامل نشد");
                read += n;
            }

            if ((resp[1] & 0x80) != 0)
                throw new TlsException($"خطای Modbus (کد {resp[2]})");

            ushort expectedCrc = ModbusProtocol.Crc16(resp.AsSpan(0, resp.Length - 2));
            ushort actualCrc = BinaryPrimitives.ReadUInt16LittleEndian(resp.AsSpan(resp.Length - 2, 2));
            if (expectedCrc != actualCrc)
                throw new TlsException("خطای CRC در پاسخ Modbus RTU");

            return resp.AsSpan(3, expectedData).ToArray();
        }
        catch (TimeoutException)
        {
            throw new TimeoutException("کنسول Modbus RTU پاسخ نداد (پایان مهلت انتظار)");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            _port?.Close();
            throw new IOException($"خطای پورت Modbus ({s.PortName}): {e.Message}", e);
        }
    }

    private async Task<byte[]> ReadTcpAsync(ushort startReg, ushort regCount, CancellationToken ct)
    {
        try
        {
            if (_client is not { Connected: true } || _stream == null)
            {
                ResetTcp();
                var client = new TcpClient();
                using var connCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                connCts.CancelAfter(s.TimeoutMs);
                await client.ConnectAsync(s.TcpHost, s.TcpPort, connCts.Token);
                _client = client;
                _stream = client.GetStream();
            }

            ushort tx = ++_txId;
            var req = ModbusProtocol.BuildTcpReadRequest(tx, s.ModbusUnitId, s.ModbusUseInputRegisters, startReg, regCount);
            await _stream.WriteAsync(req, ct);

            using var readCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            readCts.CancelAfter(s.TimeoutMs);

            var mbap = new byte[7];
            await ReadExactAsync(_stream, mbap, readCts.Token);
            int pduLen = BinaryPrimitives.ReadUInt16BigEndian(mbap.AsSpan(4, 2)) - 1;
            if (pduLen < 2 || pduLen > 256) throw new TlsException("طول پاسخ Modbus TCP نامعتبر است");

            var pdu = new byte[pduLen];
            await ReadExactAsync(_stream, pdu, readCts.Token);
            if ((pdu[0] & 0x80) != 0) throw new TlsException($"خطای Modbus TCP (کد {pdu[1]})");
            int byteCount = pdu[1];
            if (pdu.Length < 2 + byteCount) throw new TlsException("پاسخ Modbus TCP ناقص است");
            return pdu.AsSpan(2, byteCount).ToArray();
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            ResetTcp();
            throw new TimeoutException($"کنسول Modbus TCP ({s.TcpHost}:{s.TcpPort}) پاسخ نداد");
        }
        catch (Exception e) when (e is SocketException or IOException)
        {
            ResetTcp();
            throw new IOException($"خطای شبکه Modbus TCP ({s.TcpHost}:{s.TcpPort}): {e.Message}", e);
        }
    }

    private static async Task ReadExactAsync(NetworkStream stream, byte[] buf, CancellationToken ct)
    {
        int offset = 0;
        while (offset < buf.Length)
        {
            int n = await stream.ReadAsync(buf.AsMemory(offset, buf.Length - offset), ct);
            if (n == 0) throw new IOException("اتصال Modbus TCP بسته شد");
            offset += n;
        }
    }

    private void ResetTcp()
    {
        try { _stream?.Dispose(); } catch { }
        try { _client?.Dispose(); } catch { }
        _stream = null;
        _client = null;
    }

    public void Dispose()
    {
        _port?.Dispose();
        ResetTcp();
        _lock.Dispose();
    }
}
