using System.Windows;
using System.Windows.Controls;

namespace TankMonitor.Views;

public partial class SettingsView : UserControl
{
    public SettingsView() => InitializeComponent();

    private void ConsoleOrConn_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is ViewModels.SettingsViewModel vm)
            vm.NotifyConnectionChanged();
    }

    private void Settings_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        bool stacked = e.NewSize.Width < 980;
        if (stacked)
        {
            ColLeft.Width = new GridLength(1, GridUnitType.Star);
            ColGap.Width = new GridLength(0);
            ColRight.Width = new GridLength(0);
            RowGap.Height = new GridLength(16);
            Grid.SetRow(TanksCard, 2);
            Grid.SetColumn(TanksCard, 0);
        }
        else
        {
            ColLeft.Width = new GridLength(1, GridUnitType.Star);
            ColGap.Width = new GridLength(16);
            ColRight.Width = new GridLength(1.4, GridUnitType.Star);
            RowGap.Height = new GridLength(0);
            Grid.SetRow(TanksCard, 0);
            Grid.SetColumn(TanksCard, 2);
        }
    }
}
