using System.IO;
using System.Windows;
using Microsoft.Win32;
using TankMonitor.Core;
using TankMonitor.Licensing;

namespace TankMonitor.Views;

public partial class LicenseWindow : Window
{
    public string? Customer { get; private set; }

    public LicenseWindow()
    {
        InitializeComponent();
        IdBox.Text = License.MachineId();
    }

    private void Copy_Click(object sender, RoutedEventArgs e) => Clipboard.SetText(IdBox.Text);

    private void Load_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "License (*.key)|*.key|All files|*.*" };
        if (dlg.ShowDialog(this) != true) return;
        var tmp = AppPaths.License + ".new";
        File.Copy(dlg.FileName, tmp, overwrite: true);
        Customer = License.Check(tmp);
        if (Customer == null)
        {
            File.Delete(tmp);
            ErrorText.Visibility = Visibility.Visible;
            return;
        }
        File.Move(tmp, AppPaths.License, overwrite: true);
        DialogResult = true;
    }
}
