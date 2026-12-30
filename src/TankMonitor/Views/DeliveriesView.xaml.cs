namespace TankMonitor.Views;

public partial class DeliveriesView : System.Windows.Controls.UserControl
{
    public DeliveriesView()
    {
        InitializeComponent();
        IsVisibleChanged += (_, e) => { if ((bool)e.NewValue) ((ViewModels.DeliveriesViewModel)DataContext).RefreshCommand.Execute(null); };
    }
}
