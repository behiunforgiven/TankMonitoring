using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace TankMonitor.Licensing;

public static class License
{
    // Public half of licensing-private-key.pem (made with LicenseGen keygen).
    private const string PublicKey =
        "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE9cF4onDKdi2Fsfr2l5YWyN/L28Qi2PAUQY/Lg5zMUzPA6PXoQjnY2GlzKX0A6oi00nMrNe/QzEfMdxVMPAEbCg==";

    /// <summary>
    /// Stable per-PC id derived from Windows' MachineGuid.
    /// shortcut: changes if Windows is reinstalled; the customer then needs a new license.
    /// </summary>
    public static string MachineId()
    {
        using var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
        var guid = hklm.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography")?.GetValue("MachineGuid") as string
                   ?? throw new InvalidOperationException("MachineGuid not found");
        var hex = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(guid)))[..16];
        return string.Join('-', Enumerable.Range(0, 4).Select(i => hex.Substring(i * 4, 4)));
    }

    /// <summary>Customer name when license.key at <paramref name="path"/> is valid for this PC, else null.</summary>
    public static string? Check(string path)
    {
        if (!File.Exists(path)) return null;
        using var key = ECDsa.Create();
        key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(PublicKey), out _);
        return LicenseFormat.Verify(File.ReadAllText(path), MachineId(), key);
    }
}
