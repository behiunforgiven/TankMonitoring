using System.ComponentModel;
using System.Windows;
using TankMonitor.ViewModels;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace TankMonitor;

public partial class MainWindow : Window
{
    private Forms.NotifyIcon? _tray;
    private bool _reallyClosing;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Closing += OnClosing;
        Closed += OnClosed;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        SetupTrayIcon();
        if (DataContext is MainViewModel vm)
        {
            vm.CriticalAlarmRaised += (tankName, msg) =>
            {
                _tray?.ShowBalloonTip(5000, $"هشدار بحرانی — {tankName}", msg, Forms.ToolTipIcon.Warning);
            };
        }
    }

    private void SetupTrayIcon()
    {
        try
        {
            Drawing.Icon? icon = null;
            var res = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/app.ico"));
            if (res != null)
            {
                using var s = res.Stream;
                icon = new Drawing.Icon(s);
            }

            var menu = new Forms.ContextMenuStrip();
            menu.Items.Add("نمایش سامانه", null, (_, _) => RestoreFromTray());
            menu.Items.Add("خروج کامل", null, (_, _) => ExitApplication());

            _tray = new Forms.NotifyIcon
            {
                Icon = icon ?? Drawing.SystemIcons.Application,
                Text = "سامانه پایش مخازن سوخت",
                Visible = true,
                ContextMenuStrip = menu,
            };
            _tray.DoubleClick += (_, _) => RestoreFromTray();
        }
        catch
        {
            // Tray icon is optional if shell notification area is unavailable
        }
    }

    private void RestoreFromTray()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void ExitApplication()
    {
        _reallyClosing = true;
        Close();
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!_reallyClosing && DataContext is MainViewModel vm && vm.Settings.MinimizeToTray && _tray != null)
        {
            e.Cancel = true;
            Hide();
            _tray.ShowBalloonTip(3000, "سامانه پایش مخازن سوخت",
                "برنامه در پس‌زمینه (System Tray) به پایش مخازن ادامه می‌دهد.", Forms.ToolTipIcon.Info);
        }
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        if (_tray != null)
        {
            _tray.Visible = false;
            _tray.Dispose();
            _tray = null;
        }
    }
}
