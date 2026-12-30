using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using TankMonitoring.Properties;

namespace TankMonitoring;

public class DeliveryFrm : Form
{
	private int TankNumber = 0;

	private string sBuffer;

	private Delivery_Class dc = new Delivery_Class();

	private IContainer components = null;

	private SerialPort serialPort1;

	private Label lblInfo;

	private DataGridView dataGridView1;

	private Button btnPrint;

	private DataGridViewTextBoxColumn dStartTime;

	private DataGridViewTextBoxColumn dEndTime;

	private DataGridViewTextBoxColumn dStartVol;

	private DataGridViewTextBoxColumn dEndVol;

	private DataGridViewTextBoxColumn dStartTcVol;

	private DataGridViewTextBoxColumn dEndTcVol;

	private DataGridViewTextBoxColumn dStartWater;

	private DataGridViewTextBoxColumn dEndWater;

	private DataGridViewTextBoxColumn dStartTemp;

	private DataGridViewTextBoxColumn dEndTemp;

	private DataGridViewTextBoxColumn dStartHeight;

	private DataGridViewTextBoxColumn dEndHeight;

	private DataGridViewTextBoxColumn dDriverName;

	private DataGridViewTextBoxColumn dTruckNo;

	private DataGridViewTextBoxColumn dTruckVol;

	private DataGridViewTextBoxColumn dTotalDelivery;

	private DataGridViewButtonColumn Save;

	private DataGridViewTextBoxColumn dID;

	private Label label1;

	private TextBox txtDays;

	private Label label2;

	public DeliveryFrm(int TankNo)
	{
		TankNumber = TankNo;
		InitializeComponent();
	}

	private void DeliveryFrm_Load(object sender, EventArgs e)
	{
		serialPort1.PortName = MainFrm.serialPort1.PortName;
		serialPort1.BaudRate = MainFrm.serialPort1.BaudRate;
		serialPort1.DataBits = MainFrm.serialPort1.DataBits;
		serialPort1.Parity = MainFrm.serialPort1.Parity;
		serialPort1.StopBits = MainFrm.serialPort1.StopBits;
		serialPort1.Handshake = MainFrm.serialPort1.Handshake;
		serialPort1.PortName = MainFrm.serialPort1.PortName;
		serialPort1.Open();
		serialPort1.Write(new byte[1] { 1 }, 0, 1);
		serialPort1.Write("i2020" + TankNumber);
	}

	private void DeliveryFrm_FormClosed(object sender, FormClosedEventArgs e)
	{
		MainFrm mainFrm = new MainFrm();
		Hide();
		mainFrm.Show();
	}

