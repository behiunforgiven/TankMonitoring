using System.Security.Cryptography;
using TankMonitor.Licensing;

namespace TankMonitor.Tests;

public class LicenseTests
{
    private readonly ECDsa _key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    private static readonly DateOnly Today = new(2026, 12, 30);

    private static LicenseData Sample(
        string machine = "ab12-0000-0000-0001",
        string customer = "جایگاه ۱",
        DateOnly? issued = null,
        DateOnly? expires = null,
        string stationCode = "ST-01",
        string phone = "09120000000",
        string notes = "Annual plan") =>
        new("LIC-2026-ABCDEF", machine, customer, issued ?? Today, expires, stationCode, phone, notes);

    [Fact]
    public void Valid_perpetual_license_verifies_all_fields()
    {
        var text = LicenseFormat.Create(Sample(expires: null), _key);
        var res = LicenseFormat.Verify(text, "AB12-0000-0000-0001", _key, Today);

        Assert.True(res.IsValid);
        Assert.Equal(LicenseStatus.Valid, res.Status);
        Assert.NotNull(res.Data);
        Assert.Equal("LIC-2026-ABCDEF", res.Data!.Id);
        Assert.Equal("AB12-0000-0000-0001", res.Data.MachineId);
        Assert.Equal("جایگاه ۱", res.Data.Customer);
        Assert.Equal("ST-01", res.Data.StationCode);
        Assert.Equal("09120000000", res.Data.Phone);
        Assert.Equal("Annual plan", res.Data.Notes);
        Assert.True(res.Data.IsPerpetual);
    }

    [Fact]
    public void Valid_expiring_license_verifies_before_and_on_end_date()
    {
        var exp = new DateOnly(2027, 12, 30);
        var text = LicenseFormat.Create(Sample(expires: exp), _key);

        var onIssue = LicenseFormat.Verify(text, "AB12-0000-0000-0001", _key, Today);
        Assert.True(onIssue.IsValid);
        Assert.Equal(365, onIssue.Data!.DaysRemaining(Today));

        var onExpiry = LicenseFormat.Verify(text, "AB12-0000-0000-0001", _key, exp);
        Assert.True(onExpiry.IsValid);
        Assert.Equal(0, onExpiry.Data!.DaysRemaining(exp));
    }

    [Fact]
    public void Expired_license_rejected_with_Expired_status()
    {
        var exp = new DateOnly(2027, 1, 15);
        var text = LicenseFormat.Create(Sample(expires: exp), _key);

        var res = LicenseFormat.Verify(text, "AB12-0000-0000-0001", _key, new DateOnly(2027, 1, 16));
        Assert.False(res.IsValid);
        Assert.Equal(LicenseStatus.Expired, res.Status);
        Assert.NotNull(res.Data);
        Assert.Equal(exp, res.Data!.ExpiresDate);
    }

    [Fact]
    public void Clock_rollback_before_issued_date_rejected()
    {
        var text = LicenseFormat.Create(Sample(issued: new DateOnly(2026, 12, 30), expires: new DateOnly(2027, 12, 30)), _key);
        var res = LicenseFormat.Verify(text, "AB12-0000-0000-0001", _key, new DateOnly(2025, 1, 1));

        Assert.False(res.IsValid);
        Assert.Equal(LicenseStatus.ClockTampered, res.Status);
    }

    [Fact]
    public void Other_machine_rejected_with_MachineMismatch()
    {
        var text = LicenseFormat.Create(Sample(machine: "AAAA-0000-0000-0001"), _key);
        var res = LicenseFormat.Verify(text, "AAAA-0000-0000-0002", _key, Today);

        Assert.False(res.IsValid);
        Assert.Equal(LicenseStatus.MachineMismatch, res.Status);
    }

    [Fact]
    public void Inspect_mode_allows_null_expected_machine()
    {
        var text = LicenseFormat.Create(Sample(machine: "AAAA-0000-0000-0001", expires: new DateOnly(2027, 6, 1)), _key);
        var res = LicenseFormat.Verify(text, expectedMachineId: null, _key, Today);

        Assert.True(res.IsValid);
        Assert.Equal("AAAA-0000-0000-0001", res.Data!.MachineId);
    }

    [Fact]
    public void Edited_customer_or_expiry_or_metadata_rejected()
    {
        var text = LicenseFormat.Create(Sample(expires: new DateOnly(2027, 1, 1)), _key);

        Assert.Equal(LicenseStatus.InvalidSignature,
            LicenseFormat.Verify(text.Replace("جایگاه ۱", "جایگاه ۲"), "AB12-0000-0000-0001", _key, Today).Status);
        Assert.Equal(LicenseStatus.InvalidSignature,
            LicenseFormat.Verify(text.Replace("2027-01-01", "2099-01-01"), "AB12-0000-0000-0001", _key, Today).Status);
        Assert.Equal(LicenseStatus.InvalidSignature,
            LicenseFormat.Verify(text.Replace("ST-01", "ST-99"), "AB12-0000-0000-0001", _key, Today).Status);
        Assert.Equal(LicenseStatus.InvalidSignature,
            LicenseFormat.Verify(text.Replace("Annual plan", "Lifetime"), "AB12-0000-0000-0001", _key, Today).Status);
    }

    [Fact]
    public void Other_key_rejected()
    {
        using var other = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var text = LicenseFormat.Create(Sample(), other);
        var res = LicenseFormat.Verify(text, "AB12-0000-0000-0001", _key, Today);

        Assert.Equal(LicenseStatus.InvalidSignature, res.Status);
    }

    [Fact]
    public void Garbage_and_v1_rejected()
    {
        Assert.Equal(LicenseStatus.InvalidFormat, LicenseFormat.Verify("hello", "AAAA", _key, Today).Status);
        Assert.Equal(LicenseStatus.InvalidFormat, LicenseFormat.Verify("AAAA-0000-0000-0001\nCustomer\nZmFrZQ==\n", "AAAA-0000-0000-0001", _key, Today).Status);
    }

    [Fact]
    public void Hardware_id_is_stable_and_sensitive_to_hardware_changes()
    {
        Assert.Equal(License.MachineId(), License.MachineId());
        Assert.Matches("^[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{4}$", License.MachineId());

        var baseHw = new HardwareComponents("CPU123", "BOARD456", "UUID-789", "DISK001", "GUID-ABC");
        var sameHw = new HardwareComponents(" cpu123 ", "board456", "uuid-789", "disk001", "guid-abc");
        var diffDisk = baseHw with { DiskSerial = "DISK002" };
        var diffCpu = baseHw with { CpuId = "CPU999" };

        Assert.Equal(HardwareId.ComputeId(baseHw), HardwareId.ComputeId(sameHw));
        Assert.NotEqual(HardwareId.ComputeId(baseHw), HardwareId.ComputeId(diffDisk));
        Assert.NotEqual(HardwareId.ComputeId(baseHw), HardwareId.ComputeId(diffCpu));
    }

    [Fact]
    public void Hardware_id_ignores_oem_placeholders()
    {
        var withPlaceholder = new HardwareComponents("CPU123", "To be filled by O.E.M.", "00000000-0000-0000-0000-000000000000", "Default string", "GUID-ABC");
        var withEmpty = new HardwareComponents("CPU123", "", "", "", "GUID-ABC");

        Assert.Equal(HardwareId.ComputeId(withPlaceholder), HardwareId.ComputeId(withEmpty));
    }
}
