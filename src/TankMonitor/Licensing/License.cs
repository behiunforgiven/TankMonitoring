using System.IO;
using System.Security.Cryptography;

namespace TankMonitor.Licensing;

public static class License
{
    // Public half of licensing-private-key.pem (made with LicenseGen).
    public const string PublicKey =
        "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE9cF4onDKdi2Fsfr2l5YWyN/L28Qi2PAUQY/Lg5zMUzPA6PXoQjnY2GlzKX0A6oi00nMrNe/QzEfMdxVMPAEbCg==";

    /// <summary>Stable per-PC hardware fingerprint.</summary>
    public static string MachineId() => HardwareId.Current();

    /// <summary>Verifies license.key at <paramref name="path"/> for this PC.</summary>
    public static LicenseCheckResult Check(string path)
    {
        if (!File.Exists(path)) return new LicenseCheckResult(LicenseStatus.Missing);
        using var key = ECDsa.Create();
        key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(PublicKey), out _);
        return LicenseFormat.Verify(File.ReadAllText(path), MachineId(), key);
    }
}
