using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using System.Management;

namespace TankMonitor.Licensing;

public sealed record HardwareComponents(
    string CpuId,
    string BoardSerial,
    string SystemUuid,
    string DiskSerial,
    string MachineGuid);

/// <summary>
/// Computes a strict, deterministic per-PC hardware fingerprint combining
/// CPU, motherboard/BIOS, primary disk, and Windows MachineGuid.
/// </summary>
[SupportedOSPlatform("windows")]
public static class HardwareId
{
    private static readonly HashSet<string> Placeholders = new(StringComparer.OrdinalIgnoreCase)
    {
        "", "NONE", "N/A", "NA", "NULL", "UNKNOWN", "DEFAULT",
        "DEFAULT STRING", "TO BE FILLED BY O.E.M.", "TO BE FILLED BY OEM",
        "SYSTEM SERIAL NUMBER", "BASE BOARD SERIAL NUMBER", "CHASSIS SERIAL NUMBER",
        "NOT SPECIFIED", "NOT AVAILABLE", "EMPTY", "OEM",
        "0", "00000000", "000000000000",
        "00000000-0000-0000-0000-000000000000",
        "FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF",
    };

    private static readonly Lazy<HardwareComponents> CachedComponents = new(ReadComponents);
    private static readonly Lazy<string> CachedId = new(() => ComputeId(CachedComponents.Value));

    public static string Current() => CachedId.Value;

    public static HardwareComponents CurrentComponents() => CachedComponents.Value;

    public static string ComputeId(HardwareComponents c)
    {
        var cpu = Normalize(c.CpuId);
        var board = Normalize(c.BoardSerial);
        var uuid = Normalize(c.SystemUuid);
        var disk = Normalize(c.DiskSerial);
        var guid = Normalize(c.MachineGuid);

        if (cpu.Length == 0 && board.Length == 0 && uuid.Length == 0 && disk.Length == 0 && guid.Length == 0)
            throw new InvalidOperationException("Unable to read any hardware or system identifiers.");

        var raw = $"TM-HW-V2|CPU={cpu}|BOARD={board}|UUID={uuid}|DISK={disk}|GUID={guid}";
        var hex = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)))[..16];
        return string.Join('-', Enumerable.Range(0, 4).Select(i => hex.Substring(i * 4, 4)));
    }

    internal static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var clean = value.Trim().ToUpperInvariant();
        if (Placeholders.Contains(clean)) return "";
        // Reject strings made solely of zeros, dots, dashes, or spaces
        if (clean.All(ch => ch is '0' or '.' or '-' or ' ' or 'F')) return "";
        return clean;
    }

    private static HardwareComponents ReadComponents() => new(
        CpuId: QueryWmiFirst("SELECT ProcessorId FROM Win32_Processor", "ProcessorId"),
        BoardSerial: QueryWmiFirst("SELECT SerialNumber FROM Win32_BaseBoard", "SerialNumber"),
        SystemUuid: QueryWmiFirst("SELECT UUID FROM Win32_ComputerSystemProduct", "UUID"),
        DiskSerial: QueryPrimaryDiskSerial(),
        MachineGuid: ReadMachineGuid());

    private static string QueryWmiFirst(string query, string property)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            foreach (var obj in searcher.Get())
            {
                using (obj)
                {
                    var val = Normalize(obj[property]?.ToString());
                    if (val.Length > 0) return val;
                }
            }
        }
        catch
        {
            // Degrade gracefully if WMI class is unavailable on this machine
        }
        return "";
    }

    private static string QueryPrimaryDiskSerial()
    {
        try
        {
            var candidates = new List<(int Index, bool IsUsb, string Serial)>();
            using var searcher = new ManagementObjectSearcher("SELECT Index, InterfaceType, SerialNumber FROM Win32_DiskDrive");
            foreach (var obj in searcher.Get())
            {
                using (obj)
                {
                    var serial = Normalize(obj["SerialNumber"]?.ToString());
                    if (serial.Length == 0) continue;
                    var iface = obj["InterfaceType"]?.ToString() ?? "";
                    var isUsb = iface.Equals("USB", StringComparison.OrdinalIgnoreCase);
                    var index = int.TryParse(obj["Index"]?.ToString(), out var idx) ? idx : int.MaxValue;
                    candidates.Add((index, isUsb, serial));
                }
            }

            // Prefer internal (non-USB) disk with lowest index (boot/system drive)
            return candidates
                .OrderBy(c => c.IsUsb ? 1 : 0)
                .ThenBy(c => c.Index)
                .Select(c => c.Serial)
                .FirstOrDefault() ?? "";
        }
        catch
        {
            return "";
        }
    }

    private static string ReadMachineGuid()
    {
        try
        {
            using var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            return Normalize(hklm.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography")?.GetValue("MachineGuid") as string);
        }
        catch
        {
            return "";
        }
    }
}
