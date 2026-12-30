namespace TankMonitor.Core;

/// <summary>
/// Reads every configured tank in turn, then waits PollSeconds. Start it from the UI thread:
/// awaits resume there, so events and the save callback run on the UI thread.
/// </summary>
public sealed class Poller(AppSettings settings, ITankConsole console, Action<TankReading> save)
{
    private readonly Dictionary<int, DateTime> _lastSaved = [];
    private CancellationTokenSource? _cts;

    public event Action<TankReading>? Reading;
    public event Action<int, string>? Failed;

    public async void Start()
    {
        if (_cts != null) return;
        var cts = _cts = new CancellationTokenSource();
        try
        {
            while (!cts.IsCancellationRequested)
            {
                foreach (var tank in settings.Tanks.ToList())
                {
                    if (cts.IsCancellationRequested) break;
                    await PollOne(tank.Number, cts.Token);
                }
                await Task.Delay(TimeSpan.FromSeconds(Math.Max(1, settings.PollSeconds)), cts.Token);
            }
        }
        catch (OperationCanceledException) { }
    }

    public void Stop()
    {
        _cts?.Cancel();
        _cts = null;
    }

    private async Task PollOne(int tank, CancellationToken ct)
    {
        try
        {
            var reply = await console.QueryAsync(TlsProtocol.InventoryCommand(tank), ct);
            var r = TlsProtocol.ParseInventory(reply, tank);
            var now = DateTime.Now;
            if (!_lastSaved.TryGetValue(tank, out var last) || now - last >= TimeSpan.FromMinutes(settings.SaveMinutes))
            {
                save(r);
                _lastSaved[tank] = now;
            }
            Reading?.Invoke(r);
        }
        catch (Exception e) when (e is not OperationCanceledException) // incl. DB errors: keep polling, report it
        {
            if (!ct.IsCancellationRequested) // errors from the console being closed on Stop aren't failures
                Failed?.Invoke(tank, e is TlsException ? "پاسخ نامعتبر از کنسول: " + e.Message : e.Message);
        }
    }
}
