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

[DesignerCategory("code")]
[DataObject(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[HelpKeyword("vs.data.TableAdapter")]
[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
[ToolboxItem(true)]
public class TDeliveryTableAdapter : Component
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
	public TDeliveryTableAdapter()
	{
		ClearBeforeFill = true;
	}

	[DebuggerNonUserCode]
	private void InitAdapter()
	{
		_adapter = new SqlDataAdapter();
		DataTableMapping dataTableMapping = new DataTableMapping();
		dataTableMapping.SourceTable = "Table";
		dataTableMapping.DataSetTable = "TDelivery";
		dataTableMapping.ColumnMappings.Add("dID", "dID");
		dataTableMapping.ColumnMappings.Add("dStartVol", "dStartVol");
		dataTableMapping.ColumnMappings.Add("dStartTcVol", "dStartTcVol");
		dataTableMapping.ColumnMappings.Add("dStartWater", "dStartWater");
		dataTableMapping.ColumnMappings.Add("dStartTemp", "dStartTemp");
		dataTableMapping.ColumnMappings.Add("dEndVol", "dEndVol");
		dataTableMapping.ColumnMappings.Add("dEndTcVol", "dEndTcVol");
		dataTableMapping.ColumnMappings.Add("dEndWater", "dEndWater");
		dataTableMapping.ColumnMappings.Add("dEndTemp", "dEndTemp");
		dataTableMapping.ColumnMappings.Add("dStartHeight", "dStartHeight");
		dataTableMapping.ColumnMappings.Add("dEndHeight", "dEndHeight");
		dataTableMapping.ColumnMappings.Add("dTankNo", "dTankNo");
		dataTableMapping.ColumnMappings.Add("dDriverName", "dDriverName");
		dataTableMapping.ColumnMappings.Add("dTruckNo", "dTruckNo");
		dataTableMapping.ColumnMappings.Add("dTruckVol", "dTruckVol");
		dataTableMapping.ColumnMappings.Add("dStartTime", "dStartTime");
		dataTableMapping.ColumnMappings.Add("dEndTime", "dEndTime");
		dataTableMapping.ColumnMappings.Add("dTotalDelivery", "dTotalDelivery");
		dataTableMapping.ColumnMappings.Add("dStartDateTime", "dStartDateTime");
		dataTableMapping.ColumnMappings.Add("dEndDateTime", "dEndDateTime");
		_adapter.TableMappings.Add(dataTableMapping);
		_adapter.DeleteCommand = new SqlCommand();
		_adapter.DeleteCommand.Connection = Connection;
		_adapter.DeleteCommand.CommandText = "DELETE FROM [TDelivery] WHERE (([dID] = @Original_dID) AND ((@IsNull_dStartVol = 1 AND [dStartVol] IS NULL) OR ([dStartVol] = @Original_dStartVol)) AND ((@IsNull_dStartTcVol = 1 AND [dStartTcVol] IS NULL) OR ([dStartTcVol] = @Original_dStartTcVol)) AND ((@IsNull_dStartWater = 1 AND [dStartWater] IS NULL) OR ([dStartWater] = @Original_dStartWater)) AND ((@IsNull_dStartTemp = 1 AND [dStartTemp] IS NULL) OR ([dStartTemp] = @Original_dStartTemp)) AND ((@IsNull_dEndVol = 1 AND [dEndVol] IS NULL) OR ([dEndVol] = @Original_dEndVol)) AND ((@IsNull_dEndTcVol = 1 AND [dEndTcVol] IS NULL) OR ([dEndTcVol] = @Original_dEndTcVol)) AND ((@IsNull_dEndWater = 1 AND [dEndWater] IS NULL) OR ([dEndWater] = @Original_dEndWater)) AND ((@IsNull_dEndTemp = 1 AND [dEndTemp] IS NULL) OR ([dEndTemp] = @Original_dEndTemp)) AND ((@IsNull_dStartHeight = 1 AND [dStartHeight] IS NULL) OR ([dStartHeight] = @Original_dStartHeight)) AND ((@IsNull_dEndHeight = 1 AND [dEndHeight] IS NULL) OR ([dEndHeight] = @Original_dEndHeight)) AND ((@IsNull_dTankNo = 1 AND [dTankNo] IS NULL) OR ([dTankNo] = @Original_dTankNo)) AND ((@IsNull_dDriverName = 1 AND [dDriverName] IS NULL) OR ([dDriverName] = @Original_dDriverName)) AND ((@IsNull_dTruckNo = 1 AND [dTruckNo] IS NULL) OR ([dTruckNo] = @Original_dTruckNo)) AND ((@IsNull_dTruckVol = 1 AND [dTruckVol] IS NULL) OR ([dTruckVol] = @Original_dTruckVol)) AND ((@IsNull_dStartTime = 1 AND [dStartTime] IS NULL) OR ([dStartTime] = @Original_dStartTime)) AND ((@IsNull_dEndTime = 1 AND [dEndTime] IS NULL) OR ([dEndTime] = @Original_dEndTime)) AND ((@IsNull_dTotalDelivery = 1 AND [dTotalDelivery] IS NULL) OR ([dTotalDelivery] = @Original_dTotalDelivery)) AND ((@IsNull_dStartDateTime = 1 AND [dStartDateTime] IS NULL) OR ([dStartDateTime] = @Original_dStartDateTime)) AND ((@IsNull_dEndDateTime = 1 AND [dEndDateTime] IS NULL) OR ([dEndDateTime] = @Original_dEndDateTime)))";
		_adapter.DeleteCommand.CommandType = CommandType.Text;
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dStartVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dStartVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dStartTcVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartTcVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dStartTcVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTcVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dStartWater", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartWater", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dStartWater", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartWater", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dStartTemp", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartTemp", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dStartTemp", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTemp", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dEndVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dEndVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dEndTcVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndTcVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dEndTcVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTcVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dEndWater", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndWater", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dEndWater", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndWater", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dEndTemp", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndTemp", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dEndTemp", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTemp", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dStartHeight", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartHeight", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dStartHeight", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartHeight", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dEndHeight", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndHeight", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dEndHeight", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndHeight", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dTankNo", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dTankNo", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dDriverName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dDriverName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dTruckNo", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dTruckNo", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dTruckVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dTruckVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dStartTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dStartTime", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dEndTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dEndTime", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dTotalDelivery", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTotalDelivery", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dTotalDelivery", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTotalDelivery", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dStartDateTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dStartDateTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_dEndDateTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndDateTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_dEndDateTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "dEndDateTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand = new SqlCommand();
		_adapter.InsertCommand.Connection = Connection;
		_adapter.InsertCommand.CommandText = "INSERT INTO [TDelivery] ([dStartVol], [dStartTcVol], [dStartWater], [dStartTemp], [dEndVol], [dEndTcVol], [dEndWater], [dEndTemp], [dStartHeight], [dEndHeight], [dTankNo], [dDriverName], [dTruckNo], [dTruckVol], [dStartTime], [dEndTime], [dTotalDelivery], [dStartDateTime], [dEndDateTime]) VALUES (@dStartVol, @dStartTcVol, @dStartWater, @dStartTemp, @dEndVol, @dEndTcVol, @dEndWater, @dEndTemp, @dStartHeight, @dEndHeight, @dTankNo, @dDriverName, @dTruckNo, @dTruckVol, @dStartTime, @dEndTime, @dTotalDelivery, @dStartDateTime, @dEndDateTime);\r\nSELECT dID, dStartVol, dStartTcVol, dStartWater, dStartTemp, dEndVol, dEndTcVol, dEndWater, dEndTemp, dStartHeight, dEndHeight, dTankNo, dDriverName, dTruckNo, dTruckVol, dStartTime, dEndTime, dTotalDelivery, dStartDateTime, dEndDateTime FROM TDelivery WHERE (dID = SCOPE_IDENTITY())";
		_adapter.InsertCommand.CommandType = CommandType.Text;
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dStartVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dStartTcVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTcVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dStartWater", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartWater", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dStartTemp", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTemp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dEndVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dEndTcVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTcVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dEndWater", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndWater", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dEndTemp", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTemp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dStartHeight", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartHeight", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dEndHeight", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndHeight", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dTankNo", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dDriverName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dTruckNo", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dTruckVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dStartTime", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dEndTime", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dTotalDelivery", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTotalDelivery", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dStartDateTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@dEndDateTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "dEndDateTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand = new SqlCommand();
		_adapter.UpdateCommand.Connection = Connection;
		_adapter.UpdateCommand.CommandText = "UPDATE [TDelivery] SET [dStartVol] = @dStartVol, [dStartTcVol] = @dStartTcVol, [dStartWater] = @dStartWater, [dStartTemp] = @dStartTemp, [dEndVol] = @dEndVol, [dEndTcVol] = @dEndTcVol, [dEndWater] = @dEndWater, [dEndTemp] = @dEndTemp, [dStartHeight] = @dStartHeight, [dEndHeight] = @dEndHeight, [dTankNo] = @dTankNo, [dDriverName] = @dDriverName, [dTruckNo] = @dTruckNo, [dTruckVol] = @dTruckVol, [dStartTime] = @dStartTime, [dEndTime] = @dEndTime, [dTotalDelivery] = @dTotalDelivery, [dStartDateTime] = @dStartDateTime, [dEndDateTime] = @dEndDateTime WHERE (([dID] = @Original_dID) AND ((@IsNull_dStartVol = 1 AND [dStartVol] IS NULL) OR ([dStartVol] = @Original_dStartVol)) AND ((@IsNull_dStartTcVol = 1 AND [dStartTcVol] IS NULL) OR ([dStartTcVol] = @Original_dStartTcVol)) AND ((@IsNull_dStartWater = 1 AND [dStartWater] IS NULL) OR ([dStartWater] = @Original_dStartWater)) AND ((@IsNull_dStartTemp = 1 AND [dStartTemp] IS NULL) OR ([dStartTemp] = @Original_dStartTemp)) AND ((@IsNull_dEndVol = 1 AND [dEndVol] IS NULL) OR ([dEndVol] = @Original_dEndVol)) AND ((@IsNull_dEndTcVol = 1 AND [dEndTcVol] IS NULL) OR ([dEndTcVol] = @Original_dEndTcVol)) AND ((@IsNull_dEndWater = 1 AND [dEndWater] IS NULL) OR ([dEndWater] = @Original_dEndWater)) AND ((@IsNull_dEndTemp = 1 AND [dEndTemp] IS NULL) OR ([dEndTemp] = @Original_dEndTemp)) AND ((@IsNull_dStartHeight = 1 AND [dStartHeight] IS NULL) OR ([dStartHeight] = @Original_dStartHeight)) AND ((@IsNull_dEndHeight = 1 AND [dEndHeight] IS NULL) OR ([dEndHeight] = @Original_dEndHeight)) AND ((@IsNull_dTankNo = 1 AND [dTankNo] IS NULL) OR ([dTankNo] = @Original_dTankNo)) AND ((@IsNull_dDriverName = 1 AND [dDriverName] IS NULL) OR ([dDriverName] = @Original_dDriverName)) AND ((@IsNull_dTruckNo = 1 AND [dTruckNo] IS NULL) OR ([dTruckNo] = @Original_dTruckNo)) AND ((@IsNull_dTruckVol = 1 AND [dTruckVol] IS NULL) OR ([dTruckVol] = @Original_dTruckVol)) AND ((@IsNull_dStartTime = 1 AND [dStartTime] IS NULL) OR ([dStartTime] = @Original_dStartTime)) AND ((@IsNull_dEndTime = 1 AND [dEndTime] IS NULL) OR ([dEndTime] = @Original_dEndTime)) AND ((@IsNull_dTotalDelivery = 1 AND [dTotalDelivery] IS NULL) OR ([dTotalDelivery] = @Original_dTotalDelivery)) AND ((@IsNull_dStartDateTime = 1 AND [dStartDateTime] IS NULL) OR ([dStartDateTime] = @Original_dStartDateTime)) AND ((@IsNull_dEndDateTime = 1 AND [dEndDateTime] IS NULL) OR ([dEndDateTime] = @Original_dEndDateTime)));\r\nSELECT dID, dStartVol, dStartTcVol, dStartWater, dStartTemp, dEndVol, dEndTcVol, dEndWater, dEndTemp, dStartHeight, dEndHeight, dTankNo, dDriverName, dTruckNo, dTruckVol, dStartTime, dEndTime, dTotalDelivery, dStartDateTime, dEndDateTime FROM TDelivery WHERE (dID = @dID)";
		_adapter.UpdateCommand.CommandType = CommandType.Text;
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dStartVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dStartTcVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTcVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dStartWater", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartWater", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dStartTemp", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTemp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dEndVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dEndTcVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTcVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dEndWater", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndWater", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dEndTemp", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTemp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dStartHeight", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartHeight", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dEndHeight", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndHeight", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dTankNo", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dDriverName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dTruckNo", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dTruckVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dStartTime", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dEndTime", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dTotalDelivery", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTotalDelivery", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dStartDateTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dEndDateTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "dEndDateTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dStartVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dStartVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dStartTcVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartTcVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dStartTcVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTcVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dStartWater", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartWater", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dStartWater", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartWater", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dStartTemp", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartTemp", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dStartTemp", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTemp", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dEndVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dEndVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dEndTcVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndTcVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dEndTcVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTcVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dEndWater", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndWater", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dEndWater", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndWater", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dEndTemp", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndTemp", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dEndTemp", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTemp", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dStartHeight", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartHeight", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dStartHeight", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartHeight", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dEndHeight", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndHeight", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dEndHeight", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndHeight", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dTankNo", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dTankNo", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dDriverName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dDriverName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dTruckNo", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dTruckNo", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dTruckVol", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dTruckVol", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dStartTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dStartTime", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dEndTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dEndTime", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dTotalDelivery", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dTotalDelivery", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dTotalDelivery", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "dTotalDelivery", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dStartDateTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dStartDateTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_dEndDateTime", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "dEndDateTime", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_dEndDateTime", SqlDbType.DateTime, 0, ParameterDirection.Input, 0, 0, "dEndDateTime", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@dID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dID", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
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
		_commandCollection = new SqlCommand[8];
		_commandCollection[0] = new SqlCommand();
		_commandCollection[0].Connection = Connection;
		_commandCollection[0].CommandText = "SELECT        dID, dStartVol, dStartTcVol, dStartWater, dStartTemp, dEndVol, dEndTcVol, dEndWater, dEndTemp, dStartHeight, dEndHeight, dTankNo, dDriverName, dTruckNo, \r\n                         dTruckVol, dStartTime, dEndTime, dTotalDelivery, dStartDateTime, dEndDateTime\r\nFROM            TDelivery";
		_commandCollection[0].CommandType = CommandType.Text;
		_commandCollection[1] = new SqlCommand();
		_commandCollection[1].Connection = Connection;
		_commandCollection[1].CommandText = "DELETE FROM [TDelivery] WHERE ([dID] = @dID)";
		_commandCollection[1].CommandType = CommandType.Text;
		_commandCollection[1].Parameters.Add(new SqlParameter("@dID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2] = new SqlCommand();
		_commandCollection[2].Connection = Connection;
		_commandCollection[2].CommandText = "SELECT        dID, dStartVol, dStartTcVol, dStartWater, dStartTemp, dEndVol, dEndTcVol, dEndWater, dEndTemp, dStartHeight, dEndHeight, dTankNo, dDriverName, dTruckNo, \r\n                         dTruckVol, dStartTime, dEndTime, dTotalDelivery\r\nFROM            TDelivery\r\nwhere dTankNo = @dTankNo and dStartDateTime between @StartTime and @Today";
		_commandCollection[2].CommandType = CommandType.Text;
		_commandCollection[2].Parameters.Add(new SqlParameter("@dTankNo", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@StartTime", SqlDbType.DateTime, 8, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@Today", SqlDbType.DateTime, 8, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[3] = new SqlCommand();
		_commandCollection[3].Connection = Connection;
		_commandCollection[3].CommandText = "SELECT        count(*)\r\nFROM            TDelivery\r\nwhere dStartTime = @dStartTime and dEndTime = @dEndTime and dTankNo = @dTankNo";
		_commandCollection[3].CommandType = CommandType.Text;
		_commandCollection[3].Parameters.Add(new SqlParameter("@dStartTime", SqlDbType.NVarChar, 15, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[3].Parameters.Add(new SqlParameter("@dEndTime", SqlDbType.NVarChar, 15, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[3].Parameters.Add(new SqlParameter("@dTankNo", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[4] = new SqlCommand();
		_commandCollection[4].Connection = Connection;
		_commandCollection[4].CommandText = "SELECT dDriverName, dEndDateTime, dEndHeight, dEndTcVol, dEndTemp, dEndTime, dEndVol, dEndWater, dID, dStartDateTime, dStartHeight, dStartTcVol, dStartTemp, dStartTime, dStartVol, dStartWater, dTankNo, dTotalDelivery, dTruckNo, dTruckVol FROM TDelivery WHERE (dTankNo = @dTankNo)";
		_commandCollection[4].CommandType = CommandType.Text;
		_commandCollection[4].Parameters.Add(new SqlParameter("@dTankNo", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5] = new SqlCommand();
		_commandCollection[5].Connection = Connection;
		_commandCollection[5].CommandText = "INSERT INTO TDelivery\r\n                         (dStartVol, dStartTcVol, dStartWater, dStartTemp, dEndVol, dEndTcVol, dEndWater, dEndTemp, dStartHeight, dEndHeight, dTankNo, dDriverName, dTruckNo, \r\n                         dTruckVol, dStartTime, dEndTime, dTotalDelivery, dStartDateTime, dEndDateTime)\r\nVALUES        (@dStartVol,@dStartTcVol,@dStartWater,@dStartTemp,@dEndVol,@dEndTcVol,@dEndWater,@dEndTemp,@dStartHeight,@dEndHeight,@dTankNo,@dDriverName,@dTruckNo,@dTruckVol,@dStartTime,@dEndTime,@dTotalDelivery,@dStartDateTime,@dEndDateTime)";
		_commandCollection[5].CommandType = CommandType.Text;
		_commandCollection[5].Parameters.Add(new SqlParameter("@dStartVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dStartTcVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartTcVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dStartWater", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartWater", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dStartTemp", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartTemp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dEndVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dEndTcVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndTcVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dEndWater", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndWater", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dEndTemp", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndTemp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dStartHeight", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartHeight", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dEndHeight", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndHeight", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dTankNo", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dDriverName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dTruckNo", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dTruckVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dStartTime", SqlDbType.NVarChar, 15, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dEndTime", SqlDbType.NVarChar, 15, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dTotalDelivery", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dTotalDelivery", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dStartDateTime", SqlDbType.DateTime, 8, ParameterDirection.Input, 0, 0, "dStartDateTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5].Parameters.Add(new SqlParameter("@dEndDateTime", SqlDbType.DateTime, 8, ParameterDirection.Input, 0, 0, "dEndDateTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6] = new SqlCommand();
		_commandCollection[6].Connection = Connection;
		_commandCollection[6].CommandText = "UPDATE       TDelivery\r\nSET                dStartVol = @dStartVol, dStartTcVol = @dStartTcVol, dStartWater = @dStartWater, dStartTemp = @dStartTemp, dEndVol = @dEndVol, dEndTcVol = @dEndTcVol, \r\n                         dEndWater = @dEndWater, dEndTemp = @dEndTemp, dStartHeight = @dStartHeight, dEndHeight = @dEndHeight, dTankNo = @dTankNo, \r\n                         dDriverName = @dDriverName, dTruckNo = @dTruckNo, dTruckVol = @dTruckVol, dStartTime =@dStartTime , dEndTime =@dEndTime \r\nWHERE        (dID = @dID)";
		_commandCollection[6].CommandType = CommandType.Text;
		_commandCollection[6].Parameters.Add(new SqlParameter("@dStartVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dStartTcVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartTcVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dStartWater", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartWater", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dStartTemp", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartTemp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dEndVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dEndTcVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndTcVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dEndWater", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndWater", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dEndTemp", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndTemp", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dStartHeight", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dStartHeight", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dEndHeight", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dEndHeight", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dTankNo", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dTankNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dDriverName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dTruckNo", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dTruckVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dStartTime", SqlDbType.NVarChar, 15, ParameterDirection.Input, 0, 0, "dStartTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dEndTime", SqlDbType.NVarChar, 15, ParameterDirection.Input, 0, 0, "dEndTime", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6].Parameters.Add(new SqlParameter("@dID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[7] = new SqlCommand();
		_commandCollection[7].Connection = Connection;
		_commandCollection[7].CommandText = "UPDATE       TDelivery\r\nSET                dDriverName = @dDriverName, dTruckNo = @dTruckNo, dTruckVol = @dTruckVol\r\nWHERE        (dID = @dID)";
		_commandCollection[7].CommandType = CommandType.Text;
		_commandCollection[7].Parameters.Add(new SqlParameter("@dDriverName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dDriverName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[7].Parameters.Add(new SqlParameter("@dTruckNo", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dTruckNo", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[7].Parameters.Add(new SqlParameter("@dTruckVol", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "dTruckVol", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[7].Parameters.Add(new SqlParameter("@dID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "dID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Fill(DataSet1.TDeliveryDataTable dataTable)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return Adapter.Fill(dataTable);
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	public virtual DataSet1.TDeliveryDataTable GetData()
	{
		Adapter.SelectCommand = CommandCollection[0];
		DataSet1.TDeliveryDataTable tDeliveryDataTable = new DataSet1.TDeliveryDataTable();
		Adapter.Fill(tDeliveryDataTable);
		return tDeliveryDataTable;
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Select, false)]
	public virtual DataSet1.TDeliveryDataTable GetDataByDateFilter(int? dTankNo, DateTime? StartTime, DateTime? Today)
	{
		Adapter.SelectCommand = CommandCollection[2];
		if (dTankNo.HasValue)
		{
			Adapter.SelectCommand.Parameters[0].Value = dTankNo.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[0].Value = DBNull.Value;
		}
		if (StartTime.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = StartTime.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Today.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = Today.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		DataSet1.TDeliveryDataTable tDeliveryDataTable = new DataSet1.TDeliveryDataTable();
		Adapter.Fill(tDeliveryDataTable);
		return tDeliveryDataTable;
	}

	[DataObjectMethod(DataObjectMethodType.Select, false)]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual DataSet1.TDeliveryDataTable GetDeliveryById(int? dTankNo)
	{
		Adapter.SelectCommand = CommandCollection[4];
		if (dTankNo.HasValue)
		{
			Adapter.SelectCommand.Parameters[0].Value = dTankNo.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[0].Value = DBNull.Value;
		}
		DataSet1.TDeliveryDataTable tDeliveryDataTable = new DataSet1.TDeliveryDataTable();
		Adapter.Fill(tDeliveryDataTable);
		return tDeliveryDataTable;
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(DataSet1.TDeliveryDataTable dataTable)
	{
		return Adapter.Update(dataTable);
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Update(DataSet1 dataSet)
	{
		return Adapter.Update(dataSet, "TDelivery");
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(DataRow dataRow)
	{
		return Adapter.Update(new DataRow[1] { dataRow });
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(DataRow[] dataRows)
	{
		return Adapter.Update(dataRows);
	}

	[DataObjectMethod(DataObjectMethodType.Delete, true)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Delete(int Original_dID, string Original_dStartVol, string Original_dStartTcVol, string Original_dStartWater, string Original_dStartTemp, string Original_dEndVol, string Original_dEndTcVol, string Original_dEndWater, string Original_dEndTemp, string Original_dStartHeight, string Original_dEndHeight, int? Original_dTankNo, string Original_dDriverName, string Original_dTruckNo, string Original_dTruckVol, string Original_dStartTime, string Original_dEndTime, string Original_dTotalDelivery, DateTime? Original_dStartDateTime, DateTime? Original_dEndDateTime)
	{
		Adapter.DeleteCommand.Parameters[0].Value = Original_dID;
		if (Original_dStartVol == null)
		{
			Adapter.DeleteCommand.Parameters[1].Value = 1;
			Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[1].Value = 0;
			Adapter.DeleteCommand.Parameters[2].Value = Original_dStartVol;
		}
		if (Original_dStartTcVol == null)
		{
			Adapter.DeleteCommand.Parameters[3].Value = 1;
			Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[3].Value = 0;
			Adapter.DeleteCommand.Parameters[4].Value = Original_dStartTcVol;
		}
		if (Original_dStartWater == null)
		{
			Adapter.DeleteCommand.Parameters[5].Value = 1;
			Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[5].Value = 0;
			Adapter.DeleteCommand.Parameters[6].Value = Original_dStartWater;
		}
		if (Original_dStartTemp == null)
		{
			Adapter.DeleteCommand.Parameters[7].Value = 1;
			Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[7].Value = 0;
			Adapter.DeleteCommand.Parameters[8].Value = Original_dStartTemp;
		}
		if (Original_dEndVol == null)
		{
			Adapter.DeleteCommand.Parameters[9].Value = 1;
			Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[9].Value = 0;
			Adapter.DeleteCommand.Parameters[10].Value = Original_dEndVol;
		}
		if (Original_dEndTcVol == null)
		{
			Adapter.DeleteCommand.Parameters[11].Value = 1;
			Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[11].Value = 0;
			Adapter.DeleteCommand.Parameters[12].Value = Original_dEndTcVol;
		}
		if (Original_dEndWater == null)
		{
			Adapter.DeleteCommand.Parameters[13].Value = 1;
			Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[13].Value = 0;
			Adapter.DeleteCommand.Parameters[14].Value = Original_dEndWater;
		}
		if (Original_dEndTemp == null)
		{
			Adapter.DeleteCommand.Parameters[15].Value = 1;
			Adapter.DeleteCommand.Parameters[16].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[15].Value = 0;
			Adapter.DeleteCommand.Parameters[16].Value = Original_dEndTemp;
		}
		if (Original_dStartHeight == null)
		{
			Adapter.DeleteCommand.Parameters[17].Value = 1;
			Adapter.DeleteCommand.Parameters[18].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[17].Value = 0;
			Adapter.DeleteCommand.Parameters[18].Value = Original_dStartHeight;
		}
		if (Original_dEndHeight == null)
		{
			Adapter.DeleteCommand.Parameters[19].Value = 1;
			Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[19].Value = 0;
			Adapter.DeleteCommand.Parameters[20].Value = Original_dEndHeight;
		}
		if (Original_dTankNo.HasValue)
		{
			Adapter.DeleteCommand.Parameters[21].Value = 0;
			Adapter.DeleteCommand.Parameters[22].Value = Original_dTankNo.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[21].Value = 1;
			Adapter.DeleteCommand.Parameters[22].Value = DBNull.Value;
		}
		if (Original_dDriverName == null)
		{
			Adapter.DeleteCommand.Parameters[23].Value = 1;
			Adapter.DeleteCommand.Parameters[24].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[23].Value = 0;
			Adapter.DeleteCommand.Parameters[24].Value = Original_dDriverName;
		}
		if (Original_dTruckNo == null)
		{
			Adapter.DeleteCommand.Parameters[25].Value = 1;
			Adapter.DeleteCommand.Parameters[26].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[25].Value = 0;
			Adapter.DeleteCommand.Parameters[26].Value = Original_dTruckNo;
		}
		if (Original_dTruckVol == null)
		{
			Adapter.DeleteCommand.Parameters[27].Value = 1;
			Adapter.DeleteCommand.Parameters[28].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[27].Value = 0;
			Adapter.DeleteCommand.Parameters[28].Value = Original_dTruckVol;
		}
		if (Original_dStartTime == null)
		{
			Adapter.DeleteCommand.Parameters[29].Value = 1;
			Adapter.DeleteCommand.Parameters[30].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[29].Value = 0;
			Adapter.DeleteCommand.Parameters[30].Value = Original_dStartTime;
		}
		if (Original_dEndTime == null)
		{
			Adapter.DeleteCommand.Parameters[31].Value = 1;
			Adapter.DeleteCommand.Parameters[32].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[31].Value = 0;
			Adapter.DeleteCommand.Parameters[32].Value = Original_dEndTime;
		}
		if (Original_dTotalDelivery == null)
		{
			Adapter.DeleteCommand.Parameters[33].Value = 1;
			Adapter.DeleteCommand.Parameters[34].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[33].Value = 0;
			Adapter.DeleteCommand.Parameters[34].Value = Original_dTotalDelivery;
		}
		if (Original_dStartDateTime.HasValue)
		{
			Adapter.DeleteCommand.Parameters[35].Value = 0;
			Adapter.DeleteCommand.Parameters[36].Value = Original_dStartDateTime.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[35].Value = 1;
			Adapter.DeleteCommand.Parameters[36].Value = DBNull.Value;
		}
		if (Original_dEndDateTime.HasValue)
		{
			Adapter.DeleteCommand.Parameters[37].Value = 0;
			Adapter.DeleteCommand.Parameters[38].Value = Original_dEndDateTime.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[37].Value = 1;
			Adapter.DeleteCommand.Parameters[38].Value = DBNull.Value;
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

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Insert, true)]
	public virtual int Insert(string dStartVol, string dStartTcVol, string dStartWater, string dStartTemp, string dEndVol, string dEndTcVol, string dEndWater, string dEndTemp, string dStartHeight, string dEndHeight, int? dTankNo, string dDriverName, string dTruckNo, string dTruckVol, string dStartTime, string dEndTime, string dTotalDelivery, DateTime? dStartDateTime, DateTime? dEndDateTime)
	{
		if (dStartVol == null)
		{
			Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[0].Value = dStartVol;
		}
		if (dStartTcVol == null)
		{
			Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[1].Value = dStartTcVol;
		}
		if (dStartWater == null)
		{
			Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[2].Value = dStartWater;
		}
		if (dStartTemp == null)
		{
			Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[3].Value = dStartTemp;
		}
		if (dEndVol == null)
		{
			Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[4].Value = dEndVol;
		}
		if (dEndTcVol == null)
		{
			Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[5].Value = dEndTcVol;
		}
		if (dEndWater == null)
		{
			Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[6].Value = dEndWater;
		}
		if (dEndTemp == null)
		{
			Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[7].Value = dEndTemp;
		}
		if (dStartHeight == null)
		{
			Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[8].Value = dStartHeight;
		}
		if (dEndHeight == null)
		{
			Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[9].Value = dEndHeight;
		}
		if (dTankNo.HasValue)
		{
			Adapter.InsertCommand.Parameters[10].Value = dTankNo.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
		}
		if (dDriverName == null)
		{
			Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[11].Value = dDriverName;
		}
		if (dTruckNo == null)
		{
			Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[12].Value = dTruckNo;
		}
		if (dTruckVol == null)
		{
			Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[13].Value = dTruckVol;
		}
		if (dStartTime == null)
		{
			Adapter.InsertCommand.Parameters[14].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[14].Value = dStartTime;
		}
		if (dEndTime == null)
		{
			Adapter.InsertCommand.Parameters[15].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[15].Value = dEndTime;
		}
		if (dTotalDelivery == null)
		{
			Adapter.InsertCommand.Parameters[16].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[16].Value = dTotalDelivery;
		}
		if (dStartDateTime.HasValue)
		{
			Adapter.InsertCommand.Parameters[17].Value = dStartDateTime.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[17].Value = DBNull.Value;
		}
		if (dEndDateTime.HasValue)
		{
			Adapter.InsertCommand.Parameters[18].Value = dEndDateTime.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[18].Value = DBNull.Value;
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

	[DataObjectMethod(DataObjectMethodType.Update, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Update(string dStartVol, string dStartTcVol, string dStartWater, string dStartTemp, string dEndVol, string dEndTcVol, string dEndWater, string dEndTemp, string dStartHeight, string dEndHeight, int? dTankNo, string dDriverName, string dTruckNo, string dTruckVol, string dStartTime, string dEndTime, string dTotalDelivery, DateTime? dStartDateTime, DateTime? dEndDateTime, int Original_dID, string Original_dStartVol, string Original_dStartTcVol, string Original_dStartWater, string Original_dStartTemp, string Original_dEndVol, string Original_dEndTcVol, string Original_dEndWater, string Original_dEndTemp, string Original_dStartHeight, string Original_dEndHeight, int? Original_dTankNo, string Original_dDriverName, string Original_dTruckNo, string Original_dTruckVol, string Original_dStartTime, string Original_dEndTime, string Original_dTotalDelivery, DateTime? Original_dStartDateTime, DateTime? Original_dEndDateTime, int dID)
	{
		if (dStartVol == null)
		{
			Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[0].Value = dStartVol;
		}
		if (dStartTcVol == null)
		{
			Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[1].Value = dStartTcVol;
		}
		if (dStartWater == null)
		{
			Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[2].Value = dStartWater;
		}
		if (dStartTemp == null)
		{
			Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[3].Value = dStartTemp;
		}
		if (dEndVol == null)
		{
			Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[4].Value = dEndVol;
		}
		if (dEndTcVol == null)
		{
			Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[5].Value = dEndTcVol;
		}
		if (dEndWater == null)
		{
			Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[6].Value = dEndWater;
		}
		if (dEndTemp == null)
		{
			Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[7].Value = dEndTemp;
		}
		if (dStartHeight == null)
		{
			Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[8].Value = dStartHeight;
		}
		if (dEndHeight == null)
		{
			Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[9].Value = dEndHeight;
		}
		if (dTankNo.HasValue)
		{
			Adapter.UpdateCommand.Parameters[10].Value = dTankNo.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
		}
		if (dDriverName == null)
		{
			Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[11].Value = dDriverName;
		}
		if (dTruckNo == null)
		{
			Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[12].Value = dTruckNo;
		}
		if (dTruckVol == null)
		{
			Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[13].Value = dTruckVol;
		}
		if (dStartTime == null)
		{
			Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[14].Value = dStartTime;
		}
		if (dEndTime == null)
		{
			Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[15].Value = dEndTime;
		}
		if (dTotalDelivery == null)
		{
			Adapter.UpdateCommand.Parameters[16].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[16].Value = dTotalDelivery;
		}
		if (dStartDateTime.HasValue)
		{
			Adapter.UpdateCommand.Parameters[17].Value = dStartDateTime.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[17].Value = DBNull.Value;
		}
		if (dEndDateTime.HasValue)
		{
			Adapter.UpdateCommand.Parameters[18].Value = dEndDateTime.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[18].Value = DBNull.Value;
		}
		Adapter.UpdateCommand.Parameters[19].Value = Original_dID;
		if (Original_dStartVol == null)
		{
			Adapter.UpdateCommand.Parameters[20].Value = 1;
			Adapter.UpdateCommand.Parameters[21].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[20].Value = 0;
			Adapter.UpdateCommand.Parameters[21].Value = Original_dStartVol;
		}
		if (Original_dStartTcVol == null)
		{
			Adapter.UpdateCommand.Parameters[22].Value = 1;
			Adapter.UpdateCommand.Parameters[23].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[22].Value = 0;
			Adapter.UpdateCommand.Parameters[23].Value = Original_dStartTcVol;
		}
		if (Original_dStartWater == null)
		{
			Adapter.UpdateCommand.Parameters[24].Value = 1;
			Adapter.UpdateCommand.Parameters[25].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[24].Value = 0;
			Adapter.UpdateCommand.Parameters[25].Value = Original_dStartWater;
		}
		if (Original_dStartTemp == null)
		{
			Adapter.UpdateCommand.Parameters[26].Value = 1;
			Adapter.UpdateCommand.Parameters[27].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[26].Value = 0;
			Adapter.UpdateCommand.Parameters[27].Value = Original_dStartTemp;
		}
		if (Original_dEndVol == null)
		{
			Adapter.UpdateCommand.Parameters[28].Value = 1;
			Adapter.UpdateCommand.Parameters[29].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[28].Value = 0;
			Adapter.UpdateCommand.Parameters[29].Value = Original_dEndVol;
		}
		if (Original_dEndTcVol == null)
		{
			Adapter.UpdateCommand.Parameters[30].Value = 1;
			Adapter.UpdateCommand.Parameters[31].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[30].Value = 0;
			Adapter.UpdateCommand.Parameters[31].Value = Original_dEndTcVol;
		}
		if (Original_dEndWater == null)
		{
			Adapter.UpdateCommand.Parameters[32].Value = 1;
			Adapter.UpdateCommand.Parameters[33].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[32].Value = 0;
			Adapter.UpdateCommand.Parameters[33].Value = Original_dEndWater;
		}
		if (Original_dEndTemp == null)
		{
			Adapter.UpdateCommand.Parameters[34].Value = 1;
			Adapter.UpdateCommand.Parameters[35].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[34].Value = 0;
			Adapter.UpdateCommand.Parameters[35].Value = Original_dEndTemp;
		}
		if (Original_dStartHeight == null)
		{
			Adapter.UpdateCommand.Parameters[36].Value = 1;
			Adapter.UpdateCommand.Parameters[37].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[36].Value = 0;
			Adapter.UpdateCommand.Parameters[37].Value = Original_dStartHeight;
		}
		if (Original_dEndHeight == null)
		{
			Adapter.UpdateCommand.Parameters[38].Value = 1;
			Adapter.UpdateCommand.Parameters[39].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[38].Value = 0;
			Adapter.UpdateCommand.Parameters[39].Value = Original_dEndHeight;
		}
		if (Original_dTankNo.HasValue)
		{
			Adapter.UpdateCommand.Parameters[40].Value = 0;
			Adapter.UpdateCommand.Parameters[41].Value = Original_dTankNo.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[40].Value = 1;
			Adapter.UpdateCommand.Parameters[41].Value = DBNull.Value;
		}
		if (Original_dDriverName == null)
		{
			Adapter.UpdateCommand.Parameters[42].Value = 1;
			Adapter.UpdateCommand.Parameters[43].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[42].Value = 0;
			Adapter.UpdateCommand.Parameters[43].Value = Original_dDriverName;
		}
		if (Original_dTruckNo == null)
		{
			Adapter.UpdateCommand.Parameters[44].Value = 1;
			Adapter.UpdateCommand.Parameters[45].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[44].Value = 0;
			Adapter.UpdateCommand.Parameters[45].Value = Original_dTruckNo;
		}
		if (Original_dTruckVol == null)
		{
			Adapter.UpdateCommand.Parameters[46].Value = 1;
			Adapter.UpdateCommand.Parameters[47].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[46].Value = 0;
			Adapter.UpdateCommand.Parameters[47].Value = Original_dTruckVol;
		}
		if (Original_dStartTime == null)
		{
			Adapter.UpdateCommand.Parameters[48].Value = 1;
			Adapter.UpdateCommand.Parameters[49].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[48].Value = 0;
			Adapter.UpdateCommand.Parameters[49].Value = Original_dStartTime;
		}
		if (Original_dEndTime == null)
		{
			Adapter.UpdateCommand.Parameters[50].Value = 1;
			Adapter.UpdateCommand.Parameters[51].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[50].Value = 0;
			Adapter.UpdateCommand.Parameters[51].Value = Original_dEndTime;
		}
		if (Original_dTotalDelivery == null)
		{
			Adapter.UpdateCommand.Parameters[52].Value = 1;
			Adapter.UpdateCommand.Parameters[53].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[52].Value = 0;
			Adapter.UpdateCommand.Parameters[53].Value = Original_dTotalDelivery;
		}
		if (Original_dStartDateTime.HasValue)
		{
			Adapter.UpdateCommand.Parameters[54].Value = 0;
			Adapter.UpdateCommand.Parameters[55].Value = Original_dStartDateTime.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[54].Value = 1;
			Adapter.UpdateCommand.Parameters[55].Value = DBNull.Value;
		}
		if (Original_dEndDateTime.HasValue)
		{
			Adapter.UpdateCommand.Parameters[56].Value = 0;
			Adapter.UpdateCommand.Parameters[57].Value = Original_dEndDateTime.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[56].Value = 1;
			Adapter.UpdateCommand.Parameters[57].Value = DBNull.Value;
		}
		Adapter.UpdateCommand.Parameters[58].Value = dID;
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

	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Update, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(string dStartVol, string dStartTcVol, string dStartWater, string dStartTemp, string dEndVol, string dEndTcVol, string dEndWater, string dEndTemp, string dStartHeight, string dEndHeight, int? dTankNo, string dDriverName, string dTruckNo, string dTruckVol, string dStartTime, string dEndTime, string dTotalDelivery, DateTime? dStartDateTime, DateTime? dEndDateTime, int Original_dID, string Original_dStartVol, string Original_dStartTcVol, string Original_dStartWater, string Original_dStartTemp, string Original_dEndVol, string Original_dEndTcVol, string Original_dEndWater, string Original_dEndTemp, string Original_dStartHeight, string Original_dEndHeight, int? Original_dTankNo, string Original_dDriverName, string Original_dTruckNo, string Original_dTruckVol, string Original_dStartTime, string Original_dEndTime, string Original_dTotalDelivery, DateTime? Original_dStartDateTime, DateTime? Original_dEndDateTime)
	{
		return Update(dStartVol, dStartTcVol, dStartWater, dStartTemp, dEndVol, dEndTcVol, dEndWater, dEndTemp, dStartHeight, dEndHeight, dTankNo, dDriverName, dTruckNo, dTruckVol, dStartTime, dEndTime, dTotalDelivery, dStartDateTime, dEndDateTime, Original_dID, Original_dStartVol, Original_dStartTcVol, Original_dStartWater, Original_dStartTemp, Original_dEndVol, Original_dEndTcVol, Original_dEndWater, Original_dEndTemp, Original_dStartHeight, Original_dEndHeight, Original_dTankNo, Original_dDriverName, Original_dTruckNo, Original_dTruckVol, Original_dStartTime, Original_dEndTime, Original_dTotalDelivery, Original_dStartDateTime, Original_dEndDateTime, Original_dID);
	}

	[DataObjectMethod(DataObjectMethodType.Delete, false)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int DeleteQuery(int dID)
	{
		SqlCommand sqlCommand = CommandCollection[1];
		sqlCommand.Parameters[0].Value = dID;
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

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual object GetDataByTimes(string dStartTime, string dEndTime, int? dTankNo)
	{
		SqlCommand sqlCommand = CommandCollection[3];
		if (dStartTime == null)
		{
			sqlCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[0].Value = dStartTime;
		}
		if (dEndTime == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = dEndTime;
		}
		if (dTankNo.HasValue)
		{
			sqlCommand.Parameters[2].Value = dTankNo.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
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
		return obj;
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Insert, false)]
	[DebuggerNonUserCode]
	public virtual int InsertQuery(string dStartVol, string dStartTcVol, string dStartWater, string dStartTemp, string dEndVol, string dEndTcVol, string dEndWater, string dEndTemp, string dStartHeight, string dEndHeight, int? dTankNo, string dDriverName, string dTruckNo, string dTruckVol, string dStartTime, string dEndTime, string dTotalDelivery, DateTime? dStartDateTime, DateTime? dEndDateTime)
	{
		SqlCommand sqlCommand = CommandCollection[5];
		if (dStartVol == null)
		{
			sqlCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[0].Value = dStartVol;
		}
		if (dStartTcVol == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = dStartTcVol;
		}
		if (dStartWater == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = dStartWater;
		}
		if (dStartTemp == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = dStartTemp;
		}
		if (dEndVol == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = dEndVol;
		}
		if (dEndTcVol == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = dEndTcVol;
		}
		if (dEndWater == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = dEndWater;
		}
		if (dEndTemp == null)
		{
			sqlCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[7].Value = dEndTemp;
		}
		if (dStartHeight == null)
		{
			sqlCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[8].Value = dStartHeight;
		}
		if (dEndHeight == null)
		{
			sqlCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[9].Value = dEndHeight;
		}
		if (dTankNo.HasValue)
		{
			sqlCommand.Parameters[10].Value = dTankNo.Value;
		}
		else
		{
			sqlCommand.Parameters[10].Value = DBNull.Value;
		}
		if (dDriverName == null)
		{
			sqlCommand.Parameters[11].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[11].Value = dDriverName;
		}
		if (dTruckNo == null)
		{
			sqlCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[12].Value = dTruckNo;
		}
		if (dTruckVol == null)
		{
			sqlCommand.Parameters[13].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[13].Value = dTruckVol;
		}
		if (dStartTime == null)
		{
			sqlCommand.Parameters[14].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[14].Value = dStartTime;
		}
		if (dEndTime == null)
		{
			sqlCommand.Parameters[15].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[15].Value = dEndTime;
		}
		if (dTotalDelivery == null)
		{
			sqlCommand.Parameters[16].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[16].Value = dTotalDelivery;
		}
		if (dStartDateTime.HasValue)
		{
			sqlCommand.Parameters[17].Value = dStartDateTime.Value;
		}
		else
		{
			sqlCommand.Parameters[17].Value = DBNull.Value;
		}
		if (dEndDateTime.HasValue)
		{
			sqlCommand.Parameters[18].Value = dEndDateTime.Value;
		}
		else
		{
			sqlCommand.Parameters[18].Value = DBNull.Value;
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

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Update, false)]
	public virtual int UpdateQuery(string dStartVol, string dStartTcVol, string dStartWater, string dStartTemp, string dEndVol, string dEndTcVol, string dEndWater, string dEndTemp, string dStartHeight, string dEndHeight, int? dTankNo, string dDriverName, string dTruckNo, string dTruckVol, string dStartTime, string dEndTime, int dID)
	{
		SqlCommand sqlCommand = CommandCollection[6];
		if (dStartVol == null)
		{
			sqlCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[0].Value = dStartVol;
		}
		if (dStartTcVol == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = dStartTcVol;
		}
		if (dStartWater == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = dStartWater;
		}
		if (dStartTemp == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = dStartTemp;
		}
		if (dEndVol == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = dEndVol;
		}
		if (dEndTcVol == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = dEndTcVol;
		}
		if (dEndWater == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = dEndWater;
		}
		if (dEndTemp == null)
		{
			sqlCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[7].Value = dEndTemp;
		}
		if (dStartHeight == null)
		{
			sqlCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[8].Value = dStartHeight;
		}
		if (dEndHeight == null)
		{
			sqlCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[9].Value = dEndHeight;
		}
		if (dTankNo.HasValue)
		{
			sqlCommand.Parameters[10].Value = dTankNo.Value;
		}
		else
		{
			sqlCommand.Parameters[10].Value = DBNull.Value;
		}
		if (dDriverName == null)
		{
			sqlCommand.Parameters[11].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[11].Value = dDriverName;
		}
		if (dTruckNo == null)
		{
			sqlCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[12].Value = dTruckNo;
		}
		if (dTruckVol == null)
		{
			sqlCommand.Parameters[13].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[13].Value = dTruckVol;
		}
		if (dStartTime == null)
		{
			sqlCommand.Parameters[14].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[14].Value = dStartTime;
		}
		if (dEndTime == null)
		{
			sqlCommand.Parameters[15].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[15].Value = dEndTime;
		}
		sqlCommand.Parameters[16].Value = dID;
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

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Update, false)]
	public virtual int UpdateUserInfo(string dDriverName, string dTruckNo, string dTruckVol, int dID)
	{
		SqlCommand sqlCommand = CommandCollection[7];
		if (dDriverName == null)
		{
			sqlCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[0].Value = dDriverName;
		}
		if (dTruckNo == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = dTruckNo;
		}
		if (dTruckVol == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = dTruckVol;
		}
		sqlCommand.Parameters[3].Value = dID;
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
