using System.Security.Cryptography;
using TankMonitor.Licensing;

namespace TankMonitor.Tests;

public class LicenseTests
{
    private readonly ECDsa _key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

    [Fact]
    public void Valid_license_verifies() =>
        Assert.Equal("جایگاه ۱", LicenseFormat.Verify(LicenseFormat.Create("ab12-0000-0000-0001", "جایگاه ۱", _key), "AB12-0000-0000-0001", _key));

    [Fact]
    public void Other_machine_rejected() =>
        Assert.Null(LicenseFormat.Verify(LicenseFormat.Create("AAAA-0000-0000-0001", "X", _key), "AAAA-0000-0000-0002", _key));

    [Fact]
    public void Edited_customer_rejected()
    {
        var text = LicenseFormat.Create("AAAA-0000-0000-0001", "X", _key).Replace("\nX\n", "\nY\n");
        Assert.Null(LicenseFormat.Verify(text, "AAAA-0000-0000-0001", _key));
    }

    [Fact]
    public void Other_key_rejected()
    {
        using var other = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        Assert.Null(LicenseFormat.Verify(LicenseFormat.Create("AAAA-0000-0000-0001", "X", other), "AAAA-0000-0000-0001", _key));
    }

    [Fact]
    public void Garbage_rejected() => Assert.Null(LicenseFormat.Verify("hello", "AAAA", _key));

    [Fact]
    public void Machine_id_is_stable() => Assert.Equal(License.MachineId(), License.MachineId());
}
