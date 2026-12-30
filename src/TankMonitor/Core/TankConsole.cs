using System.IO;
using System.IO.Ports;
using System.Text;

namespace TankMonitor.Core;

/// <summary>A tank gauge console: the real serial device or the built-in simulator.</summary>
public interface ITankConsole : IDisposable
{
    /// <summary>Sends SOH+command and returns the reply body (without SOH/ETX).</summary>
    Task<string> QueryAsync(string command, CancellationToken ct = default);

    /// <summary>Sends text as-is, no framing (used for the OPW iTouch sync string).</summary>
    Task SendRawAsync(string text);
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
