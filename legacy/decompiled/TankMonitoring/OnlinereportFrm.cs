using System;
using System.ComponentModel;
using System.Drawing;
using System.Net.Sockets;
using System.Windows.Forms;
using TankMonitoring.Properties;

namespace TankMonitoring;

public class OnlinereportFrm : Form
{
	private IContainer components = null;

	private Button button1;

	private Label lblStatus;

	private Button button2;

	private TextBox tbxUser;

	private TextBox tbxPass;

	private Label label1;

	private Label label2;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TankMonitoring.OnlinereportFrm));
		this.button1 = new System.Windows.Forms.Button();
		this.lblStatus = new System.Windows.Forms.Label();
		this.button2 = new System.Windows.Forms.Button();
		this.tbxUser = new System.Windows.Forms.TextBox();
		this.tbxPass = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.button1.Location = new System.Drawing.Point(140, 209);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(176, 57);
		this.button1.TabIndex = 0;
		this.button1.Text = "ارسال اطلاعات";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(this.button1_Click);
		this.lblStatus.AutoSize = true;
		this.lblStatus.BackColor = System.Drawing.Color.Transparent;
		this.lblStatus.Location = new System.Drawing.Point(208, 138);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblStatus.Size = new System.Drawing.Size(29, 14);
		this.lblStatus.TabIndex = 2;
		this.lblStatus.Text = "Info";
		this.lblStatus.Visible = false;
		this.button2.Location = new System.Drawing.Point(140, 96);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(176, 23);
		this.button2.TabIndex = 3;
		this.button2.Text = "بررسی صحت اطلاعات";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(this.button2_Click);
		this.tbxUser.Location = new System.Drawing.Point(140, 15);
		this.tbxUser.Name = "tbxUser";
		this.tbxUser.Size = new System.Drawing.Size(176, 22);
		this.tbxUser.TabIndex = 4;
		this.tbxPass.Location = new System.Drawing.Point(140, 52);
		this.tbxPass.Name = "tbxPass";
		this.tbxPass.Size = new System.Drawing.Size(176, 22);
		this.tbxPass.TabIndex = 5;
		this.label1.AutoSize = true;
		this.label1.BackColor = System.Drawing.Color.Transparent;
		this.label1.Location = new System.Drawing.Point(354, 18);
		this.label1.Name = "label1";
		this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label1.Size = new System.Drawing.Size(61, 14);
		this.label1.TabIndex = 6;
		this.label1.Text = "نام کاربری:";
		this.label2.AutoSize = true;
		this.label2.BackColor = System.Drawing.Color.Transparent;
		this.label2.Location = new System.Drawing.Point(354, 55);
		this.label2.Name = "label2";
		this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label2.Size = new System.Drawing.Size(59, 14);
		this.label2.TabIndex = 7;
		this.label2.Text = "کلمه عبور:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 14f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = TankMonitoring.Properties.Resources.background;
		base.ClientSize = new System.Drawing.Size(457, 287);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.tbxPass);
		base.Controls.Add(this.tbxUser);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.lblStatus);
		base.Controls.Add(this.button1);
		this.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "OnlinereportFrm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Online Report";
		base.Load += new System.EventHandler(this.OnlinereportFrm_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public OnlinereportFrm()
	{
		InitializeComponent();
	}

	private void OnlinereportFrm_Load(object sender, EventArgs e)
	{
	}

	private bool ConnectionExists()
	{
		try
		{
			TcpClient tcpClient = new TcpClient("www.google.com", 80);
			tcpClient.Close();
			if (lblStatus.Visible)
			{
				lblStatus.Visible = false;
			}
			return true;
		}
		catch (Exception)
		{
			lblStatus.Text = "ارتباط برقرار نیست.";
			lblStatus.ForeColor = Color.Red;
			lblStatus.BackColor = Color.Transparent;
			lblStatus.Visible = true;
			return false;
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
	{
		ConnectionExists();
	}
}
