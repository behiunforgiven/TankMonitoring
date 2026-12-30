using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace TankMonitor.Licensing;

public enum LicenseStatus
{
    Valid,
    Missing,
    InvalidFormat,
    InvalidSignature,
    MachineMismatch,
    Expired,
    ClockTampered,
}

public sealed record LicenseData(
    string Id,
    string MachineId,
    string Customer,
    DateOnly IssuedDate,
    DateOnly? ExpiresDate,
    string StationCode = "",
    string Phone = "",
    string Notes = "")
{
    public bool IsPerpetual => ExpiresDate is null;

    public int? DaysRemaining(DateOnly? today = null)
    {
        if (ExpiresDate is null) return null;
        var now = today ?? DateOnly.FromDateTime(DateTime.UtcNow);
        return ExpiresDate.Value.DayNumber - now.DayNumber;
    }
}

public sealed record LicenseCheckResult(LicenseStatus Status, LicenseData? Data = null)
{
    public bool IsValid => Status == LicenseStatus.Valid && Data is not null;
}

/// <summary>
/// license.key v2 format: key=value lines signed with ECDSA-P256 (SHA-256).
/// Shared by TankMonitor (verify with public key) and LicenseGen (sign with private key).
/// </summary>
public static class LicenseFormat
{
    public const int CurrentVersion = 2;

    public static string GenerateLicenseId(DateOnly? date = null)
    {
        var year = (date ?? DateOnly.FromDateTime(DateTime.UtcNow)).Year;
        var suffix = Convert.ToHexString(RandomNumberGenerator.GetBytes(3));
        return $"LIC-{year}-{suffix}";
    }

    private static byte[] CanonicalPayload(LicenseData data)
    {
        var issued = data.IssuedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var expires = data.ExpiresDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";
        var canonical = string.Join('|',
            "TankMonitor",
            $"v{CurrentVersion}",
            data.Id.Trim(),
            data.MachineId.Trim().ToUpperInvariant(),
            data.Customer.Trim(),
            issued,
            expires,
            data.StationCode.Trim(),
            data.Phone.Trim(),
            data.Notes.Trim());
        return Encoding.UTF8.GetBytes(canonical);
    }

    private static string CleanSingleLine(string value, string fieldName)
    {
        if (value.Contains('\n') || value.Contains('\r'))
            throw new ArgumentException($"{fieldName} must be a single line.");
        return value.Trim();
    }

    public static string Create(LicenseData input, ECDsa privateKey)
    {
        var id = CleanSingleLine(string.IsNullOrWhiteSpace(input.Id) ? GenerateLicenseId(input.IssuedDate) : input.Id, nameof(input.Id));
        var machine = CleanSingleLine(input.MachineId, nameof(input.MachineId)).ToUpperInvariant();
        var customer = CleanSingleLine(input.Customer, nameof(input.Customer));
        var stationCode = CleanSingleLine(input.StationCode ?? "", nameof(input.StationCode));
        var phone = CleanSingleLine(input.Phone ?? "", nameof(input.Phone));
        var notes = CleanSingleLine(input.Notes ?? "", nameof(input.Notes));

        if (machine.Length == 0) throw new ArgumentException("Machine ID is required.");
        if (customer.Length == 0) throw new ArgumentException("Customer name is required.");

        var normalized = new LicenseData(id, machine, customer, input.IssuedDate, input.ExpiresDate, stationCode, phone, notes);
        var sig = privateKey.SignData(CanonicalPayload(normalized), HashAlgorithmName.SHA256);

        var sb = new StringBuilder();
        sb.AppendLine($"version={CurrentVersion}");
        sb.AppendLine($"id={normalized.Id}");
        sb.AppendLine($"machine={normalized.MachineId}");
        sb.AppendLine($"customer={normalized.Customer}");
        sb.AppendLine($"issued={normalized.IssuedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
        if (normalized.ExpiresDate is { } exp)
            sb.AppendLine($"expires={exp.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
        if (normalized.StationCode.Length > 0)
            sb.AppendLine($"station_code={normalized.StationCode}");
        if (normalized.Phone.Length > 0)
            sb.AppendLine($"phone={normalized.Phone}");
        if (normalized.Notes.Length > 0)
            sb.AppendLine($"notes={normalized.Notes}");
        sb.AppendLine($"signature={Convert.ToBase64String(sig)}");
        return sb.ToString();
    }

    /// <summary>
    /// Verifies a v2 license file. Pass <paramref name="expectedMachineId"/> = null to inspect
    /// and validate signature/expiry without binding to the current machine.
    /// </summary>
    public static LicenseCheckResult Verify(string text, string? expectedMachineId, ECDsa publicKey, DateOnly? today = null)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new LicenseCheckResult(LicenseStatus.InvalidFormat);

        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var rawLine in text.Replace("\r", "").Split('\n'))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var eq = line.IndexOf('=');
            if (eq <= 0) return new LicenseCheckResult(LicenseStatus.InvalidFormat);
            var key = line[..eq].Trim();
            var val = line[(eq + 1)..].Trim();
            fields[key] = val;
        }

