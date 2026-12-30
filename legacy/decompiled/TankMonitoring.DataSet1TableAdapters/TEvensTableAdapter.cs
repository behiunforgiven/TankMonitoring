using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using TankMonitoring.Properties;

namespace TankMonitoring.DataSet1TableAdapters;

[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[DesignerCategory("code")]
[DataObject(true)]
[ToolboxItem(true)]
[HelpKeyword("vs.data.TableAdapter")]
[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
public class TEvensTableAdapter : Component
{
	private SqlDataAdapter _adapter;

	private SqlConnection _connection;

	private SqlTransaction _transaction;

	private SqlCommand[] _commandCollection;

	private bool _clearBeforeFill;

	[DebuggerNonUserCode]
	protected internal SqlDataAdapter Adapter
	{
		get
		{
			if (_adapter == null)
			{
				InitAdapter();
			}
			return _adapter;
		}
	}

	[DebuggerNonUserCode]
	internal SqlConnection Connection
	{
		get
		{
			if (_connection == null)
			{
				InitConnection();
			}
			return _connection;
		}
		set
		{
			_connection = value;
			if (Adapter.InsertCommand != null)
			{
				Adapter.InsertCommand.Connection = value;
			}
			if (Adapter.DeleteCommand != null)
			{
				Adapter.DeleteCommand.Connection = value;
			}
			if (Adapter.UpdateCommand != null)
			{
				Adapter.UpdateCommand.Connection = value;
			}
			for (int i = 0; i < CommandCollection.Length; i++)
			{
				if (CommandCollection[i] != null)
				{
					CommandCollection[i].Connection = value;
				}
			}
		}
	}

	[DebuggerNonUserCode]
	internal SqlTransaction Transaction
	{
		get
		{
			return _transaction;
		}
		set
		{
			_transaction = value;
			for (int i = 0; i < CommandCollection.Length; i++)
			{
				CommandCollection[i].Transaction = _transaction;
			}
			if (Adapter != null && Adapter.DeleteCommand != null)
			{
				Adapter.DeleteCommand.Transaction = _transaction;
			}
			if (Adapter != null && Adapter.InsertCommand != null)
			{
				Adapter.InsertCommand.Transaction = _transaction;
			}
			if (Adapter != null && Adapter.UpdateCommand != null)
			{
				Adapter.UpdateCommand.Transaction = _transaction;
			}
		}
	}

	[DebuggerNonUserCode]
	protected SqlCommand[] CommandCollection
	{
		get
		{
			if (_commandCollection == null)
			{
				InitCommandCollection();
			}
			return _commandCollection;
		}
	}

	[DebuggerNonUserCode]
	public bool ClearBeforeFill
	{
		get
		{
			return _clearBeforeFill;
		}
		set
		{
			_clearBeforeFill = value;
		}
	}

	[DebuggerNonUserCode]
	public TEvensTableAdapter()
	{
		ClearBeforeFill = true;
	}

	[DebuggerNonUserCode]
	private void InitAdapter()
	{
		_adapter = new SqlDataAdapter();
		DataTableMapping dataTableMapping = new DataTableMapping();
		dataTableMapping.SourceTable = "Table";
		dataTableMapping.DataSetTable = "TEvens";
		dataTableMapping.ColumnMappings.Add("ID", "ID");
		dataTableMapping.ColumnMappings.Add("DateAndTime", "DateAndTime");
		dataTableMapping.ColumnMappings.Add("Volum", "Volum");
		dataTableMapping.ColumnMappings.Add("TankNumber", "TankNumber");
		dataTableMapping.ColumnMappings.Add("Temp", "Temp");
		dataTableMapping.ColumnMappings.Add("Water", "Water");
		_adapter.TableMappings.Add(dataTableMapping);
		_adapter.DeleteCommand = new SqlCommand();
		_adapter.DeleteCommand.Connection = Connection;
		_adapter.DeleteCommand.CommandText = "DELETE FROM [TEvens] WHERE (([ID] = @Original_ID) AND ((@IsNull_DateAndTime = 1 AND [DateAndTime] IS NULL) OR ([DateAndTime] = @Original_DateAndTime)) AND ((@IsNull_Volum = 1 AND [Volum] IS NULL) OR ([Volum] = @Original_Volum)) AND ((@IsNull_TankNumber = 1 AND [TankNumber] IS NULL) OR ([TankNumber] = @Original_TankNumber)) AND ((@IsNull_Temp = 1 AND [Temp] IS NULL) OR ([Temp] = @Original_Temp)) AND ((@IsNull_Water = 1 AND [Water] IS NULL) OR ([Water] = @Original_Water)))";
		_adapter.DeleteCommand.CommandType = CommandType.Text;
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_DateAndTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "DateAndTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_DateAndTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "DateAndTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Volum", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Volum", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Volum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Volum", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_TankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TankNumber", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_TankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TankNumber", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Temp", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Temp", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Temp", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Temp", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Water", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Water", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Water", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Water", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand = new SqlCommand();
		_adapter.InsertCommand.Connection = Connection;
		_adapter.InsertCommand.CommandText = "INSERT INTO [TEvens] ([DateAndTime], [Volum], [TankNumber], [Temp], [Water]) VALUES (@DateAndTime, @Volum, @TankNumber, @Temp, @Water);\r\nSELECT ID, DateAndTime, Volum, TankNumber, Temp, Water FROM TEvens WHERE (ID = SCOPE_IDENTITY())";
		_adapter.InsertCommand.CommandType = CommandType.Text;
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@DateAndTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "DateAndTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@Volum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Volum", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@TankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TankNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@Temp", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Temp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@Water", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Water", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand = new SqlCommand();
		_adapter.UpdateCommand.Connection = Connection;
		_adapter.UpdateCommand.CommandText = "UPDATE [TEvens] SET [DateAndTime] = @DateAndTime, [Volum] = @Volum, [TankNumber] = @TankNumber, [Temp] = @Temp, [Water] = @Water WHERE (([ID] = @Original_ID) AND ((@IsNull_DateAndTime = 1 AND [DateAndTime] IS NULL) OR ([DateAndTime] = @Original_DateAndTime)) AND ((@IsNull_Volum = 1 AND [Volum] IS NULL) OR ([Volum] = @Original_Volum)) AND ((@IsNull_TankNumber = 1 AND [TankNumber] IS NULL) OR ([TankNumber] = @Original_TankNumber)) AND ((@IsNull_Temp = 1 AND [Temp] IS NULL) OR ([Temp] = @Original_Temp)) AND ((@IsNull_Water = 1 AND [Water] IS NULL) OR ([Water] = @Original_Water)));\r\nSELECT ID, DateAndTime, Volum, TankNumber, Temp, Water FROM TEvens WHERE (ID = @ID)";
		_adapter.UpdateCommand.CommandType = CommandType.Text;
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@DateAndTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "DateAndTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Volum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Volum", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@TankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TankNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Temp", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Temp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Water", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Water", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_DateAndTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "DateAndTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_DateAndTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "DateAndTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Volum", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Volum", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Volum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Volum", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_TankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TankNumber", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_TankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TankNumber", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Temp", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Temp", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Temp", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Temp", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Water", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Water", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Water", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Water", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DebuggerNonUserCode]
	private void InitConnection()
	{
		_connection = new SqlConnection();
		_connection.ConnectionString = Settings.Default.DB1ConnectionString1;
	}

	[DebuggerNonUserCode]
	private void InitCommandCollection()
	{
		_commandCollection = new SqlCommand[5];
		_commandCollection[0] = new SqlCommand();
		_commandCollection[0].Connection = Connection;
		_commandCollection[0].CommandText = "SELECT     ID, DateAndTime, Volum, TankNumber, Temp, Water\r\nFROM         TEvens";
		_commandCollection[0].CommandType = CommandType.Text;
		_commandCollection[1] = new SqlCommand();
		_commandCollection[1].Connection = Connection;
		_commandCollection[1].CommandText = "SELECT      DateAndTime\r\nFROM         TEvens\r\nwhere ID=@ID";
		_commandCollection[1].CommandType = CommandType.Text;
		_commandCollection[1].Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2] = new SqlCommand();
		_commandCollection[2].Connection = Connection;
		_commandCollection[2].CommandText = "SELECT     Max(ID)\r\nFROM         TEvens";
		_commandCollection[2].CommandType = CommandType.Text;
		_commandCollection[3] = new SqlCommand();
		_commandCollection[3].Connection = Connection;
		_commandCollection[3].CommandText = "SELECT   Min(ID)\r\nFROM         TEvens";
		_commandCollection[3].CommandType = CommandType.Text;
		_commandCollection[4] = new SqlCommand();
		_commandCollection[4].Connection = Connection;
		_commandCollection[4].CommandText = "INSERT INTO [TEvens] ([DateAndTime], [Volum], [TankNumber], [Temp], [Water]) VALUES (@DateAndTime, @Volum, @TankNumber, @Temp, @Water);\r\nSELECT ID, DateAndTime, Volum, TankNumber, Temp, Water FROM TEvens WHERE (ID = SCOPE_IDENTITY())";
		_commandCollection[4].CommandType = CommandType.Text;
		_commandCollection[4].Parameters.Add(new SqlParameter("@DateAndTime", SqlDbType.DateTime, 8, ParameterDirection.Input, 0, 0, "DateAndTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[4].Parameters.Add(new SqlParameter("@Volum", SqlDbType.Float, 8, ParameterDirection.Input, 0, 0, "Volum", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[4].Parameters.Add(new SqlParameter("@TankNumber", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "TankNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[4].Parameters.Add(new SqlParameter("@Temp", SqlDbType.Float, 8, ParameterDirection.Input, 0, 0, "Temp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[4].Parameters.Add(new SqlParameter("@Water", SqlDbType.Float, 8, ParameterDirection.Input, 0, 0, "Water", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	public virtual int Fill(DataSet1.TEvensDataTable dataTable)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return Adapter.Fill(dataTable);
	}

	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual DataSet1.TEvensDataTable GetData()
	{
		Adapter.SelectCommand = CommandCollection[0];
		DataSet1.TEvensDataTable tEvensDataTable = new DataSet1.TEvensDataTable();
		Adapter.Fill(tEvensDataTable);
		return tEvensDataTable;
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(DataSet1.TEvensDataTable dataTable)
	{
		return Adapter.Update(dataTable);
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(DataSet1 dataSet)
	{
		return Adapter.Update(dataSet, "TEvens");
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Update(DataRow dataRow)
	{
		return Adapter.Update(new DataRow[1] { dataRow });
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Update(DataRow[] dataRows)
	{
		return Adapter.Update(dataRows);
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Delete, true)]
	public virtual int Delete(int Original_ID, DateTime? Original_DateAndTime, double? Original_Volum, int? Original_TankNumber, double? Original_Temp, double? Original_Water)
	{
		Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
		if (Original_DateAndTime.HasValue)
		{
			Adapter.DeleteCommand.Parameters[1].Value = 0;
			Adapter.DeleteCommand.Parameters[2].Value = Original_DateAndTime.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[1].Value = 1;
			Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Original_Volum.HasValue)
		{
			Adapter.DeleteCommand.Parameters[3].Value = 0;
			Adapter.DeleteCommand.Parameters[4].Value = Original_Volum.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[3].Value = 1;
			Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
		}
		if (Original_TankNumber.HasValue)
		{
			Adapter.DeleteCommand.Parameters[5].Value = 0;
			Adapter.DeleteCommand.Parameters[6].Value = Original_TankNumber.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[5].Value = 1;
			Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
		}
		if (Original_Temp.HasValue)
		{
			Adapter.DeleteCommand.Parameters[7].Value = 0;
			Adapter.DeleteCommand.Parameters[8].Value = Original_Temp.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[7].Value = 1;
			Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
		}
		if (Original_Water.HasValue)
		{
			Adapter.DeleteCommand.Parameters[9].Value = 0;
			Adapter.DeleteCommand.Parameters[10].Value = Original_Water.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[9].Value = 1;
			Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
		}
		ConnectionState state = Adapter.DeleteCommand.Connection.State;
		if ((Adapter.DeleteCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			Adapter.DeleteCommand.Connection.Open();
		}
		try
		{
			return Adapter.DeleteCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				Adapter.DeleteCommand.Connection.Close();
			}
		}
	}

	[DataObjectMethod(DataObjectMethodType.Insert, true)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Insert(DateTime? DateAndTime, double? Volum, int? TankNumber, double? Temp, double? Water)
	{
		if (DateAndTime.HasValue)
		{
			Adapter.InsertCommand.Parameters[0].Value = DateAndTime.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
		}
		if (Volum.HasValue)
		{
			Adapter.InsertCommand.Parameters[1].Value = Volum.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
		}
		if (TankNumber.HasValue)
		{
			Adapter.InsertCommand.Parameters[2].Value = TankNumber.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Temp.HasValue)
		{
			Adapter.InsertCommand.Parameters[3].Value = Temp.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Water.HasValue)
		{
			Adapter.InsertCommand.Parameters[4].Value = Water.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
		}
		ConnectionState state = Adapter.InsertCommand.Connection.State;
		if ((Adapter.InsertCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			Adapter.InsertCommand.Connection.Open();
		}
		try
		{
			return Adapter.InsertCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				Adapter.InsertCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Update, true)]
	public virtual int Update(DateTime? DateAndTime, double? Volum, int? TankNumber, double? Temp, double? Water, int Original_ID, DateTime? Original_DateAndTime, double? Original_Volum, int? Original_TankNumber, double? Original_Temp, double? Original_Water, int ID)
	{
		if (DateAndTime.HasValue)
		{
			Adapter.UpdateCommand.Parameters[0].Value = DateAndTime.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
		}
		if (Volum.HasValue)
		{
			Adapter.UpdateCommand.Parameters[1].Value = Volum.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
		}
		if (TankNumber.HasValue)
		{
			Adapter.UpdateCommand.Parameters[2].Value = TankNumber.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Temp.HasValue)
		{
			Adapter.UpdateCommand.Parameters[3].Value = Temp.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Water.HasValue)
		{
			Adapter.UpdateCommand.Parameters[4].Value = Water.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
		}
		Adapter.UpdateCommand.Parameters[5].Value = Original_ID;
		if (Original_DateAndTime.HasValue)
		{
			Adapter.UpdateCommand.Parameters[6].Value = 0;
			Adapter.UpdateCommand.Parameters[7].Value = Original_DateAndTime.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[6].Value = 1;
			Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
		}
		if (Original_Volum.HasValue)
		{
			Adapter.UpdateCommand.Parameters[8].Value = 0;
			Adapter.UpdateCommand.Parameters[9].Value = Original_Volum.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[8].Value = 1;
			Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
		}
		if (Original_TankNumber.HasValue)
		{
			Adapter.UpdateCommand.Parameters[10].Value = 0;
			Adapter.UpdateCommand.Parameters[11].Value = Original_TankNumber.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[10].Value = 1;
			Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
		}
		if (Original_Temp.HasValue)
		{
			Adapter.UpdateCommand.Parameters[12].Value = 0;
			Adapter.UpdateCommand.Parameters[13].Value = Original_Temp.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[12].Value = 1;
			Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
		}
		if (Original_Water.HasValue)
		{
			Adapter.UpdateCommand.Parameters[14].Value = 0;
			Adapter.UpdateCommand.Parameters[15].Value = Original_Water.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[14].Value = 1;
			Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
		}
		Adapter.UpdateCommand.Parameters[16].Value = ID;
		ConnectionState state = Adapter.UpdateCommand.Connection.State;
		if ((Adapter.UpdateCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			Adapter.UpdateCommand.Connection.Open();
		}
		try
		{
			return Adapter.UpdateCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				Adapter.UpdateCommand.Connection.Close();
			}
		}
	}

	[DataObjectMethod(DataObjectMethodType.Update, true)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(DateTime? DateAndTime, double? Volum, int? TankNumber, double? Temp, double? Water, int Original_ID, DateTime? Original_DateAndTime, double? Original_Volum, int? Original_TankNumber, double? Original_Temp, double? Original_Water)
	{
		return Update(DateAndTime, Volum, TankNumber, Temp, Water, Original_ID, Original_DateAndTime, Original_Volum, Original_TankNumber, Original_Temp, Original_Water, Original_ID);
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual DateTime? GetDate(int ID)
	{
		SqlCommand sqlCommand = CommandCollection[1];
		sqlCommand.Parameters[0].Value = ID;
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		object obj;
		try
		{
			obj = sqlCommand.ExecuteScalar();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
		if (obj == null || obj.GetType() == typeof(DBNull))
		{
			return null;
		}
		return (DateTime)obj;
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int? GetMaxID()
	{
		SqlCommand sqlCommand = CommandCollection[2];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		object obj;
		try
		{
			obj = sqlCommand.ExecuteScalar();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
		if (obj == null || obj.GetType() == typeof(DBNull))
		{
			return null;
		}
		return (int)obj;
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int? GetMinID()
	{
		SqlCommand sqlCommand = CommandCollection[3];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		object obj;
		try
		{
			obj = sqlCommand.ExecuteScalar();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
		if (obj == null || obj.GetType() == typeof(DBNull))
		{
			return null;
		}
		return (int)obj;
	}

	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Insert, false)]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int InsertQuery(DateTime? DateAndTime, double? Volum, int? TankNumber, double? Temp, double? Water)
	{
		SqlCommand sqlCommand = CommandCollection[4];
		if (DateAndTime.HasValue)
		{
			sqlCommand.Parameters[0].Value = DateAndTime.Value;
		}
		else
		{
			sqlCommand.Parameters[0].Value = DBNull.Value;
		}
		if (Volum.HasValue)
		{
			sqlCommand.Parameters[1].Value = Volum.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (TankNumber.HasValue)
		{
			sqlCommand.Parameters[2].Value = TankNumber.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Temp.HasValue)
		{
			sqlCommand.Parameters[3].Value = Temp.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Water.HasValue)
		{
			sqlCommand.Parameters[4].Value = Water.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}
}
