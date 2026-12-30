using System.IO;
using System.IO.Ports;
using System.Net.Sockets;
using System.Text;

namespace TankMonitor.Core;

/// <summary>A tank gauge console: serial, TCP/IP, Modbus, or the built-in simulator.</summary>
public interface ITankConsole : IDisposable
{
    /// <summary>Sends SOH+command and returns the reply body (without SOH/ETX).</summary>
    Task<string> QueryAsync(string command, CancellationToken ct = default);

    /// <summary>Sends text as-is, no framing (used for the OPW iTouch sync string).</summary>
    Task SendRawAsync(string text);
}

public static class ConsoleFactory
{
    public static ITankConsole Create(AppSettings s, bool useSimulator)
    {
        if (useSimulator) return new SimulatorConsole(s.Tanks);
        return s.Console switch
        {
            ConsoleModel.ModbusRtu => new ModbusConsole(s, isTcp: false),
            ConsoleModel.ModbusTcp => new ModbusConsole(s, isTcp: true),
            _ => s.Connection == ConnectionMode.Tcp ? new TcpConsole(s) : new SerialConsole(s),
        };
    }
}

public sealed class SerialConsole(AppSettings s) : ITankConsole
{
    private readonly SerialPort _port = new(s.PortName, s.BaudRate, s.Parity, s.DataBits, s.StopBits)
    {
        Handshake = s.Handshake,
        ReadTimeout = s.TimeoutMs,
        WriteTimeout = s.TimeoutMs,
        Encoding = Encoding.Latin1,
    };
    private readonly SemaphoreSlim _lock = new(1, 1); // one request on the wire at a time

    public async Task<string> QueryAsync(string command, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { return await Task.Run(() => Exchange(command), ct); }
        finally { _lock.Release(); }
    }

    public async Task SendRawAsync(string text)
    {
        await _lock.WaitAsync();
        try { await Task.Run(() => { EnsureOpen(); _port.Write(text); }); }
        finally { _lock.Release(); }
    }

    private string Exchange(string command)
    {
        try
        {
            EnsureOpen();
            _port.DiscardInBuffer(); // drop late replies from a previous timed-out request
            _port.Write([TlsProtocol.Soh], 0, 1);
            var sec = s.SecurityCode?.Trim();
            if (!string.IsNullOrEmpty(sec)) _port.Write(sec);
            _port.Write(command);

            // Allow enough total time for long i202 multi-delivery replies at slow baud rates (e.g. 1200-2400 baud),
            // while ReadTimeout still catches a silent/unresponsive console within TimeoutMs.
            var deadline = DateTime.UtcNow.AddMilliseconds(Math.Max(s.TimeoutMs * 4, 15000));
            var sb = new StringBuilder();
            bool started = false;
            while (true)
            {
                if (DateTime.UtcNow > deadline) throw new TimeoutException("Reply did not finish in time");
                int b = _port.ReadByte(); // throws TimeoutException after ReadTimeout of silence
                if (b == TlsProtocol.Soh) { started = true; sb.Clear(); continue; }
                if (!started) continue;
                if (b == TlsProtocol.Etx) return sb.ToString();
                sb.Append((char)b);
            }
        }
        catch (TimeoutException)
        {
            throw new TimeoutException("کنسول پاسخ نداد (پایان مهلت انتظار)");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            _port.Close(); // reopen on next request (e.g. USB adapter unplugged)
            throw new IOException(e switch
            {
                FileNotFoundException => $"پورت {s.PortName} پیدا نشد",
                UnauthorizedAccessException => $"پورت {s.PortName} در اختیار برنامه دیگری است",
                _ => $"خطای پورت {s.PortName}: {e.Message}",
            }, e);
        }
    }

    private void EnsureOpen()
    {
        if (!_port.IsOpen) _port.Open();
    }

    public void Dispose()
    {
        _port.Dispose();
        _lock.Dispose();
    }
}

/// <summary>
/// Veeder-Root TLS / OPW / Fafnir / Franklin console over Ethernet TCP/IP (direct or Moxa NPort serial server, typically port 10001).
/// </summary>
public sealed class TcpConsole(AppSettings s) : ITankConsole
{
    private readonly SemaphoreSlim _lock = new(1, 1);
    private TcpClient? _client;
    private NetworkStream? _stream;

    public async Task<string> QueryAsync(string command, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { return await ExchangeAsync(command, ct); }
        finally { _lock.Release(); }
    }

    public async Task SendRawAsync(string text)
    {
        await _lock.WaitAsync();
        try
        {
            await EnsureConnectedAsync(CancellationToken.None);
            var bytes = Encoding.Latin1.GetBytes(text);
            await _stream!.WriteAsync(bytes);
        }
        finally { _lock.Release(); }
    }

    private async Task<string> ExchangeAsync(string command, CancellationToken ct)
    {
        try
        {
            await EnsureConnectedAsync(ct);
            var stream = _stream!;

            // Drain any stale bytes already buffered
            var drain = new byte[256];
            while (stream.DataAvailable) _ = await stream.ReadAsync(drain, ct);

            var sec = s.SecurityCode?.Trim() ?? "";
            var payload = Encoding.Latin1.GetBytes($"{(char)TlsProtocol.Soh}{sec}{command}");
            await stream.WriteAsync(payload, ct);

            using var readCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            readCts.CancelAfter(Math.Max(s.TimeoutMs * 4, 15000));

            var sb = new StringBuilder();
            var buf = new byte[1];
            bool started = false;
            while (true)
            {
                using var byteCts = CancellationTokenSource.CreateLinkedTokenSource(readCts.Token);
                byteCts.CancelAfter(s.TimeoutMs);
                int n = await stream.ReadAsync(buf, byteCts.Token);
                if (n == 0) throw new IOException($"اتصال با {s.TcpHost}:{s.TcpPort} بسته شد");
                byte b = buf[0];
                if (b == TlsProtocol.Soh) { started = true; sb.Clear(); continue; }
                if (!started) continue;
                if (b == TlsProtocol.Etx) return sb.ToString();
                sb.Append((char)b);
            }
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            ResetConnection();
            throw new TimeoutException($"کنسول شبکه‌ای {s.TcpHost}:{s.TcpPort} پاسخ نداد");
        }
        catch (Exception e) when (e is SocketException or IOException)
        {
            ResetConnection();
            throw new IOException($"خطای ارتباط شبکه ({s.TcpHost}:{s.TcpPort}): {e.Message}", e);
        }
    }

    private async Task EnsureConnectedAsync(CancellationToken ct)
    {
        if (_client is { Connected: true } && _stream != null) return;
        ResetConnection();
        var client = new TcpClient();
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(s.TimeoutMs);
        await client.ConnectAsync(s.TcpHost, s.TcpPort, cts.Token);
        _client = client;
        _stream = client.GetStream();
    }

    private void ResetConnection()
    {
        try { _stream?.Dispose(); } catch { }
        try { _client?.Dispose(); } catch { }
        _stream = null;
        _client = null;
    }

    public void Dispose()
    {
        ResetConnection();
        _lock.Dispose();
    }
}
