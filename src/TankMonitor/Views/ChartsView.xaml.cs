namespace TankMonitor.Views;

public partial class ChartsView : System.Windows.Controls.UserControl
{
    public ChartsView()
    {
        InitializeComponent();
        IsVisibleChanged += (_, e) =>
        {
            if ((bool)e.NewValue && DataContext is ViewModels.ChartsViewModel vm)
                vm.RefreshCommand.Execute(null);
        };
    }
}
