using System.IO;
using System.Windows;
using TankMonitor.Core;
using TankMonitor.Data;
using TankMonitor.Licensing;
using TankMonitor.ViewModels;
using TankMonitor.Views;

namespace TankMonitor;

public partial class App : Application
{
    private Mutex? _singleInstance;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (_, a) =>
        {
            LogError(a.Exception);
            Error("خطای پیش‌بینی‌نشده:\n" + a.Exception.Message);
            a.Handled = true;
        };

        // Two copies would fight over the COM port and the database.
        _singleInstance = new Mutex(true, @"Global\TankMonitor.SingleInstance", out bool first);
        if (!first)
        {
            Error("برنامه پایش مخازن هم‌اکنون در حال اجراست.");
            Shutdown();
            return;
        }

        Directory.CreateDirectory(AppPaths.DataDir);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var check = License.Check(AppPaths.License);
        LicenseData license;
        if (!check.IsValid)
        {
            var lw = new LicenseWindow(check);
            if (lw.ShowDialog() != true) { Shutdown(); return; }
            license = lw.LicenseData!;
        }
        else
        {
            license = check.Data!;
        }

        var vm = new MainViewModel(new Db(AppPaths.Database), AppSettings.Load(AppPaths.Settings), license);
        var main = new MainWindow { DataContext = vm };
        main.Closed += (_, _) => vm.Shutdown();
        MainWindow = main;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        main.Show();
    }

    public static void Error(string message) =>
        MessageBox.Show(message, "پایش مخازن", MessageBoxButton.OK, MessageBoxImage.Error,
            MessageBoxResult.OK, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

    private static void LogError(Exception ex)
    {
        try { File.AppendAllText(AppPaths.ErrorLog, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex}\n\n"); }
        catch (IOException) { } // logging must never crash the app
    }
}
