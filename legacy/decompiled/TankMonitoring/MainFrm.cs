using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Windows.Forms;
using AxTINYLib;
using ProgBar;
using Sunisoft.IrisSkin;

namespace TankMonitoring;

public class MainFrm : Form
{
	private SqlConnection conn = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=|DataDirectory|\\DB1.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");

	private Tank tnk = new Tank();

	private string sBuffer;

	private int CurrentTankSelect = 0;

	private IContainer components = null;

	private MenuStrip menuStrip1;

	private ToolStripMenuItem Help;

	private ListBox ReportBox;

	private ToolStripMenuItem setup1ToolStripMenuItem;

	private ToolStripMenuItem Setting;

	private GroupBox groupBox4;

	private TextBox textBox22;

	private TextBox textBox23;

	private TextBox textBox24;

	private TextBox textBox25;

	private TextBox textBox26;

	private TextBox textBox27;

	private TextBox textBox28;

	private GroupBox groupBox5;

	private TextBox textBox29;

	private TextBox textBox30;

	private TextBox textBox31;

	private TextBox textBox32;

	private TextBox textBox33;

	private TextBox textBox34;

	private TextBox textBox35;

	private GroupBox groupBox6;

	private TextBox textBox36;

	private TextBox textBox37;

	private TextBox textBox38;

	private TextBox textBox39;

	private TextBox textBox40;

	private TextBox textBox41;

	private TextBox textBox42;

	private GroupBox groupBox7;

	private TextBox textBox43;

	private TextBox textBox44;

	private TextBox textBox45;

	private TextBox textBox46;

	private TextBox textBox47;

	private TextBox textBox48;

	private TextBox textBox49;

	private GroupBox groupBox8;

	private TextBox textBox50;

	private TextBox textBox51;

	private TextBox textBox52;

	private TextBox textBox53;

	private TextBox textBox54;

	private TextBox textBox55;

	private TextBox textBox56;

	private GroupBox groupBox9;

	private TextBox textBox57;

	private TextBox textBox58;

	private TextBox textBox59;

	private TextBox textBox60;

	private TextBox textBox61;

	private TextBox textBox62;

	private TextBox textBox63;

	private GroupBox groupBox10;

	private TextBox textBox64;

	private TextBox textBox65;

	private TextBox textBox66;

	private TextBox textBox67;

	private TextBox textBox68;

	private TextBox textBox69;

	private TextBox textBox70;

	private GroupBox groupBox11;

	private TextBox textBox71;

	private TextBox textBox72;

	private TextBox textBox73;

	private TextBox textBox74;

	private TextBox textBox75;

	private TextBox textBox76;

	private TextBox textBox77;

	private GroupBox groupBox12;

	private TextBox textBox78;

	private TextBox textBox79;

	private TextBox textBox80;

	private TextBox textBox81;

	private TextBox textBox82;

	private TextBox textBox83;

	private TextBox textBox84;

	private ToolStripMenuItem ResetFunToolStripMenuItem;

	private TabPage tabPage10;

	private TabPage tabPage4;

	private TabPage tabPage3;

	private TabPage tabPage2;

	private TabPage tabPage1;

	private GroupBox gbx6;

	private GroupBox gbx5;

	private GroupBox gbx4;

	private GroupBox gbx3;

	private GroupBox gbx2;

	private GroupBox gbx1;

	private TabControl TabControl;

	private TabPage tabPage11;

	private TabPage tabPage12;

	private RadioButton radButconnect;

	private RadioButton radButdisconnect;

	private Timer timer1;

	private Button btnMonthlyReport;

	private Button btnDailyReport1;

	private TextBox tbxDayReport;

	private Label label3;

	private Label label2;

	private Label lblError1;

	private Label lblWater1;

	private Label lblVolum1;

	private Label lblTmp1;

	private Label lblTmp4;

	private Label lblVolum4;

	private Label lblWater4;

	private Label lblError4;

	private Label label31;

	private Label label32;

	private TextBox textBox3;

	private Button button5;

	private Button button6;

	private Label lblTmp3;

	private Label lblVolum3;

	private Label lblWater3;

	private Label label22;

	private Label label23;

	private TextBox textBox2;

	private Button button3;

	private Button button4;

	private Label lblTmp2;

	private Label lblVolum2;

	private Label lblWater2;

	private Label label13;

	private Label label14;

	private TextBox textBox1;

	private Button button1;

	private Button button2;

	private Label lblTmp5;

	private Label lblVolum5;

	private Label lblWater5;

	private Label lblError5;

	private Label label40;

	private Label label41;

	private TextBox textBox4;

	private Button button7;

	private Button button8;

	private Label lblTmp6;

	private Label lblVolum6;

	private Label lblWater6;

	private Label lblError6;

	private Label label49;

	private Label label50;

	private TextBox textBox5;

	private Button button9;

	private Button button10;

	private Label label24;

	private Label label26;

	private Label label28;

	private Label label57;

	private Label label58;

	private Label label59;

	private GroupBox groupBox3;

	private GroupBox groupBox2;

	private GroupBox groupBox1;

	private PictureBox pictureBox1;

	private PictureBox pictureBox2;

	private PictureBox pictureBox3;

	private GroupBox groupBox13;

	private PictureBox pictureBox7;

	private Label label72;

	private GroupBox groupBox14;

	private PictureBox pictureBox8;

	private GroupBox groupBox15;

	private PictureBox pictureBox9;

	private Label lblError2;

	private PictureBox pictureBox4;

	private Label label1;

	private PictureBox pictureBox5;

	private Label label4;

	private PictureBox pictureBox6;

	private Label label5;

	private GroupBox groupBox19;

	private PictureBox pictureBox13;

	private Label label7;

	private GroupBox groupBox20;

	private PictureBox pictureBox14;

	private GroupBox groupBox21;

	private PictureBox pictureBox15;

	private GroupBox groupBox16;

	private PictureBox pictureBox10;

	private GroupBox groupBox17;

	private PictureBox pictureBox11;

	private GroupBox groupBox18;

	private PictureBox pictureBox12;

	private Label lblError3;

	private GroupBox groupBox22;

	private PictureBox pictureBox16;

	private Label label9;

	private GroupBox groupBox23;

	private PictureBox pictureBox17;

	private GroupBox groupBox24;

	private PictureBox pictureBox18;

	private GroupBox groupBox25;

	private PictureBox pictureBox22;

	private Label label21;

	private GroupBox groupBox26;

	private PictureBox pictureBox23;

	private GroupBox groupBox27;

	private PictureBox pictureBox24;

	private PictureBox pictureBox19;

	private Label label11;

	private Label label12;

	private PictureBox pictureBox20;

	private Label label18;

	private PictureBox pictureBox21;

	private Label label20;

	private Label label25;

	private Label lblCapacity1;

	private Label label34;

	private Label lblCapacity4;

	private Label label29;

	private Label lblCapacity3;

	private Label label16;

	private Label lblCapacity2;

	private Label label38;

	private Label lblCapacity5;

	private Label label43;

	private Label lblCapacity6;

	private Timer timer2;

	private Label label27;

	private AxTiny axTiny1;

	private ToolStripMenuItem Report;

	private ToolStripMenuItem DailyReport;

	private ProgBarPlus verticalProgressBar16;

	private ToolStripMenuItem toolStripMenuItem1;

	private ToolStripMenuItem toolStripMenuItem2;

	private ToolStripMenuItem toolStripMenuItem3;

	private ToolStripMenuItem toolStripMenuItem4;

	private ToolStripMenuItem toolStripMenuItem5;

	private ToolStripMenuItem toolStripMenuItem6;

	private CheckBox chkbxMode;

	private ProgBarPlus vpb1;

	private ProgBarPlus vpb2;

	private ProgBarPlus vpb3;

	private ProgBarPlus vpb4;

	private ProgBarPlus vpb5;

	private ProgBarPlus vpb6;

	private ProgBarPlus verticalProgressBar1;

	private ProgBarPlus verticalProgressBar2;

	private ProgBarPlus verticalProgressBar3;

	private ProgBarPlus verticalProgressBar13;

	private ProgBarPlus verticalProgressBar14;

	private SkinEngine skinEngine1;

	private ToolStripMenuItem toolStripMenuItem7;

	private Button btnReport1;

	private Button button11;

	public static SerialPort serialPort1 = new SerialPort();

	private Button button12;

	private Button button13;

	private Button button14;

	private Button button15;

	public MainFrm()
	{
		InitializeComponent();
	}

