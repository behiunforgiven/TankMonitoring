using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.Windows.Forms;

namespace TankMonitoring;

public class CrystalFrm : Form
{
	private IContainer components = null;

	public CrystalReportViewer crystalReportViewer1;

	public CrystalFrm()
	{
		InitializeComponent();
	}

	private void CrystalFrm_Load(object sender, EventArgs e)
	{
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TankMonitoring.CrystalFrm));
		this.crystalReportViewer1 = new CrystalReportViewer();
		base.SuspendLayout();
		this.crystalReportViewer1.ActiveViewIndex = -1;
		((System.Windows.Forms.UserControl)(object)this.crystalReportViewer1).BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		((System.Windows.Forms.Control)(object)this.crystalReportViewer1).Dock = System.Windows.Forms.DockStyle.Fill;
		((System.Windows.Forms.Control)(object)this.crystalReportViewer1).Location = new System.Drawing.Point(0, 0);
		((System.Windows.Forms.Control)(object)this.crystalReportViewer1).Name = "crystalReportViewer1";
		this.crystalReportViewer1.SelectionFormula = "";
		((System.Windows.Forms.Control)(object)this.crystalReportViewer1).Size = new System.Drawing.Size(940, 486);
		((System.Windows.Forms.Control)(object)this.crystalReportViewer1).TabIndex = 0;
		this.crystalReportViewer1.ViewTimeSelectionFormula = "";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(940, 486);
		base.Controls.Add((System.Windows.Forms.Control)(object)this.crystalReportViewer1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "CrystalFrm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "CrystalFrm";
		base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		base.Load += new System.EventHandler(this.CrystalFrm_Load);
		base.ResumeLayout(false);
	}
}
