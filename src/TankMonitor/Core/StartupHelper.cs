using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace TankMonitor.Core;

/// <summary>Helpers for Windows auto-start registry entry and Settings PIN hashing.</summary>
public static class StartupHelper
{
    private const string RunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "TankMonitor";

    public static void SetStartWithWindows(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            if (key == null) return;
            if (enable)
            {
                var exe = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName;
                if (!string.IsNullOrWhiteSpace(exe))
                    key.SetValue(ValueName, $"\"{exe}\"");
            }
            else
            {
                key.DeleteValue(ValueName, throwOnMissingValue: false);
            }
        }
        catch
        {
            // Registry write may be blocked by group policy; ignore gracefully
        }
    }

    public static string HashPin(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin)) return "";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes("TankMonitorPin|" + pin.Trim()));
        return Convert.ToHexString(bytes);
    }

    public static bool VerifyPin(string pin, string expectedHash) =>
        string.IsNullOrEmpty(expectedHash) ||
        string.Equals(HashPin(pin), expectedHash, StringComparison.OrdinalIgnoreCase);
}
