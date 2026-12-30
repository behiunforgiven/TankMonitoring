using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using TankMonitor.Licensing;

namespace LicenseGen;

public partial class MainWindow : Window
{
    private ECDsa? _privateKey;
    private string? _lastGeneratedKeyText;
    private LicenseData? _lastGeneratedData;

    public MainWindow()
    {
        InitializeComponent();

        ExpiryPicker.SelectedDate = DateTime.Today.AddYears(1);
        LicenseIdBox.Text = LicenseFormat.GenerateLicenseId();

        LoadHardwareInfo();
        TryAutoLoadPrivateKey();
    }

    protected override void OnClosed(EventArgs e)
    {
        _privateKey?.Dispose();
        base.OnClosed(e);
    }

    private void LoadHardwareInfo()
    {
        try
        {
            ThisPcIdBox.Text = HardwareId.Current();
            var c = HardwareId.CurrentComponents();
            HwCpu.Text = DisplayOrDash(c.CpuId);
            HwBoard.Text = DisplayOrDash(c.BoardSerial);
            HwUuid.Text = DisplayOrDash(c.SystemUuid);
            HwDisk.Text = DisplayOrDash(c.DiskSerial);
            HwGuid.Text = DisplayOrDash(c.MachineGuid);
        }
        catch (Exception ex)
        {
            ThisPcIdBox.Text = "Unavailable: " + ex.Message;
        }
    }

    private static string DisplayOrDash(string value) => string.IsNullOrWhiteSpace(value) ? "— (not reported)" : value;

    private void TryAutoLoadPrivateKey()
    {
        var candidates = new List<string>();
        foreach (var start in new[] { Environment.CurrentDirectory, AppContext.BaseDirectory })
        {
            var dir = new DirectoryInfo(start);
            for (int i = 0; i < 6 && dir is not null; i++, dir = dir.Parent)
            {
                candidates.Add(Path.Combine(dir.FullName, "licensing-private-key.pem"));
            }
        }

        var found = candidates.FirstOrDefault(File.Exists);
        if (found is not null)
        {
            LoadPrivateKey(found);
        }
    }

    private void LoadPrivateKey(string path)
    {
        try
        {
            var key = ECDsa.Create();
            key.ImportFromPem(File.ReadAllText(path));
            _privateKey?.Dispose();
            _privateKey = key;
            KeyPathBox.Text = path;

            var pubBase64 = Convert.ToBase64String(key.ExportSubjectPublicKeyInfo());
            PublicKeyBox.Text = pubBase64;

            var matchesApp = string.Equals(pubBase64, License.PublicKey, StringComparison.Ordinal);
            if (matchesApp)
            {
                SetBadge(KeyStatusBadge, KeyStatusText, "#059669", "Key Ready (Matches App)");
                SetBanner(KeyMatchBanner, KeyMatchText, "OkSoft", "Ok",
                    "This private key matches TankMonitor's embedded PublicKey. Licenses signed with it will be accepted.");
            }
            else
            {
                SetBadge(KeyStatusBadge, KeyStatusText, "#D97706", "Key Loaded (Different PublicKey)");
                SetBanner(KeyMatchBanner, KeyMatchText, "WarnSoft", "Warn",
                    "This private key does NOT match TankMonitor's current License.PublicKey. Update License.cs and rebuild TankMonitor if you want to use this key.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load private key:\n{ex.Message}", "Invalid Private Key",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BrowseKey_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Select Private Key (PEM)",
            Filter = "PEM Private Key (*.pem)|*.pem|All files|*.*",
        };
        if (dlg.ShowDialog(this) == true)
        {
            LoadPrivateKey(dlg.FileName);
        }
    }

    private void GenerateKeyPair_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Title = "Save New Private Key",
            FileName = "licensing-private-key.pem",
            Filter = "PEM Private Key (*.pem)|*.pem|All files|*.*",
            OverwritePrompt = true,
        };
        if (dlg.ShowDialog(this) != true) return;

        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        File.WriteAllText(dlg.FileName, key.ExportECPrivateKeyPem());
        LoadPrivateKey(dlg.FileName);

        MessageBox.Show(
            "New ECDSA P-256 private key created and loaded.\n\n" +
            "Keep this .pem file secret and backed up.\n" +
            "Remember to copy the Public Key from the 'Keys & This PC' tab into src/TankMonitor/Licensing/License.cs if this replaces the existing key.",
            "Key Pair Generated", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void PasteMachineId_Click(object sender, RoutedEventArgs e)
    {
        if (Clipboard.ContainsText())
        {
            MachineIdBox.Text = Clipboard.GetText().Trim().ToUpperInvariant();
        }
    }

    private void UseThisPc_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            MachineIdBox.Text = HardwareId.Current();
        }
        catch (Exception ex)
        {
            ShowFormError("Could not read this PC's hardware ID: " + ex.Message);
        }
    }

