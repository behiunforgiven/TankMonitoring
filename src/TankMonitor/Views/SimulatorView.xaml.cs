using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace TankMonitor.Views;

public partial class SimulatorView : UserControl
{
    private UniformGrid? _simGrid;

    public SimulatorView() => InitializeComponent();

    private void SimTanksGrid_Loaded(object sender, RoutedEventArgs e)
    {
        _simGrid = sender as UniformGrid;
        UpdateColumns(ActualWidth);
    }

    private void Simulator_SizeChanged(object sender, SizeChangedEventArgs e) =>
        UpdateColumns(e.NewSize.Width);

    private void UpdateColumns(double width)
    {
        if (_simGrid == null || width <= 0) return;
        _simGrid.Columns = width >= 980 ? 2 : 1;
    }
}