	private float convertion_stringtofloat(string eghitbyte)
	{
		char[] array = eghitbyte.ToCharArray();
		int value = int.Parse(eghitbyte, NumberStyles.AllowHexSpecifier);
		byte[] bytes = BitConverter.GetBytes(value);
		float num = BitConverter.ToSingle(bytes, 0);
		return (float)Math.Round(num, 3);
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
			if (!(text == "3"))
			{
				continue;
			}
			try
			{
				sBuffer = sBuffer.Substring(1);
				string text2 = sBuffer.Substring(19, 2);
				int.TryParse(text2, out var result);
				string[] array3 = new string[result];
				int num2 = 21;
				DataTable delivery = dc.GetDelivery(TankNumber);
				for (int j = 0; j < result; j++)
				{
					array3[j] = sBuffer.Substring(num2, 102);
					num2 += 102;
					string s = array3[j].Substring(0, 2);
					string s2 = array3[j].Substring(2, 2);
					string s3 = array3[j].Substring(4, 2);
					string s4 = array3[j].Substring(6, 2);
					string s5 = array3[j].Substring(8, 2);
					string s6 = array3[j].Substring(10, 2);
					string s7 = array3[j].Substring(12, 2);
					string s8 = array3[j].Substring(14, 2);
					string s9 = array3[j].Substring(16, 2);
					string s10 = array3[j].Substring(18, 2);
					int.TryParse(s, out var result2);
					int.TryParse(s2, out var result3);
					int.TryParse(s3, out var result4);
					int.TryParse(s4, out var result5);
					int.TryParse(s5, out var result6);
					int.TryParse(s6, out var result7);
					int.TryParse(s7, out var result8);
					int.TryParse(s8, out var result9);
					int.TryParse(s9, out var result10);
					int.TryParse(s10, out var result11);
					PersianCalendar persianCalendar = new PersianCalendar();
					DateTime dateTime = new DateTime(2000 + result2, result3, result4, result5, result6, 0);
					DateTime dateTime2 = new DateTime(2000 + result7, result8, result9, result10, result11, 0);
					string startTime = persianCalendar.GetYear(dateTime) + "/" + persianCalendar.GetMonth(dateTime) + "/" + persianCalendar.GetDayOfMonth(dateTime) + " " + persianCalendar.GetHour(dateTime) + ":" + persianCalendar.GetMinute(dateTime);
					string endTime = persianCalendar.GetYear(dateTime2) + "/" + persianCalendar.GetMonth(dateTime2) + "/" + persianCalendar.GetDayOfMonth(dateTime2) + " " + persianCalendar.GetHour(dateTime2) + ":" + persianCalendar.GetMinute(dateTime2);
					string eghitbyte = array3[j].Substring(22, 8);
					float num3 = convertion_stringtofloat(eghitbyte);
					eghitbyte = num3.ToString();
					string eghitbyte2 = array3[j].Substring(30, 8);
					eghitbyte2 = convertion_stringtofloat(eghitbyte2).ToString();
					string eghitbyte3 = array3[j].Substring(38, 8);
					eghitbyte3 = convertion_stringtofloat(eghitbyte3).ToString();
					string eghitbyte4 = array3[j].Substring(46, 8);
					eghitbyte4 = convertion_stringtofloat(eghitbyte4).ToString();
					string eghitbyte5 = array3[j].Substring(54, 8);
					float num4 = convertion_stringtofloat(eghitbyte5);
					eghitbyte5 = num4.ToString();
					string eghitbyte6 = array3[j].Substring(62, 8);
					eghitbyte6 = convertion_stringtofloat(eghitbyte6).ToString();
					string eghitbyte7 = array3[j].Substring(70, 8);
					eghitbyte7 = convertion_stringtofloat(eghitbyte7).ToString();
					string eghitbyte8 = array3[j].Substring(78, 8);
					eghitbyte8 = convertion_stringtofloat(eghitbyte8).ToString();
					string eghitbyte9 = array3[j].Substring(86, 8);
					eghitbyte9 = convertion_stringtofloat(eghitbyte9).ToString();
					string eghitbyte10 = array3[j].Substring(94, 8);
					eghitbyte10 = convertion_stringtofloat(eghitbyte10).ToString();
					string totalDelivery = (num4 - num3).ToString();
					if (dc.checkDelivery(startTime, endTime, TankNumber) == 0)
					{
						dc.insertDelivery(eghitbyte, eghitbyte2, eghitbyte3, eghitbyte4, eghitbyte5, eghitbyte6, eghitbyte7, eghitbyte8, eghitbyte9, eghitbyte10, TankNumber, string.Empty, string.Empty, string.Empty, startTime, endTime, totalDelivery, dateTime, dateTime2);
					}
				}
				lblInfo.Text = "تانک شماره " + TankNumber + " دارای " + text2 + " گزارش بارگیری می باشد.";
				dataGridView1.AutoGenerateColumns = false;
				DataTable delivery2 = dc.GetDelivery(TankNumber);
				dataGridView1.DataSource = delivery2;
				btnPrint.Enabled = true;
			}
			catch (Exception)
			{
				lblInfo.Text = "داده دریافتی با مشکل مواجه شده است.";
			}
			sBuffer = string.Empty;
		}
	}

	private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == dataGridView1.Columns.Count - 2)
		{
			dc.updateUserInfo(dataGridView1.Rows[e.RowIndex].Cells["dDriverName"].Value.ToString(), dataGridView1.Rows[e.RowIndex].Cells["dTruckNo"].Value.ToString(), dataGridView1.Rows[e.RowIndex].Cells["dTruckVol"].Value.ToString(), int.Parse(dataGridView1.Rows[e.RowIndex].Cells["dID"].Value.ToString()));
			MessageBox.Show("داده ها در جدول ذخیره شد");
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ReportDocument val = new ReportDocument();
		val.Load(Environment.CurrentDirectory + "\\DeliveryReport.rpt");
		int.TryParse(txtDays.Text, out var result);
		DateTime date = ((result != 0) ? DateTime.Now.AddDays(-result) : DateTime.Now);
		DataTable deliveryByDateFilter = dc.GetDeliveryByDateFilter(date, TankNumber);
		val.SetDataSource(deliveryByDateFilter);
		CrystalFrm crystalFrm = new CrystalFrm();
		crystalFrm.crystalReportViewer1.ReportSource = val;
		((Control)(object)crystalFrm.crystalReportViewer1).Show();
		crystalFrm.ShowDialog();
	}

	private void txtDays_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
		{
			e.Handled = true;
		}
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TankMonitoring.DeliveryFrm));
		this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
		this.lblInfo = new System.Windows.Forms.Label();
		this.dataGridView1 = new System.Windows.Forms.DataGridView();
		this.dStartTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dEndTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dStartVol = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dEndVol = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dStartTcVol = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dEndTcVol = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dStartWater = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dEndWater = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dStartTemp = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dEndTemp = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dStartHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dEndHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dTruckNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dTruckVol = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dTotalDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Save = new System.Windows.Forms.DataGridViewButtonColumn();
		this.dID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btnPrint = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		this.txtDays = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
		base.SuspendLayout();
		this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
		this.lblInfo.AutoSize = true;
		this.lblInfo.BackColor = System.Drawing.Color.Transparent;
		this.lblInfo.Font = new System.Drawing.Font("Tahoma", 14f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		this.lblInfo.Location = new System.Drawing.Point(418, 25);
		this.lblInfo.Name = "lblInfo";
		this.lblInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblInfo.Size = new System.Drawing.Size(133, 17);
		this.lblInfo.TabIndex = 0;
		this.lblInfo.Text = "در حال دریافت داده ...";
		this.dataGridView1.AllowUserToAddRows = false;
		this.dataGridView1.AllowUserToDeleteRows = false;
		this.dataGridView1.AllowUserToResizeColumns = false;
		this.dataGridView1.AllowUserToResizeRows = false;
		this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView1.Columns.AddRange(this.dStartTime, this.dEndTime, this.dStartVol, this.dEndVol, this.dStartTcVol, this.dEndTcVol, this.dStartWater, this.dEndWater, this.dStartTemp, this.dEndTemp, this.dStartHeight, this.dEndHeight, this.dDriverName, this.dTruckNo, this.dTruckVol, this.dTotalDelivery, this.Save, this.dID);
		this.dataGridView1.Location = new System.Drawing.Point(12, 62);
		this.dataGridView1.Name = "dataGridView1";
		this.dataGridView1.Size = new System.Drawing.Size(760, 412);
		this.dataGridView1.TabIndex = 1;
		this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
		this.dStartTime.DataPropertyName = "dStartTime";
		this.dStartTime.FillWeight = 120f;
		this.dStartTime.HeaderText = "زمان شروع";
		this.dStartTime.Name = "dStartTime";
		this.dStartTime.ReadOnly = true;
		this.dStartTime.Width = 120;
		this.dEndTime.DataPropertyName = "dEndTime";
		this.dEndTime.FillWeight = 120f;
		this.dEndTime.HeaderText = "زمان پایان";
		this.dEndTime.Name = "dEndTime";
		this.dEndTime.ReadOnly = true;
		this.dEndTime.Width = 120;
		this.dStartVol.DataPropertyName = "dStartVol";
		this.dStartVol.HeaderText = "مقدار اولیه";
		this.dStartVol.Name = "dStartVol";
		this.dStartVol.ReadOnly = true;
		this.dEndVol.DataPropertyName = "dEndVol";
		this.dEndVol.HeaderText = "مقدار پایانی";
		this.dEndVol.Name = "dEndVol";
		this.dEndVol.ReadOnly = true;
		this.dStartTcVol.DataPropertyName = "dStartTcVol";
		this.dStartTcVol.HeaderText = "مقدار تصحیح شده اولیه";
		this.dStartTcVol.Name = "dStartTcVol";
		this.dStartTcVol.ReadOnly = true;
		this.dEndTcVol.DataPropertyName = "dEndTcVol";
		this.dEndTcVol.HeaderText = "مقدار تصحیح شده پایانی";
		this.dEndTcVol.Name = "dEndTcVol";
		this.dEndTcVol.ReadOnly = true;
		this.dStartWater.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		this.dStartWater.DataPropertyName = "dStartWater";
		this.dStartWater.FillWeight = 150f;
		this.dStartWater.HeaderText = "میزان آب اولیه";
		this.dStartWater.Name = "dStartWater";
		this.dStartWater.ReadOnly = true;
		this.dStartWater.Width = 73;
		this.dEndWater.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		this.dEndWater.DataPropertyName = "dEndWater";
		this.dEndWater.FillWeight = 150f;
		this.dEndWater.HeaderText = "میزان آب پایانی";
		this.dEndWater.Name = "dEndWater";
		this.dEndWater.ReadOnly = true;
		this.dEndWater.Width = 99;
		this.dStartTemp.DataPropertyName = "dStartTemp";
		this.dStartTemp.HeaderText = "C دمای اولیه";
		this.dStartTemp.Name = "dStartTemp";
		this.dStartTemp.ReadOnly = true;
		this.dEndTemp.DataPropertyName = "dEndTemp";
		this.dEndTemp.HeaderText = "C دمای پایانی";
		this.dEndTemp.Name = "dEndTemp";
		this.dEndTemp.ReadOnly = true;
		this.dStartHeight.DataPropertyName = "dStartHeight";
		this.dStartHeight.HeaderText = "ارتفاع اولیه";
		this.dStartHeight.Name = "dStartHeight";
		this.dStartHeight.ReadOnly = true;
		this.dEndHeight.DataPropertyName = "dEndHeight";
		this.dEndHeight.HeaderText = "ارتفاع پایانی";
		this.dEndHeight.Name = "dEndHeight";
		this.dEndHeight.ReadOnly = true;
		this.dDriverName.DataPropertyName = "dDriverName";
		this.dDriverName.HeaderText = "نام راننده";
		this.dDriverName.Name = "dDriverName";
		this.dTruckNo.DataPropertyName = "dTruckNo";
		this.dTruckNo.HeaderText = "شماره ماشین";
		this.dTruckNo.Name = "dTruckNo";
		this.dTruckVol.DataPropertyName = "dTruckVol";
		this.dTruckVol.HeaderText = "بار اعلام شده توسط راننده";
		this.dTruckVol.Name = "dTruckVol";
		this.dTotalDelivery.DataPropertyName = "dTotalDelivery";
		this.dTotalDelivery.HeaderText = "بارگیری محاسبه شده";
		this.dTotalDelivery.Name = "dTotalDelivery";
		this.dTotalDelivery.ReadOnly = true;
		this.Save.HeaderText = "ذخیره";
		this.Save.Name = "Save";
		this.Save.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Save.Text = "ذخیره";
		this.Save.UseColumnTextForButtonValue = true;
		this.dID.DataPropertyName = "dID";
		this.dID.HeaderText = "dID";
		this.dID.Name = "dID";
		this.dID.Visible = false;
		this.btnPrint.Enabled = false;
		this.btnPrint.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		this.btnPrint.Image = TankMonitoring.Properties.Resources.print;
		this.btnPrint.Location = new System.Drawing.Point(322, 485);
		this.btnPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnPrint.Name = "btnPrint";
		this.btnPrint.Size = new System.Drawing.Size(140, 64);
		this.btnPrint.TabIndex = 2;
		this.btnPrint.UseVisualStyleBackColor = true;
		this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
		this.label1.AutoSize = true;
		this.label1.BackColor = System.Drawing.Color.Transparent;
		this.label1.Location = new System.Drawing.Point(659, 510);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(95, 14);
		this.label1.TabIndex = 3;
		this.label1.Text = "گزارش بارگیری از ";
		this.txtDays.Location = new System.Drawing.Point(624, 507);
		this.txtDays.Name = "txtDays";
		this.txtDays.Size = new System.Drawing.Size(31, 22);
		this.txtDays.TabIndex = 4;
		this.txtDays.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDays_KeyPress);
		this.label2.AutoSize = true;
		this.label2.BackColor = System.Drawing.Color.Transparent;
		this.label2.Location = new System.Drawing.Point(577, 510);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(47, 14);
		this.label2.TabIndex = 5;
		this.label2.Text = "روز پیش";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 14f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = TankMonitoring.Properties.Resources.background;
		base.ClientSize = new System.Drawing.Size(784, 562);
		base.Controls.Add(this.txtDays);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.btnPrint);
		base.Controls.Add(this.dataGridView1);
		base.Controls.Add(this.lblInfo);
		this.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "DeliveryFrm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		base.Load += new System.EventHandler(this.DeliveryFrm_Load);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DeliveryFrm_FormClosed);
		((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