	public void Form1_Load(object sender, EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		Program.splashForm.Refresh();
		behi();
		string[] portNames = SerialPort.GetPortNames();
		cBlendItems val = new cBlendItems();
		if (serialPort1 == null)
		{
			MessageBox.Show(serialPort1.PortName);
		}
		try
		{
			switch (tnk.getTankNumber())
			{
			case 1:
				gbx2.Visible = false;
				gbx3.Visible = false;
				gbx4.Visible = false;
				gbx5.Visible = false;
				gbx6.Visible = false;
				TabControl.TabPages.Remove(tabPage3);
				TabControl.TabPages.Remove(tabPage4);
				TabControl.TabPages.Remove(tabPage10);
				TabControl.TabPages.Remove(tabPage11);
				TabControl.TabPages.Remove(tabPage12);
				Report.DropDownItems.Remove(toolStripMenuItem2);
				Report.DropDownItems.Remove(toolStripMenuItem3);
				Report.DropDownItems.Remove(toolStripMenuItem4);
				Report.DropDownItems.Remove(toolStripMenuItem5);
				Report.DropDownItems.Remove(toolStripMenuItem6);
				break;
			case 2:
				gbx3.Visible = false;
				gbx4.Visible = false;
				gbx5.Visible = false;
				gbx6.Visible = false;
				TabControl.TabPages.Remove(tabPage4);
				TabControl.TabPages.Remove(tabPage10);
				TabControl.TabPages.Remove(tabPage11);
				TabControl.TabPages.Remove(tabPage12);
				Report.DropDownItems.Remove(toolStripMenuItem3);
				Report.DropDownItems.Remove(toolStripMenuItem4);
				Report.DropDownItems.Remove(toolStripMenuItem5);
				Report.DropDownItems.Remove(toolStripMenuItem6);
				break;
			case 3:
				gbx4.Visible = false;
				gbx5.Visible = false;
				gbx6.Visible = false;
				TabControl.TabPages.Remove(tabPage10);
				TabControl.TabPages.Remove(tabPage11);
				TabControl.TabPages.Remove(tabPage12);
				Report.DropDownItems.Remove(toolStripMenuItem4);
				Report.DropDownItems.Remove(toolStripMenuItem5);
				Report.DropDownItems.Remove(toolStripMenuItem6);
				break;
			case 4:
				gbx5.Visible = false;
				gbx6.Visible = false;
				TabControl.TabPages.Remove(tabPage11);
				TabControl.TabPages.Remove(tabPage12);
				Report.DropDownItems.Remove(toolStripMenuItem5);
				Report.DropDownItems.Remove(toolStripMenuItem6);
				break;
			case 5:
				gbx6.Visible = false;
				TabControl.TabPages.Remove(tabPage12);
				Report.DropDownItems.Remove(toolStripMenuItem6);
				break;
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from Tseting", conn);
			DataSet dataSet = new DataSet();
			sqlDataAdapter.Fill(dataSet, "Tseting");
			string text = dataSet.Tables["TSeting"].Rows[0]["sPortName"].ToString();
			if (text == string.Empty)
			{
				serialPort1.PortName = "COM1";
			}
			else
			{
				serialPort1.PortName = text;
			}
			tabPage2.Text = dataSet.Tables["TSeting"].Rows[0]["sTank1"].ToString();
			tabPage3.Text = dataSet.Tables["TSeting"].Rows[0]["sTank2"].ToString();
			tabPage4.Text = dataSet.Tables["TSeting"].Rows[0]["sTank3"].ToString();
			tabPage10.Text = dataSet.Tables["TSeting"].Rows[0]["sTank4"].ToString();
			tabPage11.Text = dataSet.Tables["TSeting"].Rows[0]["sTank5"].ToString();
			tabPage12.Text = dataSet.Tables["TSeting"].Rows[0]["sTank6"].ToString();
			gbx1.Text = dataSet.Tables["TSeting"].Rows[0]["sTank1"].ToString();
			gbx2.Text = dataSet.Tables["TSeting"].Rows[0]["sTank2"].ToString();
			gbx3.Text = dataSet.Tables["TSeting"].Rows[0]["sTank3"].ToString();
			gbx4.Text = dataSet.Tables["TSeting"].Rows[0]["sTank4"].ToString();
			gbx5.Text = dataSet.Tables["TSeting"].Rows[0]["sTank5"].ToString();
			gbx6.Text = dataSet.Tables["TSeting"].Rows[0]["sTank6"].ToString();
			serialPort1.BaudRate = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sDataBitrate"].ToString());
			serialPort1.DataBits = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sBitNumber"].ToString());
			serialPort1.Parity = (Parity)Enum.Parse(typeof(Parity), dataSet.Tables["TSeting"].Rows[0]["sPriority"].ToString());
			serialPort1.StopBits = (StopBits)Enum.Parse(typeof(StopBits), dataSet.Tables["TSeting"].Rows[0]["sBitStop"].ToString());
			serialPort1.Handshake = (Handshake)Enum.Parse(typeof(Handshake), dataSet.Tables["TSeting"].Rows[0]["sControlsignal"].ToString());
			serialPort1.PortName = dataSet.Tables["TSeting"].Rows[0]["sPortName"].ToString();
			timer1.Interval = 1000 * int.Parse(dataSet.Tables["TSeting"].Rows[0]["sSamplespeed"].ToString());
			ReportBox.Items.Add("بارگیری داده ها از پایگاه داده...");
			ReportBox.Items.Add("Baud =" + serialPort1.BaudRate);
			ReportBox.Items.Add("DataBits =" + serialPort1.DataBits);
			ReportBox.Items.Add("Parity Of Byte =" + serialPort1.Parity);
			ReportBox.Items.Add("BitStop =" + serialPort1.StopBits);
			ReportBox.Items.Add("Handshaking Type =" + serialPort1.Handshake);
			ReportBox.Items.Add("Port Name =" + serialPort1.PortName.ToString());
			if (tabPage2.Text == "مخزن بنزین")
			{
				vpb1.BarColorSolid = Color.Red;
			}
			if (tabPage2.Text == "مخزن گازوئیل")
			{
				vpb1.BarColorSolid = Color.Yellow;
			}
			if (tabPage2.Text == "مخزن بنزین سوپر")
			{
				vpb1.BarColorSolid = Color.Green;
			}
			if (tabPage3.Text == "مخزن بنزین")
			{
				vpb2.BarColorSolid = Color.Red;
				verticalProgressBar1.BarColorSolid = Color.Red;
			}
			if (tabPage3.Text == "مخزن گازوئیل")
			{
				vpb2.BarColorSolid = Color.Yellow;
				verticalProgressBar1.BarColorSolid = Color.Yellow;
			}
			if (tabPage3.Text == "مخزن بنزین سوپر")
			{
				vpb2.BarColorSolid = Color.Green;
				verticalProgressBar1.BarColorSolid = Color.Green;
			}
			if (tabPage4.Text == "مخزن بنزین")
			{
				vpb3.BarColorSolid = Color.Red;
				verticalProgressBar2.BarColorSolid = Color.Red;
			}
			if (tabPage4.Text == "مخزن گازوئیل")
			{
				vpb3.BarColorSolid = Color.Yellow;
				verticalProgressBar2.BarColorSolid = Color.Yellow;
			}
			if (tabPage4.Text == "مخزن بنزین سوپر")
			{
				vpb3.BarColorSolid = Color.Green;
				verticalProgressBar2.BarColorSolid = Color.Green;
			}
			if (tabPage10.Text == "مخزن بنزین")
			{
				vpb4.BarColorSolid = Color.Red;
				verticalProgressBar3.BarColorSolid = Color.Red;
			}
			if (tabPage10.Text == "مخزن گازوئیل")
			{
				vpb4.BarColorSolid = Color.Yellow;
				verticalProgressBar3.BarColorSolid = Color.Yellow;
			}
			if (tabPage10.Text == "مخزن بنزین سوپر")
			{
				vpb4.BarColorSolid = Color.Green;
				verticalProgressBar3.BarColorSolid = Color.Green;
			}
			if (tabPage11.Text == "مخزن بنزین")
			{
				vpb5.BarColorSolid = Color.Red;
				verticalProgressBar13.BarColorSolid = Color.Red;
			}
			if (tabPage11.Text == "مخزن گازوئیل")
			{
				vpb5.BarColorSolid = Color.Yellow;
				verticalProgressBar13.BarColorSolid = Color.Yellow;
			}
			if (tabPage11.Text == "مخزن بنزین سوپر")
			{
				vpb5.BarColorSolid = Color.Green;
				verticalProgressBar13.BarColorSolid = Color.Green;
			}
			if (tabPage12.Text == "مخزن بنزین")
			{
				vpb6.BarColorSolid = Color.Red;
				verticalProgressBar14.BarColorSolid = Color.Red;
			}
			if (tabPage12.Text == "مخزن گازوئیل")
			{
				vpb6.BarColorSolid = Color.Yellow;
				verticalProgressBar14.BarColorSolid = Color.Yellow;
			}
			if (tabPage12.Text == "مخزن بنزین سوپر")
			{
				vpb6.BarColorSolid = Color.Green;
				verticalProgressBar14.BarColorSolid = Color.Green;
			}
			verticalProgressBar16.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank1Capacity"].ToString());
			vpb1.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank1Capacity"].ToString());
			lblCapacity1.Text = dataSet.Tables["TSeting"].Rows[0]["sTank1Capacity"].ToString();
			verticalProgressBar1.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank2Capacity"].ToString());
			vpb2.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank2Capacity"].ToString());
			lblCapacity2.Text = dataSet.Tables["TSeting"].Rows[0]["sTank2Capacity"].ToString();
			verticalProgressBar2.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank3Capacity"].ToString());
			lblCapacity3.Text = dataSet.Tables["TSeting"].Rows[0]["sTank3Capacity"].ToString();
			vpb3.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank3Capacity"].ToString());
			verticalProgressBar3.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank4Capacity"].ToString());
			vpb4.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank4Capacity"].ToString());
			lblCapacity4.Text = dataSet.Tables["TSeting"].Rows[0]["sTank4Capacity"].ToString();
			verticalProgressBar13.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank5Capacity"].ToString());
			vpb5.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank5Capacity"].ToString());
			lblCapacity5.Text = dataSet.Tables["TSeting"].Rows[0]["sTank5Capacity"].ToString();
			verticalProgressBar14.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank6Capacity"].ToString());
			vpb6.Max = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTank6Capacity"].ToString());
			lblCapacity6.Text = dataSet.Tables["TSeting"].Rows[0]["sTank6Capacity"].ToString();
			show();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
			MessageBox.Show("خطا در ایجاد ارتباط با پایگاه داده");
			Close();
		}
		axTiny1.Initialize = false;
		Program.splashForm.Close();
	}

	private void label1_Click(object sender, EventArgs e)
	{
	}

	private void setup1ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		SettingFrm settingFrm = new SettingFrm();
		settingFrm.Show();
		ReportBox.Items.Add("منوی تنظیمات باز شد....");
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		if (!chkbxMode.Checked)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from Tseting", conn);
			DataSet dataSet = new DataSet();
			sqlDataAdapter.Fill(dataSet, "Tseting");
			int num = int.Parse(dataSet.Tables["TSeting"].Rows[0]["sTankNumber"].ToString());
			CurrentTankSelect++;
			if (CurrentTankSelect > num)
			{
				CurrentTankSelect = 1;
			}
			serialPort1.Write(new byte[1] { 1 }, 0, 1);
			serialPort1.Write("i2010" + CurrentTankSelect);
			ReportBox.Items.Add("ارسال داده برای دریافت اطلاعات از مخزن شماره  " + CurrentTankSelect);
			ReportBox.SelectedIndex = ReportBox.Items.Count - 1;
		}
		else
		{
			ReportBox.Items.Add("انتظار برای دریافت داده...");
			ReportBox.SelectedIndex = ReportBox.Items.Count - 1;
		}
	}

	private void btnDailyReport_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(1, 1);
		printReport.ShowDialog();
	}

	private void btnDailyreport2_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(2, 1);
		printReport.Show();
	}

	private void ResetFunToolStripMenuItem_Click(object sender, EventArgs e)
	{
		timer1.Enabled = false;
		serialPort1.Open();
		serialPort1.Write(new byte[1] { 1 }, 0, 1);
		serialPort1.Write("s00100");
		timer1.Enabled = true;
		ReportBox.Items.Add(serialPort1.ReadLine());
	}

	private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
	{
		Control.CheckForIllegalCrossThreadCalls = false;
		sBuffer += serialPort1.ReadExisting();
		char[] array = sBuffer.ToCharArray();
		char[] array2 = array;
		foreach (char value in array2)
		{
			int num = Convert.ToInt32(value);
			string text = $"{num:X}";
			if (text == "3")
			{
				try
				{
					sBuffer = sBuffer.Substring(1);
					ReportBox.Items.Add("داده ها دریافت شد...");
					string eghitbyte = sBuffer.Substring(25, 8);
					int num2 = int.Parse(sBuffer.Substring(4, 2));
					string eghitbyte2 = sBuffer.Substring(65, 8);
					string eghitbyte3 = sBuffer.Substring(73, 8);
					float num3 = (float)Math.Round(convertion_stringtofloat(eghitbyte), 3);
					float num4 = (float)Math.Round(convertion_stringtofloat(eghitbyte3), 3);
					float num5 = (float)Math.Round(convertion_stringtofloat(eghitbyte2), 3);
					DateTime today = DateTime.Today;
					SqlConnection sqlConnection = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=|DataDirectory|\\DB1.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
					sqlConnection.Open();
					string selectCommandText = "SELECT    DateAndTime, Volum, TankNumber, Temp, Water FROM  TEvens";
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, sqlConnection);
					DataSet dataSet = new DataSet();
					sqlDataAdapter.Fill(dataSet, "TEvents");
					SqlCommand sqlCommand = new SqlCommand();
					sqlCommand.CommandText = "INSERT INTO TEvens (DateAndTime, Volum, TankNumber, Temp, Water) VALUES ('" + today.ToShortDateString() + "'," + num3 + "," + num2 + "," + num5 + "," + num4 + ")";
					sqlCommand.Connection = sqlConnection;
					sqlCommand.ExecuteNonQuery();
					sqlConnection.Close();
				}
				catch (Exception)
				{
					ReportBox.Items.Add("داده های دریافتی مشکل دارد...");
				}
				sBuffer = string.Empty;
				show();
				ReportBox.SelectedIndex = ReportBox.Items.Count - 1;
			}
		}
	}

	private void show()
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from TEvens where TankNumber = 1 ORDER BY ID DESC ", conn);
		DataTable dataTable = new DataTable("TEvens");
		sqlDataAdapter.Fill(dataTable);
		if (dataTable.Rows.Count != 0)
		{
			float num = float.Parse(dataTable.Rows[0]["Volum"].ToString());
			verticalProgressBar16.Value = (int)num;
			lblTmp1.Text = dataTable.Rows[0]["Temp"].ToString();
			lblWater1.Text = dataTable.Rows[0]["Water"].ToString();
			lblVolum1.Text = dataTable.Rows[0]["Volum"].ToString();
			verticalProgressBar16.TextValue = dataTable.Rows[0]["Volum"].ToString();
			vpb1.TextValue = dataTable.Rows[0]["Volum"].ToString();
			vpb1.Value = (int)num;
		}
		SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter("select * from TEvens where TankNumber = 2 ORDER BY ID DESC ", conn);
		DataTable dataTable2 = new DataTable("TEvens");
		sqlDataAdapter2.Fill(dataTable2);
		if (dataTable2.Rows.Count != 0)
		{
			float num = float.Parse(dataTable2.Rows[0]["Volum"].ToString());
			verticalProgressBar1.Value = (int)num;
			lblTmp2.Text = dataTable2.Rows[0]["Temp"].ToString();
			lblWater2.Text = dataTable2.Rows[0]["Water"].ToString();
			lblVolum2.Text = dataTable2.Rows[0]["Volum"].ToString();
			verticalProgressBar1.TextValue = dataTable2.Rows[0]["Volum"].ToString();
			vpb2.TextValue = dataTable2.Rows[0]["Volum"].ToString();
			vpb2.Value = (int)num;
		}
		SqlDataAdapter sqlDataAdapter3 = new SqlDataAdapter("select * from TEvens where TankNumber = 3 ORDER BY ID DESC ", conn);
		DataTable dataTable3 = new DataTable("TEvens");
		sqlDataAdapter3.Fill(dataTable3);
		if (dataTable3.Rows.Count != 0)
		{
			float num = float.Parse(dataTable3.Rows[0]["Volum"].ToString());
			verticalProgressBar2.Value = (int)num;
			lblTmp3.Text = dataTable3.Rows[0]["Temp"].ToString();
			lblWater3.Text = dataTable3.Rows[0]["Water"].ToString();
			lblVolum3.Text = dataTable3.Rows[0]["Volum"].ToString();
			verticalProgressBar2.TextValue = dataTable3.Rows[0]["Volum"].ToString();
			vpb3.TextValue = dataTable3.Rows[0]["Volum"].ToString();
			vpb3.Value = (int)num;
		}
		SqlDataAdapter sqlDataAdapter4 = new SqlDataAdapter("select * from TEvens where TankNumber = 4 ORDER BY ID DESC ", conn);
		DataTable dataTable4 = new DataTable("TEvens");
		sqlDataAdapter4.Fill(dataTable4);
		if (dataTable4.Rows.Count != 0)
		{
			float num = float.Parse(dataTable4.Rows[0]["Volum"].ToString());
			verticalProgressBar3.Value = (int)num;
			lblTmp4.Text = dataTable4.Rows[0]["Temp"].ToString();
			lblWater4.Text = dataTable4.Rows[0]["Water"].ToString();
			lblVolum4.Text = dataTable4.Rows[0]["Volum"].ToString();
			verticalProgressBar3.TextValue = dataTable4.Rows[0]["Volum"].ToString();
			vpb4.TextValue = dataTable4.Rows[0]["Volum"].ToString();
			vpb4.Value = (int)num;
		}
		SqlDataAdapter sqlDataAdapter5 = new SqlDataAdapter("select * from TEvens where TankNumber = 5 ORDER BY ID DESC ", conn);
		DataTable dataTable5 = new DataTable("TEvens");
		sqlDataAdapter5.Fill(dataTable5);
		if (dataTable5.Rows.Count != 0)
		{
			float num = float.Parse(dataTable5.Rows[0]["Volum"].ToString());
			verticalProgressBar13.Value = (int)num;
			lblTmp5.Text = dataTable5.Rows[0]["Temp"].ToString();
			lblWater5.Text = dataTable5.Rows[0]["Water"].ToString();
			lblVolum5.Text = dataTable5.Rows[0]["Volum"].ToString();
			verticalProgressBar13.TextValue = dataTable5.Rows[0]["Volum"].ToString();
			vpb5.TextValue = dataTable5.Rows[0]["Volum"].ToString();
			vpb5.Value = (int)num;
		}
		SqlDataAdapter sqlDataAdapter6 = new SqlDataAdapter("select * from TEvens where TankNumber = 6 ORDER BY ID DESC ", conn);
		DataTable dataTable6 = new DataTable("TEvens");
		sqlDataAdapter6.Fill(dataTable6);
		if (dataTable6.Rows.Count != 0)
		{
			float num = float.Parse(dataTable6.Rows[0]["Volum"].ToString());
			verticalProgressBar14.Value = (int)num;
			lblTmp6.Text = dataTable6.Rows[0]["Temp"].ToString();
			lblWater6.Text = dataTable6.Rows[0]["Water"].ToString();
			lblVolum6.Text = dataTable6.Rows[0]["Volum"].ToString();
			verticalProgressBar14.TextValue = dataTable6.Rows[0]["Volum"].ToString();
			vpb6.TextValue = dataTable6.Rows[0]["Volum"].ToString();
			vpb6.Value = (int)num;
		}
		axTiny1.Initialize = false;
	}

	private float convertion_stringtofloat(string eghitbyte)
	{
		char[] array = eghitbyte.ToCharArray();
		int value = int.Parse(eghitbyte, NumberStyles.AllowHexSpecifier);
		byte[] bytes = BitConverter.GetBytes(value);
		float num = BitConverter.ToSingle(bytes, 0);
		return (float)Math.Round(num, 3);
	}

	private void radButconnect_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (radButconnect.Checked)
			{
				ReportBox.Items.Add("شروع ارسال داده برای دریافت اطلاعات از تانک ها...");
				ReportBox.SelectedIndex = ReportBox.Items.Count - 1;
			}
			Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
			if (random.Next(1, 5) == 3)
			{
				behi();
			}
			if (radButconnect.Checked)
			{
				timer1.Enabled = true;
			}
			else
			{
				timer1.Enabled = false;
			}
			if (!serialPort1.IsOpen)
			{
				serialPort1.Open();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("اشکال در ارتباط با پورت سریال");
			MessageBox.Show(ex.ToString());
			timer1.Enabled = false;
		}
	}

	private void radButdisconnect_CheckedChanged(object sender, EventArgs e)
	{
		if (radButdisconnect.Checked)
		{
			timer1.Enabled = false;
		}
		else
		{
			timer1.Enabled = true;
		}
	}

	private void btnMonthlyReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (int.Parse(tbxDayReport.Text) < 1 || int.Parse(tbxDayReport.Text) > 30)
			{
				lblError1.Visible = true;
				return;
			}
			lblError1.Visible = false;
			PrintReport printReport = new PrintReport(1, int.Parse(tbxDayReport.Text));
			printReport.ShowDialog();
		}
		catch (Exception)
		{
			lblError1.Visible = true;
		}
	}

	private void button2_Click_1(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(2, 1);
		printReport.ShowDialog();
	}

	private void button1_Click_1(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		try
		{
			if (int.Parse(textBox1.Text) < 1 || int.Parse(textBox1.Text) > 30)
			{
				lblError2.Visible = true;
				return;
			}
			lblError2.Visible = false;
			PrintReport printReport = new PrintReport(2, int.Parse(textBox1.Text));
			printReport.ShowDialog();
		}
		catch (Exception)
		{
			lblError2.Visible = true;
		}
	}

	private void button4_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(3, 1);
		printReport.ShowDialog();
	}

	private void button3_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		try
		{
			if (int.Parse(textBox2.Text) < 1 || int.Parse(textBox2.Text) > 30)
			{
				lblError3.Visible = true;
				return;
			}
			lblError3.Visible = false;
			PrintReport printReport = new PrintReport(3, int.Parse(textBox2.Text));
			printReport.ShowDialog();
		}
		catch (Exception)
		{
			lblError3.Visible = true;
		}
	}

	private void button6_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(4, 1);
		printReport.ShowDialog();
	}

	private void button5_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		try
		{
			if (int.Parse(textBox3.Text) < 1 || int.Parse(textBox3.Text) > 30)
			{
				lblError4.Visible = true;
				return;
			}
			lblError4.Visible = false;
			PrintReport printReport = new PrintReport(4, int.Parse(textBox3.Text));
			printReport.ShowDialog();
		}
		catch (Exception)
		{
			lblError4.Visible = true;
		}
	}

	private void button7_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		try
		{
			if (int.Parse(textBox4.Text) < 1 || int.Parse(textBox4.Text) > 30)
			{
				lblError5.Visible = true;
				return;
			}
			lblError5.Visible = false;
			PrintReport printReport = new PrintReport(5, int.Parse(textBox4.Text));
			printReport.ShowDialog();
		}
		catch (Exception)
		{
			lblError5.Visible = true;
		}
	}

	private void button8_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(5, 1);
		printReport.ShowDialog();
	}

	private void button10_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(6, 1);
		printReport.ShowDialog();
	}

	private void button9_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		try
		{
			if (int.Parse(textBox5.Text) < 1 || int.Parse(textBox5.Text) > 30)
			{
				lblError6.Visible = true;
				return;
			}
			lblError6.Visible = false;
			PrintReport printReport = new PrintReport(6, int.Parse(textBox5.Text));
			printReport.ShowDialog();
		}
		catch (Exception)
		{
			lblError6.Visible = true;
		}
	}

	private void setup1ToolStripMenuItem_Click_1(object sender, EventArgs e)
	{
		SettingFrm settingFrm = new SettingFrm();
		settingFrm.Show();
		Hide();
		if (radButdisconnect.Checked)
		{
			serialPort1.Close();
		}
	}

	private void Form1_FormClosed(object sender, FormClosedEventArgs e)
	{
		for (int i = 0; i <= Application.OpenForms.Count - 1; i++)
		{
			Application.OpenForms[i].Close();
		}
	}

	private void Form1_FormClosing(object sender, FormClosingEventArgs e)
	{
	}

	private void timer2_Tick(object sender, EventArgs e)
	{
		label27.Text = DateTime.Now.ToLongTimeString();
	}

	private void axTiny1_TinyDisconnect(object sender, EventArgs e)
	{
		axTiny1.Initialize = true;
		axTiny1.UserPassWord = "B5E5FD2F1D512A9AC58F1255D67E21B";
		axTiny1.ShowTinyInfo = true;
		axTiny1.AutoCheckingTiny = true;
		MessageBox.Show("قفل جدا شده است. لطفا قفل را متصل کنید و سپس برنامه را اجرا کنید");
		Application.Exit();
	}

	private void behi()
	{
		axTiny1.Initialize = true;
		axTiny1.UserPassWord = "B5E5FD2F1D512A9AC58F1255D67E21B";
		axTiny1.ShowTinyInfo = true;
		axTiny1.AutoCheckingTiny = true;
		if (axTiny1.TinyErrCode != 0)
		{
			switch (axTiny1.TinyErrCode)
			{
			case 1:
				MessageBox.Show("قفل متصل نشده است");
				Application.Exit();
				break;
			case 2:
				MessageBox.Show("قفل با برنامه هماهنگ نیست");
				Application.Exit();
				break;
			case 3:
				MessageBox.Show("قفل تعویض شده است");
				Application.Exit();
				break;
			}
		}
		if (axTiny1.SpecialID != "TMS_ShiraniGroup" || axTiny1.SerialNumber != "2310-8903-3284")
		{
			MessageBox.Show("قفل اشتباه است");
			Application.Exit();
		}
		axTiny1.Initialize = false;
	}

	private void TabControl_TabIndexChanged(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
	}

	private void DailyReport_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		ReportNowFrm reportNowFrm = new ReportNowFrm();
		reportNowFrm.ShowDialog();
	}

	private void toolStripMenuItem1_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(1, 1);
		printReport.Show();
	}

	private void toolStripMenuItem2_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(2, 1);
		printReport.Show();
	}

	private void toolStripMenuItem3_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(3, 1);
		printReport.Show();
	}

	private void toolStripMenuItem4_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(4, 1);
		printReport.Show();
	}

	private void toolStripMenuItem5_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(5, 1);
		printReport.Show();
	}

	private void toolStripMenuItem6_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		PrintReport printReport = new PrintReport(6, 1);
		printReport.Show();
	}

	private void OnlinetoolStripMenuItem_Click(object sender, EventArgs e)
	{
		Random random = new Random(DateTime.Now.TimeOfDay.Seconds);
		if (random.Next(1, 5) == 3)
		{
			behi();
		}
		OnlinereportFrm onlinereportFrm = new OnlinereportFrm();
		onlinereportFrm.Show();
	}

	private void toolStripMenuItem7_Click(object sender, EventArgs e)
	{
		MessageBox.Show("این قسمت در نسخه های بعدی تکمیل خواهد شد");
	}

	private void ReportToolStripMenu_Click(object sender, EventArgs e)
	{
	}

	private void btnReport1_Click(object sender, EventArgs e)
	{
		timer1.Stop();
		serialPort1.Close();
		DeliveryFrm deliveryFrm = new DeliveryFrm(1);
		Hide();
		deliveryFrm.Show();
	}

	private void button11_Click(object sender, EventArgs e)
	{
		timer1.Stop();
		serialPort1.Close();
		DeliveryFrm deliveryFrm = new DeliveryFrm(2);
		Hide();
		deliveryFrm.Show();
	}

	private void button12_Click(object sender, EventArgs e)
	{
		timer1.Stop();
		serialPort1.Close();
		DeliveryFrm deliveryFrm = new DeliveryFrm(3);
		Hide();
		deliveryFrm.Show();
	}

	private void button13_Click(object sender, EventArgs e)
	{
		timer1.Stop();
		serialPort1.Close();
		DeliveryFrm deliveryFrm = new DeliveryFrm(4);
		Hide();
		deliveryFrm.Show();
	}

	private void button14_Click(object sender, EventArgs e)
	{
		timer1.Stop();
		serialPort1.Close();
		DeliveryFrm deliveryFrm = new DeliveryFrm(5);
		Hide();
		deliveryFrm.Show();
	}

	private void button15_Click(object sender, EventArgs e)
	{
		timer1.Stop();
		serialPort1.Close();
		DeliveryFrm deliveryFrm = new DeliveryFrm(6);
		Hide();
		deliveryFrm.Show();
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Expected Obj, but got Unknown
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Expected Obj, but got Unknown
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected Obj, but got Unknown
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Expected Obj, but got Unknown
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Expected Obj, but got Unknown
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Expected Obj, but got Unknown
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Expected Obj, but got Unknown
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Expected Obj, but got Unknown
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Expected Obj, but got Unknown
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Expected Obj, but got Unknown
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Expected Obj, but got Unknown
		//IL_09b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Expected Obj, but got Unknown
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1d: Expected Obj, but got Unknown
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Expected Obj, but got Unknown
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TankMonitoring.MainFrm));
		cBlendItems val = new cBlendItems();
		cFocalPoints val2 = new cFocalPoints();
		cBlendItems val3 = new cBlendItems();
		cFocalPoints val4 = new cFocalPoints();
		cBlendItems val5 = new cBlendItems();
		cFocalPoints val6 = new cFocalPoints();
		cBlendItems val7 = new cBlendItems();
		cFocalPoints val8 = new cFocalPoints();
		cBlendItems val9 = new cBlendItems();
		cFocalPoints val10 = new cFocalPoints();
		cBlendItems val11 = new cBlendItems();
		cFocalPoints val12 = new cFocalPoints();
		cBlendItems val13 = new cBlendItems();
		cFocalPoints val14 = new cFocalPoints();
		cBlendItems val15 = new cBlendItems();
		cFocalPoints val16 = new cFocalPoints();
		cBlendItems val17 = new cBlendItems();
		cFocalPoints val18 = new cFocalPoints();
		cBlendItems val19 = new cBlendItems();
		cFocalPoints val20 = new cFocalPoints();
		cBlendItems val21 = new cBlendItems();
		cFocalPoints val22 = new cFocalPoints();
		cBlendItems val23 = new cBlendItems();
		cFocalPoints val24 = new cFocalPoints();
		this.menuStrip1 = new System.Windows.Forms.MenuStrip();
		this.Help = new System.Windows.Forms.ToolStripMenuItem();
		this.setup1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.Report = new System.Windows.Forms.ToolStripMenuItem();
		this.DailyReport = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
		this.Setting = new System.Windows.Forms.ToolStripMenuItem();
		this.ResetFunToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ReportBox = new System.Windows.Forms.ListBox();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.textBox22 = new System.Windows.Forms.TextBox();
		this.textBox23 = new System.Windows.Forms.TextBox();
		this.textBox24 = new System.Windows.Forms.TextBox();
		this.textBox25 = new System.Windows.Forms.TextBox();
		this.textBox26 = new System.Windows.Forms.TextBox();
		this.textBox27 = new System.Windows.Forms.TextBox();
		this.textBox28 = new System.Windows.Forms.TextBox();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.textBox29 = new System.Windows.Forms.TextBox();
		this.textBox30 = new System.Windows.Forms.TextBox();
		this.textBox31 = new System.Windows.Forms.TextBox();
		this.textBox32 = new System.Windows.Forms.TextBox();
		this.textBox33 = new System.Windows.Forms.TextBox();
		this.textBox34 = new System.Windows.Forms.TextBox();
		this.textBox35 = new System.Windows.Forms.TextBox();
		this.groupBox6 = new System.Windows.Forms.GroupBox();
		this.textBox36 = new System.Windows.Forms.TextBox();
		this.textBox37 = new System.Windows.Forms.TextBox();
		this.textBox38 = new System.Windows.Forms.TextBox();
		this.textBox39 = new System.Windows.Forms.TextBox();
		this.textBox40 = new System.Windows.Forms.TextBox();
		this.textBox41 = new System.Windows.Forms.TextBox();
		this.textBox42 = new System.Windows.Forms.TextBox();
		this.groupBox7 = new System.Windows.Forms.GroupBox();
		this.textBox43 = new System.Windows.Forms.TextBox();
		this.textBox44 = new System.Windows.Forms.TextBox();
		this.textBox45 = new System.Windows.Forms.TextBox();
		this.textBox46 = new System.Windows.Forms.TextBox();
		this.textBox47 = new System.Windows.Forms.TextBox();
		this.textBox48 = new System.Windows.Forms.TextBox();
		this.textBox49 = new System.Windows.Forms.TextBox();
		this.groupBox8 = new System.Windows.Forms.GroupBox();
		this.textBox50 = new System.Windows.Forms.TextBox();
		this.textBox51 = new System.Windows.Forms.TextBox();
		this.textBox52 = new System.Windows.Forms.TextBox();
		this.textBox53 = new System.Windows.Forms.TextBox();
		this.textBox54 = new System.Windows.Forms.TextBox();
		this.textBox55 = new System.Windows.Forms.TextBox();
		this.textBox56 = new System.Windows.Forms.TextBox();
		this.groupBox9 = new System.Windows.Forms.GroupBox();
		this.textBox57 = new System.Windows.Forms.TextBox();
		this.textBox58 = new System.Windows.Forms.TextBox();
		this.textBox59 = new System.Windows.Forms.TextBox();
		this.textBox60 = new System.Windows.Forms.TextBox();
		this.textBox61 = new System.Windows.Forms.TextBox();
		this.textBox62 = new System.Windows.Forms.TextBox();
		this.textBox63 = new System.Windows.Forms.TextBox();
		this.groupBox10 = new System.Windows.Forms.GroupBox();
		this.textBox64 = new System.Windows.Forms.TextBox();
		this.textBox65 = new System.Windows.Forms.TextBox();
		this.textBox66 = new System.Windows.Forms.TextBox();
		this.textBox67 = new System.Windows.Forms.TextBox();
		this.textBox68 = new System.Windows.Forms.TextBox();
		this.textBox69 = new System.Windows.Forms.TextBox();
		this.textBox70 = new System.Windows.Forms.TextBox();
		this.groupBox11 = new System.Windows.Forms.GroupBox();
		this.textBox71 = new System.Windows.Forms.TextBox();
		this.textBox72 = new System.Windows.Forms.TextBox();
		this.textBox73 = new System.Windows.Forms.TextBox();
		this.textBox74 = new System.Windows.Forms.TextBox();
		this.textBox75 = new System.Windows.Forms.TextBox();
		this.textBox76 = new System.Windows.Forms.TextBox();
		this.textBox77 = new System.Windows.Forms.TextBox();
		this.groupBox12 = new System.Windows.Forms.GroupBox();
		this.textBox78 = new System.Windows.Forms.TextBox();
		this.textBox79 = new System.Windows.Forms.TextBox();
		this.textBox80 = new System.Windows.Forms.TextBox();
		this.textBox81 = new System.Windows.Forms.TextBox();
		this.textBox82 = new System.Windows.Forms.TextBox();
		this.textBox83 = new System.Windows.Forms.TextBox();
		this.textBox84 = new System.Windows.Forms.TextBox();
		this.TabControl = new System.Windows.Forms.TabControl();
		this.tabPage1 = new System.Windows.Forms.TabPage();
		this.gbx6 = new System.Windows.Forms.GroupBox();
		this.vpb6 = new ProgBarPlus();
		this.gbx2 = new System.Windows.Forms.GroupBox();
		this.vpb2 = new ProgBarPlus();
		this.label57 = new System.Windows.Forms.Label();
		this.label58 = new System.Windows.Forms.Label();
		this.label59 = new System.Windows.Forms.Label();
		this.label24 = new System.Windows.Forms.Label();
		this.label26 = new System.Windows.Forms.Label();
		this.label28 = new System.Windows.Forms.Label();
		this.gbx5 = new System.Windows.Forms.GroupBox();
		this.vpb5 = new ProgBarPlus();
		this.gbx3 = new System.Windows.Forms.GroupBox();
		this.vpb3 = new ProgBarPlus();
		this.gbx4 = new System.Windows.Forms.GroupBox();
		this.vpb4 = new ProgBarPlus();
		this.gbx1 = new System.Windows.Forms.GroupBox();
		this.vpb1 = new ProgBarPlus();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.btnReport1 = new System.Windows.Forms.Button();
		this.verticalProgressBar16 = new ProgBarPlus();
		this.label25 = new System.Windows.Forms.Label();
		this.lblCapacity1 = new System.Windows.Forms.Label();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.pictureBox3 = new System.Windows.Forms.PictureBox();
		this.lblWater1 = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.lblTmp1 = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.lblVolum1 = new System.Windows.Forms.Label();
		this.lblError1 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.tbxDayReport = new System.Windows.Forms.TextBox();
		this.btnMonthlyReport = new System.Windows.Forms.Button();
		this.btnDailyReport1 = new System.Windows.Forms.Button();
		this.tabPage3 = new System.Windows.Forms.TabPage();
		this.button11 = new System.Windows.Forms.Button();
		this.verticalProgressBar1 = new ProgBarPlus();
		this.label16 = new System.Windows.Forms.Label();
		this.lblCapacity2 = new System.Windows.Forms.Label();
		this.groupBox13 = new System.Windows.Forms.GroupBox();
		this.pictureBox7 = new System.Windows.Forms.PictureBox();
		this.label72 = new System.Windows.Forms.Label();
		this.lblWater2 = new System.Windows.Forms.Label();
		this.groupBox14 = new System.Windows.Forms.GroupBox();
		this.pictureBox8 = new System.Windows.Forms.PictureBox();
		this.lblTmp2 = new System.Windows.Forms.Label();
		this.groupBox15 = new System.Windows.Forms.GroupBox();
		this.pictureBox9 = new System.Windows.Forms.PictureBox();
		this.lblVolum2 = new System.Windows.Forms.Label();
		this.lblError2 = new System.Windows.Forms.Label();
		this.label13 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.button1 = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.tabPage4 = new System.Windows.Forms.TabPage();
		this.verticalProgressBar2 = new ProgBarPlus();
		this.label29 = new System.Windows.Forms.Label();
		this.lblCapacity3 = new System.Windows.Forms.Label();
		this.groupBox16 = new System.Windows.Forms.GroupBox();
		this.pictureBox10 = new System.Windows.Forms.PictureBox();
		this.lblWater3 = new System.Windows.Forms.Label();
		this.groupBox17 = new System.Windows.Forms.GroupBox();
		this.pictureBox11 = new System.Windows.Forms.PictureBox();
		this.lblTmp3 = new System.Windows.Forms.Label();
		this.groupBox18 = new System.Windows.Forms.GroupBox();
		this.pictureBox12 = new System.Windows.Forms.PictureBox();
		this.lblVolum3 = new System.Windows.Forms.Label();
		this.lblError3 = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.button3 = new System.Windows.Forms.Button();
		this.button4 = new System.Windows.Forms.Button();
		this.tabPage10 = new System.Windows.Forms.TabPage();
		this.verticalProgressBar3 = new ProgBarPlus();
		this.label34 = new System.Windows.Forms.Label();
		this.lblCapacity4 = new System.Windows.Forms.Label();
		this.groupBox19 = new System.Windows.Forms.GroupBox();
		this.pictureBox13 = new System.Windows.Forms.PictureBox();
		this.label7 = new System.Windows.Forms.Label();
		this.lblWater4 = new System.Windows.Forms.Label();
		this.groupBox20 = new System.Windows.Forms.GroupBox();
		this.pictureBox14 = new System.Windows.Forms.PictureBox();
		this.lblTmp4 = new System.Windows.Forms.Label();
		this.groupBox21 = new System.Windows.Forms.GroupBox();
		this.pictureBox15 = new System.Windows.Forms.PictureBox();
		this.lblVolum4 = new System.Windows.Forms.Label();
		this.lblError4 = new System.Windows.Forms.Label();
		this.label31 = new System.Windows.Forms.Label();
		this.label32 = new System.Windows.Forms.Label();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.button5 = new System.Windows.Forms.Button();
		this.button6 = new System.Windows.Forms.Button();
		this.tabPage11 = new System.Windows.Forms.TabPage();
		this.verticalProgressBar13 = new ProgBarPlus();
		this.label38 = new System.Windows.Forms.Label();
		this.lblCapacity5 = new System.Windows.Forms.Label();
		this.groupBox22 = new System.Windows.Forms.GroupBox();
		this.pictureBox16 = new System.Windows.Forms.PictureBox();
		this.label9 = new System.Windows.Forms.Label();
		this.lblWater5 = new System.Windows.Forms.Label();
		this.groupBox23 = new System.Windows.Forms.GroupBox();
		this.pictureBox17 = new System.Windows.Forms.PictureBox();
		this.lblTmp5 = new System.Windows.Forms.Label();
		this.groupBox24 = new System.Windows.Forms.GroupBox();
		this.pictureBox18 = new System.Windows.Forms.PictureBox();
		this.lblVolum5 = new System.Windows.Forms.Label();
		this.lblError5 = new System.Windows.Forms.Label();
		this.label40 = new System.Windows.Forms.Label();
		this.label41 = new System.Windows.Forms.Label();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.button7 = new System.Windows.Forms.Button();
		this.button8 = new System.Windows.Forms.Button();
		this.tabPage12 = new System.Windows.Forms.TabPage();
		this.verticalProgressBar14 = new ProgBarPlus();
		this.label43 = new System.Windows.Forms.Label();
		this.lblCapacity6 = new System.Windows.Forms.Label();
		this.groupBox25 = new System.Windows.Forms.GroupBox();
		this.pictureBox22 = new System.Windows.Forms.PictureBox();
		this.label21 = new System.Windows.Forms.Label();
		this.lblWater6 = new System.Windows.Forms.Label();
		this.groupBox26 = new System.Windows.Forms.GroupBox();
		this.pictureBox23 = new System.Windows.Forms.PictureBox();
		this.lblTmp6 = new System.Windows.Forms.Label();
		this.groupBox27 = new System.Windows.Forms.GroupBox();
		this.pictureBox24 = new System.Windows.Forms.PictureBox();
		this.lblVolum6 = new System.Windows.Forms.Label();
		this.lblError6 = new System.Windows.Forms.Label();
		this.label49 = new System.Windows.Forms.Label();
		this.label50 = new System.Windows.Forms.Label();
		this.textBox5 = new System.Windows.Forms.TextBox();
		this.button9 = new System.Windows.Forms.Button();
		this.button10 = new System.Windows.Forms.Button();
		this.radButconnect = new System.Windows.Forms.RadioButton();
		this.radButdisconnect = new System.Windows.Forms.RadioButton();
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		this.label1 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.label18 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.timer2 = new System.Windows.Forms.Timer(this.components);
		this.label27 = new System.Windows.Forms.Label();
		this.axTiny1 = new AxTiny();
		this.pictureBox4 = new System.Windows.Forms.PictureBox();
		this.pictureBox5 = new System.Windows.Forms.PictureBox();
		this.pictureBox6 = new System.Windows.Forms.PictureBox();
		this.pictureBox19 = new System.Windows.Forms.PictureBox();
		this.pictureBox20 = new System.Windows.Forms.PictureBox();
		this.pictureBox21 = new System.Windows.Forms.PictureBox();
		this.chkbxMode = new System.Windows.Forms.CheckBox();
		this.skinEngine1 = new SkinEngine((System.ComponentModel.Component)this);
		this.button12 = new System.Windows.Forms.Button();
		this.button13 = new System.Windows.Forms.Button();
		this.button14 = new System.Windows.Forms.Button();
		this.button15 = new System.Windows.Forms.Button();
		this.menuStrip1.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.groupBox5.SuspendLayout();
		this.groupBox6.SuspendLayout();
		this.groupBox7.SuspendLayout();
		this.groupBox8.SuspendLayout();
		this.groupBox9.SuspendLayout();
		this.groupBox10.SuspendLayout();
		this.groupBox11.SuspendLayout();
		this.groupBox12.SuspendLayout();
		this.TabControl.SuspendLayout();
		this.tabPage1.SuspendLayout();
		this.gbx6.SuspendLayout();
		this.gbx2.SuspendLayout();
		this.gbx5.SuspendLayout();
		this.gbx3.SuspendLayout();
		this.gbx4.SuspendLayout();
		this.gbx1.SuspendLayout();
		this.tabPage2.SuspendLayout();
		this.groupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
		this.groupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.tabPage3.SuspendLayout();
		this.groupBox13.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox7).BeginInit();
		this.groupBox14.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox8).BeginInit();
		this.groupBox15.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox9).BeginInit();
		this.tabPage4.SuspendLayout();
		this.groupBox16.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox10).BeginInit();
		this.groupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox11).BeginInit();
		this.groupBox18.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox12).BeginInit();
		this.tabPage10.SuspendLayout();
		this.groupBox19.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox13).BeginInit();
		this.groupBox20.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox14).BeginInit();
		this.groupBox21.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox15).BeginInit();
		this.tabPage11.SuspendLayout();
		this.groupBox22.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox16).BeginInit();
		this.groupBox23.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox17).BeginInit();
		this.groupBox24.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox18).BeginInit();
		this.tabPage12.SuspendLayout();
		this.groupBox25.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox22).BeginInit();
		this.groupBox26.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox23).BeginInit();
		this.groupBox27.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox24).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.axTiny1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox19).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox20).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox21).BeginInit();
		base.SuspendLayout();
		TankMonitoring.MainFrm.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
		this.menuStrip1.Font = new System.Drawing.Font("Tahoma", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
		this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.Help, this.Report, this.Setting });
		this.menuStrip1.Location = new System.Drawing.Point(0, 0);
		this.menuStrip1.Name = "menuStrip1";
		this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 3, 0, 3);
		this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.menuStrip1.Size = new System.Drawing.Size(812, 26);
		this.menuStrip1.TabIndex = 4;
		this.menuStrip1.Text = "menuStrip1";
		this.Help.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.setup1ToolStripMenuItem });
		this.Help.Name = "Help";
		this.Help.Size = new System.Drawing.Size(66, 20);
		this.Help.Text = "تنظیمات";
		this.setup1ToolStripMenuItem.Name = "setup1ToolStripMenuItem";
		this.setup1ToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
		this.setup1ToolStripMenuItem.Text = "انتخاب کنسول و نحوه اتباط";
		this.setup1ToolStripMenuItem.Click += new System.EventHandler(this.setup1ToolStripMenuItem_Click_1);
		this.Report.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.DailyReport, this.toolStripMenuItem7, this.toolStripMenuItem1, this.toolStripMenuItem2, this.toolStripMenuItem3, this.toolStripMenuItem4, this.toolStripMenuItem5, this.toolStripMenuItem6 });
		this.Report.Name = "Report";
		this.Report.Size = new System.Drawing.Size(55, 20);
		this.Report.Text = "گزارش";
		this.DailyReport.Name = "DailyReport";
		this.DailyReport.Size = new System.Drawing.Size(218, 22);
		this.DailyReport.Text = "گزارش کل مخازن";
		this.DailyReport.Click += new System.EventHandler(this.DailyReport_Click);
		this.toolStripMenuItem7.Name = "toolStripMenuItem7";
		this.toolStripMenuItem7.Size = new System.Drawing.Size(218, 22);
		this.toolStripMenuItem7.Text = "گزارش Online";
		this.toolStripMenuItem7.Click += new System.EventHandler(this.toolStripMenuItem7_Click);
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Size = new System.Drawing.Size(218, 22);
		this.toolStripMenuItem1.Text = "گزارش روزانه مخزن اول";
		this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
		this.toolStripMenuItem2.Name = "toolStripMenuItem2";
		this.toolStripMenuItem2.Size = new System.Drawing.Size(218, 22);
		this.toolStripMenuItem2.Text = "گزارش روزانه مخزن دوم";
		this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
		this.toolStripMenuItem3.Name = "toolStripMenuItem3";
		this.toolStripMenuItem3.Size = new System.Drawing.Size(218, 22);
		this.toolStripMenuItem3.Text = "گزارش روزانه مخزن سوم";
		this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
		this.toolStripMenuItem4.Name = "toolStripMenuItem4";
		this.toolStripMenuItem4.Size = new System.Drawing.Size(218, 22);
		this.toolStripMenuItem4.Text = "گزارش روزانه مخزن چهارم";
		this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
		this.toolStripMenuItem5.Name = "toolStripMenuItem5";
		this.toolStripMenuItem5.Size = new System.Drawing.Size(218, 22);
		this.toolStripMenuItem5.Text = "گزارش روزانه مخزن پنجم";
		this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
		this.toolStripMenuItem6.Name = "toolStripMenuItem6";
		this.toolStripMenuItem6.Size = new System.Drawing.Size(218, 22);
		this.toolStripMenuItem6.Text = "گزارش روزانه مخزن ششم";
		this.toolStripMenuItem6.Click += new System.EventHandler(this.toolStripMenuItem6_Click);
		this.Setting.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ResetFunToolStripMenuItem });
		this.Setting.Name = "Setting";
		this.Setting.Size = new System.Drawing.Size(45, 20);
		this.Setting.Text = "توابع";
		this.ResetFunToolStripMenuItem.Name = "ResetFunToolStripMenuItem";
		this.ResetFunToolStripMenuItem.Size = new System.Drawing.Size(161, 22);
		this.ResetFunToolStripMenuItem.Text = "ریست سیستم";
		this.ResetFunToolStripMenuItem.Click += new System.EventHandler(this.ResetFunToolStripMenuItem_Click);
		this.ReportBox.AllowDrop = true;
		this.ReportBox.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReportBox.FormattingEnabled = true;
		this.ReportBox.HorizontalScrollbar = true;
		this.ReportBox.ItemHeight = 16;
		this.ReportBox.Location = new System.Drawing.Point(5, 577);
		this.ReportBox.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.ReportBox.Name = "ReportBox";
		this.ReportBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.ReportBox.ScrollAlwaysVisible = true;
		this.ReportBox.Size = new System.Drawing.Size(682, 84);
		this.ReportBox.TabIndex = 7;
		this.groupBox4.Controls.Add(this.textBox22);
		this.groupBox4.Controls.Add(this.textBox23);
		this.groupBox4.Controls.Add(this.textBox24);
		this.groupBox4.Controls.Add(this.textBox25);
		this.groupBox4.Controls.Add(this.textBox26);
		this.groupBox4.Controls.Add(this.textBox27);
		this.groupBox4.Controls.Add(this.textBox28);
		this.groupBox4.Location = new System.Drawing.Point(292, 6);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Size = new System.Drawing.Size(136, 446);
		this.groupBox4.TabIndex = 8;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "مخزن بنزین یک";
		this.textBox22.Location = new System.Drawing.Point(6, 398);
		this.textBox22.Name = "textBox22";
		this.textBox22.Size = new System.Drawing.Size(73, 20);
		this.textBox22.TabIndex = 10;
		this.textBox23.Location = new System.Drawing.Point(6, 372);
		this.textBox23.Name = "textBox23";
		this.textBox23.Size = new System.Drawing.Size(73, 20);
		this.textBox23.TabIndex = 9;
		this.textBox24.Location = new System.Drawing.Point(6, 346);
		this.textBox24.Name = "textBox24";
		this.textBox24.Size = new System.Drawing.Size(73, 20);
		this.textBox24.TabIndex = 8;
		this.textBox25.Location = new System.Drawing.Point(6, 320);
		this.textBox25.Name = "textBox25";
		this.textBox25.Size = new System.Drawing.Size(73, 20);
		this.textBox25.TabIndex = 7;
		this.textBox26.Location = new System.Drawing.Point(6, 294);
		this.textBox26.Name = "textBox26";
		this.textBox26.Size = new System.Drawing.Size(73, 20);
		this.textBox26.TabIndex = 6;
		this.textBox27.Location = new System.Drawing.Point(6, 268);
		this.textBox27.Name = "textBox27";
		this.textBox27.Size = new System.Drawing.Size(73, 20);
		this.textBox27.TabIndex = 5;
		this.textBox28.Location = new System.Drawing.Point(6, 242);
		this.textBox28.Name = "textBox28";
		this.textBox28.Size = new System.Drawing.Size(73, 20);
		this.textBox28.TabIndex = 4;
		this.groupBox5.Controls.Add(this.textBox29);
		this.groupBox5.Controls.Add(this.textBox30);
		this.groupBox5.Controls.Add(this.textBox31);
		this.groupBox5.Controls.Add(this.textBox32);
		this.groupBox5.Controls.Add(this.textBox33);
		this.groupBox5.Controls.Add(this.textBox34);
		this.groupBox5.Controls.Add(this.textBox35);
		this.groupBox5.Location = new System.Drawing.Point(150, 6);
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.Size = new System.Drawing.Size(136, 446);
		this.groupBox5.TabIndex = 7;
		this.groupBox5.TabStop = false;
		this.groupBox5.Text = "مخزن بنزین یک";
		this.textBox29.Location = new System.Drawing.Point(6, 398);
		this.textBox29.Name = "textBox29";
		this.textBox29.Size = new System.Drawing.Size(73, 20);
		this.textBox29.TabIndex = 10;
		this.textBox30.Location = new System.Drawing.Point(6, 372);
		this.textBox30.Name = "textBox30";
		this.textBox30.Size = new System.Drawing.Size(73, 20);
		this.textBox30.TabIndex = 9;
		this.textBox31.Location = new System.Drawing.Point(6, 346);
		this.textBox31.Name = "textBox31";
		this.textBox31.Size = new System.Drawing.Size(73, 20);
		this.textBox31.TabIndex = 8;
		this.textBox32.Location = new System.Drawing.Point(6, 320);
		this.textBox32.Name = "textBox32";
		this.textBox32.Size = new System.Drawing.Size(73, 20);
		this.textBox32.TabIndex = 7;
		this.textBox33.Location = new System.Drawing.Point(6, 294);
		this.textBox33.Name = "textBox33";
		this.textBox33.Size = new System.Drawing.Size(73, 20);
		this.textBox33.TabIndex = 6;
		this.textBox34.Location = new System.Drawing.Point(6, 268);
		this.textBox34.Name = "textBox34";
		this.textBox34.Size = new System.Drawing.Size(73, 20);
		this.textBox34.TabIndex = 5;
		this.textBox35.Location = new System.Drawing.Point(6, 242);
		this.textBox35.Name = "textBox35";
		this.textBox35.Size = new System.Drawing.Size(73, 20);
		this.textBox35.TabIndex = 4;
		this.groupBox6.Controls.Add(this.textBox36);
		this.groupBox6.Controls.Add(this.textBox37);
		this.groupBox6.Controls.Add(this.textBox38);
		this.groupBox6.Controls.Add(this.textBox39);
		this.groupBox6.Controls.Add(this.textBox40);
		this.groupBox6.Controls.Add(this.textBox41);
		this.groupBox6.Controls.Add(this.textBox42);
		this.groupBox6.Location = new System.Drawing.Point(8, 6);
		this.groupBox6.Name = "groupBox6";
		this.groupBox6.Size = new System.Drawing.Size(136, 446);
		this.groupBox6.TabIndex = 6;
		this.groupBox6.TabStop = false;
		this.groupBox6.Text = "مخزن بنزین یک";
		this.textBox36.Location = new System.Drawing.Point(6, 398);
		this.textBox36.Name = "textBox36";
		this.textBox36.Size = new System.Drawing.Size(73, 20);
		this.textBox36.TabIndex = 10;
		this.textBox37.Location = new System.Drawing.Point(6, 372);
		this.textBox37.Name = "textBox37";
		this.textBox37.Size = new System.Drawing.Size(73, 20);
		this.textBox37.TabIndex = 9;
		this.textBox38.Location = new System.Drawing.Point(6, 346);
		this.textBox38.Name = "textBox38";
		this.textBox38.Size = new System.Drawing.Size(73, 20);
		this.textBox38.TabIndex = 8;
		this.textBox39.Location = new System.Drawing.Point(6, 320);
		this.textBox39.Name = "textBox39";
		this.textBox39.Size = new System.Drawing.Size(73, 20);
		this.textBox39.TabIndex = 7;
		this.textBox40.Location = new System.Drawing.Point(6, 294);
		this.textBox40.Name = "textBox40";
		this.textBox40.Size = new System.Drawing.Size(73, 20);
		this.textBox40.TabIndex = 6;
		this.textBox41.Location = new System.Drawing.Point(6, 268);
		this.textBox41.Name = "textBox41";
		this.textBox41.Size = new System.Drawing.Size(73, 20);
		this.textBox41.TabIndex = 5;
		this.textBox42.Location = new System.Drawing.Point(6, 242);
		this.textBox42.Name = "textBox42";
		this.textBox42.Size = new System.Drawing.Size(73, 20);
		this.textBox42.TabIndex = 4;
		this.groupBox7.Controls.Add(this.textBox43);
		this.groupBox7.Controls.Add(this.textBox44);
		this.groupBox7.Controls.Add(this.textBox45);
		this.groupBox7.Controls.Add(this.textBox46);
		this.groupBox7.Controls.Add(this.textBox47);
		this.groupBox7.Controls.Add(this.textBox48);
		this.groupBox7.Controls.Add(this.textBox49);
		this.groupBox7.Location = new System.Drawing.Point(292, 6);
		this.groupBox7.Name = "groupBox7";
		this.groupBox7.Size = new System.Drawing.Size(136, 446);
		this.groupBox7.TabIndex = 8;
		this.groupBox7.TabStop = false;
		this.groupBox7.Text = "مخزن بنزین یک";
		this.textBox43.Location = new System.Drawing.Point(6, 398);
		this.textBox43.Name = "textBox43";
		this.textBox43.Size = new System.Drawing.Size(73, 20);
		this.textBox43.TabIndex = 10;
		this.textBox44.Location = new System.Drawing.Point(6, 372);
		this.textBox44.Name = "textBox44";
		this.textBox44.Size = new System.Drawing.Size(73, 20);
		this.textBox44.TabIndex = 9;
		this.textBox45.Location = new System.Drawing.Point(6, 346);
		this.textBox45.Name = "textBox45";
		this.textBox45.Size = new System.Drawing.Size(73, 20);
		this.textBox45.TabIndex = 8;
		this.textBox46.Location = new System.Drawing.Point(6, 320);
		this.textBox46.Name = "textBox46";
		this.textBox46.Size = new System.Drawing.Size(73, 20);
		this.textBox46.TabIndex = 7;
		this.textBox47.Location = new System.Drawing.Point(6, 294);
		this.textBox47.Name = "textBox47";
		this.textBox47.Size = new System.Drawing.Size(73, 20);
		this.textBox47.TabIndex = 6;
		this.textBox48.Location = new System.Drawing.Point(6, 268);
		this.textBox48.Name = "textBox48";
		this.textBox48.Size = new System.Drawing.Size(73, 20);
		this.textBox48.TabIndex = 5;
		this.textBox49.Location = new System.Drawing.Point(6, 242);
		this.textBox49.Name = "textBox49";
		this.textBox49.Size = new System.Drawing.Size(73, 20);
		this.textBox49.TabIndex = 4;
		this.groupBox8.Controls.Add(this.textBox50);
		this.groupBox8.Controls.Add(this.textBox51);
		this.groupBox8.Controls.Add(this.textBox52);
		this.groupBox8.Controls.Add(this.textBox53);
		this.groupBox8.Controls.Add(this.textBox54);
		this.groupBox8.Controls.Add(this.textBox55);
		this.groupBox8.Controls.Add(this.textBox56);
		this.groupBox8.Location = new System.Drawing.Point(150, 6);
		this.groupBox8.Name = "groupBox8";
		this.groupBox8.Size = new System.Drawing.Size(136, 446);
		this.groupBox8.TabIndex = 7;
		this.groupBox8.TabStop = false;
		this.groupBox8.Text = "مخزن بنزین یک";
		this.textBox50.Location = new System.Drawing.Point(6, 398);
		this.textBox50.Name = "textBox50";
		this.textBox50.Size = new System.Drawing.Size(73, 20);
		this.textBox50.TabIndex = 10;
		this.textBox51.Location = new System.Drawing.Point(6, 372);
		this.textBox51.Name = "textBox51";
		this.textBox51.Size = new System.Drawing.Size(73, 20);
		this.textBox51.TabIndex = 9;
		this.textBox52.Location = new System.Drawing.Point(6, 346);
		this.textBox52.Name = "textBox52";
		this.textBox52.Size = new System.Drawing.Size(73, 20);
		this.textBox52.TabIndex = 8;
		this.textBox53.Location = new System.Drawing.Point(6, 320);
		this.textBox53.Name = "textBox53";
		this.textBox53.Size = new System.Drawing.Size(73, 20);
		this.textBox53.TabIndex = 7;
		this.textBox54.Location = new System.Drawing.Point(6, 294);
		this.textBox54.Name = "textBox54";
		this.textBox54.Size = new System.Drawing.Size(73, 20);
		this.textBox54.TabIndex = 6;
		this.textBox55.Location = new System.Drawing.Point(6, 268);
		this.textBox55.Name = "textBox55";
		this.textBox55.Size = new System.Drawing.Size(73, 20);
		this.textBox55.TabIndex = 5;
		this.textBox56.Location = new System.Drawing.Point(6, 242);
		this.textBox56.Name = "textBox56";
		this.textBox56.Size = new System.Drawing.Size(73, 20);
		this.textBox56.TabIndex = 4;
		this.groupBox9.Controls.Add(this.textBox57);
		this.groupBox9.Controls.Add(this.textBox58);
		this.groupBox9.Controls.Add(this.textBox59);
		this.groupBox9.Controls.Add(this.textBox60);
		this.groupBox9.Controls.Add(this.textBox61);
		this.groupBox9.Controls.Add(this.textBox62);
		this.groupBox9.Controls.Add(this.textBox63);
		this.groupBox9.Location = new System.Drawing.Point(8, 6);
		this.groupBox9.Name = "groupBox9";
		this.groupBox9.Size = new System.Drawing.Size(136, 446);
		this.groupBox9.TabIndex = 6;
		this.groupBox9.TabStop = false;
		this.groupBox9.Text = "مخزن بنزین یک";
		this.textBox57.Location = new System.Drawing.Point(6, 398);
		this.textBox57.Name = "textBox57";
		this.textBox57.Size = new System.Drawing.Size(73, 20);
		this.textBox57.TabIndex = 10;
		this.textBox58.Location = new System.Drawing.Point(6, 372);
		this.textBox58.Name = "textBox58";
		this.textBox58.Size = new System.Drawing.Size(73, 20);
		this.textBox58.TabIndex = 9;
		this.textBox59.Location = new System.Drawing.Point(6, 346);
		this.textBox59.Name = "textBox59";
		this.textBox59.Size = new System.Drawing.Size(73, 20);
		this.textBox59.TabIndex = 8;
		this.textBox60.Location = new System.Drawing.Point(6, 320);
		this.textBox60.Name = "textBox60";
		this.textBox60.Size = new System.Drawing.Size(73, 20);
		this.textBox60.TabIndex = 7;
		this.textBox61.Location = new System.Drawing.Point(6, 294);
		this.textBox61.Name = "textBox61";
		this.textBox61.Size = new System.Drawing.Size(73, 20);
		this.textBox61.TabIndex = 6;
		this.textBox62.Location = new System.Drawing.Point(6, 268);
		this.textBox62.Name = "textBox62";
		this.textBox62.Size = new System.Drawing.Size(73, 20);
		this.textBox62.TabIndex = 5;
		this.textBox63.Location = new System.Drawing.Point(6, 242);
		this.textBox63.Name = "textBox63";
		this.textBox63.Size = new System.Drawing.Size(73, 20);
		this.textBox63.TabIndex = 4;
		this.groupBox10.Controls.Add(this.textBox64);
		this.groupBox10.Controls.Add(this.textBox65);
		this.groupBox10.Controls.Add(this.textBox66);
		this.groupBox10.Controls.Add(this.textBox67);
		this.groupBox10.Controls.Add(this.textBox68);
		this.groupBox10.Controls.Add(this.textBox69);
		this.groupBox10.Controls.Add(this.textBox70);
		this.groupBox10.Location = new System.Drawing.Point(292, 6);
		this.groupBox10.Name = "groupBox10";
		this.groupBox10.Size = new System.Drawing.Size(136, 446);
		this.groupBox10.TabIndex = 8;
		this.groupBox10.TabStop = false;
		this.groupBox10.Text = "مخزن بنزین یک";
		this.textBox64.Location = new System.Drawing.Point(6, 398);
		this.textBox64.Name = "textBox64";
		this.textBox64.Size = new System.Drawing.Size(73, 20);
		this.textBox64.TabIndex = 10;
		this.textBox65.Location = new System.Drawing.Point(6, 372);
		this.textBox65.Name = "textBox65";
		this.textBox65.Size = new System.Drawing.Size(73, 20);
		this.textBox65.TabIndex = 9;
		this.textBox66.Location = new System.Drawing.Point(6, 346);
		this.textBox66.Name = "textBox66";
		this.textBox66.Size = new System.Drawing.Size(73, 20);
		this.textBox66.TabIndex = 8;
		this.textBox67.Location = new System.Drawing.Point(6, 320);
		this.textBox67.Name = "textBox67";
		this.textBox67.Size = new System.Drawing.Size(73, 20);
		this.textBox67.TabIndex = 7;
		this.textBox68.Location = new System.Drawing.Point(6, 294);
		this.textBox68.Name = "textBox68";
		this.textBox68.Size = new System.Drawing.Size(73, 20);
		this.textBox68.TabIndex = 6;
		this.textBox69.Location = new System.Drawing.Point(6, 268);
		this.textBox69.Name = "textBox69";
		this.textBox69.Size = new System.Drawing.Size(73, 20);
		this.textBox69.TabIndex = 5;
		this.textBox70.Location = new System.Drawing.Point(6, 242);
		this.textBox70.Name = "textBox70";
		this.textBox70.Size = new System.Drawing.Size(73, 20);
		this.textBox70.TabIndex = 4;
		this.groupBox11.Controls.Add(this.textBox71);
		this.groupBox11.Controls.Add(this.textBox72);
		this.groupBox11.Controls.Add(this.textBox73);
		this.groupBox11.Controls.Add(this.textBox74);
		this.groupBox11.Controls.Add(this.textBox75);
		this.groupBox11.Controls.Add(this.textBox76);
		this.groupBox11.Controls.Add(this.textBox77);
		this.groupBox11.Location = new System.Drawing.Point(150, 6);
		this.groupBox11.Name = "groupBox11";
		this.groupBox11.Size = new System.Drawing.Size(136, 446);
		this.groupBox11.TabIndex = 7;
		this.groupBox11.TabStop = false;
		this.groupBox11.Text = "مخزن بنزین یک";
		this.textBox71.Location = new System.Drawing.Point(6, 398);
		this.textBox71.Name = "textBox71";
		this.textBox71.Size = new System.Drawing.Size(73, 20);
		this.textBox71.TabIndex = 10;
		this.textBox72.Location = new System.Drawing.Point(6, 372);
		this.textBox72.Name = "textBox72";
		this.textBox72.Size = new System.Drawing.Size(73, 20);
		this.textBox72.TabIndex = 9;
		this.textBox73.Location = new System.Drawing.Point(6, 346);
		this.textBox73.Name = "textBox73";
		this.textBox73.Size = new System.Drawing.Size(73, 20);
		this.textBox73.TabIndex = 8;
		this.textBox74.Location = new System.Drawing.Point(6, 320);
		this.textBox74.Name = "textBox74";
		this.textBox74.Size = new System.Drawing.Size(73, 20);
		this.textBox74.TabIndex = 7;
		this.textBox75.Location = new System.Drawing.Point(6, 294);
		this.textBox75.Name = "textBox75";
		this.textBox75.Size = new System.Drawing.Size(73, 20);
		this.textBox75.TabIndex = 6;
		this.textBox76.Location = new System.Drawing.Point(6, 268);
		this.textBox76.Name = "textBox76";
		this.textBox76.Size = new System.Drawing.Size(73, 20);
		this.textBox76.TabIndex = 5;
		this.textBox77.Location = new System.Drawing.Point(6, 242);
		this.textBox77.Name = "textBox77";
		this.textBox77.Size = new System.Drawing.Size(73, 20);
		this.textBox77.TabIndex = 4;
		this.groupBox12.Controls.Add(this.textBox78);
		this.groupBox12.Controls.Add(this.textBox79);
		this.groupBox12.Controls.Add(this.textBox80);
		this.groupBox12.Controls.Add(this.textBox81);
		this.groupBox12.Controls.Add(this.textBox82);
		this.groupBox12.Controls.Add(this.textBox83);
		this.groupBox12.Controls.Add(this.textBox84);
		this.groupBox12.Location = new System.Drawing.Point(8, 6);
		this.groupBox12.Name = "groupBox12";
		this.groupBox12.Size = new System.Drawing.Size(136, 446);
		this.groupBox12.TabIndex = 6;
		this.groupBox12.TabStop = false;
		this.groupBox12.Text = "مخزن بنزین یک";
		this.textBox78.Location = new System.Drawing.Point(6, 398);
		this.textBox78.Name = "textBox78";
		this.textBox78.Size = new System.Drawing.Size(73, 20);
		this.textBox78.TabIndex = 10;
		this.textBox79.Location = new System.Drawing.Point(6, 372);
		this.textBox79.Name = "textBox79";
		this.textBox79.Size = new System.Drawing.Size(73, 20);
		this.textBox79.TabIndex = 9;
		this.textBox80.Location = new System.Drawing.Point(6, 346);
		this.textBox80.Name = "textBox80";
		this.textBox80.Size = new System.Drawing.Size(73, 20);
		this.textBox80.TabIndex = 8;
		this.textBox81.Location = new System.Drawing.Point(6, 320);
		this.textBox81.Name = "textBox81";
		this.textBox81.Size = new System.Drawing.Size(73, 20);
		this.textBox81.TabIndex = 7;
		this.textBox82.Location = new System.Drawing.Point(6, 294);
		this.textBox82.Name = "textBox82";
		this.textBox82.Size = new System.Drawing.Size(73, 20);
		this.textBox82.TabIndex = 6;
		this.textBox83.Location = new System.Drawing.Point(6, 268);
		this.textBox83.Name = "textBox83";
		this.textBox83.Size = new System.Drawing.Size(73, 20);
		this.textBox83.TabIndex = 5;
		this.textBox84.Location = new System.Drawing.Point(6, 242);
		this.textBox84.Name = "textBox84";
		this.textBox84.Size = new System.Drawing.Size(73, 20);
		this.textBox84.TabIndex = 4;
		this.TabControl.Controls.Add(this.tabPage1);
		this.TabControl.Controls.Add(this.tabPage2);
		this.TabControl.Controls.Add(this.tabPage3);
		this.TabControl.Controls.Add(this.tabPage4);
		this.TabControl.Controls.Add(this.tabPage10);
		this.TabControl.Controls.Add(this.tabPage11);
		this.TabControl.Controls.Add(this.tabPage12);
		this.TabControl.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TabControl.Location = new System.Drawing.Point(5, 26);
		this.TabControl.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.TabControl.Name = "TabControl";
		this.TabControl.SelectedIndex = 0;
		this.TabControl.Size = new System.Drawing.Size(805, 550);
		this.TabControl.TabIndex = 5;
		this.TabControl.TabIndexChanged += new System.EventHandler(this.TabControl_TabIndexChanged);
		this.tabPage1.BackgroundImage = (System.Drawing.Image)resources.GetObject("tabPage1.BackgroundImage");
		this.tabPage1.Controls.Add(this.gbx6);
		this.tabPage1.Controls.Add(this.gbx2);
		this.tabPage1.Controls.Add(this.gbx5);
		this.tabPage1.Controls.Add(this.gbx3);
		this.tabPage1.Controls.Add(this.gbx4);
		this.tabPage1.Controls.Add(this.gbx1);
		this.tabPage1.Location = new System.Drawing.Point(4, 23);
		this.tabPage1.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage1.Name = "tabPage1";
		this.tabPage1.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage1.Size = new System.Drawing.Size(797, 523);
		this.tabPage1.TabIndex = 0;
		this.tabPage1.Text = "همه مخزن ها";
		this.tabPage1.UseVisualStyleBackColor = true;
		this.gbx6.Controls.Add((System.Windows.Forms.Control)(object)this.vpb6);
		this.gbx6.Location = new System.Drawing.Point(537, 264);
		this.gbx6.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx6.Name = "gbx6";
		this.gbx6.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx6.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.gbx6.Size = new System.Drawing.Size(250, 250);
		this.gbx6.TabIndex = 11;
		this.gbx6.TabStop = false;
		this.gbx6.Text = "مخزن بنزین 6";
		this.vpb6.BarBackColor = System.Drawing.Color.DarkGray;
		val.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val.iPoint = new float[2] { 0f, 1f };
		this.vpb6.BarColorBlend = val;
		this.vpb6.BarColorSolid = System.Drawing.Color.Yellow;
		this.vpb6.BarColorSolidB = System.Drawing.Color.White;
		this.vpb6.BarLength = (eBarLength)0;
		this.vpb6.BarLengthValue = 25;
		this.vpb6.BarPadding = new System.Windows.Forms.Padding(0);
		this.vpb6.BarStyleFill = (eBarStyle)0;
		this.vpb6.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.vpb6.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
		this.vpb6.BarStyleTexture = null;
		this.vpb6.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.vpb6.BarType = (eBarType)0;
		this.vpb6.BorderWidth = 1;
		this.vpb6.Corners.All = 0;
		this.vpb6.Corners.LowerLeft = 0;
		this.vpb6.Corners.LowerRight = 0;
		this.vpb6.Corners.UpperLeft = 0;
		this.vpb6.Corners.UpperRight = 0;
		this.vpb6.CornersApply = (eCornersApply)0;
		this.vpb6.CylonInterval = 1;
		this.vpb6.CylonMove = 5f;
		this.vpb6.FillDirection = (eFillDirection)0;
		val2.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints50.CenterPoint");
		val2.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints50.FocusScales");
		this.vpb6.FocalPoints = val2;
		((System.Windows.Forms.Control)(object)this.vpb6).Font = new System.Drawing.Font("Tahoma", 20f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		((System.Windows.Forms.Control)(object)this.vpb6).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.vpb6).Location = new System.Drawing.Point(15, 15);
		((System.Windows.Forms.Control)(object)this.vpb6).Name = "vpb6";
		this.vpb6.Orientation = (eOrientation)1;
		this.vpb6.Shape = (eShape)1;
		this.vpb6.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.vpb6.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.vpb6).Size = new System.Drawing.Size(220, 220);
		((System.Windows.Forms.Control)(object)this.vpb6).TabIndex = 0;
		this.vpb6.TextAlignment = System.Drawing.StringAlignment.Center;
		this.vpb6.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.vpb6.TextFormat = "{0} لیتر";
		this.vpb6.TextPlacement = (eTextPlacement)0;
		this.vpb6.TextRotate = (eRotateText)0;
		this.vpb6.TextShow = (eTextShow)4;
		this.vpb6.Value = 50;
		this.gbx2.Controls.Add((System.Windows.Forms.Control)(object)this.vpb2);
		this.gbx2.Controls.Add(this.label57);
		this.gbx2.Controls.Add(this.label58);
		this.gbx2.Controls.Add(this.label59);
		this.gbx2.Controls.Add(this.label24);
		this.gbx2.Controls.Add(this.label26);
		this.gbx2.Controls.Add(this.label28);
		this.gbx2.Location = new System.Drawing.Point(274, 6);
		this.gbx2.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx2.Name = "gbx2";
		this.gbx2.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.gbx2.Size = new System.Drawing.Size(250, 250);
		this.gbx2.TabIndex = 7;
		this.gbx2.TabStop = false;
		this.gbx2.Text = "مخزن بنزین 2";
		this.vpb2.BarBackColor = System.Drawing.Color.DarkGray;
		val3.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val3.iPoint = new float[2] { 0f, 1f };
		this.vpb2.BarColorBlend = val3;
		this.vpb2.BarColorSolid = System.Drawing.Color.Yellow;
		this.vpb2.BarColorSolidB = System.Drawing.Color.White;
		this.vpb2.BarLength = (eBarLength)0;
		this.vpb2.BarLengthValue = 25;
		this.vpb2.BarPadding = new System.Windows.Forms.Padding(0);
		this.vpb2.BarStyleFill = (eBarStyle)0;
		this.vpb2.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.vpb2.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
		this.vpb2.BarStyleTexture = null;
		this.vpb2.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.vpb2.BarType = (eBarType)0;
		this.vpb2.BorderWidth = 1;
		this.vpb2.Corners.All = 0;
		this.vpb2.Corners.LowerLeft = 0;
		this.vpb2.Corners.LowerRight = 0;
		this.vpb2.Corners.UpperLeft = 0;
		this.vpb2.Corners.UpperRight = 0;
		this.vpb2.CornersApply = (eCornersApply)0;
		this.vpb2.CylonInterval = 1;
		this.vpb2.CylonMove = 5f;
		this.vpb2.FillDirection = (eFillDirection)0;
		val4.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints51.CenterPoint");
		val4.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints51.FocusScales");
		this.vpb2.FocalPoints = val4;
		((System.Windows.Forms.Control)(object)this.vpb2).Font = new System.Drawing.Font("Tahoma", 20f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		((System.Windows.Forms.Control)(object)this.vpb2).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.vpb2).Location = new System.Drawing.Point(15, 15);
		((System.Windows.Forms.Control)(object)this.vpb2).Name = "vpb2";
		this.vpb2.Orientation = (eOrientation)1;
		this.vpb2.Shape = (eShape)1;
		this.vpb2.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.vpb2.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.vpb2).Size = new System.Drawing.Size(220, 220);
		((System.Windows.Forms.Control)(object)this.vpb2).TabIndex = 16;
		this.vpb2.TextAlignment = System.Drawing.StringAlignment.Center;
		this.vpb2.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.vpb2.TextFormat = "{0} لیتر";
		this.vpb2.TextPlacement = (eTextPlacement)0;
		this.vpb2.TextRotate = (eRotateText)0;
		this.vpb2.TextShow = (eTextShow)4;
		this.vpb2.Value = 50;
		this.label57.AutoSize = true;
		this.label57.Location = new System.Drawing.Point(5, 377);
		this.label57.Name = "label57";
		this.label57.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.label57.Size = new System.Drawing.Size(0, 14);
		this.label57.TabIndex = 15;
		this.label58.AutoSize = true;
		this.label58.Location = new System.Drawing.Point(5, 421);
		this.label58.Name = "label58";
		this.label58.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.label58.Size = new System.Drawing.Size(0, 14);
		this.label58.TabIndex = 14;
		this.label59.AutoSize = true;
		this.label59.Location = new System.Drawing.Point(5, 328);
		this.label59.Name = "label59";
		this.label59.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.label59.Size = new System.Drawing.Size(0, 14);
		this.label59.TabIndex = 13;
		this.label24.AutoSize = true;
		this.label24.Location = new System.Drawing.Point(30, 354);
		this.label24.Name = "label24";
		this.label24.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label24.Size = new System.Drawing.Size(82, 14);
		this.label24.TabIndex = 12;
		this.label24.Text = "موجودی مخزن:";
		this.label26.AutoSize = true;
		this.label26.Location = new System.Drawing.Point(55, 402);
		this.label26.Name = "label26";
		this.label26.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label26.Size = new System.Drawing.Size(54, 14);
		this.label26.TabIndex = 11;
		this.label26.Text = "میزان آب:";
		this.label28.AutoSize = true;
		this.label28.Location = new System.Drawing.Point(42, 306);
		this.label28.Name = "label28";
		this.label28.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label28.Size = new System.Drawing.Size(70, 14);
		this.label28.TabIndex = 10;
		this.label28.Text = "درجه حرارت:";
		this.gbx5.Controls.Add((System.Windows.Forms.Control)(object)this.vpb5);
		this.gbx5.Location = new System.Drawing.Point(274, 264);
		this.gbx5.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx5.Name = "gbx5";
		this.gbx5.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.gbx5.Size = new System.Drawing.Size(250, 250);
		this.gbx5.TabIndex = 10;
		this.gbx5.TabStop = false;
		this.gbx5.Text = "مخزن بنزین 5";
		this.vpb5.BarBackColor = System.Drawing.Color.DarkGray;
		val5.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val5.iPoint = new float[2] { 0f, 1f };
		this.vpb5.BarColorBlend = val5;
		this.vpb5.BarColorSolid = System.Drawing.Color.Red;
		this.vpb5.BarColorSolidB = System.Drawing.Color.White;
		this.vpb5.BarLength = (eBarLength)0;
		this.vpb5.BarLengthValue = 25;
		this.vpb5.BarPadding = new System.Windows.Forms.Padding(0);
		this.vpb5.BarStyleFill = (eBarStyle)0;
		this.vpb5.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.vpb5.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
		this.vpb5.BarStyleTexture = null;
		this.vpb5.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.vpb5.BarType = (eBarType)0;
		this.vpb5.BorderWidth = 1;
		this.vpb5.Corners.All = 0;
		this.vpb5.Corners.LowerLeft = 0;
		this.vpb5.Corners.LowerRight = 0;
		this.vpb5.Corners.UpperLeft = 0;
		this.vpb5.Corners.UpperRight = 0;
		this.vpb5.CornersApply = (eCornersApply)0;
		this.vpb5.CylonInterval = 1;
		this.vpb5.CylonMove = 5f;
		this.vpb5.FillDirection = (eFillDirection)0;
		val6.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints52.CenterPoint");
		val6.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints52.FocusScales");
		this.vpb5.FocalPoints = val6;
		((System.Windows.Forms.Control)(object)this.vpb5).Font = new System.Drawing.Font("Tahoma", 20f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		((System.Windows.Forms.Control)(object)this.vpb5).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.vpb5).Location = new System.Drawing.Point(15, 15);
		((System.Windows.Forms.Control)(object)this.vpb5).Name = "vpb5";
		this.vpb5.Orientation = (eOrientation)1;
		this.vpb5.Shape = (eShape)1;
		this.vpb5.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.vpb5.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.vpb5).Size = new System.Drawing.Size(220, 220);
		((System.Windows.Forms.Control)(object)this.vpb5).TabIndex = 0;
		this.vpb5.TextAlignment = System.Drawing.StringAlignment.Center;
		this.vpb5.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.vpb5.TextFormat = "{0} لیتر";
		this.vpb5.TextPlacement = (eTextPlacement)0;
		this.vpb5.TextRotate = (eRotateText)0;
		this.vpb5.TextShow = (eTextShow)4;
		this.vpb5.Value = 50;
		this.gbx3.Controls.Add((System.Windows.Forms.Control)(object)this.vpb3);
		this.gbx3.Location = new System.Drawing.Point(537, 6);
		this.gbx3.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx3.Name = "gbx3";
		this.gbx3.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.gbx3.Size = new System.Drawing.Size(250, 250);
		this.gbx3.TabIndex = 8;
		this.gbx3.TabStop = false;
		this.gbx3.Text = "مخزن بنزین 3";
		this.vpb3.BarBackColor = System.Drawing.Color.DarkGray;
		val7.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val7.iPoint = new float[2] { 0f, 1f };
		this.vpb3.BarColorBlend = val7;
		this.vpb3.BarColorSolid = System.Drawing.Color.Green;
		this.vpb3.BarColorSolidB = System.Drawing.Color.White;
		this.vpb3.BarLength = (eBarLength)0;
		this.vpb3.BarLengthValue = 25;
		this.vpb3.BarPadding = new System.Windows.Forms.Padding(0);
		this.vpb3.BarStyleFill = (eBarStyle)0;
		this.vpb3.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.vpb3.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
		this.vpb3.BarStyleTexture = null;
		this.vpb3.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.vpb3.BarType = (eBarType)0;
		this.vpb3.BorderWidth = 1;
		this.vpb3.Corners.All = 0;
		this.vpb3.Corners.LowerLeft = 0;
		this.vpb3.Corners.LowerRight = 0;
		this.vpb3.Corners.UpperLeft = 0;
		this.vpb3.Corners.UpperRight = 0;
		this.vpb3.CornersApply = (eCornersApply)0;
		this.vpb3.CylonInterval = 1;
		this.vpb3.CylonMove = 5f;
		this.vpb3.FillDirection = (eFillDirection)0;
		val8.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints53.CenterPoint");
		val8.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints53.FocusScales");
		this.vpb3.FocalPoints = val8;
		((System.Windows.Forms.Control)(object)this.vpb3).Font = new System.Drawing.Font("Tahoma", 20f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		((System.Windows.Forms.Control)(object)this.vpb3).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.vpb3).Location = new System.Drawing.Point(15, 15);
		((System.Windows.Forms.Control)(object)this.vpb3).Name = "vpb3";
		this.vpb3.Orientation = (eOrientation)1;
		this.vpb3.Shape = (eShape)1;
		this.vpb3.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.vpb3.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.vpb3).Size = new System.Drawing.Size(220, 220);
		((System.Windows.Forms.Control)(object)this.vpb3).TabIndex = 0;
		this.vpb3.TextAlignment = System.Drawing.StringAlignment.Center;
		this.vpb3.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.vpb3.TextFormat = "{0} لیتر";
		this.vpb3.TextPlacement = (eTextPlacement)0;
		this.vpb3.TextRotate = (eRotateText)0;
		this.vpb3.TextShow = (eTextShow)4;
		this.vpb3.Value = 50;
		this.gbx4.Controls.Add((System.Windows.Forms.Control)(object)this.vpb4);
		this.gbx4.Location = new System.Drawing.Point(11, 264);
		this.gbx4.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx4.Name = "gbx4";
		this.gbx4.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.gbx4.Size = new System.Drawing.Size(250, 250);
		this.gbx4.TabIndex = 9;
		this.gbx4.TabStop = false;
		this.gbx4.Text = "مخزن بنزین 4";
		this.vpb4.BarBackColor = System.Drawing.Color.DarkGray;
		val9.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val9.iPoint = new float[2] { 0f, 1f };
		this.vpb4.BarColorBlend = val9;
		this.vpb4.BarColorSolid = System.Drawing.Color.Green;
		this.vpb4.BarColorSolidB = System.Drawing.Color.White;
		this.vpb4.BarLength = (eBarLength)0;
		this.vpb4.BarLengthValue = 25;
		this.vpb4.BarPadding = new System.Windows.Forms.Padding(0);
		this.vpb4.BarStyleFill = (eBarStyle)0;
		this.vpb4.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.vpb4.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
		this.vpb4.BarStyleTexture = null;
		this.vpb4.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.vpb4.BarType = (eBarType)0;
		this.vpb4.BorderWidth = 1;
		this.vpb4.Corners.All = 0;
		this.vpb4.Corners.LowerLeft = 0;
		this.vpb4.Corners.LowerRight = 0;
		this.vpb4.Corners.UpperLeft = 0;
		this.vpb4.Corners.UpperRight = 0;
		this.vpb4.CornersApply = (eCornersApply)0;
		this.vpb4.CylonInterval = 1;
		this.vpb4.CylonMove = 5f;
		this.vpb4.FillDirection = (eFillDirection)0;
		val10.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints54.CenterPoint");
		val10.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints54.FocusScales");
		this.vpb4.FocalPoints = val10;
		((System.Windows.Forms.Control)(object)this.vpb4).Font = new System.Drawing.Font("Tahoma", 20f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		((System.Windows.Forms.Control)(object)this.vpb4).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.vpb4).Location = new System.Drawing.Point(15, 15);
		((System.Windows.Forms.Control)(object)this.vpb4).Name = "vpb4";
		this.vpb4.Orientation = (eOrientation)1;
		this.vpb4.Shape = (eShape)1;
		this.vpb4.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.vpb4.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.vpb4).Size = new System.Drawing.Size(220, 220);
		((System.Windows.Forms.Control)(object)this.vpb4).TabIndex = 0;
		this.vpb4.TextAlignment = System.Drawing.StringAlignment.Center;
		this.vpb4.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.vpb4.TextFormat = "{0} لیتر";
		this.vpb4.TextPlacement = (eTextPlacement)0;
		this.vpb4.TextRotate = (eRotateText)0;
		this.vpb4.TextShow = (eTextShow)4;
		this.vpb4.Value = 50;
		this.gbx1.Controls.Add((System.Windows.Forms.Control)(object)this.vpb1);
		this.gbx1.Location = new System.Drawing.Point(11, 6);
		this.gbx1.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx1.Name = "gbx1";
		this.gbx1.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.gbx1.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.gbx1.Size = new System.Drawing.Size(250, 250);
		this.gbx1.TabIndex = 6;
		this.gbx1.TabStop = false;
		this.gbx1.Text = "مخزن بنزین یک";
		this.vpb1.BarBackColor = System.Drawing.Color.DarkGray;
		val11.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val11.iPoint = new float[2] { 0f, 1f };
		this.vpb1.BarColorBlend = val11;
		this.vpb1.BarColorSolid = System.Drawing.Color.Red;
		this.vpb1.BarColorSolidB = System.Drawing.Color.White;
		this.vpb1.BarLength = (eBarLength)0;
		this.vpb1.BarLengthValue = 25;
		this.vpb1.BarPadding = new System.Windows.Forms.Padding(0);
		this.vpb1.BarStyleFill = (eBarStyle)0;
		this.vpb1.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.vpb1.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
		this.vpb1.BarStyleTexture = null;
		this.vpb1.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.vpb1.BarType = (eBarType)0;
		this.vpb1.BorderWidth = 1;
		this.vpb1.Corners.All = 0;
		this.vpb1.Corners.LowerLeft = 0;
		this.vpb1.Corners.LowerRight = 0;
		this.vpb1.Corners.UpperLeft = 0;
		this.vpb1.Corners.UpperRight = 0;
		this.vpb1.CornersApply = (eCornersApply)0;
		this.vpb1.CylonInterval = 1;
		this.vpb1.CylonMove = 5f;
		this.vpb1.FillDirection = (eFillDirection)0;
		val12.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints55.CenterPoint");
		val12.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints55.FocusScales");
		this.vpb1.FocalPoints = val12;
		((System.Windows.Forms.Control)(object)this.vpb1).Font = new System.Drawing.Font("Tahoma", 20f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		((System.Windows.Forms.Control)(object)this.vpb1).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.vpb1).Location = new System.Drawing.Point(15, 15);
		((System.Windows.Forms.Control)(object)this.vpb1).Name = "vpb1";
		this.vpb1.Orientation = (eOrientation)1;
		this.vpb1.Shape = (eShape)1;
		this.vpb1.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.vpb1.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.vpb1).Size = new System.Drawing.Size(220, 220);
		((System.Windows.Forms.Control)(object)this.vpb1).TabIndex = 0;
		this.vpb1.TextAlignment = System.Drawing.StringAlignment.Center;
		this.vpb1.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.vpb1.TextFormat = "{0} لیتر";
		this.vpb1.TextPlacement = (eTextPlacement)0;
		this.vpb1.TextRotate = (eRotateText)0;
		this.vpb1.TextShow = (eTextShow)4;
		this.vpb1.Value = 50;
		this.tabPage2.BackColor = System.Drawing.Color.Transparent;
		this.tabPage2.BackgroundImage = (System.Drawing.Image)resources.GetObject("tabPage2.BackgroundImage");
		this.tabPage2.Controls.Add(this.btnReport1);
		this.tabPage2.Controls.Add((System.Windows.Forms.Control)(object)this.verticalProgressBar16);
		this.tabPage2.Controls.Add(this.label25);
		this.tabPage2.Controls.Add(this.lblCapacity1);
		this.tabPage2.Controls.Add(this.groupBox3);
		this.tabPage2.Controls.Add(this.groupBox2);
		this.tabPage2.Controls.Add(this.groupBox1);
		this.tabPage2.Controls.Add(this.lblError1);
		this.tabPage2.Controls.Add(this.label3);
		this.tabPage2.Controls.Add(this.label2);
		this.tabPage2.Controls.Add(this.tbxDayReport);
		this.tabPage2.Controls.Add(this.btnMonthlyReport);
		this.tabPage2.Controls.Add(this.btnDailyReport1);
		this.tabPage2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.tabPage2.Location = new System.Drawing.Point(4, 23);
		this.tabPage2.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage2.Size = new System.Drawing.Size(797, 523);
		this.tabPage2.TabIndex = 1;
		this.tabPage2.Text = "مخزن یک";
		this.btnReport1.Location = new System.Drawing.Point(73, 37);
		this.btnReport1.Name = "btnReport1";
		this.btnReport1.Size = new System.Drawing.Size(99, 23);
		this.btnReport1.TabIndex = 25;
		this.btnReport1.Text = "گزارش بارگیری";
		this.btnReport1.UseVisualStyleBackColor = true;
		this.btnReport1.Click += new System.EventHandler(this.btnReport1_Click);
		this.verticalProgressBar16.BarBackColor = System.Drawing.Color.DarkGray;
		val13.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val13.iPoint = new float[2] { 0f, 1f };
		this.verticalProgressBar16.BarColorBlend = val13;
		this.verticalProgressBar16.BarColorSolid = System.Drawing.Color.Red;
		this.verticalProgressBar16.BarColorSolidB = System.Drawing.Color.White;
		this.verticalProgressBar16.BarLength = (eBarLength)0;
		this.verticalProgressBar16.BarLengthValue = 25;
		this.verticalProgressBar16.BarPadding = new System.Windows.Forms.Padding(0);
		this.verticalProgressBar16.BarStyleFill = (eBarStyle)0;
		this.verticalProgressBar16.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.verticalProgressBar16.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
		this.verticalProgressBar16.BarStyleTexture = null;
		this.verticalProgressBar16.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.verticalProgressBar16.BarType = (eBarType)0;
		this.verticalProgressBar16.BorderWidth = 1;
		this.verticalProgressBar16.Corners.All = 26;
		this.verticalProgressBar16.Corners.LowerLeft = 26;
		this.verticalProgressBar16.Corners.LowerRight = 26;
		this.verticalProgressBar16.Corners.UpperLeft = 26;
		this.verticalProgressBar16.Corners.UpperRight = 26;
		this.verticalProgressBar16.CornersApply = (eCornersApply)0;
		this.verticalProgressBar16.CylonInterval = 1;
		this.verticalProgressBar16.CylonMove = 5f;
		this.verticalProgressBar16.FillDirection = (eFillDirection)0;
		val14.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints56.CenterPoint");
		val14.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints56.FocusScales");
		this.verticalProgressBar16.FocalPoints = val14;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar16).Font = new System.Drawing.Font("Times New Roman", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar16).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar16).Location = new System.Drawing.Point(50, 100);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar16).Name = "verticalProgressBar16";
		this.verticalProgressBar16.Orientation = (eOrientation)1;
		this.verticalProgressBar16.Shape = (eShape)1;
		this.verticalProgressBar16.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.verticalProgressBar16.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar16).Size = new System.Drawing.Size(323, 344);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar16).TabIndex = 24;
		this.verticalProgressBar16.TextAlignment = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar16.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar16.TextFormat = "{0} لیتر";
		this.verticalProgressBar16.TextPlacement = (eTextPlacement)0;
		this.verticalProgressBar16.TextRotate = (eRotateText)0;
		this.verticalProgressBar16.TextShow = (eTextShow)4;
		this.verticalProgressBar16.Value = 50;
		this.label25.AutoSize = true;
		this.label25.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label25.Location = new System.Drawing.Point(203, 74);
		this.label25.Name = "label25";
		this.label25.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label25.Size = new System.Drawing.Size(66, 14);
		this.label25.TabIndex = 23;
		this.label25.Text = "حجم مخزن:";
		this.lblCapacity1.AutoSize = true;
		this.lblCapacity1.Location = new System.Drawing.Point(154, 74);
		this.lblCapacity1.Name = "lblCapacity1";
		this.lblCapacity1.Size = new System.Drawing.Size(45, 14);
		this.lblCapacity1.TabIndex = 22;
		this.lblCapacity1.Text = "label16";
		this.groupBox3.Controls.Add(this.pictureBox3);
		this.groupBox3.Controls.Add(this.lblWater1);
		this.groupBox3.Location = new System.Drawing.Point(453, 328);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox3.Size = new System.Drawing.Size(327, 110);
		this.groupBox3.TabIndex = 21;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "میزان آب";
		this.pictureBox3.Image = (System.Drawing.Image)resources.GetObject("pictureBox3.Image");
		this.pictureBox3.Location = new System.Drawing.Point(246, 20);
		this.pictureBox3.Name = "pictureBox3";
		this.pictureBox3.Size = new System.Drawing.Size(79, 83);
		this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox3.TabIndex = 17;
		this.pictureBox3.TabStop = false;
		this.lblWater1.AutoSize = true;
		this.lblWater1.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWater1.ForeColor = System.Drawing.Color.OrangeRed;
		this.lblWater1.Location = new System.Drawing.Point(22, 25);
		this.lblWater1.Name = "lblWater1";
		this.lblWater1.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblWater1.Size = new System.Drawing.Size(0, 48);
		this.lblWater1.TabIndex = 16;
		this.groupBox2.Controls.Add(this.pictureBox2);
		this.groupBox2.Controls.Add(this.lblTmp1);
		this.groupBox2.Location = new System.Drawing.Point(453, 213);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox2.Size = new System.Drawing.Size(327, 110);
		this.groupBox2.TabIndex = 20;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "درجه حرارت";
		this.pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
		this.pictureBox2.Location = new System.Drawing.Point(246, 20);
		this.pictureBox2.Name = "pictureBox2";
		this.pictureBox2.Size = new System.Drawing.Size(79, 83);
		this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox2.TabIndex = 19;
		this.pictureBox2.TabStop = false;
		this.lblTmp1.AutoSize = true;
		this.lblTmp1.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTmp1.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblTmp1.Location = new System.Drawing.Point(22, 25);
		this.lblTmp1.Name = "lblTmp1";
		this.lblTmp1.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblTmp1.Size = new System.Drawing.Size(0, 48);
		this.lblTmp1.TabIndex = 4;
		this.groupBox1.Controls.Add(this.pictureBox1);
		this.groupBox1.Controls.Add(this.lblVolum1);
		this.groupBox1.Location = new System.Drawing.Point(453, 97);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox1.Size = new System.Drawing.Size(327, 110);
		this.groupBox1.TabIndex = 19;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "موجودی مخزن";
		this.pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		this.pictureBox1.Location = new System.Drawing.Point(246, 20);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(79, 83);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox1.TabIndex = 5;
		this.pictureBox1.TabStop = false;
		this.lblVolum1.AutoSize = true;
		this.lblVolum1.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVolum1.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblVolum1.Location = new System.Drawing.Point(22, 25);
		this.lblVolum1.Name = "lblVolum1";
		this.lblVolum1.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblVolum1.Size = new System.Drawing.Size(0, 48);
		this.lblVolum1.TabIndex = 18;
		this.lblError1.AutoSize = true;
		this.lblError1.ForeColor = System.Drawing.Color.Red;
		this.lblError1.Location = new System.Drawing.Point(381, 74);
		this.lblError1.Name = "lblError1";
		this.lblError1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblError1.Size = new System.Drawing.Size(199, 14);
		this.lblError1.TabIndex = 13;
		this.lblError1.Text = "خطا: عدد وارد شده صحیح نمی باشد.";
		this.lblError1.Visible = false;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label3.Location = new System.Drawing.Point(473, 39);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(47, 14);
		this.label3.TabIndex = 12;
		this.label3.Text = "روز پیش";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label2.Location = new System.Drawing.Point(571, 39);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(84, 14);
		this.label2.TabIndex = 11;
		this.label2.Text = "گزارش گیری از ";
		this.tbxDayReport.Location = new System.Drawing.Point(526, 37);
		this.tbxDayReport.Name = "tbxDayReport";
		this.tbxDayReport.Size = new System.Drawing.Size(41, 22);
		this.tbxDayReport.TabIndex = 10;
		this.btnMonthlyReport.Location = new System.Drawing.Point(381, 37);
		this.btnMonthlyReport.Name = "btnMonthlyReport";
		this.btnMonthlyReport.Size = new System.Drawing.Size(86, 23);
		this.btnMonthlyReport.TabIndex = 3;
		this.btnMonthlyReport.Text = "گزارش گیری ";
		this.btnMonthlyReport.UseVisualStyleBackColor = true;
		this.btnMonthlyReport.Click += new System.EventHandler(this.btnMonthlyReport_Click);
		this.btnDailyReport1.Location = new System.Drawing.Point(224, 37);
		this.btnDailyReport1.Name = "btnDailyReport1";
		this.btnDailyReport1.Size = new System.Drawing.Size(114, 23);
		this.btnDailyReport1.TabIndex = 2;
		this.btnDailyReport1.Text = "گزارش گیری روزانه";
		this.btnDailyReport1.UseVisualStyleBackColor = true;
		this.btnDailyReport1.Click += new System.EventHandler(this.btnDailyReport_Click);
		this.tabPage3.BackgroundImage = (System.Drawing.Image)resources.GetObject("tabPage3.BackgroundImage");
		this.tabPage3.Controls.Add(this.button11);
		this.tabPage3.Controls.Add((System.Windows.Forms.Control)(object)this.verticalProgressBar1);
		this.tabPage3.Controls.Add(this.label16);
		this.tabPage3.Controls.Add(this.lblCapacity2);
		this.tabPage3.Controls.Add(this.groupBox13);
		this.tabPage3.Controls.Add(this.groupBox14);
		this.tabPage3.Controls.Add(this.groupBox15);
		this.tabPage3.Controls.Add(this.lblError2);
		this.tabPage3.Controls.Add(this.label13);
		this.tabPage3.Controls.Add(this.label14);
		this.tabPage3.Controls.Add(this.textBox1);
		this.tabPage3.Controls.Add(this.button1);
		this.tabPage3.Controls.Add(this.button2);
		this.tabPage3.Location = new System.Drawing.Point(4, 23);
		this.tabPage3.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage3.Name = "tabPage3";
		this.tabPage3.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage3.Size = new System.Drawing.Size(797, 523);
		this.tabPage3.TabIndex = 2;
		this.tabPage3.Text = "مخزن 2";
		this.tabPage3.UseVisualStyleBackColor = true;
		this.button11.Location = new System.Drawing.Point(73, 37);
		this.button11.Name = "button11";
		this.button11.Size = new System.Drawing.Size(99, 23);
		this.button11.TabIndex = 39;
		this.button11.Text = "گزارش بارگیری";
		this.button11.UseVisualStyleBackColor = true;
		this.button11.Click += new System.EventHandler(this.button11_Click);
		this.verticalProgressBar1.BarBackColor = System.Drawing.Color.DarkGray;
		val15.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val15.iPoint = new float[2] { 0f, 1f };
		this.verticalProgressBar1.BarColorBlend = val15;
		this.verticalProgressBar1.BarColorSolid = System.Drawing.Color.Red;
		this.verticalProgressBar1.BarColorSolidB = System.Drawing.Color.White;
		this.verticalProgressBar1.BarLength = (eBarLength)0;
		this.verticalProgressBar1.BarLengthValue = 25;
		this.verticalProgressBar1.BarPadding = new System.Windows.Forms.Padding(0);
		this.verticalProgressBar1.BarStyleFill = (eBarStyle)0;
		this.verticalProgressBar1.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.verticalProgressBar1.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
		this.verticalProgressBar1.BarStyleTexture = null;
		this.verticalProgressBar1.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.verticalProgressBar1.BarType = (eBarType)0;
		this.verticalProgressBar1.BorderWidth = 1;
		this.verticalProgressBar1.Corners.All = 26;
		this.verticalProgressBar1.Corners.LowerLeft = 26;
		this.verticalProgressBar1.Corners.LowerRight = 26;
		this.verticalProgressBar1.Corners.UpperLeft = 26;
		this.verticalProgressBar1.Corners.UpperRight = 26;
		this.verticalProgressBar1.CornersApply = (eCornersApply)0;
		this.verticalProgressBar1.CylonInterval = 1;
		this.verticalProgressBar1.CylonMove = 5f;
		this.verticalProgressBar1.FillDirection = (eFillDirection)0;
		val16.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints57.CenterPoint");
		val16.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints57.FocusScales");
		this.verticalProgressBar1.FocalPoints = val16;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar1).Font = new System.Drawing.Font("Times New Roman", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar1).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar1).Location = new System.Drawing.Point(50, 100);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar1).Name = "verticalProgressBar1";
		this.verticalProgressBar1.Orientation = (eOrientation)1;
		this.verticalProgressBar1.Shape = (eShape)1;
		this.verticalProgressBar1.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.verticalProgressBar1.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar1).Size = new System.Drawing.Size(323, 344);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar1).TabIndex = 38;
		this.verticalProgressBar1.TextAlignment = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar1.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar1.TextFormat = "{0} لیتر";
		this.verticalProgressBar1.TextPlacement = (eTextPlacement)0;
		this.verticalProgressBar1.TextRotate = (eRotateText)0;
		this.verticalProgressBar1.TextShow = (eTextShow)4;
		this.verticalProgressBar1.Value = 50;
		this.label16.AutoSize = true;
		this.label16.Location = new System.Drawing.Point(203, 74);
		this.label16.Name = "label16";
		this.label16.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label16.Size = new System.Drawing.Size(66, 14);
		this.label16.TabIndex = 37;
		this.label16.Text = "حجم مخزن:";
		this.lblCapacity2.AutoSize = true;
		this.lblCapacity2.Location = new System.Drawing.Point(154, 74);
		this.lblCapacity2.Name = "lblCapacity2";
		this.lblCapacity2.Size = new System.Drawing.Size(45, 14);
		this.lblCapacity2.TabIndex = 36;
		this.lblCapacity2.Text = "label16";
		this.groupBox13.Controls.Add(this.pictureBox7);
		this.groupBox13.Controls.Add(this.label72);
		this.groupBox13.Controls.Add(this.lblWater2);
		this.groupBox13.Location = new System.Drawing.Point(453, 328);
		this.groupBox13.Name = "groupBox13";
		this.groupBox13.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox13.Size = new System.Drawing.Size(327, 110);
		this.groupBox13.TabIndex = 35;
		this.groupBox13.TabStop = false;
		this.groupBox13.Text = "میزان آب";
		this.pictureBox7.Image = (System.Drawing.Image)resources.GetObject("pictureBox7.Image");
		this.pictureBox7.Location = new System.Drawing.Point(246, 20);
		this.pictureBox7.Name = "pictureBox7";
		this.pictureBox7.Size = new System.Drawing.Size(79, 83);
		this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox7.TabIndex = 17;
		this.pictureBox7.TabStop = false;
		this.label72.AutoSize = true;
		this.label72.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label72.ForeColor = System.Drawing.Color.OrangeRed;
		this.label72.Location = new System.Drawing.Point(22, 31);
		this.label72.Name = "label72";
		this.label72.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.label72.Size = new System.Drawing.Size(0, 48);
		this.label72.TabIndex = 16;
		this.lblWater2.AutoSize = true;
		this.lblWater2.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWater2.ForeColor = System.Drawing.Color.OrangeRed;
		this.lblWater2.Location = new System.Drawing.Point(22, 25);
		this.lblWater2.Name = "lblWater2";
		this.lblWater2.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblWater2.Size = new System.Drawing.Size(0, 48);
		this.lblWater2.TabIndex = 29;
		this.groupBox14.Controls.Add(this.pictureBox8);
		this.groupBox14.Controls.Add(this.lblTmp2);
		this.groupBox14.Location = new System.Drawing.Point(453, 213);
		this.groupBox14.Name = "groupBox14";
		this.groupBox14.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox14.Size = new System.Drawing.Size(327, 110);
		this.groupBox14.TabIndex = 34;
		this.groupBox14.TabStop = false;
		this.groupBox14.Text = "درجه حرارت";
		this.pictureBox8.Image = (System.Drawing.Image)resources.GetObject("pictureBox8.Image");
		this.pictureBox8.Location = new System.Drawing.Point(246, 20);
		this.pictureBox8.Name = "pictureBox8";
		this.pictureBox8.Size = new System.Drawing.Size(79, 83);
		this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox8.TabIndex = 19;
		this.pictureBox8.TabStop = false;
		this.lblTmp2.AutoSize = true;
		this.lblTmp2.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTmp2.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblTmp2.Location = new System.Drawing.Point(22, 25);
		this.lblTmp2.Name = "lblTmp2";
		this.lblTmp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblTmp2.Size = new System.Drawing.Size(0, 48);
		this.lblTmp2.TabIndex = 22;
		this.groupBox15.Controls.Add(this.pictureBox9);
		this.groupBox15.Controls.Add(this.lblVolum2);
		this.groupBox15.Location = new System.Drawing.Point(453, 97);
		this.groupBox15.Name = "groupBox15";
		this.groupBox15.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox15.Size = new System.Drawing.Size(327, 110);
		this.groupBox15.TabIndex = 33;
		this.groupBox15.TabStop = false;
		this.groupBox15.Text = "موجودی مخزن";
		this.pictureBox9.Image = (System.Drawing.Image)resources.GetObject("pictureBox9.Image");
		this.pictureBox9.Location = new System.Drawing.Point(246, 20);
		this.pictureBox9.Name = "pictureBox9";
		this.pictureBox9.Size = new System.Drawing.Size(79, 83);
		this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox9.TabIndex = 5;
		this.pictureBox9.TabStop = false;
		this.lblVolum2.AutoSize = true;
		this.lblVolum2.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVolum2.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblVolum2.Location = new System.Drawing.Point(22, 25);
		this.lblVolum2.Name = "lblVolum2";
		this.lblVolum2.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblVolum2.Size = new System.Drawing.Size(0, 48);
		this.lblVolum2.TabIndex = 31;
		this.lblError2.AutoSize = true;
		this.lblError2.ForeColor = System.Drawing.Color.Red;
		this.lblError2.Location = new System.Drawing.Point(381, 74);
		this.lblError2.Name = "lblError2";
		this.lblError2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblError2.Size = new System.Drawing.Size(199, 14);
		this.lblError2.TabIndex = 32;
		this.lblError2.Text = "خطا: عدد وارد شده صحیح نمی باشد.";
		this.lblError2.Visible = false;
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label13.Location = new System.Drawing.Point(473, 40);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(47, 14);
		this.label13.TabIndex = 25;
		this.label13.Text = "روز پیش";
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label14.Location = new System.Drawing.Point(571, 40);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(84, 14);
		this.label14.TabIndex = 24;
		this.label14.Text = "گزارش گیری از ";
		this.textBox1.Location = new System.Drawing.Point(526, 37);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(41, 22);
		this.textBox1.TabIndex = 23;
		this.button1.Location = new System.Drawing.Point(381, 37);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(86, 23);
		this.button1.TabIndex = 21;
		this.button1.Text = "گزارش گیری ";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(this.button1_Click_1);
		this.button2.Location = new System.Drawing.Point(224, 37);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(114, 23);
		this.button2.TabIndex = 20;
		this.button2.Text = "گزارش گیری روزانه";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(this.button2_Click_1);
		this.tabPage4.BackgroundImage = (System.Drawing.Image)resources.GetObject("tabPage4.BackgroundImage");
		this.tabPage4.Controls.Add(this.button12);
		this.tabPage4.Controls.Add((System.Windows.Forms.Control)(object)this.verticalProgressBar2);
		this.tabPage4.Controls.Add(this.label29);
		this.tabPage4.Controls.Add(this.lblCapacity3);
		this.tabPage4.Controls.Add(this.groupBox16);
		this.tabPage4.Controls.Add(this.groupBox17);
		this.tabPage4.Controls.Add(this.groupBox18);
		this.tabPage4.Controls.Add(this.lblError3);
		this.tabPage4.Controls.Add(this.label22);
		this.tabPage4.Controls.Add(this.label23);
		this.tabPage4.Controls.Add(this.textBox2);
		this.tabPage4.Controls.Add(this.button3);
		this.tabPage4.Controls.Add(this.button4);
		this.tabPage4.Location = new System.Drawing.Point(4, 23);
		this.tabPage4.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage4.Name = "tabPage4";
		this.tabPage4.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage4.Size = new System.Drawing.Size(797, 523);
		this.tabPage4.TabIndex = 3;
		this.tabPage4.Text = "مخزن 3";
		this.tabPage4.UseVisualStyleBackColor = true;
		this.verticalProgressBar2.BarBackColor = System.Drawing.Color.DarkGray;
		val17.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val17.iPoint = new float[2] { 0f, 1f };
		this.verticalProgressBar2.BarColorBlend = val17;
		this.verticalProgressBar2.BarColorSolid = System.Drawing.Color.Red;
		this.verticalProgressBar2.BarColorSolidB = System.Drawing.Color.White;
		this.verticalProgressBar2.BarLength = (eBarLength)0;
		this.verticalProgressBar2.BarLengthValue = 25;
		this.verticalProgressBar2.BarPadding = new System.Windows.Forms.Padding(0);
		this.verticalProgressBar2.BarStyleFill = (eBarStyle)0;
		this.verticalProgressBar2.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.verticalProgressBar2.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
		this.verticalProgressBar2.BarStyleTexture = null;
		this.verticalProgressBar2.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.verticalProgressBar2.BarType = (eBarType)0;
		this.verticalProgressBar2.BorderWidth = 1;
		this.verticalProgressBar2.Corners.All = 26;
		this.verticalProgressBar2.Corners.LowerLeft = 26;
		this.verticalProgressBar2.Corners.LowerRight = 26;
		this.verticalProgressBar2.Corners.UpperLeft = 26;
		this.verticalProgressBar2.Corners.UpperRight = 26;
		this.verticalProgressBar2.CornersApply = (eCornersApply)0;
		this.verticalProgressBar2.CylonInterval = 1;
		this.verticalProgressBar2.CylonMove = 5f;
		this.verticalProgressBar2.FillDirection = (eFillDirection)0;
		val18.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints58.CenterPoint");
		val18.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints58.FocusScales");
		this.verticalProgressBar2.FocalPoints = val18;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar2).Font = new System.Drawing.Font("Times New Roman", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar2).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar2).Location = new System.Drawing.Point(50, 100);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar2).Name = "verticalProgressBar2";
		this.verticalProgressBar2.Orientation = (eOrientation)1;
		this.verticalProgressBar2.Shape = (eShape)1;
		this.verticalProgressBar2.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.verticalProgressBar2.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar2).Size = new System.Drawing.Size(323, 344);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar2).TabIndex = 39;
		this.verticalProgressBar2.TextAlignment = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar2.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar2.TextFormat = "{0} لیتر";
		this.verticalProgressBar2.TextPlacement = (eTextPlacement)0;
		this.verticalProgressBar2.TextRotate = (eRotateText)0;
		this.verticalProgressBar2.TextShow = (eTextShow)4;
		this.verticalProgressBar2.Value = 50;
		this.label29.AutoSize = true;
		this.label29.Location = new System.Drawing.Point(203, 74);
		this.label29.Name = "label29";
		this.label29.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label29.Size = new System.Drawing.Size(66, 14);
		this.label29.TabIndex = 37;
		this.label29.Text = "حجم مخزن:";
		this.lblCapacity3.AutoSize = true;
		this.lblCapacity3.Location = new System.Drawing.Point(154, 74);
		this.lblCapacity3.Name = "lblCapacity3";
		this.lblCapacity3.Size = new System.Drawing.Size(45, 14);
		this.lblCapacity3.TabIndex = 36;
		this.lblCapacity3.Text = "label16";
		this.groupBox16.Controls.Add(this.pictureBox10);
		this.groupBox16.Controls.Add(this.lblWater3);
		this.groupBox16.Location = new System.Drawing.Point(453, 328);
		this.groupBox16.Name = "groupBox16";
		this.groupBox16.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox16.Size = new System.Drawing.Size(327, 110);
		this.groupBox16.TabIndex = 35;
		this.groupBox16.TabStop = false;
		this.groupBox16.Text = "میزان آب";
		this.pictureBox10.Image = (System.Drawing.Image)resources.GetObject("pictureBox10.Image");
		this.pictureBox10.Location = new System.Drawing.Point(246, 20);
		this.pictureBox10.Name = "pictureBox10";
		this.pictureBox10.Size = new System.Drawing.Size(79, 83);
		this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox10.TabIndex = 17;
		this.pictureBox10.TabStop = false;
		this.lblWater3.AutoSize = true;
		this.lblWater3.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWater3.ForeColor = System.Drawing.Color.OrangeRed;
		this.lblWater3.Location = new System.Drawing.Point(22, 25);
		this.lblWater3.Name = "lblWater3";
		this.lblWater3.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblWater3.Size = new System.Drawing.Size(0, 48);
		this.lblWater3.TabIndex = 29;
		this.groupBox17.Controls.Add(this.pictureBox11);
		this.groupBox17.Controls.Add(this.lblTmp3);
		this.groupBox17.Location = new System.Drawing.Point(453, 213);
		this.groupBox17.Name = "groupBox17";
		this.groupBox17.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox17.Size = new System.Drawing.Size(327, 110);
		this.groupBox17.TabIndex = 34;
		this.groupBox17.TabStop = false;
		this.groupBox17.Text = "درجه حرارت";
		this.pictureBox11.Image = (System.Drawing.Image)resources.GetObject("pictureBox11.Image");
		this.pictureBox11.Location = new System.Drawing.Point(246, 20);
		this.pictureBox11.Name = "pictureBox11";
		this.pictureBox11.Size = new System.Drawing.Size(79, 83);
		this.pictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox11.TabIndex = 19;
		this.pictureBox11.TabStop = false;
		this.lblTmp3.AutoSize = true;
		this.lblTmp3.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTmp3.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblTmp3.Location = new System.Drawing.Point(22, 25);
		this.lblTmp3.Name = "lblTmp3";
		this.lblTmp3.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblTmp3.Size = new System.Drawing.Size(0, 48);
		this.lblTmp3.TabIndex = 22;
		this.groupBox18.Controls.Add(this.pictureBox12);
		this.groupBox18.Controls.Add(this.lblVolum3);
		this.groupBox18.Location = new System.Drawing.Point(453, 97);
		this.groupBox18.Name = "groupBox18";
		this.groupBox18.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox18.Size = new System.Drawing.Size(327, 110);
		this.groupBox18.TabIndex = 33;
		this.groupBox18.TabStop = false;
		this.groupBox18.Text = "موجودی مخزن";
		this.pictureBox12.Image = (System.Drawing.Image)resources.GetObject("pictureBox12.Image");
		this.pictureBox12.Location = new System.Drawing.Point(246, 20);
		this.pictureBox12.Name = "pictureBox12";
		this.pictureBox12.Size = new System.Drawing.Size(79, 83);
		this.pictureBox12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox12.TabIndex = 5;
		this.pictureBox12.TabStop = false;
		this.lblVolum3.AutoSize = true;
		this.lblVolum3.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVolum3.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblVolum3.Location = new System.Drawing.Point(22, 25);
		this.lblVolum3.Name = "lblVolum3";
		this.lblVolum3.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblVolum3.Size = new System.Drawing.Size(0, 48);
		this.lblVolum3.TabIndex = 31;
		this.lblError3.AutoSize = true;
		this.lblError3.ForeColor = System.Drawing.Color.Red;
		this.lblError3.Location = new System.Drawing.Point(381, 74);
		this.lblError3.Name = "lblError3";
		this.lblError3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblError3.Size = new System.Drawing.Size(199, 14);
		this.lblError3.TabIndex = 32;
		this.lblError3.Text = "خطا: عدد وارد شده صحیح نمی باشد.";
		this.lblError3.Visible = false;
		this.label22.AutoSize = true;
		this.label22.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label22.Location = new System.Drawing.Point(473, 40);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(47, 14);
		this.label22.TabIndex = 25;
		this.label22.Text = "روز پیش";
		this.label23.AutoSize = true;
		this.label23.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label23.Location = new System.Drawing.Point(571, 40);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(84, 14);
		this.label23.TabIndex = 24;
		this.label23.Text = "گزارش گیری از ";
		this.textBox2.Location = new System.Drawing.Point(526, 37);
		this.textBox2.Name = "textBox2";
		this.textBox2.Size = new System.Drawing.Size(41, 22);
		this.textBox2.TabIndex = 23;
		this.button3.Location = new System.Drawing.Point(381, 37);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(86, 23);
		this.button3.TabIndex = 21;
		this.button3.Text = "گزارش گیری ";
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new System.EventHandler(this.button3_Click);
		this.button4.Location = new System.Drawing.Point(224, 37);
		this.button4.Name = "button4";
		this.button4.Size = new System.Drawing.Size(114, 23);
		this.button4.TabIndex = 20;
		this.button4.Text = "گزارش گیری روزانه";
		this.button4.UseVisualStyleBackColor = true;
		this.button4.Click += new System.EventHandler(this.button4_Click);
		this.tabPage10.BackgroundImage = (System.Drawing.Image)resources.GetObject("tabPage10.BackgroundImage");
		this.tabPage10.Controls.Add(this.button13);
		this.tabPage10.Controls.Add((System.Windows.Forms.Control)(object)this.verticalProgressBar3);
		this.tabPage10.Controls.Add(this.label34);
		this.tabPage10.Controls.Add(this.lblCapacity4);
		this.tabPage10.Controls.Add(this.groupBox19);
		this.tabPage10.Controls.Add(this.groupBox20);
		this.tabPage10.Controls.Add(this.groupBox21);
		this.tabPage10.Controls.Add(this.lblError4);
		this.tabPage10.Controls.Add(this.label31);
		this.tabPage10.Controls.Add(this.label32);
		this.tabPage10.Controls.Add(this.textBox3);
		this.tabPage10.Controls.Add(this.button5);
		this.tabPage10.Controls.Add(this.button6);
		this.tabPage10.Location = new System.Drawing.Point(4, 23);
		this.tabPage10.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage10.Name = "tabPage10";
		this.tabPage10.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage10.Size = new System.Drawing.Size(797, 523);
		this.tabPage10.TabIndex = 9;
		this.tabPage10.Text = "مخزن 4";
		this.tabPage10.UseVisualStyleBackColor = true;
		this.verticalProgressBar3.BarBackColor = System.Drawing.Color.DarkGray;
		val19.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val19.iPoint = new float[2] { 0f, 1f };
		this.verticalProgressBar3.BarColorBlend = val19;
		this.verticalProgressBar3.BarColorSolid = System.Drawing.Color.Red;
		this.verticalProgressBar3.BarColorSolidB = System.Drawing.Color.White;
		this.verticalProgressBar3.BarLength = (eBarLength)0;
		this.verticalProgressBar3.BarLengthValue = 25;
		this.verticalProgressBar3.BarPadding = new System.Windows.Forms.Padding(0);
		this.verticalProgressBar3.BarStyleFill = (eBarStyle)0;
		this.verticalProgressBar3.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.verticalProgressBar3.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
		this.verticalProgressBar3.BarStyleTexture = null;
		this.verticalProgressBar3.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.verticalProgressBar3.BarType = (eBarType)0;
		this.verticalProgressBar3.BorderWidth = 1;
		this.verticalProgressBar3.Corners.All = 26;
		this.verticalProgressBar3.Corners.LowerLeft = 26;
		this.verticalProgressBar3.Corners.LowerRight = 26;
		this.verticalProgressBar3.Corners.UpperLeft = 26;
		this.verticalProgressBar3.Corners.UpperRight = 26;
		this.verticalProgressBar3.CornersApply = (eCornersApply)0;
		this.verticalProgressBar3.CylonInterval = 1;
		this.verticalProgressBar3.CylonMove = 5f;
		this.verticalProgressBar3.FillDirection = (eFillDirection)0;
		val20.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints59.CenterPoint");
		val20.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints59.FocusScales");
		this.verticalProgressBar3.FocalPoints = val20;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar3).Font = new System.Drawing.Font("Times New Roman", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar3).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar3).Location = new System.Drawing.Point(50, 100);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar3).Name = "verticalProgressBar3";
		this.verticalProgressBar3.Orientation = (eOrientation)1;
		this.verticalProgressBar3.Shape = (eShape)1;
		this.verticalProgressBar3.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.verticalProgressBar3.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar3).Size = new System.Drawing.Size(323, 344);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar3).TabIndex = 41;
		this.verticalProgressBar3.TextAlignment = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar3.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar3.TextFormat = "{0} لیتر";
		this.verticalProgressBar3.TextPlacement = (eTextPlacement)0;
		this.verticalProgressBar3.TextRotate = (eRotateText)0;
		this.verticalProgressBar3.TextShow = (eTextShow)4;
		this.verticalProgressBar3.Value = 50;
		this.label34.AutoSize = true;
		this.label34.Location = new System.Drawing.Point(203, 74);
		this.label34.Name = "label34";
		this.label34.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label34.Size = new System.Drawing.Size(66, 14);
		this.label34.TabIndex = 40;
		this.label34.Text = "حجم مخزن:";
		this.lblCapacity4.AutoSize = true;
		this.lblCapacity4.Location = new System.Drawing.Point(154, 74);
		this.lblCapacity4.Name = "lblCapacity4";
		this.lblCapacity4.Size = new System.Drawing.Size(45, 14);
		this.lblCapacity4.TabIndex = 39;
		this.lblCapacity4.Text = "label16";
		this.groupBox19.Controls.Add(this.pictureBox13);
		this.groupBox19.Controls.Add(this.label7);
		this.groupBox19.Controls.Add(this.lblWater4);
		this.groupBox19.Location = new System.Drawing.Point(453, 328);
		this.groupBox19.Name = "groupBox19";
		this.groupBox19.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox19.Size = new System.Drawing.Size(327, 110);
		this.groupBox19.TabIndex = 38;
		this.groupBox19.TabStop = false;
		this.groupBox19.Text = "میزان آب";
		this.pictureBox13.Image = (System.Drawing.Image)resources.GetObject("pictureBox13.Image");
		this.pictureBox13.Location = new System.Drawing.Point(246, 20);
		this.pictureBox13.Name = "pictureBox13";
		this.pictureBox13.Size = new System.Drawing.Size(79, 83);
		this.pictureBox13.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox13.TabIndex = 17;
		this.pictureBox13.TabStop = false;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.Color.OrangeRed;
		this.label7.Location = new System.Drawing.Point(22, 31);
		this.label7.Name = "label7";
		this.label7.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.label7.Size = new System.Drawing.Size(0, 48);
		this.label7.TabIndex = 16;
		this.lblWater4.AutoSize = true;
		this.lblWater4.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWater4.ForeColor = System.Drawing.Color.OrangeRed;
		this.lblWater4.Location = new System.Drawing.Point(22, 25);
		this.lblWater4.Name = "lblWater4";
		this.lblWater4.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblWater4.Size = new System.Drawing.Size(0, 48);
		this.lblWater4.TabIndex = 29;
		this.groupBox20.Controls.Add(this.pictureBox14);
		this.groupBox20.Controls.Add(this.lblTmp4);
		this.groupBox20.Location = new System.Drawing.Point(453, 213);
		this.groupBox20.Name = "groupBox20";
		this.groupBox20.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox20.Size = new System.Drawing.Size(327, 110);
		this.groupBox20.TabIndex = 37;
		this.groupBox20.TabStop = false;
		this.groupBox20.Text = "درجه حرارت";
		this.pictureBox14.Image = (System.Drawing.Image)resources.GetObject("pictureBox14.Image");
		this.pictureBox14.Location = new System.Drawing.Point(246, 20);
		this.pictureBox14.Name = "pictureBox14";
		this.pictureBox14.Size = new System.Drawing.Size(79, 83);
		this.pictureBox14.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox14.TabIndex = 19;
		this.pictureBox14.TabStop = false;
		this.lblTmp4.AutoSize = true;
		this.lblTmp4.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTmp4.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblTmp4.Location = new System.Drawing.Point(22, 25);
		this.lblTmp4.Name = "lblTmp4";
		this.lblTmp4.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblTmp4.Size = new System.Drawing.Size(0, 48);
		this.lblTmp4.TabIndex = 22;
		this.groupBox21.Controls.Add(this.pictureBox15);
		this.groupBox21.Controls.Add(this.lblVolum4);
		this.groupBox21.Location = new System.Drawing.Point(453, 97);
		this.groupBox21.Name = "groupBox21";
		this.groupBox21.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox21.Size = new System.Drawing.Size(327, 110);
		this.groupBox21.TabIndex = 36;
		this.groupBox21.TabStop = false;
		this.groupBox21.Text = "موجودی مخزن";
		this.pictureBox15.Image = (System.Drawing.Image)resources.GetObject("pictureBox15.Image");
		this.pictureBox15.Location = new System.Drawing.Point(246, 20);
		this.pictureBox15.Name = "pictureBox15";
		this.pictureBox15.Size = new System.Drawing.Size(79, 83);
		this.pictureBox15.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox15.TabIndex = 5;
		this.pictureBox15.TabStop = false;
		this.lblVolum4.AutoSize = true;
		this.lblVolum4.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVolum4.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblVolum4.Location = new System.Drawing.Point(22, 25);
		this.lblVolum4.Name = "lblVolum4";
		this.lblVolum4.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblVolum4.Size = new System.Drawing.Size(0, 48);
		this.lblVolum4.TabIndex = 31;
		this.lblError4.AutoSize = true;
		this.lblError4.ForeColor = System.Drawing.Color.Red;
		this.lblError4.Location = new System.Drawing.Point(381, 74);
		this.lblError4.Name = "lblError4";
		this.lblError4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblError4.Size = new System.Drawing.Size(199, 14);
		this.lblError4.TabIndex = 26;
		this.lblError4.Text = "خطا: عدد وارد شده صحیح نمی باشد.";
		this.lblError4.Visible = false;
		this.label31.AutoSize = true;
		this.label31.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label31.Location = new System.Drawing.Point(473, 40);
		this.label31.Name = "label31";
		this.label31.Size = new System.Drawing.Size(47, 14);
		this.label31.TabIndex = 25;
		this.label31.Text = "روز پیش";
		this.label32.AutoSize = true;
		this.label32.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label32.Location = new System.Drawing.Point(571, 40);
		this.label32.Name = "label32";
		this.label32.Size = new System.Drawing.Size(84, 14);
		this.label32.TabIndex = 24;
		this.label32.Text = "گزارش گیری از ";
		this.textBox3.Location = new System.Drawing.Point(526, 37);
		this.textBox3.Name = "textBox3";
		this.textBox3.Size = new System.Drawing.Size(41, 22);
		this.textBox3.TabIndex = 23;
		this.button5.Location = new System.Drawing.Point(381, 37);
		this.button5.Name = "button5";
		this.button5.Size = new System.Drawing.Size(86, 23);
		this.button5.TabIndex = 21;
		this.button5.Text = "گزارش گیری ";
		this.button5.UseVisualStyleBackColor = true;
		this.button5.Click += new System.EventHandler(this.button5_Click);
		this.button6.Location = new System.Drawing.Point(224, 37);
		this.button6.Name = "button6";
		this.button6.Size = new System.Drawing.Size(114, 23);
		this.button6.TabIndex = 20;
		this.button6.Text = "گزارش گیری روزانه";
		this.button6.UseVisualStyleBackColor = true;
		this.button6.Click += new System.EventHandler(this.button6_Click);
		this.tabPage11.BackgroundImage = (System.Drawing.Image)resources.GetObject("tabPage11.BackgroundImage");
		this.tabPage11.Controls.Add(this.button14);
		this.tabPage11.Controls.Add((System.Windows.Forms.Control)(object)this.verticalProgressBar13);
		this.tabPage11.Controls.Add(this.label38);
		this.tabPage11.Controls.Add(this.lblCapacity5);
		this.tabPage11.Controls.Add(this.groupBox22);
		this.tabPage11.Controls.Add(this.groupBox23);
		this.tabPage11.Controls.Add(this.groupBox24);
		this.tabPage11.Controls.Add(this.lblError5);
		this.tabPage11.Controls.Add(this.label40);
		this.tabPage11.Controls.Add(this.label41);
		this.tabPage11.Controls.Add(this.textBox4);
		this.tabPage11.Controls.Add(this.button7);
		this.tabPage11.Controls.Add(this.button8);
		this.tabPage11.Location = new System.Drawing.Point(4, 23);
		this.tabPage11.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage11.Name = "tabPage11";
		this.tabPage11.Size = new System.Drawing.Size(797, 523);
		this.tabPage11.TabIndex = 10;
		this.tabPage11.Text = "مخزن 5";
		this.tabPage11.UseVisualStyleBackColor = true;
		this.verticalProgressBar13.BarBackColor = System.Drawing.Color.DarkGray;
		val21.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val21.iPoint = new float[2] { 0f, 1f };
		this.verticalProgressBar13.BarColorBlend = val21;
		this.verticalProgressBar13.BarColorSolid = System.Drawing.Color.Red;
		this.verticalProgressBar13.BarColorSolidB = System.Drawing.Color.White;
		this.verticalProgressBar13.BarLength = (eBarLength)0;
		this.verticalProgressBar13.BarLengthValue = 25;
		this.verticalProgressBar13.BarPadding = new System.Windows.Forms.Padding(0);
		this.verticalProgressBar13.BarStyleFill = (eBarStyle)0;
		this.verticalProgressBar13.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.verticalProgressBar13.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
		this.verticalProgressBar13.BarStyleTexture = null;
		this.verticalProgressBar13.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.verticalProgressBar13.BarType = (eBarType)0;
		this.verticalProgressBar13.BorderWidth = 1;
		this.verticalProgressBar13.Corners.All = 26;
		this.verticalProgressBar13.Corners.LowerLeft = 26;
		this.verticalProgressBar13.Corners.LowerRight = 26;
		this.verticalProgressBar13.Corners.UpperLeft = 26;
		this.verticalProgressBar13.Corners.UpperRight = 26;
		this.verticalProgressBar13.CornersApply = (eCornersApply)0;
		this.verticalProgressBar13.CylonInterval = 1;
		this.verticalProgressBar13.CylonMove = 5f;
		this.verticalProgressBar13.FillDirection = (eFillDirection)0;
		val22.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints60.CenterPoint");
		val22.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints60.FocusScales");
		this.verticalProgressBar13.FocalPoints = val22;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar13).Font = new System.Drawing.Font("Times New Roman", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar13).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar13).Location = new System.Drawing.Point(50, 100);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar13).Name = "verticalProgressBar13";
		this.verticalProgressBar13.Orientation = (eOrientation)1;
		this.verticalProgressBar13.Shape = (eShape)1;
		this.verticalProgressBar13.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.verticalProgressBar13.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar13).Size = new System.Drawing.Size(323, 344);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar13).TabIndex = 42;
		this.verticalProgressBar13.TextAlignment = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar13.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar13.TextFormat = "{0} لیتر";
		this.verticalProgressBar13.TextPlacement = (eTextPlacement)0;
		this.verticalProgressBar13.TextRotate = (eRotateText)0;
		this.verticalProgressBar13.TextShow = (eTextShow)4;
		this.verticalProgressBar13.Value = 50;
		this.label38.AutoSize = true;
		this.label38.Location = new System.Drawing.Point(203, 74);
		this.label38.Name = "label38";
		this.label38.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label38.Size = new System.Drawing.Size(66, 14);
		this.label38.TabIndex = 40;
		this.label38.Text = "حجم مخزن:";
		this.lblCapacity5.AutoSize = true;
		this.lblCapacity5.Location = new System.Drawing.Point(154, 74);
		this.lblCapacity5.Name = "lblCapacity5";
		this.lblCapacity5.Size = new System.Drawing.Size(45, 14);
		this.lblCapacity5.TabIndex = 39;
		this.lblCapacity5.Text = "label16";
		this.groupBox22.Controls.Add(this.pictureBox16);
		this.groupBox22.Controls.Add(this.label9);
		this.groupBox22.Controls.Add(this.lblWater5);
		this.groupBox22.Location = new System.Drawing.Point(453, 328);
		this.groupBox22.Name = "groupBox22";
		this.groupBox22.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox22.Size = new System.Drawing.Size(327, 110);
		this.groupBox22.TabIndex = 38;
		this.groupBox22.TabStop = false;
		this.groupBox22.Text = "میزان آب";
		this.pictureBox16.Image = (System.Drawing.Image)resources.GetObject("pictureBox16.Image");
		this.pictureBox16.Location = new System.Drawing.Point(246, 20);
		this.pictureBox16.Name = "pictureBox16";
		this.pictureBox16.Size = new System.Drawing.Size(79, 83);
		this.pictureBox16.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox16.TabIndex = 17;
		this.pictureBox16.TabStop = false;
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.Color.OrangeRed;
		this.label9.Location = new System.Drawing.Point(22, 31);
		this.label9.Name = "label9";
		this.label9.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.label9.Size = new System.Drawing.Size(0, 48);
		this.label9.TabIndex = 16;
		this.lblWater5.AutoSize = true;
		this.lblWater5.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWater5.ForeColor = System.Drawing.Color.OrangeRed;
		this.lblWater5.Location = new System.Drawing.Point(22, 25);
		this.lblWater5.Name = "lblWater5";
		this.lblWater5.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblWater5.Size = new System.Drawing.Size(0, 48);
		this.lblWater5.TabIndex = 29;
		this.groupBox23.Controls.Add(this.pictureBox17);
		this.groupBox23.Controls.Add(this.lblTmp5);
		this.groupBox23.Location = new System.Drawing.Point(453, 213);
		this.groupBox23.Name = "groupBox23";
		this.groupBox23.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox23.Size = new System.Drawing.Size(327, 110);
		this.groupBox23.TabIndex = 37;
		this.groupBox23.TabStop = false;
		this.groupBox23.Text = "درجه حرارت";
		this.pictureBox17.Image = (System.Drawing.Image)resources.GetObject("pictureBox17.Image");
		this.pictureBox17.Location = new System.Drawing.Point(246, 20);
		this.pictureBox17.Name = "pictureBox17";
		this.pictureBox17.Size = new System.Drawing.Size(79, 83);
		this.pictureBox17.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox17.TabIndex = 19;
		this.pictureBox17.TabStop = false;
		this.lblTmp5.AutoSize = true;
		this.lblTmp5.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTmp5.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblTmp5.Location = new System.Drawing.Point(22, 25);
		this.lblTmp5.Name = "lblTmp5";
		this.lblTmp5.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblTmp5.Size = new System.Drawing.Size(0, 48);
		this.lblTmp5.TabIndex = 22;
		this.groupBox24.Controls.Add(this.pictureBox18);
		this.groupBox24.Controls.Add(this.lblVolum5);
		this.groupBox24.Location = new System.Drawing.Point(453, 97);
		this.groupBox24.Name = "groupBox24";
		this.groupBox24.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox24.Size = new System.Drawing.Size(327, 110);
		this.groupBox24.TabIndex = 36;
		this.groupBox24.TabStop = false;
		this.groupBox24.Text = "موجودی مخزن";
		this.pictureBox18.Image = (System.Drawing.Image)resources.GetObject("pictureBox18.Image");
		this.pictureBox18.Location = new System.Drawing.Point(246, 20);
		this.pictureBox18.Name = "pictureBox18";
		this.pictureBox18.Size = new System.Drawing.Size(79, 83);
		this.pictureBox18.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox18.TabIndex = 5;
		this.pictureBox18.TabStop = false;
		this.lblVolum5.AutoSize = true;
		this.lblVolum5.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVolum5.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblVolum5.Location = new System.Drawing.Point(22, 25);
		this.lblVolum5.Name = "lblVolum5";
		this.lblVolum5.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblVolum5.Size = new System.Drawing.Size(0, 48);
		this.lblVolum5.TabIndex = 31;
		this.lblError5.AutoSize = true;
		this.lblError5.ForeColor = System.Drawing.Color.Red;
		this.lblError5.Location = new System.Drawing.Point(381, 74);
		this.lblError5.Name = "lblError5";
		this.lblError5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblError5.Size = new System.Drawing.Size(199, 14);
		this.lblError5.TabIndex = 26;
		this.lblError5.Text = "خطا: عدد وارد شده صحیح نمی باشد.";
		this.lblError5.Visible = false;
		this.label40.AutoSize = true;
		this.label40.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label40.Location = new System.Drawing.Point(473, 40);
		this.label40.Name = "label40";
		this.label40.Size = new System.Drawing.Size(47, 14);
		this.label40.TabIndex = 25;
		this.label40.Text = "روز پیش";
		this.label41.AutoSize = true;
		this.label41.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label41.Location = new System.Drawing.Point(571, 40);
		this.label41.Name = "label41";
		this.label41.Size = new System.Drawing.Size(84, 14);
		this.label41.TabIndex = 24;
		this.label41.Text = "گزارش گیری از ";
		this.textBox4.Location = new System.Drawing.Point(526, 37);
		this.textBox4.Name = "textBox4";
		this.textBox4.Size = new System.Drawing.Size(41, 22);
		this.textBox4.TabIndex = 23;
		this.button7.Location = new System.Drawing.Point(381, 37);
		this.button7.Name = "button7";
		this.button7.Size = new System.Drawing.Size(86, 23);
		this.button7.TabIndex = 21;
		this.button7.Text = "گزارش گیری ";
		this.button7.UseVisualStyleBackColor = true;
		this.button7.Click += new System.EventHandler(this.button7_Click);
		this.button8.Location = new System.Drawing.Point(224, 37);
		this.button8.Name = "button8";
		this.button8.Size = new System.Drawing.Size(114, 23);
		this.button8.TabIndex = 20;
		this.button8.Text = "گزارش گیری روزانه";
		this.button8.UseVisualStyleBackColor = true;
		this.button8.Click += new System.EventHandler(this.button8_Click);
		this.tabPage12.BackgroundImage = (System.Drawing.Image)resources.GetObject("tabPage12.BackgroundImage");
		this.tabPage12.Controls.Add(this.button15);
		this.tabPage12.Controls.Add((System.Windows.Forms.Control)(object)this.verticalProgressBar14);
		this.tabPage12.Controls.Add(this.label43);
		this.tabPage12.Controls.Add(this.lblCapacity6);
		this.tabPage12.Controls.Add(this.groupBox25);
		this.tabPage12.Controls.Add(this.groupBox26);
		this.tabPage12.Controls.Add(this.groupBox27);
		this.tabPage12.Controls.Add(this.lblError6);
		this.tabPage12.Controls.Add(this.label49);
		this.tabPage12.Controls.Add(this.label50);
		this.tabPage12.Controls.Add(this.textBox5);
		this.tabPage12.Controls.Add(this.button9);
		this.tabPage12.Controls.Add(this.button10);
		this.tabPage12.Location = new System.Drawing.Point(4, 23);
		this.tabPage12.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.tabPage12.Name = "tabPage12";
		this.tabPage12.Size = new System.Drawing.Size(797, 523);
		this.tabPage12.TabIndex = 11;
		this.tabPage12.Text = "مخزن 6";
		this.tabPage12.UseVisualStyleBackColor = true;
		this.verticalProgressBar14.BarBackColor = System.Drawing.Color.DarkGray;
		val23.iColor = new System.Drawing.Color[2]
		{
			System.Drawing.Color.Navy,
			System.Drawing.Color.Blue
		};
		val23.iPoint = new float[2] { 0f, 1f };
		this.verticalProgressBar14.BarColorBlend = val23;
		this.verticalProgressBar14.BarColorSolid = System.Drawing.Color.Red;
		this.verticalProgressBar14.BarColorSolidB = System.Drawing.Color.White;
		this.verticalProgressBar14.BarLength = (eBarLength)0;
		this.verticalProgressBar14.BarLengthValue = 25;
		this.verticalProgressBar14.BarPadding = new System.Windows.Forms.Padding(0);
		this.verticalProgressBar14.BarStyleFill = (eBarStyle)0;
		this.verticalProgressBar14.BarStyleHatch = System.Drawing.Drawing2D.HatchStyle.SmallCheckerBoard;
		this.verticalProgressBar14.BarStyleLinear = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
		this.verticalProgressBar14.BarStyleTexture = null;
		this.verticalProgressBar14.BarStyleWrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
		this.verticalProgressBar14.BarType = (eBarType)0;
		this.verticalProgressBar14.BorderWidth = 1;
		this.verticalProgressBar14.Corners.All = 26;
		this.verticalProgressBar14.Corners.LowerLeft = 26;
		this.verticalProgressBar14.Corners.LowerRight = 26;
		this.verticalProgressBar14.Corners.UpperLeft = 26;
		this.verticalProgressBar14.Corners.UpperRight = 26;
		this.verticalProgressBar14.CornersApply = (eCornersApply)0;
		this.verticalProgressBar14.CylonInterval = 1;
		this.verticalProgressBar14.CylonMove = 5f;
		this.verticalProgressBar14.FillDirection = (eFillDirection)0;
		val24.CenterPoint = (System.Drawing.PointF)resources.GetObject("cFocalPoints49.CenterPoint");
		val24.FocusScales = (System.Drawing.PointF)resources.GetObject("cFocalPoints49.FocusScales");
		this.verticalProgressBar14.FocalPoints = val24;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar14).Font = new System.Drawing.Font("Times New Roman", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar14).ForeColor = System.Drawing.Color.Blue;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar14).Location = new System.Drawing.Point(50, 100);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar14).Name = "verticalProgressBar14";
		this.verticalProgressBar14.Orientation = (eOrientation)1;
		this.verticalProgressBar14.Shape = (eShape)1;
		this.verticalProgressBar14.ShapeTextFont = new System.Drawing.Font("Arial Black", 30f);
		this.verticalProgressBar14.ShapeTextRotate = (eRotateText)0;
		((System.Windows.Forms.Control)(object)this.verticalProgressBar14).Size = new System.Drawing.Size(323, 344);
		((System.Windows.Forms.Control)(object)this.verticalProgressBar14).TabIndex = 43;
		this.verticalProgressBar14.TextAlignment = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar14.TextAlignmentVert = System.Drawing.StringAlignment.Center;
		this.verticalProgressBar14.TextFormat = "{0} لیتر";
		this.verticalProgressBar14.TextPlacement = (eTextPlacement)0;
		this.verticalProgressBar14.TextRotate = (eRotateText)0;
		this.verticalProgressBar14.TextShow = (eTextShow)4;
		this.verticalProgressBar14.Value = 50;
		this.label43.AutoSize = true;
		this.label43.Location = new System.Drawing.Point(203, 74);
		this.label43.Name = "label43";
		this.label43.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label43.Size = new System.Drawing.Size(66, 14);
		this.label43.TabIndex = 40;
		this.label43.Text = "حجم مخزن:";
		this.lblCapacity6.AutoSize = true;
		this.lblCapacity6.Location = new System.Drawing.Point(154, 74);
		this.lblCapacity6.Name = "lblCapacity6";
		this.lblCapacity6.Size = new System.Drawing.Size(45, 14);
		this.lblCapacity6.TabIndex = 39;
		this.lblCapacity6.Text = "label16";
		this.groupBox25.Controls.Add(this.pictureBox22);
		this.groupBox25.Controls.Add(this.label21);
		this.groupBox25.Controls.Add(this.lblWater6);
		this.groupBox25.Location = new System.Drawing.Point(453, 328);
		this.groupBox25.Name = "groupBox25";
		this.groupBox25.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox25.Size = new System.Drawing.Size(327, 110);
		this.groupBox25.TabIndex = 38;
		this.groupBox25.TabStop = false;
		this.groupBox25.Text = "میزان آب";
		this.pictureBox22.Image = (System.Drawing.Image)resources.GetObject("pictureBox22.Image");
		this.pictureBox22.Location = new System.Drawing.Point(246, 20);
		this.pictureBox22.Name = "pictureBox22";
		this.pictureBox22.Size = new System.Drawing.Size(79, 83);
		this.pictureBox22.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox22.TabIndex = 17;
		this.pictureBox22.TabStop = false;
		this.label21.AutoSize = true;
		this.label21.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.Color.OrangeRed;
		this.label21.Location = new System.Drawing.Point(22, 31);
		this.label21.Name = "label21";
		this.label21.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.label21.Size = new System.Drawing.Size(0, 48);
		this.label21.TabIndex = 16;
		this.lblWater6.AutoSize = true;
		this.lblWater6.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWater6.ForeColor = System.Drawing.Color.OrangeRed;
		this.lblWater6.Location = new System.Drawing.Point(22, 25);
		this.lblWater6.Name = "lblWater6";
		this.lblWater6.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblWater6.Size = new System.Drawing.Size(0, 48);
		this.lblWater6.TabIndex = 29;
		this.groupBox26.Controls.Add(this.pictureBox23);
		this.groupBox26.Controls.Add(this.lblTmp6);
		this.groupBox26.Location = new System.Drawing.Point(453, 213);
		this.groupBox26.Name = "groupBox26";
		this.groupBox26.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox26.Size = new System.Drawing.Size(327, 110);
		this.groupBox26.TabIndex = 37;
		this.groupBox26.TabStop = false;
		this.groupBox26.Text = "درجه حرارت";
		this.pictureBox23.Image = (System.Drawing.Image)resources.GetObject("pictureBox23.Image");
		this.pictureBox23.Location = new System.Drawing.Point(246, 20);
		this.pictureBox23.Name = "pictureBox23";
		this.pictureBox23.Size = new System.Drawing.Size(79, 83);
		this.pictureBox23.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox23.TabIndex = 19;
		this.pictureBox23.TabStop = false;
		this.lblTmp6.AutoSize = true;
		this.lblTmp6.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTmp6.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblTmp6.Location = new System.Drawing.Point(22, 25);
		this.lblTmp6.Name = "lblTmp6";
		this.lblTmp6.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblTmp6.Size = new System.Drawing.Size(0, 48);
		this.lblTmp6.TabIndex = 22;
		this.groupBox27.Controls.Add(this.pictureBox24);
		this.groupBox27.Controls.Add(this.lblVolum6);
		this.groupBox27.Location = new System.Drawing.Point(453, 97);
		this.groupBox27.Name = "groupBox27";
		this.groupBox27.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.groupBox27.Size = new System.Drawing.Size(327, 110);
		this.groupBox27.TabIndex = 36;
		this.groupBox27.TabStop = false;
		this.groupBox27.Text = "موجودی مخزن";
		this.pictureBox24.Image = (System.Drawing.Image)resources.GetObject("pictureBox24.Image");
		this.pictureBox24.Location = new System.Drawing.Point(246, 20);
		this.pictureBox24.Name = "pictureBox24";
		this.pictureBox24.Size = new System.Drawing.Size(79, 83);
		this.pictureBox24.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox24.TabIndex = 5;
		this.pictureBox24.TabStop = false;
		this.lblVolum6.AutoSize = true;
		this.lblVolum6.Font = new System.Drawing.Font("Tahoma", 30f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVolum6.ForeColor = System.Drawing.Color.DarkOrange;
		this.lblVolum6.Location = new System.Drawing.Point(22, 25);
		this.lblVolum6.Name = "lblVolum6";
		this.lblVolum6.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.lblVolum6.Size = new System.Drawing.Size(0, 48);
		this.lblVolum6.TabIndex = 31;
		this.lblError6.AutoSize = true;
		this.lblError6.ForeColor = System.Drawing.Color.Red;
		this.lblError6.Location = new System.Drawing.Point(381, 74);
		this.lblError6.Name = "lblError6";
		this.lblError6.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblError6.Size = new System.Drawing.Size(199, 14);
		this.lblError6.TabIndex = 26;
		this.lblError6.Text = "خطا: عدد وارد شده صحیح نمی باشد.";
		this.lblError6.Visible = false;
		this.label49.AutoSize = true;
		this.label49.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label49.Location = new System.Drawing.Point(473, 40);
		this.label49.Name = "label49";
		this.label49.Size = new System.Drawing.Size(47, 14);
		this.label49.TabIndex = 25;
		this.label49.Text = "روز پیش";
		this.label50.AutoSize = true;
		this.label50.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label50.Location = new System.Drawing.Point(571, 40);
		this.label50.Name = "label50";
		this.label50.Size = new System.Drawing.Size(84, 14);
		this.label50.TabIndex = 24;
		this.label50.Text = "گزارش گیری از ";
		this.textBox5.Location = new System.Drawing.Point(526, 37);
		this.textBox5.Name = "textBox5";
		this.textBox5.Size = new System.Drawing.Size(41, 22);
		this.textBox5.TabIndex = 23;
		this.button9.Location = new System.Drawing.Point(381, 37);
		this.button9.Name = "button9";
		this.button9.Size = new System.Drawing.Size(86, 23);
		this.button9.TabIndex = 21;
		this.button9.Text = "گزارش گیری ";
		this.button9.UseVisualStyleBackColor = true;
		this.button9.Click += new System.EventHandler(this.button9_Click);
		this.button10.Location = new System.Drawing.Point(224, 37);
		this.button10.Name = "button10";
		this.button10.Size = new System.Drawing.Size(114, 23);
		this.button10.TabIndex = 20;
		this.button10.Text = "گزارش گیری روزانه";
		this.button10.UseVisualStyleBackColor = true;
		this.button10.Click += new System.EventHandler(this.button10_Click);
		this.radButconnect.AutoSize = true;
		this.radButconnect.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.radButconnect.Location = new System.Drawing.Point(703, 608);
		this.radButconnect.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.radButconnect.Name = "radButconnect";
		this.radButconnect.Size = new System.Drawing.Size(51, 18);
		this.radButconnect.TabIndex = 9;
		this.radButconnect.Text = "ارتباط";
		this.radButconnect.UseVisualStyleBackColor = true;
		this.radButconnect.CheckedChanged += new System.EventHandler(this.radButconnect_CheckedChanged);
		this.radButdisconnect.AutoSize = true;
		this.radButdisconnect.Checked = true;
		this.radButdisconnect.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.radButdisconnect.Location = new System.Drawing.Point(703, 634);
		this.radButdisconnect.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		this.radButdisconnect.Name = "radButdisconnect";
		this.radButdisconnect.Size = new System.Drawing.Size(75, 18);
		this.radButdisconnect.TabIndex = 10;
		this.radButdisconnect.TabStop = true;
		this.radButdisconnect.Text = "قطع ارتباط";
		this.radButdisconnect.UseVisualStyleBackColor = true;
		this.radButdisconnect.CheckedChanged += new System.EventHandler(this.radButdisconnect_CheckedChanged);
		this.timer1.Interval = 15000;
		this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Tahoma", 40f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.OrangeRed;
		this.label1.Location = new System.Drawing.Point(22, 31);
		this.label1.Name = "label1";
		this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label1.Size = new System.Drawing.Size(0, 65);
		this.label1.TabIndex = 16;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Tahoma", 40f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.Color.DarkOrange;
		this.label4.Location = new System.Drawing.Point(22, 26);
		this.label4.Name = "label4";
		this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label4.Size = new System.Drawing.Size(0, 65);
		this.label4.TabIndex = 4;
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Tahoma", 40f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.Color.DarkOrange;
		this.label5.Location = new System.Drawing.Point(22, 25);
		this.label5.Name = "label5";
		this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label5.Size = new System.Drawing.Size(0, 65);
		this.label5.TabIndex = 18;
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Tahoma", 40f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.ForeColor = System.Drawing.Color.OrangeRed;
		this.label11.Location = new System.Drawing.Point(22, 31);
		this.label11.Name = "label11";
		this.label11.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label11.Size = new System.Drawing.Size(0, 65);
		this.label11.TabIndex = 16;
		this.label12.AutoSize = true;
		this.label12.Font = new System.Drawing.Font("Tahoma", 40f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label12.ForeColor = System.Drawing.Color.OrangeRed;
		this.label12.Location = new System.Drawing.Point(0, 31);
		this.label12.Name = "label12";
		this.label12.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label12.Size = new System.Drawing.Size(167, 65);
		this.label12.TabIndex = 29;
		this.label12.Text = "label1";
		this.label18.AutoSize = true;
		this.label18.Font = new System.Drawing.Font("Tahoma", 40f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label18.ForeColor = System.Drawing.Color.DarkOrange;
		this.label18.Location = new System.Drawing.Point(0, 18);
		this.label18.Name = "label18";
		this.label18.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label18.Size = new System.Drawing.Size(167, 65);
		this.label18.TabIndex = 31;
		this.label18.Text = "label1";
		this.label20.AutoSize = true;
		this.label20.Font = new System.Drawing.Font("Tahoma", 40f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label20.ForeColor = System.Drawing.Color.DarkOrange;
		this.label20.Location = new System.Drawing.Point(0, 27);
		this.label20.Name = "label20";
		this.label20.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label20.Size = new System.Drawing.Size(167, 65);
		this.label20.TabIndex = 22;
		this.label20.Text = "label1";
		this.timer2.Enabled = true;
		this.timer2.Interval = 1000;
		this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
		this.label27.AutoSize = true;
		this.label27.BackColor = System.Drawing.Color.Transparent;
		this.label27.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, 0);
		this.label27.Location = new System.Drawing.Point(10, 5);
		this.label27.Name = "label27";
		this.label27.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label27.Size = new System.Drawing.Size(0, 14);
		this.label27.TabIndex = 12;
		((System.Windows.Forms.AxHost)(object)this.axTiny1).Enabled = true;
		((System.Windows.Forms.Control)(object)this.axTiny1).Location = new System.Drawing.Point(565, 582);
		((System.Windows.Forms.Control)(object)this.axTiny1).Name = "axTiny1";
		((System.Windows.Forms.AxHost)(object)this.axTiny1).OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("axTiny1.OcxState");
		((System.Windows.Forms.Control)(object)this.axTiny1).Size = new System.Drawing.Size(100, 50);
		((System.Windows.Forms.Control)(object)this.axTiny1).TabIndex = 21;
		((System.Windows.Forms.Control)(object)this.axTiny1).Visible = false;
		this.axTiny1.TinyDisconnect += new System.EventHandler(this.axTiny1_TinyDisconnect);
		this.pictureBox4.Image = (System.Drawing.Image)resources.GetObject("pictureBox4.Image");
		this.pictureBox4.Location = new System.Drawing.Point(425, 21);
		this.pictureBox4.Name = "pictureBox4";
		this.pictureBox4.Size = new System.Drawing.Size(79, 83);
		this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox4.TabIndex = 17;
		this.pictureBox4.TabStop = false;
		this.pictureBox5.Image = (System.Drawing.Image)resources.GetObject("pictureBox5.Image");
		this.pictureBox5.Location = new System.Drawing.Point(425, 21);
		this.pictureBox5.Name = "pictureBox5";
		this.pictureBox5.Size = new System.Drawing.Size(79, 83);
		this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox5.TabIndex = 19;
		this.pictureBox5.TabStop = false;
		this.pictureBox6.Image = (System.Drawing.Image)resources.GetObject("pictureBox6.Image");
		this.pictureBox6.Location = new System.Drawing.Point(425, 21);
		this.pictureBox6.Name = "pictureBox6";
		this.pictureBox6.Size = new System.Drawing.Size(79, 83);
		this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox6.TabIndex = 5;
		this.pictureBox6.TabStop = false;
		this.pictureBox19.Image = (System.Drawing.Image)resources.GetObject("pictureBox19.Image");
		this.pictureBox19.Location = new System.Drawing.Point(425, 21);
		this.pictureBox19.Name = "pictureBox19";
		this.pictureBox19.Size = new System.Drawing.Size(79, 83);
		this.pictureBox19.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox19.TabIndex = 17;
		this.pictureBox19.TabStop = false;
		this.pictureBox20.Image = (System.Drawing.Image)resources.GetObject("pictureBox20.Image");
		this.pictureBox20.Location = new System.Drawing.Point(425, 21);
		this.pictureBox20.Name = "pictureBox20";
		this.pictureBox20.Size = new System.Drawing.Size(79, 83);
		this.pictureBox20.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox20.TabIndex = 19;
		this.pictureBox20.TabStop = false;
		this.pictureBox21.Image = (System.Drawing.Image)resources.GetObject("pictureBox21.Image");
		this.pictureBox21.Location = new System.Drawing.Point(425, 21);
		this.pictureBox21.Name = "pictureBox21";
		this.pictureBox21.Size = new System.Drawing.Size(79, 83);
		this.pictureBox21.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox21.TabIndex = 5;
		this.pictureBox21.TabStop = false;
		this.chkbxMode.AutoSize = true;
		this.chkbxMode.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.chkbxMode.Location = new System.Drawing.Point(702, 582);
		this.chkbxMode.Name = "chkbxMode";
		this.chkbxMode.Size = new System.Drawing.Size(52, 18);
		this.chkbxMode.TabIndex = 22;
		this.chkbxMode.Text = "انتظار";
		this.chkbxMode.UseVisualStyleBackColor = true;
		this.skinEngine1.ChangeDataGridColors = false;
		this.skinEngine1.SerialNumber = "";
		this.skinEngine1.SkinFile = null;
		this.skinEngine1.SkinStreamMain = (System.IO.Stream)resources.GetObject("skinEngine1.SkinStreamMain");
		this.button12.Location = new System.Drawing.Point(73, 37);
		this.button12.Name = "button12";
		this.button12.Size = new System.Drawing.Size(99, 23);
		this.button12.TabIndex = 40;
		this.button12.Text = "گزارش بارگیری";
		this.button12.UseVisualStyleBackColor = true;
		this.button12.Click += new System.EventHandler(this.button12_Click);
		this.button13.Location = new System.Drawing.Point(73, 37);
		this.button13.Name = "button13";
		this.button13.Size = new System.Drawing.Size(99, 23);
		this.button13.TabIndex = 42;
		this.button13.Text = "گزارش بارگیری";
		this.button13.UseVisualStyleBackColor = true;
		this.button13.Click += new System.EventHandler(this.button13_Click);
		this.button14.Location = new System.Drawing.Point(73, 37);
		this.button14.Name = "button14";
		this.button14.Size = new System.Drawing.Size(99, 23);
		this.button14.TabIndex = 43;
		this.button14.Text = "گزارش بارگیری";
		this.button14.UseVisualStyleBackColor = true;
		this.button14.Click += new System.EventHandler(this.button14_Click);
		this.button15.Location = new System.Drawing.Point(73, 37);
		this.button15.Name = "button15";
		this.button15.Size = new System.Drawing.Size(99, 23);
		this.button15.TabIndex = 44;
		this.button15.Text = "گزارش بارگیری";
		this.button15.UseVisualStyleBackColor = true;
		this.button15.Click += new System.EventHandler(this.button15_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		base.ClientSize = new System.Drawing.Size(812, 666);
		base.Controls.Add(this.chkbxMode);
		base.Controls.Add((System.Windows.Forms.Control)(object)this.axTiny1);
		base.Controls.Add(this.label27);
		base.Controls.Add(this.radButdisconnect);
		base.Controls.Add(this.radButconnect);
		base.Controls.Add(this.ReportBox);
		base.Controls.Add(this.TabControl);
		base.Controls.Add(this.menuStrip1);
		this.Font = new System.Drawing.Font("MS Reference Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuStrip1;
		base.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
		base.MaximizeBox = false;
		base.Name = "MainFrm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Tank Monitoring";
		base.Load += new System.EventHandler(this.Form1_Load);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
		this.menuStrip1.ResumeLayout(false);
		this.menuStrip1.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.groupBox5.PerformLayout();
		this.groupBox6.ResumeLayout(false);
		this.groupBox6.PerformLayout();
		this.groupBox7.ResumeLayout(false);
		this.groupBox7.PerformLayout();
		this.groupBox8.ResumeLayout(false);
		this.groupBox8.PerformLayout();
		this.groupBox9.ResumeLayout(false);
		this.groupBox9.PerformLayout();
		this.groupBox10.ResumeLayout(false);
		this.groupBox10.PerformLayout();
		this.groupBox11.ResumeLayout(false);
		this.groupBox11.PerformLayout();
		this.groupBox12.ResumeLayout(false);
		this.groupBox12.PerformLayout();
		this.TabControl.ResumeLayout(false);
		this.tabPage1.ResumeLayout(false);
		this.gbx6.ResumeLayout(false);
		this.gbx2.ResumeLayout(false);
		this.gbx2.PerformLayout();
		this.gbx5.ResumeLayout(false);
		this.gbx3.ResumeLayout(false);
		this.gbx4.ResumeLayout(false);
		this.gbx1.ResumeLayout(false);
		this.tabPage2.ResumeLayout(false);
		this.tabPage2.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.tabPage3.ResumeLayout(false);
		this.tabPage3.PerformLayout();
		this.groupBox13.ResumeLayout(false);
		this.groupBox13.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox7).EndInit();
		this.groupBox14.ResumeLayout(false);
		this.groupBox14.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox8).EndInit();
		this.groupBox15.ResumeLayout(false);
		this.groupBox15.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox9).EndInit();
		this.tabPage4.ResumeLayout(false);
		this.tabPage4.PerformLayout();
		this.groupBox16.ResumeLayout(false);
		this.groupBox16.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox10).EndInit();
		this.groupBox17.ResumeLayout(false);
		this.groupBox17.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox11).EndInit();
		this.groupBox18.ResumeLayout(false);
		this.groupBox18.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox12).EndInit();
		this.tabPage10.ResumeLayout(false);
		this.tabPage10.PerformLayout();
		this.groupBox19.ResumeLayout(false);
		this.groupBox19.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox13).EndInit();
		this.groupBox20.ResumeLayout(false);
		this.groupBox20.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox14).EndInit();
		this.groupBox21.ResumeLayout(false);
		this.groupBox21.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox15).EndInit();
		this.tabPage11.ResumeLayout(false);
		this.tabPage11.PerformLayout();
		this.groupBox22.ResumeLayout(false);
		this.groupBox22.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox16).EndInit();
		this.groupBox23.ResumeLayout(false);
		this.groupBox23.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox17).EndInit();
		this.groupBox24.ResumeLayout(false);
		this.groupBox24.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox18).EndInit();
		this.tabPage12.ResumeLayout(false);
		this.tabPage12.PerformLayout();
		this.groupBox25.ResumeLayout(false);
		this.groupBox25.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox22).EndInit();
		this.groupBox26.ResumeLayout(false);
		this.groupBox26.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox23).EndInit();
		this.groupBox27.ResumeLayout(false);
		this.groupBox27.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox24).EndInit();
		((System.ComponentModel.ISupportInitialize)this.axTiny1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox19).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox20).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox21).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
