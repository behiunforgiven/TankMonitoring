using System.Security.Cryptography;
using TankMonitor.Licensing;

// Vendor-only tool. Never ship it or the private key with the app.
switch (args.FirstOrDefault())
{
    case "keygen" when args.Length == 2:
        if (File.Exists(args[1])) { Console.Error.WriteLine($"{args[1]} exists; refusing to overwrite a private key."); return 1; }
        using (var key = ECDsa.Create(ECCurve.NamedCurves.nistP256))
        {
            File.WriteAllText(args[1], key.ExportECPrivateKeyPem());
            Console.WriteLine($"Private key written to {args[1]} — keep it secret and backed up.");
            Console.WriteLine("Paste this public key into src/TankMonitor/Licensing/License.cs (PublicKey):");
            Console.WriteLine(Convert.ToBase64String(key.ExportSubjectPublicKeyInfo()));
        }
        return 0;

    case "issue" when args.Length == 5:
        using (var key = ECDsa.Create())
        {
            key.ImportFromPem(File.ReadAllText(args[1]));
            File.WriteAllText(args[4], LicenseFormat.Create(args[2], args[3], key));
            Console.WriteLine($"License for {args[3]} ({args[2]}) written to {args[4]}");
        }
        return 0;

    default:
        Console.WriteLine("""
            Usage:
              LicenseGen keygen <private-key.pem>                                   (once)
              LicenseGen issue  <private-key.pem> <machine-id> "<customer>" <license.key>
            The machine id is shown by Tank Monitor when it has no valid license.
            """);
        return 1;
}
