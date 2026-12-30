using System.Security.Cryptography;
using System.Text;

namespace TankMonitor.Licensing;

/// <summary>
/// license.key = 3 lines: machine id, customer name, base64 ECDSA-P256 signature.
/// Shared by the app (verify with the public key) and LicenseGen (sign with the private key).
/// </summary>
public static class LicenseFormat
{
    private static byte[] Payload(string machineId, string customer) =>
        Encoding.UTF8.GetBytes($"TankMonitor|{machineId.Trim().ToUpperInvariant()}|{customer.Trim()}");

    public static string Create(string machineId, string customer, ECDsa privateKey)
    {
        if (customer.Contains('\n')) throw new ArgumentException("Customer name must be one line");
        var sig = privateKey.SignData(Payload(machineId, customer), HashAlgorithmName.SHA256);
        return $"{machineId.Trim().ToUpperInvariant()}\n{customer.Trim()}\n{Convert.ToBase64String(sig)}\n";
    }

    /// <summary>Returns the customer name if the license is validly signed for this machine, else null.</summary>
    public static string? Verify(string text, string machineId, ECDsa publicKey)
    {
        var lines = text.Replace("\r", "").Split('\n');
        if (lines.Length < 3) return null;
        if (!string.Equals(lines[0].Trim(), machineId, StringComparison.OrdinalIgnoreCase)) return null;
        byte[] sig;
        try { sig = Convert.FromBase64String(lines[2].Trim()); }
        catch (FormatException) { return null; }
        return publicKey.VerifyData(Payload(lines[0], lines[1]), sig, HashAlgorithmName.SHA256) ? lines[1].Trim() : null;
    }
}
