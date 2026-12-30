namespace TankMonitor.Views;

public partial class DeliveriesView : System.Windows.Controls.UserControl
{
    public DeliveriesView()
    {
        InitializeComponent();
        IsVisibleChanged += (_, e) =>
        {
            if ((bool)e.NewValue && DataContext is ViewModels.DeliveriesViewModel vm)
                vm.RefreshCommand.Execute(null);
        };
    }
}
