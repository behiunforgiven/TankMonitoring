using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TankMonitoring.Properties;

namespace TankMonitoring;

public class SplashFrm : Form
{
	private IContainer components = null;

	public SplashFrm()
	{
		InitializeComponent();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		base.SuspendLayout();
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		this.BackgroundImage = TankMonitoring.Properties.Resources.Splash;
		base.ClientSize = new System.Drawing.Size(400, 400);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "SplashFrm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SplashFrm";
		base.TransparencyKey = System.Drawing.Color.Transparent;
		base.ResumeLayout(false);
	}
}
