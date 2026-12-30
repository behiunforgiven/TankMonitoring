using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TankMonitoring;

public class SettingFrm : Form
{
	private const int SC_CLOSE = 61536;

	private const int MF_GRAYED = 1;

	private IContainer components = null;

	private Label label14;

	private Button btnOK;

	private Button btnCancel;

	private ComboBox cbxconsulName;

	private GroupBox groupBox2;

	private Label label15;

	private Label label6;

	private Label label5;

	private Label label4;

	private Label label3;

	private Label label2;

	private Label label1;

	private ComboBox cbxControlSignal;

	private ComboBox cbxBitStop;

	private ComboBox cbxBitrate;

	private ComboBox cbxParity;

	private ComboBox cbxBitNumber;

	private TrackBar trackBar1;

	private ComboBox cbxConnection;

	private GroupBox groupBox1;

	private Label label7;

	private ComboBox cbxTank6;

	private ComboBox cbxTank5;

	private ComboBox cbxTank4;

	private ComboBox cbxTank3;

	private ComboBox cbxTank2;

	private ComboBox cbxTank1;

	private ComboBox cbxTankNumber;

	private PictureBox PicBoxTLS;

	private GroupBox groupBox3;

	private PictureBox PicBoxOPW;

	private Label label13;

	private Label label12;

	private Label label11;

	private Label label10;

	private Label label9;

	private Label label8;

	private Label label21;

	private Label label20;

	private Label label19;

	private Label label18;

	private Label label17;

	private Label lblHjm1;

	private TextBox tbxHjm6;

	private TextBox tbxHjm5;

	private TextBox tbxHjm4;

	private TextBox tbxHjm3;

	private TextBox tbxHjm2;

	private TextBox tbxHjm1;

	private Label label16;

	private ComboBox cbxPorts;

	private SerialPort serialPort1;

	private Button btnSync;

