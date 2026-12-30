using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using TankMonitoring.Properties;

namespace TankMonitoring;

public class ReportNowFrm : Form
{
	private IContainer components = null;

	private DataGridView dataGridView1;

	private BindingSource bindingSource1;

	private Button btnPrint;

	private Label lblDate;

	private Label label2;

	private DataGridViewTextBoxColumn C1;

	private Label lblTime;

	private Label lblDay;

	private DataTable tbl = new DataTable();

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TankMonitoring.ReportNowFrm));
		this.dataGridView1 = new System.Windows.Forms.DataGridView();
		this.C1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.lblDate = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.lblTime = new System.Windows.Forms.Label();
		this.lblDay = new System.Windows.Forms.Label();
		this.btnPrint = new System.Windows.Forms.Button();
		this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
		((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.bindingSource1).BeginInit();
		base.SuspendLayout();
		this.dataGridView1.AllowUserToAddRows = false;
		this.dataGridView1.AllowUserToDeleteRows = false;
		this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView1.Columns.AddRange(this.C1);
		this.dataGridView1.Location = new System.Drawing.Point(25, 108);
		this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dataGridView1.Name = "dataGridView1";
		this.dataGridView1.ReadOnly = true;
		this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.dataGridView1.Size = new System.Drawing.Size(700, 244);
		this.dataGridView1.TabIndex = 0;
		this.C1.HeaderText = "تاریخ";
		this.C1.Name = "C1";
		this.C1.ReadOnly = true;
		this.lblDate.AutoSize = true;
		this.lblDate.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		this.lblDate.Location = new System.Drawing.Point(425, 26);
		this.lblDate.Name = "lblDate";
		this.lblDate.Size = new System.Drawing.Size(38, 14);
		this.lblDate.TabIndex = 2;
		this.lblDate.Text = "label1";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		this.label2.Location = new System.Drawing.Point(616, 27);
		this.label2.Name = "label2";
		this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.label2.Size = new System.Drawing.Size(111, 14);
		this.label2.TabIndex = 3;
		this.label2.Text = "گزارش کل مخازن در:";
		this.lblTime.AutoSize = true;
		this.lblTime.Location = new System.Drawing.Point(298, 26);
		this.lblTime.Name = "lblTime";
		this.lblTime.Size = new System.Drawing.Size(42, 16);
		this.lblTime.TabIndex = 4;
		this.lblTime.Text = "label1";
		this.lblDay.AutoSize = true;
		this.lblDay.Location = new System.Drawing.Point(530, 25);
		this.lblDay.Name = "lblDay";
		this.lblDay.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.lblDay.Size = new System.Drawing.Size(42, 16);
		this.lblDay.TabIndex = 5;
		this.lblDay.Text = "label1";
		this.btnPrint.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 178);
		this.btnPrint.Image = TankMonitoring.Properties.Resources.print;
		this.btnPrint.Location = new System.Drawing.Point(76, 14);
		this.btnPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnPrint.Name = "btnPrint";
		this.btnPrint.Size = new System.Drawing.Size(140, 64);
		this.btnPrint.TabIndex = 1;
		this.btnPrint.UseVisualStyleBackColor = true;
		this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(749, 364);
		base.Controls.Add(this.dataGridView1);
		base.Controls.Add(this.lblTime);
		base.Controls.Add(this.lblDay);
		base.Controls.Add(this.lblDate);
		base.Controls.Add(this.btnPrint);
		base.Controls.Add(this.label2);
		this.Font = new System.Drawing.Font("Tahoma", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "ReportNowFrm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Print";
		base.Load += new System.EventHandler(this.ReportNowFrm_Load);
		((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.bindingSource1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public ReportNowFrm()
	{
		InitializeComponent();
	}

	private void ReportNowFrm_Load(object sender, EventArgs e)
	{
		PersianCalendar persianCalendar = new PersianCalendar();
		DateTime now = DateTime.Now;
		switch (persianCalendar.GetDayOfWeek(now).ToString())
		{
		case "Friday":
			lblDay.Text = "جمعه";
			break;
		case "Saturday":
			lblDay.Text = "شنبه";
			break;
		case "Sunday":
			lblDay.Text = "یکشنبه";
			break;
		case "Monday":
			lblDay.Text = "دوشنبه";
			break;
		case "Tuesday":
			lblDay.Text = "سه شنبه";
			break;
		case "Wednesday":
			lblDay.Text = "چهارشنبه";
			break;
		case "Thursday":
			lblDay.Text = "پنج شنبه";
			break;
		}
		lblDate.Text = persianCalendar.GetYear(now) + "/ " + persianCalendar.GetMonth(now) + "/ " + persianCalendar.GetDayOfMonth(now);
		lblTime.Text = DateTime.Now.ToLongTimeString();
		SqlConnection selectConnection = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=|DataDirectory|\\DB1.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT     TEvens.ID, TEvens.DateAndTime, TEvens.Volum, TEvens.TankNumber, TEvens.Temp, TEvens.Water FROM TEvens INNER JOIN (SELECT DISTINCT TankNumber AS TnkNo, MAX(ID) AS Expr1  FROM  TEvens AS TEvens_1  WHERE     (DateAndTime = '" + DateTime.Today.ToShortDateString() + "')  GROUP BY TankNumber) AS q1 ON TEvens.ID = q1.Expr1", selectConnection);
		DataTable dataTable = new DataTable();
		sqlDataAdapter.Fill(dataTable);
		bindingSource1.DataSource = dataTable;
		dataGridView1.DataSource = bindingSource1;
		dataGridView1.Columns["Volum"].HeaderText = "موجودی مخزن";
		dataGridView1.Columns["Volum"].Width = 120;
		dataGridView1.Columns["TankNumber"].HeaderText = "شماره تانک";
		dataGridView1.Columns["Temp"].HeaderText = "درجه حرارت";
		dataGridView1.Columns["Water"].HeaderText = "میزان آب -میلی لیتر";
		dataGridView1.Columns["Water"].Width = 140;
		for (int i = 0; i <= dataGridView1.RowCount - 1; i++)
		{
			DateTime time = Convert.ToDateTime(dataGridView1.Rows[i].Cells["DateAndTime"].Value);
			dataGridView1.Rows[i].Cells["C1"].Value = persianCalendar.GetYear(time) + "/" + persianCalendar.GetMonth(time) + "/" + persianCalendar.GetDayOfMonth(time);
		}
		dataGridView1.Columns.Remove("DateAndTime");
		dataGridView1.Columns.Remove("ID");
		dataGridView1.ClearSelection();
		DataGridViewCell cellTemplate = new DataGridViewTextBoxCell();
		DataGridViewColumn dataGridViewColumn = new DataGridViewColumn(cellTemplate);
		dataGridViewColumn.Name = "Farenheit";
		dataGridViewColumn.HeaderText = "درجه حرارت فارنهایت";
		dataGridViewColumn.Width = 130;
		dataGridView1.Columns.Add(dataGridViewColumn);
		for (int i = 0; i <= dataGridView1.RowCount - 1; i++)
		{
			string s = dataGridView1.Rows[i].Cells["Temp"].Value.ToString();
			float.TryParse(s, out var result);
			dataGridView1.Rows[0].Cells["Farenheit"].Selected = false;
			result = result * 9f / 5f + 32f;
			dataGridView1.Rows[i].Cells["Farenheit"].Value = result.ToString();
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		ReportDocument val = new ReportDocument();
		val.Load(Environment.CurrentDirectory + "\\MyReport.rpt");
		try
		{
			for (int i = 0; i < dataGridView1.ColumnCount; i++)
			{
				tbl.Columns.Remove(dataGridView1.Columns[i].Name);
			}
			tbl.Clear();
		}
		catch (Exception)
		{
		}
		for (int i = 0; i < dataGridView1.ColumnCount; i++)
		{
			tbl.Columns.Add(dataGridView1.Columns[i].Name);
		}
		object[] array = new object[dataGridView1.ColumnCount];
		foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
		{
			array = new object[dataGridView1.ColumnCount];
			for (int i = 0; i < dataGridView1.ColumnCount; i++)
			{
				array[i] = item.Cells[i].Value;
			}
			tbl.Rows.Add(array);
		}
		((TextObject)val.ReportDefinition.ReportObjects["Text7"]).Text = lblDate.Text;
		val.SetDataSource(tbl);
		CrystalFrm crystalFrm = new CrystalFrm();
		crystalFrm.crystalReportViewer1.ReportSource = val;
		((Control)(object)crystalFrm.crystalReportViewer1).Show();
		crystalFrm.ShowDialog();
	}
}
