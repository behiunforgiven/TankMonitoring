using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace TankMonitor.Views;

public partial class DashboardView : UserControl
{
    private UniformGrid? _tanksGrid;

    public DashboardView() => InitializeComponent();

    private void TanksGrid_Loaded(object sender, RoutedEventArgs e)
    {
        _tanksGrid = sender as UniformGrid;
        UpdateColumns(ActualWidth);
    }

    private void Dashboard_SizeChanged(object sender, SizeChangedEventArgs e) =>
        UpdateColumns(e.NewSize.Width);

    private void UpdateColumns(double width)
    {
        if (width <= 0) return;
        KpiGrid.Columns = width >= 960 ? 4 : width >= 540 ? 2 : 1;
        if (_tanksGrid != null)
            _tanksGrid.Columns = Math.Clamp((int)(width / 370), 1, 4);
    }
}