	private Tank tnk = new Tank();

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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TankMonitoring.SettingFrm));
		this.label14 = new System.Windows.Forms.Label();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.cbxconsulName = new System.Windows.Forms.ComboBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.label16 = new System.Windows.Forms.Label();
		this.cbxPorts = new System.Windows.Forms.ComboBox();
		this.label15 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.cbxControlSignal = new System.Windows.Forms.ComboBox();
		this.cbxBitStop = new System.Windows.Forms.ComboBox();
		this.cbxBitrate = new System.Windows.Forms.ComboBox();
		this.cbxParity = new System.Windows.Forms.ComboBox();
		this.cbxBitNumber = new System.Windows.Forms.ComboBox();
		this.trackBar1 = new System.Windows.Forms.TrackBar();
		this.cbxConnection = new System.Windows.Forms.ComboBox();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.tbxHjm6 = new System.Windows.Forms.TextBox();
		this.tbxHjm5 = new System.Windows.Forms.TextBox();
		this.tbxHjm4 = new System.Windows.Forms.TextBox();
		this.tbxHjm3 = new System.Windows.Forms.TextBox();
		this.tbxHjm2 = new System.Windows.Forms.TextBox();
		this.tbxHjm1 = new System.Windows.Forms.TextBox();
		this.label21 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.label18 = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.lblHjm1 = new System.Windows.Forms.Label();
		this.label13 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.cbxTank6 = new System.Windows.Forms.ComboBox();
		this.cbxTank5 = new System.Windows.Forms.ComboBox();
		this.cbxTank4 = new System.Windows.Forms.ComboBox();
		this.cbxTank3 = new System.Windows.Forms.ComboBox();
		this.cbxTank2 = new System.Windows.Forms.ComboBox();
		this.cbxTank1 = new System.Windows.Forms.ComboBox();
		this.cbxTankNumber = new System.Windows.Forms.ComboBox();
		this.PicBoxTLS = new System.Windows.Forms.PictureBox();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.PicBoxOPW = new System.Windows.Forms.PictureBox();
		this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
		this.btnSync = new System.Windows.Forms.Button();
		this.groupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.trackBar1).BeginInit();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PicBoxTLS).BeginInit();
		this.groupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PicBoxOPW).BeginInit();
		base.SuspendLayout();
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		this.label14.Location = new System.Drawing.Point(113, 9);
		this.label14.Name = "label14";
		this.label14.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label14.Size = new System.Drawing.Size(417, 42);
		this.label14.TabIndex = 2;
		this.label14.Text = resources.GetString("label14.Text");
		this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnOK.Location = new System.Drawing.Point(197, 514);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(87, 24);
		this.btnOK.TabIndex = 3;
		this.btnOK.Text = "تایید";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(308, 514);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(87, 24);
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Text = "انصراف";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
		this.cbxconsulName.FormattingEnabled = true;
		this.cbxconsulName.Items.AddRange(new object[2] { "TLS2 Veeder-Root", "OPW iTouch" });
		this.cbxconsulName.Location = new System.Drawing.Point(37, 23);
		this.cbxconsulName.Name = "cbxconsulName";
		this.cbxconsulName.Size = new System.Drawing.Size(140, 22);
		this.cbxconsulName.TabIndex = 8;
		this.cbxconsulName.Text = "TLS2 Veeder-Root";
		this.cbxconsulName.SelectedIndexChanged += new System.EventHandler(this.cbxconsulName_SelectedIndexChanged);
		this.groupBox2.Controls.Add(this.label16);
		this.groupBox2.Controls.Add(this.cbxPorts);
		this.groupBox2.Controls.Add(this.label15);
		this.groupBox2.Controls.Add(this.label6);
		this.groupBox2.Controls.Add(this.label5);
		this.groupBox2.Controls.Add(this.label4);
		this.groupBox2.Controls.Add(this.label3);
		this.groupBox2.Controls.Add(this.label2);
		this.groupBox2.Controls.Add(this.label1);
		this.groupBox2.Controls.Add(this.cbxControlSignal);
		this.groupBox2.Controls.Add(this.cbxBitStop);
		this.groupBox2.Controls.Add(this.cbxBitrate);
		this.groupBox2.Controls.Add(this.cbxParity);
		this.groupBox2.Controls.Add(this.cbxBitNumber);
		this.groupBox2.Controls.Add(this.trackBar1);
		this.groupBox2.Controls.Add(this.cbxConnection);
		this.groupBox2.Location = new System.Drawing.Point(32, 310);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(589, 170);
		this.groupBox2.TabIndex = 7;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "نوع ارتباط";
		this.label16.AutoSize = true;
		this.label16.Location = new System.Drawing.Point(50, 52);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(29, 14);
		this.label16.TabIndex = 16;
		this.label16.Text = "پورت";
		this.cbxPorts.FormattingEnabled = true;
		this.cbxPorts.Location = new System.Drawing.Point(90, 52);
		this.cbxPorts.Name = "cbxPorts";
		this.cbxPorts.Size = new System.Drawing.Size(140, 22);
		this.cbxPorts.TabIndex = 15;
		this.label15.AutoSize = true;
		this.label15.Location = new System.Drawing.Point(27, 23);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(52, 14);
		this.label15.TabIndex = 14;
		this.label15.Text = "نوع ارتباط";
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(50, 104);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(106, 14);
		this.label6.TabIndex = 13;
		this.label6.Text = "سرعت نمونه برداری";
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(247, 136);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(145, 14);
		this.label5.TabIndex = 12;
		this.label5.Text = "سیگنال کنترل عبور اطلاعات";
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(339, 111);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(53, 14);
		this.label4.TabIndex = 11;
		this.label4.Text = "بیت توقف";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(340, 82);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(52, 14);
		this.label3.TabIndex = 10;
		this.label3.Text = "بیت توازن";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(322, 52);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(70, 14);
		this.label2.TabIndex = 9;
		this.label2.Text = "تعداد بیت ها";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(289, 23);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(103, 14);
		this.label1.TabIndex = 8;
		this.label1.Text = "نرخ ارسال و دریافت";
		this.cbxControlSignal.FormattingEnabled = true;
		this.cbxControlSignal.Items.AddRange(new object[2] { "XOnXOff", "None" });
		this.cbxControlSignal.Location = new System.Drawing.Point(413, 134);
		this.cbxControlSignal.Name = "cbxControlSignal";
		this.cbxControlSignal.Size = new System.Drawing.Size(140, 22);
		this.cbxControlSignal.TabIndex = 7;
		this.cbxControlSignal.Text = "Xon/Xoff";
		this.cbxBitStop.FormattingEnabled = true;
		this.cbxBitStop.Items.AddRange(new object[2] { "1", "2" });
		this.cbxBitStop.Location = new System.Drawing.Point(413, 107);
		this.cbxBitStop.Name = "cbxBitStop";
		this.cbxBitStop.Size = new System.Drawing.Size(140, 22);
		this.cbxBitStop.TabIndex = 6;
		this.cbxBitStop.Text = "1";
		this.cbxBitrate.FormattingEnabled = true;
		this.cbxBitrate.Items.AddRange(new object[8] { "110", "300", "1200", "2400", "4800", "9600", "19200", "38400" });
		this.cbxBitrate.Location = new System.Drawing.Point(413, 20);
		this.cbxBitrate.Name = "cbxBitrate";
		this.cbxBitrate.Size = new System.Drawing.Size(140, 22);
		this.cbxBitrate.TabIndex = 5;
		this.cbxBitrate.Text = "9600";
		this.cbxParity.FormattingEnabled = true;
		this.cbxParity.Items.AddRange(new object[5] { "Odd", "Even", "None", "Mark", "Space" });
		this.cbxParity.Location = new System.Drawing.Point(413, 79);
		this.cbxParity.Name = "cbxParity";
		this.cbxParity.Size = new System.Drawing.Size(140, 22);
		this.cbxParity.TabIndex = 4;
		this.cbxParity.Text = "None";
		this.cbxBitNumber.FormattingEnabled = true;
		this.cbxBitNumber.Items.AddRange(new object[4] { "5", "6", "7", "8" });
		this.cbxBitNumber.Location = new System.Drawing.Point(413, 50);
		this.cbxBitNumber.Name = "cbxBitNumber";
		this.cbxBitNumber.Size = new System.Drawing.Size(140, 22);
		this.cbxBitNumber.TabIndex = 3;
		this.cbxBitNumber.Text = "8";
		this.trackBar1.Location = new System.Drawing.Point(7, 118);
		this.trackBar1.Name = "trackBar1";
		this.trackBar1.Size = new System.Drawing.Size(223, 45);
		this.trackBar1.TabIndex = 2;
		this.cbxConnection.FormattingEnabled = true;
		this.cbxConnection.Items.AddRange(new object[4] { "RS232", "Parallel Port", "USB", "LAN" });
		this.cbxConnection.Location = new System.Drawing.Point(90, 20);
		this.cbxConnection.Name = "cbxConnection";
		this.cbxConnection.Size = new System.Drawing.Size(140, 22);
		this.cbxConnection.TabIndex = 1;
		this.cbxConnection.Text = "RS232";
		this.groupBox1.Controls.Add(this.tbxHjm6);
		this.groupBox1.Controls.Add(this.tbxHjm5);
		this.groupBox1.Controls.Add(this.tbxHjm4);
		this.groupBox1.Controls.Add(this.tbxHjm3);
		this.groupBox1.Controls.Add(this.tbxHjm2);
		this.groupBox1.Controls.Add(this.tbxHjm1);
		this.groupBox1.Controls.Add(this.label21);
		this.groupBox1.Controls.Add(this.label20);
		this.groupBox1.Controls.Add(this.label19);
		this.groupBox1.Controls.Add(this.label18);
		this.groupBox1.Controls.Add(this.label17);
		this.groupBox1.Controls.Add(this.lblHjm1);
		this.groupBox1.Controls.Add(this.label13);
		this.groupBox1.Controls.Add(this.label12);
		this.groupBox1.Controls.Add(this.label11);
		this.groupBox1.Controls.Add(this.label10);
		this.groupBox1.Controls.Add(this.label9);
		this.groupBox1.Controls.Add(this.label8);
		this.groupBox1.Controls.Add(this.label7);
		this.groupBox1.Controls.Add(this.cbxTank6);
		this.groupBox1.Controls.Add(this.cbxTank5);
		this.groupBox1.Controls.Add(this.cbxTank4);
		this.groupBox1.Controls.Add(this.cbxTank3);
		this.groupBox1.Controls.Add(this.cbxTank2);
		this.groupBox1.Controls.Add(this.cbxTank1);
		this.groupBox1.Controls.Add(this.cbxTankNumber);
		this.groupBox1.Location = new System.Drawing.Point(32, 72);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(366, 232);
		this.groupBox1.TabIndex = 6;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "تعداد مخازن و نوع آنها";
		this.tbxHjm6.Location = new System.Drawing.Point(21, 194);
		this.tbxHjm6.Name = "tbxHjm6";
		this.tbxHjm6.Size = new System.Drawing.Size(83, 22);
		this.tbxHjm6.TabIndex = 31;
		this.tbxHjm5.Location = new System.Drawing.Point(21, 166);
		this.tbxHjm5.Name = "tbxHjm5";
		this.tbxHjm5.Size = new System.Drawing.Size(83, 22);
		this.tbxHjm5.TabIndex = 30;
		this.tbxHjm4.Location = new System.Drawing.Point(21, 137);
		this.tbxHjm4.Name = "tbxHjm4";
		this.tbxHjm4.Size = new System.Drawing.Size(83, 22);
		this.tbxHjm4.TabIndex = 29;
		this.tbxHjm3.Location = new System.Drawing.Point(21, 107);
		this.tbxHjm3.Name = "tbxHjm3";
		this.tbxHjm3.Size = new System.Drawing.Size(83, 22);
		this.tbxHjm3.TabIndex = 28;
		this.tbxHjm2.Location = new System.Drawing.Point(21, 79);
		this.tbxHjm2.Name = "tbxHjm2";
		this.tbxHjm2.Size = new System.Drawing.Size(83, 22);
		this.tbxHjm2.TabIndex = 27;
		this.tbxHjm1.Location = new System.Drawing.Point(21, 49);
		this.tbxHjm1.Name = "tbxHjm1";
		this.tbxHjm1.Size = new System.Drawing.Size(83, 22);
		this.tbxHjm1.TabIndex = 26;
		this.label21.AutoSize = true;
		this.label21.Location = new System.Drawing.Point(110, 197);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(31, 14);
		this.label21.TabIndex = 25;
		this.label21.Text = "حجم";
		this.label20.AutoSize = true;
		this.label20.Location = new System.Drawing.Point(110, 169);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(31, 14);
		this.label20.TabIndex = 24;
		this.label20.Text = "حجم";
		this.label19.AutoSize = true;
		this.label19.Location = new System.Drawing.Point(110, 140);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(31, 14);
		this.label19.TabIndex = 23;
		this.label19.Text = "حجم";
		this.label18.AutoSize = true;
		this.label18.Location = new System.Drawing.Point(110, 111);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(31, 14);
		this.label18.TabIndex = 22;
		this.label18.Text = "حجم";
		this.label17.AutoSize = true;
		this.label17.Location = new System.Drawing.Point(110, 82);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(31, 14);
		this.label17.TabIndex = 21;
		this.label17.Text = "حجم";
		this.lblHjm1.AutoSize = true;
		this.lblHjm1.Location = new System.Drawing.Point(110, 53);
		this.lblHjm1.Name = "lblHjm1";
		this.lblHjm1.Size = new System.Drawing.Size(31, 14);
		this.lblHjm1.TabIndex = 20;
		this.lblHjm1.Text = "حجم";
		this.label13.AutoSize = true;
		this.label13.Location = new System.Drawing.Point(271, 197);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(90, 14);
		this.label13.TabIndex = 19;
		this.label13.Text = "نوع مخزن ششم";
		this.label12.AutoSize = true;
		this.label12.Location = new System.Drawing.Point(271, 169);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(80, 14);
		this.label12.TabIndex = 18;
		this.label12.Text = "نوع مخزن پنجم";
		this.label11.AutoSize = true;
		this.label11.Location = new System.Drawing.Point(271, 140);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(87, 14);
		this.label11.TabIndex = 17;
		this.label11.Text = "نوع مخزن چهارم";
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(271, 111);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(81, 14);
		this.label10.TabIndex = 16;
		this.label10.Text = "نوع مخزن سوم";
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(271, 82);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(75, 14);
		this.label9.TabIndex = 15;
		this.label9.Text = "نوع مخزن دوم";
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(271, 52);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(73, 14);
		this.label8.TabIndex = 14;
		this.label8.Text = "نوع مخزن اول";
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(127, 23);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(66, 14);
		this.label7.TabIndex = 2;
		this.label7.Text = "تعداد مخازن";
		this.cbxTank6.FormattingEnabled = true;
		this.cbxTank6.Items.AddRange(new object[3] { "مخزن بنزین", "مخزن گازوئیل", "مخزن بنزین سوپر" });
		this.cbxTank6.Location = new System.Drawing.Point(157, 194);
		this.cbxTank6.Name = "cbxTank6";
		this.cbxTank6.Size = new System.Drawing.Size(106, 22);
		this.cbxTank6.TabIndex = 7;
		this.cbxTank6.Text = "مخزن بنزین";
		this.cbxTank5.FormattingEnabled = true;
		this.cbxTank5.Items.AddRange(new object[3] { "مخزن بنزین", "مخزن گازوئیل", "مخزن بنزین سوپر" });
		this.cbxTank5.Location = new System.Drawing.Point(157, 166);
		this.cbxTank5.Name = "cbxTank5";
		this.cbxTank5.Size = new System.Drawing.Size(106, 22);
		this.cbxTank5.TabIndex = 6;
		this.cbxTank5.Text = "مخزن بنزین";
		this.cbxTank4.FormattingEnabled = true;
		this.cbxTank4.Items.AddRange(new object[3] { "مخزن بنزین", "مخزن گازوئیل", "مخزن بنزین سوپر" });
		this.cbxTank4.Location = new System.Drawing.Point(157, 136);
		this.cbxTank4.Name = "cbxTank4";
		this.cbxTank4.Size = new System.Drawing.Size(106, 22);
		this.cbxTank4.TabIndex = 5;
		this.cbxTank4.Text = "مخزن بنزین";
		this.cbxTank3.FormattingEnabled = true;
		this.cbxTank3.Items.AddRange(new object[3] { "مخزن بنزین", "مخزن گازوئیل", "مخزن بنزین سوپر" });
		this.cbxTank3.Location = new System.Drawing.Point(157, 107);
		this.cbxTank3.Name = "cbxTank3";
		this.cbxTank3.Size = new System.Drawing.Size(106, 22);
		this.cbxTank3.TabIndex = 4;
		this.cbxTank3.Text = "مخزن بنزین";
		this.cbxTank2.FormattingEnabled = true;
		this.cbxTank2.Items.AddRange(new object[3] { "مخزن بنزین", "مخزن گازوئیل", "مخزن بنزین سوپر" });
		this.cbxTank2.Location = new System.Drawing.Point(157, 79);
		this.cbxTank2.Name = "cbxTank2";
		this.cbxTank2.Size = new System.Drawing.Size(106, 22);
		this.cbxTank2.TabIndex = 3;
		this.cbxTank2.Text = "مخزن بنزین";
		this.cbxTank1.FormattingEnabled = true;
		this.cbxTank1.Items.AddRange(new object[3] { "مخزن بنزین", "مخزن گازوئیل", "مخزن بنزین سوپر" });
		this.cbxTank1.Location = new System.Drawing.Point(157, 50);
		this.cbxTank1.Name = "cbxTank1";
		this.cbxTank1.Size = new System.Drawing.Size(106, 22);
		this.cbxTank1.TabIndex = 2;
		this.cbxTank1.Text = "مخزن بنزین";
		this.cbxTankNumber.FormattingEnabled = true;
		this.cbxTankNumber.Items.AddRange(new object[6] { "1", "2", "3", "4", "5", "6" });
		this.cbxTankNumber.Location = new System.Drawing.Point(205, 20);
		this.cbxTankNumber.Name = "cbxTankNumber";
		this.cbxTankNumber.Size = new System.Drawing.Size(140, 22);
		this.cbxTankNumber.TabIndex = 1;
		this.cbxTankNumber.Text = "1";
		this.cbxTankNumber.SelectedIndexChanged += new System.EventHandler(this.cbxTankNumber_SelectedIndexChanged);
		this.PicBoxTLS.Image = (System.Drawing.Image)resources.GetObject("PicBoxTLS.Image");
		this.PicBoxTLS.Location = new System.Drawing.Point(15, 55);
		this.PicBoxTLS.Name = "PicBoxTLS";
		this.PicBoxTLS.Size = new System.Drawing.Size(189, 171);
		this.PicBoxTLS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PicBoxTLS.TabIndex = 5;
		this.PicBoxTLS.TabStop = false;
		this.groupBox3.Controls.Add(this.PicBoxOPW);
		this.groupBox3.Controls.Add(this.cbxconsulName);
		this.groupBox3.Controls.Add(this.PicBoxTLS);
		this.groupBox3.Location = new System.Drawing.Point(408, 72);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(222, 232);
		this.groupBox3.TabIndex = 9;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "نوع کنسول";
		this.PicBoxOPW.Image = (System.Drawing.Image)resources.GetObject("PicBoxOPW.Image");
		this.PicBoxOPW.Location = new System.Drawing.Point(15, 55);
		this.PicBoxOPW.Name = "PicBoxOPW";
		this.PicBoxOPW.Size = new System.Drawing.Size(189, 171);
		this.PicBoxOPW.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PicBoxOPW.TabIndex = 10;
		this.PicBoxOPW.TabStop = false;
		this.btnSync.Location = new System.Drawing.Point(423, 515);
		this.btnSync.Name = "btnSync";
		this.btnSync.Size = new System.Drawing.Size(114, 23);
		this.btnSync.TabIndex = 10;
		this.btnSync.Text = "هماهنگ سازی";
		this.btnSync.UseVisualStyleBackColor = true;
		this.btnSync.Visible = false;
		this.btnSync.Click += new System.EventHandler(this.btnSync_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 14f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(654, 552);
		base.Controls.Add(this.btnSync);
		base.Controls.Add(this.groupBox3);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.label14);
		this.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SettingFrm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "تنظیمات";
		base.Load += new System.EventHandler(this.Form2_Load);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SettingFrm_FormClosed);
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.trackBar1).EndInit();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PicBoxTLS).EndInit();
		this.groupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PicBoxOPW).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public SettingFrm()
	{
		InitializeComponent();
	}

	[DllImport("user32.dll")]
	private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

	[DllImport("user32.dll")]
	private static extern int EnableMenuItem(IntPtr hMenu, int wIDEnableItem, int wEnable);

	private void Form2_Load(object sender, EventArgs e)
	{
		EnableMenuItem(GetSystemMenu(Handle, bRevert: false), 61536, 1);
		SqlConnection selectConnection = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=|DataDirectory|\\DB1.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from Tseting", selectConnection);
		DataTable dataTable = new DataTable("Tseting");
		sqlDataAdapter.Fill(dataTable);
		cbxTankNumber.Text = dataTable.Rows[0]["sTankNumber"].ToString();
		cbxconsulName.Text = dataTable.Rows[0]["sConsulName"].ToString();
		cbxConnection.Text = dataTable.Rows[0]["sConnectionType"].ToString();
		cbxTank1.Text = dataTable.Rows[0]["sTank1"].ToString();
		cbxTank2.Text = dataTable.Rows[0]["sTank2"].ToString();
		cbxTank3.Text = dataTable.Rows[0]["sTank3"].ToString();
		cbxTank4.Text = dataTable.Rows[0]["sTank4"].ToString();
		cbxTank5.Text = dataTable.Rows[0]["sTank5"].ToString();
		cbxTank6.Text = dataTable.Rows[0]["sTank6"].ToString();
		cbxBitrate.Text = dataTable.Rows[0]["sDataBitrate"].ToString();
		cbxBitNumber.Text = dataTable.Rows[0]["sBitNumber"].ToString();
		cbxParity.Text = dataTable.Rows[0]["sPriority"].ToString();
		cbxBitStop.Text = dataTable.Rows[0]["sBitStop"].ToString();
		cbxControlSignal.Text = dataTable.Rows[0]["sControlsignal"].ToString();
		trackBar1.Value = (int)dataTable.Rows[0]["sSamplespeed"];
		tbxHjm1.Text = dataTable.Rows[0]["sTank1Capacity"].ToString();
		tbxHjm2.Text = dataTable.Rows[0]["sTank2Capacity"].ToString();
		tbxHjm3.Text = dataTable.Rows[0]["sTank3Capacity"].ToString();
		tbxHjm4.Text = dataTable.Rows[0]["sTank4Capacity"].ToString();
		tbxHjm5.Text = dataTable.Rows[0]["sTank5Capacity"].ToString();
		tbxHjm6.Text = dataTable.Rows[0]["sTank6Capacity"].ToString();
		cbxTank1.Enabled = true;
		cbxTank2.Enabled = true;
		cbxTank3.Enabled = true;
		cbxTank4.Enabled = true;
		cbxTank5.Enabled = true;
		cbxTank6.Enabled = true;
		switch (int.Parse(cbxTankNumber.Text))
		{
		case 1:
			cbxTank2.Enabled = false;
			cbxTank3.Enabled = false;
			cbxTank4.Enabled = false;
			cbxTank5.Enabled = false;
			cbxTank6.Enabled = false;
			break;
		case 2:
			cbxTank3.Enabled = false;
			cbxTank4.Enabled = false;
			cbxTank5.Enabled = false;
			cbxTank6.Enabled = false;
			break;
		case 3:
			cbxTank4.Enabled = false;
			cbxTank5.Enabled = false;
			cbxTank6.Enabled = false;
			break;
		case 4:
			cbxTank5.Enabled = false;
			cbxTank6.Enabled = false;
			break;
		case 5:
			cbxTank6.Enabled = false;
			break;
		}
		PicBoxTLS.Visible = true;
		PicBoxOPW.Visible = true;
		if (cbxconsulName.Text == "OPW iTouch")
		{
			PicBoxTLS.Visible = false;
		}
		if (cbxconsulName.Text == "TLS2 Veeder-Root")
		{
			PicBoxOPW.Visible = false;
		}
		string[] portNames = SerialPort.GetPortNames();
		for (int i = 0; i <= portNames.Length - 1; i++)
		{
			cbxPorts.Items.Add(portNames[i]);
		}
		cbxPorts.Text = dataTable.Rows[0]["sPortName"].ToString();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
		MainFrm mainFrm = new MainFrm();
		mainFrm.Show();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			switch (int.Parse(cbxTankNumber.Text))
			{
			case 1:
				tnk.UpdateData(cbxconsulName.Text, cbxConnection.Text, int.Parse(cbxTankNumber.Text), int.Parse(cbxBitrate.Text), cbxTank1.Text, cbxTank2.Text, cbxTank3.Text, cbxTank4.Text, cbxTank5.Text, cbxTank6.Text, int.Parse(cbxBitNumber.Text), cbxParity.Text, int.Parse(cbxBitStop.Text), cbxControlSignal.Text, trackBar1.Value, int.Parse(tbxHjm1.Text), 0, 0, 0, 0, 0, cbxPorts.Text);
				break;
			case 2:
				tnk.UpdateData(cbxconsulName.Text, cbxConnection.Text, int.Parse(cbxTankNumber.Text), int.Parse(cbxBitrate.Text), cbxTank1.Text, cbxTank2.Text, cbxTank3.Text, cbxTank4.Text, cbxTank5.Text, cbxTank6.Text, int.Parse(cbxBitNumber.Text), cbxParity.Text, int.Parse(cbxBitStop.Text), cbxControlSignal.Text, trackBar1.Value, int.Parse(tbxHjm1.Text), int.Parse(tbxHjm2.Text), 0, 0, 0, 0, cbxPorts.Text);
				break;
			case 3:
				tnk.UpdateData(cbxconsulName.Text, cbxConnection.Text, int.Parse(cbxTankNumber.Text), int.Parse(cbxBitrate.Text), cbxTank1.Text, cbxTank2.Text, cbxTank3.Text, cbxTank4.Text, cbxTank5.Text, cbxTank6.Text, int.Parse(cbxBitNumber.Text), cbxParity.Text, int.Parse(cbxBitStop.Text), cbxControlSignal.Text, trackBar1.Value, int.Parse(tbxHjm1.Text), int.Parse(tbxHjm2.Text), int.Parse(tbxHjm3.Text), 0, 0, 0, cbxPorts.Text);
				break;
			case 4:
				tnk.UpdateData(cbxconsulName.Text, cbxConnection.Text, int.Parse(cbxTankNumber.Text), int.Parse(cbxBitrate.Text), cbxTank1.Text, cbxTank2.Text, cbxTank3.Text, cbxTank4.Text, cbxTank5.Text, cbxTank6.Text, int.Parse(cbxBitNumber.Text), cbxParity.Text, int.Parse(cbxBitStop.Text), cbxControlSignal.Text, trackBar1.Value, int.Parse(tbxHjm1.Text), int.Parse(tbxHjm2.Text), int.Parse(tbxHjm3.Text), int.Parse(tbxHjm4.Text), 0, 0, cbxPorts.Text);
				break;
			case 5:
				tnk.UpdateData(cbxconsulName.Text, cbxConnection.Text, int.Parse(cbxTankNumber.Text), int.Parse(cbxBitrate.Text), cbxTank1.Text, cbxTank2.Text, cbxTank3.Text, cbxTank4.Text, cbxTank5.Text, cbxTank6.Text, int.Parse(cbxBitNumber.Text), cbxParity.Text, int.Parse(cbxBitStop.Text), cbxControlSignal.Text, trackBar1.Value, int.Parse(tbxHjm1.Text), int.Parse(tbxHjm2.Text), int.Parse(tbxHjm3.Text), int.Parse(tbxHjm4.Text), int.Parse(tbxHjm5.Text), 0, cbxPorts.Text);
				break;
			case 6:
				tnk.UpdateData(cbxconsulName.Text, cbxConnection.Text, int.Parse(cbxTankNumber.Text), int.Parse(cbxBitrate.Text), cbxTank1.Text, cbxTank2.Text, cbxTank3.Text, cbxTank4.Text, cbxTank5.Text, cbxTank6.Text, int.Parse(cbxBitNumber.Text), cbxParity.Text, int.Parse(cbxBitStop.Text), cbxControlSignal.Text, trackBar1.Value, int.Parse(tbxHjm1.Text), int.Parse(tbxHjm2.Text), int.Parse(tbxHjm3.Text), int.Parse(tbxHjm4.Text), int.Parse(tbxHjm5.Text), int.Parse(tbxHjm6.Text), cbxPorts.Text);
				break;
			}
			MessageBox.Show("برای اعمال تنظیمات نرم افزار بسته خواهد شد، دوباره آن را اجرا نمایید");
			for (int i = 0; i <= Application.OpenForms.Count - 1; i++)
			{
				Application.OpenForms[i].Close();
			}
		}
		catch (Exception)
		{
			MessageBox.Show("لطفا داده های ورودی را کنترل کنید");
		}
	}

	private void cbxTankNumber_SelectedIndexChanged(object sender, EventArgs e)
	{
		cbxTank1.Enabled = true;
		cbxTank2.Enabled = true;
		cbxTank3.Enabled = true;
		cbxTank4.Enabled = true;
		cbxTank5.Enabled = true;
		cbxTank6.Enabled = true;
		tbxHjm1.Enabled = true;
		tbxHjm2.Enabled = true;
		tbxHjm3.Enabled = true;
		tbxHjm4.Enabled = true;
		tbxHjm5.Enabled = true;
		tbxHjm6.Enabled = true;
		switch (int.Parse(cbxTankNumber.Text))
		{
		case 1:
			cbxTank2.Enabled = false;
			cbxTank3.Enabled = false;
			cbxTank4.Enabled = false;
			cbxTank5.Enabled = false;
			cbxTank6.Enabled = false;
			tbxHjm2.Enabled = false;
			tbxHjm3.Enabled = false;
			tbxHjm4.Enabled = false;
			tbxHjm5.Enabled = false;
			tbxHjm6.Enabled = false;
			break;
		case 2:
			cbxTank3.Enabled = false;
			cbxTank4.Enabled = false;
			cbxTank5.Enabled = false;
			cbxTank6.Enabled = false;
			tbxHjm3.Enabled = false;
			tbxHjm4.Enabled = false;
			tbxHjm5.Enabled = false;
			tbxHjm6.Enabled = false;
			break;
		case 3:
			cbxTank4.Enabled = false;
			cbxTank5.Enabled = false;
			cbxTank6.Enabled = false;
			tbxHjm4.Enabled = false;
			tbxHjm5.Enabled = false;
			tbxHjm6.Enabled = false;
			break;
		case 4:
			cbxTank5.Enabled = false;
			cbxTank6.Enabled = false;
			tbxHjm5.Enabled = false;
			tbxHjm6.Enabled = false;
			break;
		case 5:
			cbxTank6.Enabled = false;
			tbxHjm6.Enabled = false;
			break;
		}
	}

	private void cbxconsulName_SelectedIndexChanged(object sender, EventArgs e)
	{
		PicBoxTLS.Visible = true;
		PicBoxOPW.Visible = true;
		if (cbxconsulName.Text == "OPW iTouch")
		{
			btnOK.Visible = false;
			PicBoxTLS.Visible = false;
			btnSync.Visible = true;
		}
		if (cbxconsulName.Text == "TLS2 Veeder-Root")
		{
			PicBoxOPW.Visible = false;
			btnSync.Visible = false;
		}
	}

	private void btnSync_Click(object sender, EventArgs e)
	{
		serialPort1.BaudRate = int.Parse(cbxBitrate.Text.ToString());
		serialPort1.DataBits = int.Parse(cbxBitNumber.Text.ToString());
		serialPort1.Parity = (Parity)Enum.Parse(typeof(Parity), cbxParity.Text.ToString());
		serialPort1.StopBits = (StopBits)Enum.Parse(typeof(StopBits), cbxBitStop.Text.ToString());
		serialPort1.Handshake = (Handshake)Enum.Parse(typeof(Handshake), cbxControlSignal.Text.ToString());
		serialPort1.PortName = cbxPorts.Text.ToString();
		serialPort1.Open();
		serialPort1.Write("PETROLp533000200000");
		serialPort1.Close();
		btnOK.Visible = true;
	}

	private void SettingFrm_FormClosed(object sender, FormClosedEventArgs e)
	{
	}
}
