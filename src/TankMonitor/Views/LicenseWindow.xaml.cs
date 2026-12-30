using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using Microsoft.Win32;
using TankMonitor.Core;
using TankMonitor.Licensing;

namespace TankMonitor.Views;

public partial class LicenseWindow : Window
{
    public LicenseData? LicenseData { get; private set; }

    public LicenseWindow(LicenseCheckResult? initialCheck = null)
    {
        InitializeComponent();
        IdBox.Text = License.MachineId();

        if (initialCheck is { Status: not LicenseStatus.Missing and not LicenseStatus.Valid })
        {
            ApplyInitialStatus(initialCheck);
        }
    }

    private void ApplyInitialStatus(LicenseCheckResult check)
    {
        switch (check.Status)
        {
            case LicenseStatus.Expired:
                TitleText.Text = "اعتبار مجوز این رایانه به پایان رسیده است";
                var expStr = check.Data?.ExpiresDate is { } d
                    ? Shamsi.Date(d.ToDateTime(TimeOnly.MinValue))
                    : "";
                ShowError(string.IsNullOrEmpty(expStr)
                    ? "مجوز فعلی منقضی شده است. لطفاً فایل مجوز تمدیدشده را انتخاب کنید."
                    : $"مجوز جایگاه «{check.Data?.Customer}» در تاریخ {expStr} منقضی شده است. لطفاً مجوز جدید دریافت کنید.");
                break;

            case LicenseStatus.MachineMismatch:
                TitleText.Text = "مجوز با سخت‌افزار این رایانه همخوانی ندارد";
                ShowError("سخت‌افزار این رایانه با فایل مجوز موجود مطابقت ندارد. شناسه زیر را برای صدور مجوز جدید ارسال کنید.");
                break;

            case LicenseStatus.ClockTampered:
                TitleText.Text = "تاریخ سیستم نامعتبر است";
                ShowError("تاریخ رایانه عقب‌تر از تاریخ صدور مجوز است. لطفاً تاریخ و ساعت ویندوز را تصحیح کرده و دوباره تلاش کنید.");
                break;

            default:
                ShowError("فایل مجوز موجود معتبر نیست. لطفاً یک فایل مجوز معتبر انتخاب کنید.");
                break;
        }
    }

    private void ShowError(string message)
    {
        ErrorMessage.Text = message;
        ErrorBox.Visibility = Visibility.Visible;
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // WinForms Clipboard retries on transient CLIPBRD_E_CANT_OPEN (0x800401D0) locks
            // caused by RDP, clipboard history, or other monitors; WPF's Clipboard.SetText does not.
            System.Windows.Forms.Clipboard.SetDataObject(IdBox.Text, copy: true, retryTimes: 10, retryDelay: 50);
        }
        catch (ExternalException)
        {
            IdBox.Focus();
            IdBox.SelectAll();
            App.Error("امکان دسترسی به کلیپ‌بورد وجود ندارد. لطفاً با کلیدهای Ctrl+C شناسه انتخاب‌شده را کپی کنید.");
        }
    }

    private void Load_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "License (*.key)|*.key|All files|*.*" };
        if (dlg.ShowDialog(this) != true) return;
        var tmp = AppPaths.License + ".new";
        File.Copy(dlg.FileName, tmp, overwrite: true);
        var result = License.Check(tmp);
        if (!result.IsValid)
        {
            File.Delete(tmp);
            ShowError(DescribeFailure(result));
            return;
        }

        LicenseData = result.Data;
        File.Move(tmp, AppPaths.License, overwrite: true);
        DialogResult = true;
    }

    private static string DescribeFailure(LicenseCheckResult result) => result.Status switch
    {
        LicenseStatus.Expired when result.Data?.ExpiresDate is { } d =>
            $"این مجوز در تاریخ {Shamsi.Date(d.ToDateTime(TimeOnly.MinValue))} منقضی شده است.",
        LicenseStatus.Expired =>
            "این فایل مجوز منقضی شده است.",
        LicenseStatus.MachineMismatch =>
            "این فایل مجوز برای سخت‌افزار رایانه دیگری صادر شده است.",
        LicenseStatus.ClockTampered =>
            "تاریخ سیستم عقب‌تر از تاریخ صدور مجوز است. لطفاً تاریخ ویندوز را اصلاح کنید.",
        LicenseStatus.InvalidSignature =>
            "امضای دیجیتال فایل مجوز نامعتبر است یا فایل دستکاری شده است.",
        _ =>
            "قالب فایل مجوز انتخاب‌شده معتبر نیست.",
    };
}