        if (!fields.TryGetValue("version", out var verStr) || verStr != CurrentVersion.ToString(CultureInfo.InvariantCulture))
            return new LicenseCheckResult(LicenseStatus.InvalidFormat);

        if (!fields.TryGetValue("id", out var id) || string.IsNullOrWhiteSpace(id))
            return new LicenseCheckResult(LicenseStatus.InvalidFormat);
        if (!fields.TryGetValue("machine", out var machine) || string.IsNullOrWhiteSpace(machine))
            return new LicenseCheckResult(LicenseStatus.InvalidFormat);
        if (!fields.TryGetValue("customer", out var customer) || string.IsNullOrWhiteSpace(customer))
            return new LicenseCheckResult(LicenseStatus.InvalidFormat);
        if (!fields.TryGetValue("issued", out var issuedStr) ||
            !DateOnly.TryParseExact(issuedStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var issued))
            return new LicenseCheckResult(LicenseStatus.InvalidFormat);

        DateOnly? expires = null;
        if (fields.TryGetValue("expires", out var expiresStr) && !string.IsNullOrWhiteSpace(expiresStr))
        {
            if (!DateOnly.TryParseExact(expiresStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedExp))
                return new LicenseCheckResult(LicenseStatus.InvalidFormat);
            expires = parsedExp;
        }

        if (!fields.TryGetValue("signature", out var sigStr) || string.IsNullOrWhiteSpace(sigStr))
            return new LicenseCheckResult(LicenseStatus.InvalidFormat);

        byte[] sig;
        try { sig = Convert.FromBase64String(sigStr); }
        catch (FormatException) { return new LicenseCheckResult(LicenseStatus.InvalidFormat); }

        var data = new LicenseData(
            Id: id,
            MachineId: machine.ToUpperInvariant(),
            Customer: customer,
            IssuedDate: issued,
            ExpiresDate: expires,
            StationCode: fields.GetValueOrDefault("station_code", ""),
            Phone: fields.GetValueOrDefault("phone", ""),
            Notes: fields.GetValueOrDefault("notes", ""));

        if (!publicKey.VerifyData(CanonicalPayload(data), sig, HashAlgorithmName.SHA256))
            return new LicenseCheckResult(LicenseStatus.InvalidSignature);

        if (expectedMachineId is not null &&
            !string.Equals(data.MachineId, expectedMachineId.Trim(), StringComparison.OrdinalIgnoreCase))
            return new LicenseCheckResult(LicenseStatus.MachineMismatch, data);

        var now = today ?? DateOnly.FromDateTime(DateTime.UtcNow);
        if (now < data.IssuedDate.AddDays(-1))
            return new LicenseCheckResult(LicenseStatus.ClockTampered, data);

        if (data.ExpiresDate is { } exp && now > exp)
            return new LicenseCheckResult(LicenseStatus.Expired, data);

        return new LicenseCheckResult(LicenseStatus.Valid, data);
    }
}
