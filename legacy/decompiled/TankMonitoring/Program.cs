using System;
using System.Windows.Forms;

namespace TankMonitoring;

internal static class Program
{
	public static SplashFrm splashForm = null;

	[STAThread]
	private static void Main()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		splashForm = new SplashFrm();
		splashForm.Show();
		MainFrm mainForm = new MainFrm();
		Application.Run(mainForm);
	}
}
