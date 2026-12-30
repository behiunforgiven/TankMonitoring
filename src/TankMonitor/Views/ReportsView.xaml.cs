namespace TankMonitor.Views;

public partial class ReportsView : System.Windows.Controls.UserControl
{
    public ReportsView()
    {
        InitializeComponent();
        // Reload each time the tab is opened so new readings show up.
        IsVisibleChanged += (_, e) =>
        {
            if ((bool)e.NewValue && DataContext is ViewModels.ReportsViewModel vm)
                vm.ShowCommand.Execute(null);
        };
    }
}