    private void Perpetual_Changed(object sender, RoutedEventArgs e)
    {
        if (ExpiryControls is not null)
        {
            ExpiryControls.IsEnabled = PerpetualCheck.IsChecked != true;
            ExpiryControls.Opacity = PerpetualCheck.IsChecked == true ? 0.45 : 1.0;
        }
    }

    private void PresetExpiry_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string tag) return;
        PerpetualCheck.IsChecked = false;
        var today = DateTime.Today;
        ExpiryPicker.SelectedDate = tag switch
        {
            "30d" => today.AddDays(30),
            "3m" => today.AddMonths(3),
            "6m" => today.AddMonths(6),
            "1y" => today.AddYears(1),
            "2y" => today.AddYears(2),
            _ => today.AddYears(1),
        };
    }

    private void RegenId_Click(object sender, RoutedEventArgs e) =>
        LicenseIdBox.Text = LicenseFormat.GenerateLicenseId();

    private void FormInput_Changed(object sender, TextChangedEventArgs e) => HideFormError();
    private void ExpiryPicker_Changed(object? sender, SelectionChangedEventArgs e) => HideFormError();

    private void ClearForm_Click(object sender, RoutedEventArgs e)
    {
        MachineIdBox.Text = "";
        CustomerBox.Text = "";
        StationCodeBox.Text = "";
        PhoneBox.Text = "";
        NotesBox.Text = "";
        PerpetualCheck.IsChecked = false;
        ExpiryPicker.SelectedDate = DateTime.Today.AddYears(1);
        LicenseIdBox.Text = LicenseFormat.GenerateLicenseId();
        OutputPreviewBox.Text = "";
        _lastGeneratedKeyText = null;
        _lastGeneratedData = null;
        SaveOutputBtn.IsEnabled = false;
        CopyOutputBtn.IsEnabled = false;
        HideFormError();
        SetBanner(OutputBanner, OutputBannerText, "SurfaceAlt", "Muted",
            "Fill in the details and click Generate to sign a license.");
    }

    private bool TryGenerate(out string keyText, out LicenseData data)
    {
        keyText = "";
        data = null!;
        HideFormError();

        if (_privateKey is null)
        {
            ShowFormError("No private key is loaded. Browse for licensing-private-key.pem or generate a new key pair first.");
            return false;
        }

        var machineId = MachineIdBox.Text.Trim().ToUpperInvariant();
        if (machineId.Length == 0)
        {
            ShowFormError("Hardware Machine ID is required.");
            MachineIdBox.Focus();
            return false;
        }

        var customer = CustomerBox.Text.Trim();
        if (customer.Length == 0)
        {
            ShowFormError("Customer / Station Name is required.");
            CustomerBox.Focus();
            return false;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly? expires = null;
        if (PerpetualCheck.IsChecked != true)
        {
            if (ExpiryPicker.SelectedDate is not { } picked)
            {
                ShowFormError("Please select an End Date or check 'Perpetual license'.");
                return false;
            }
            expires = DateOnly.FromDateTime(picked);
            if (expires < today)
            {
                ShowFormError("End Date cannot be in the past.");
                return false;
            }
        }

        var id = string.IsNullOrWhiteSpace(LicenseIdBox.Text)
            ? LicenseFormat.GenerateLicenseId(today)
            : LicenseIdBox.Text.Trim();
        LicenseIdBox.Text = id;

        try
        {
            data = new LicenseData(
                Id: id,
                MachineId: machineId,
                Customer: customer,
                IssuedDate: today,
                ExpiresDate: expires,
                StationCode: StationCodeBox.Text.Trim(),
                Phone: PhoneBox.Text.Trim(),
                Notes: NotesBox.Text.Trim());

            keyText = LicenseFormat.Create(data, _privateKey);
            _lastGeneratedKeyText = keyText;
            _lastGeneratedData = data;
            OutputPreviewBox.Text = keyText;
            SaveOutputBtn.IsEnabled = true;
            CopyOutputBtn.IsEnabled = true;

            var expSummary = expires is { } exp ? $"expires {exp:yyyy-MM-dd}" : "perpetual";
            SetBanner(OutputBanner, OutputBannerText, "OkSoft", "Ok",
                $"Signed license {data.Id} for \"{data.Customer}\" ({expSummary}).");
            return true;
        }
        catch (Exception ex)
        {
            ShowFormError(ex.Message);
            return false;
        }
    }

    private void GeneratePreview_Click(object sender, RoutedEventArgs e)
    {
        TryGenerate(out _, out _);
    }

    private void GenerateAndSave_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGenerate(out var keyText, out var data)) return;
        SaveLicenseFile(keyText, data);
    }

    private void SaveOutput_Click(object sender, RoutedEventArgs e)
    {
        if (_lastGeneratedKeyText is null || _lastGeneratedData is null) return;
        SaveLicenseFile(_lastGeneratedKeyText, _lastGeneratedData);
    }

    private void SaveLicenseFile(string keyText, LicenseData data)
    {
        var safeName = Regex.Replace(data.StationCode.Length > 0 ? data.StationCode : data.Id, @"[^\w\-]+", "_");
        var dlg = new SaveFileDialog
        {
            Title = "Save license.key",
            FileName = $"license-{safeName}.key",
            Filter = "License Key (*.key)|*.key|All files|*.*",
            OverwritePrompt = true,
        };
        if (dlg.ShowDialog(this) != true) return;

        File.WriteAllText(dlg.FileName, keyText);
        SetBanner(OutputBanner, OutputBannerText, "OkSoft", "Ok",
            $"Saved to {dlg.FileName}");
    }

    private void CopyOutput_Click(object sender, RoutedEventArgs e)
    {
        if (_lastGeneratedKeyText is null) return;
        Clipboard.SetText(_lastGeneratedKeyText);
        SetBanner(OutputBanner, OutputBannerText, "AccentSoft", "Accent",
            "Signed license text copied to clipboard.");
    }

    private void OpenInspectFile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Open license.key",
            Filter = "License Key (*.key)|*.key|All files|*.*",
        };
        if (dlg.ShowDialog(this) != true) return;

        InspectInputBox.Text = File.ReadAllText(dlg.FileName);
        VerifyInspect();
    }

    private void VerifyInspect_Click(object sender, RoutedEventArgs e) => VerifyInspect();

    private void ClearInspect_Click(object sender, RoutedEventArgs e)
    {
        InspectInputBox.Text = "";
        InspectDetailsGrid.Visibility = Visibility.Collapsed;
        SetBanner(InspectBanner, InspectBannerText, "SurfaceAlt", "Muted",
            "Open or paste a license.key file and click Verify.");
    }

    private void VerifyInspect()
    {
        var text = InspectInputBox.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            InspectDetailsGrid.Visibility = Visibility.Collapsed;
            SetBanner(InspectBanner, InspectBannerText, "WarnSoft", "Warn", "No license text to verify.");
            return;
        }

        // Verify against embedded app public key first; if invalid and a different private key is loaded, try that too.
        using var appPubKey = ECDsa.Create();
        appPubKey.ImportSubjectPublicKeyInfo(Convert.FromBase64String(License.PublicKey), out _);
        var result = LicenseFormat.Verify(text, expectedMachineId: null, appPubKey);
        var verifiedWith = "TankMonitor embedded PublicKey";

        if (result.Status == LicenseStatus.InvalidSignature && _privateKey is not null)
        {
            var alt = LicenseFormat.Verify(text, expectedMachineId: null, _privateKey);
            if (alt.Status != LicenseStatus.InvalidSignature)
            {
                result = alt;
                verifiedWith = "loaded private key (differs from app PublicKey)";
            }
        }

        if (result.Data is null)
        {
            InspectDetailsGrid.Visibility = Visibility.Collapsed;
            var msg = result.Status == LicenseStatus.InvalidSignature
                ? "INVALID SIGNATURE — This license was tampered with or signed by an unknown key."
                : "INVALID FORMAT — Not a valid v2 license.key file.";
            SetBanner(InspectBanner, InspectBannerText, "DangerSoft", "Danger", msg);
            return;
        }

        var d = result.Data;
        InspectDetailsGrid.Visibility = Visibility.Visible;
        InspId.Text = d.Id;
        InspMachine.Text = d.MachineId;
        InspCustomer.Text = d.Customer;
        InspStation.Text = string.IsNullOrWhiteSpace(d.StationCode) ? "—" : d.StationCode;
        InspPhone.Text = string.IsNullOrWhiteSpace(d.Phone) ? "—" : d.Phone;
        InspIssued.Text = d.IssuedDate.ToString("yyyy-MM-dd");
        InspNotes.Text = string.IsNullOrWhiteSpace(d.Notes) ? "—" : d.Notes;

        if (d.IsPerpetual)
        {
            InspExpires.Text = "Perpetual (No Expiry)";
        }
        else
        {
            var days = d.DaysRemaining() ?? 0;
            InspExpires.Text = days >= 0
                ? $"{d.ExpiresDate:yyyy-MM-dd} ({days} days remaining)"
                : $"{d.ExpiresDate:yyyy-MM-dd} (Expired {-days} days ago)";
        }

        var thisPc = ThisPcIdBox.Text;
        var matchesPc = string.Equals(d.MachineId, thisPc, StringComparison.OrdinalIgnoreCase);
        InspPcMatch.Text = matchesPc ? "Matches this PC" : "Different PC";
        InspPcMatch.Foreground = (Brush)FindResource(matchesPc ? "Ok" : "Muted");

        switch (result.Status)
        {
            case LicenseStatus.Valid:
                SetBanner(InspectBanner, InspectBannerText, "OkSoft", "Ok",
                    $"VALID SIGNATURE ({verifiedWith}) — Active license.");
                break;
            case LicenseStatus.Expired:
                SetBanner(InspectBanner, InspectBannerText, "DangerSoft", "Danger",
                    $"EXPIRED — Signature valid ({verifiedWith}), but end date has passed.");
                break;
            case LicenseStatus.ClockTampered:
                SetBanner(InspectBanner, InspectBannerText, "WarnSoft", "Warn",
                    $"CLOCK WARNING — Issued date is in the future relative to this PC's clock.");
                break;
        }
    }

    private void CopyPublicKey_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(PublicKeyBox.Text))
        {
            Clipboard.SetText(PublicKeyBox.Text);
        }
    }

    private void CopyThisPcId_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(ThisPcIdBox.Text))
        {
            Clipboard.SetText(ThisPcIdBox.Text);
        }
    }

    private void ShowFormError(string msg)
    {
        FormErrorText.Text = msg;
        FormErrorBox.Visibility = Visibility.Visible;
    }

    private void HideFormError() => FormErrorBox.Visibility = Visibility.Collapsed;

    private static void SetBadge(Border badge, TextBlock text, string hexBg, string label)
    {
        badge.Background = (Brush)new BrushConverter().ConvertFromString(hexBg)!;
        text.Text = label;
    }

    private void SetBanner(Border banner, TextBlock text, string bgKey, string fgKey, string message)
    {
        banner.Background = (Brush)FindResource(bgKey);
        text.Foreground = (Brush)FindResource(fgKey);
        text.Text = message;
    }
}
