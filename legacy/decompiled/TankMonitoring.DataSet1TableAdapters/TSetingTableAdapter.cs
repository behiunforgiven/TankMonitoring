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

[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
[ToolboxItem(true)]
[DataObject(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[HelpKeyword("vs.data.TableAdapter")]
[DesignerCategory("code")]
public class TSetingTableAdapter : Component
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
	public TSetingTableAdapter()
	{
		ClearBeforeFill = true;
	}

	[DebuggerNonUserCode]
	private void InitAdapter()
	{
		_adapter = new SqlDataAdapter();
		DataTableMapping dataTableMapping = new DataTableMapping();
		dataTableMapping.SourceTable = "Table";
		dataTableMapping.DataSetTable = "TSeting";
		dataTableMapping.ColumnMappings.Add("sID", "sID");
		dataTableMapping.ColumnMappings.Add("sConsulName", "sConsulName");
		dataTableMapping.ColumnMappings.Add("sConnectionType", "sConnectionType");
		dataTableMapping.ColumnMappings.Add("sTankNumber", "sTankNumber");
		dataTableMapping.ColumnMappings.Add("sDataBitrate", "sDataBitrate");
		dataTableMapping.ColumnMappings.Add("sTank1", "sTank1");
		dataTableMapping.ColumnMappings.Add("sTank2", "sTank2");
		dataTableMapping.ColumnMappings.Add("sTank3", "sTank3");
		dataTableMapping.ColumnMappings.Add("sTank4", "sTank4");
		dataTableMapping.ColumnMappings.Add("sTank5", "sTank5");
		dataTableMapping.ColumnMappings.Add("sTank6", "sTank6");
		dataTableMapping.ColumnMappings.Add("sBitNumber", "sBitNumber");
		dataTableMapping.ColumnMappings.Add("sPriority", "sPriority");
		dataTableMapping.ColumnMappings.Add("sBitStop", "sBitStop");
		dataTableMapping.ColumnMappings.Add("sControlsignal", "sControlsignal");
		dataTableMapping.ColumnMappings.Add("sSamplespeed", "sSamplespeed");
		dataTableMapping.ColumnMappings.Add("sTank1Capacity", "sTank1Capacity");
		dataTableMapping.ColumnMappings.Add("sTank2Capacity", "sTank2Capacity");
		dataTableMapping.ColumnMappings.Add("sTank3Capacity", "sTank3Capacity");
		dataTableMapping.ColumnMappings.Add("sTank4Capacity", "sTank4Capacity");
		dataTableMapping.ColumnMappings.Add("sTank5Capacity", "sTank5Capacity");
		dataTableMapping.ColumnMappings.Add("sTank6Capacity", "sTank6Capacity");
		dataTableMapping.ColumnMappings.Add("sPortName", "sPortName");
		_adapter.TableMappings.Add(dataTableMapping);
		_adapter.DeleteCommand = new SqlCommand();
		_adapter.DeleteCommand.Connection = Connection;
		_adapter.DeleteCommand.CommandText = "DELETE FROM [TSeting] WHERE (([sID] = @Original_sID) AND ((@IsNull_sConsulName = 1 AND [sConsulName] IS NULL) OR ([sConsulName] = @Original_sConsulName)) AND ((@IsNull_sConnectionType = 1 AND [sConnectionType] IS NULL) OR ([sConnectionType] = @Original_sConnectionType)) AND ((@IsNull_sTankNumber = 1 AND [sTankNumber] IS NULL) OR ([sTankNumber] = @Original_sTankNumber)) AND ((@IsNull_sDataBitrate = 1 AND [sDataBitrate] IS NULL) OR ([sDataBitrate] = @Original_sDataBitrate)) AND ((@IsNull_sTank1 = 1 AND [sTank1] IS NULL) OR ([sTank1] = @Original_sTank1)) AND ((@IsNull_sTank2 = 1 AND [sTank2] IS NULL) OR ([sTank2] = @Original_sTank2)) AND ((@IsNull_sTank3 = 1 AND [sTank3] IS NULL) OR ([sTank3] = @Original_sTank3)) AND ((@IsNull_sTank4 = 1 AND [sTank4] IS NULL) OR ([sTank4] = @Original_sTank4)) AND ((@IsNull_sTank5 = 1 AND [sTank5] IS NULL) OR ([sTank5] = @Original_sTank5)) AND ((@IsNull_sTank6 = 1 AND [sTank6] IS NULL) OR ([sTank6] = @Original_sTank6)) AND ((@IsNull_sBitNumber = 1 AND [sBitNumber] IS NULL) OR ([sBitNumber] = @Original_sBitNumber)) AND ((@IsNull_sPriority = 1 AND [sPriority] IS NULL) OR ([sPriority] = @Original_sPriority)) AND ((@IsNull_sBitStop = 1 AND [sBitStop] IS NULL) OR ([sBitStop] = @Original_sBitStop)) AND ((@IsNull_sControlsignal = 1 AND [sControlsignal] IS NULL) OR ([sControlsignal] = @Original_sControlsignal)) AND ((@IsNull_sSamplespeed = 1 AND [sSamplespeed] IS NULL) OR ([sSamplespeed] = @Original_sSamplespeed)) AND ((@IsNull_sTank1Capacity = 1 AND [sTank1Capacity] IS NULL) OR ([sTank1Capacity] = @Original_sTank1Capacity)) AND ((@IsNull_sTank2Capacity = 1 AND [sTank2Capacity] IS NULL) OR ([sTank2Capacity] = @Original_sTank2Capacity)) AND ((@IsNull_sTank3Capacity = 1 AND [sTank3Capacity] IS NULL) OR ([sTank3Capacity] = @Original_sTank3Capacity)) AND ((@IsNull_sTank4Capacity = 1 AND [sTank4Capacity] IS NULL) OR ([sTank4Capacity] = @Original_sTank4Capacity)) AND ((@IsNull_sTank5Capacity = 1 AND [sTank5Capacity] IS NULL) OR ([sTank5Capacity] = @Original_sTank5Capacity)) AND ((@IsNull_sTank6Capacity = 1 AND [sTank6Capacity] IS NULL) OR ([sTank6Capacity] = @Original_sTank6Capacity)) AND ((@IsNull_sPortName = 1 AND [sPortName] IS NULL) OR ([sPortName] = @Original_sPortName)))";
		_adapter.DeleteCommand.CommandType = CommandType.Text;
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sConsulName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sConsulName", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sConsulName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sConsulName", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sConnectionType", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sConnectionType", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sConnectionType", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sConnectionType", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTankNumber", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTankNumber", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sDataBitrate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sDataBitrate", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sDataBitrate", SqlDbType.BigInt, 0, ParameterDirection.Input, 0, 0, "sDataBitrate", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank1", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank1", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank2", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank2", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank3", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank3", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank4", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank4", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank5", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank5", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank6", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank6", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sBitNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitNumber", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sBitNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitNumber", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sPriority", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sPriority", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sPriority", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sPriority", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sBitStop", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitStop", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sBitStop", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitStop", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sControlsignal", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sControlsignal", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sControlsignal", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sControlsignal", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sSamplespeed", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sSamplespeed", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sSamplespeed", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sSamplespeed", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank1Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank1Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank1Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank1Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank2Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank2Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank2Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank2Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank3Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank3Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank3Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank3Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank4Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank4Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank4Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank4Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank5Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank5Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank5Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank5Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sTank6Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank6Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sTank6Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank6Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sPortName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sPortName", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sPortName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sPortName", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand = new SqlCommand();
		_adapter.InsertCommand.Connection = Connection;
		_adapter.InsertCommand.CommandText = "INSERT INTO [TSeting] ([sID], [sConsulName], [sConnectionType], [sTankNumber], [sDataBitrate], [sTank1], [sTank2], [sTank3], [sTank4], [sTank5], [sTank6], [sBitNumber], [sPriority], [sBitStop], [sControlsignal], [sSamplespeed], [sTank1Capacity], [sTank2Capacity], [sTank3Capacity], [sTank4Capacity], [sTank5Capacity], [sTank6Capacity], [sPortName]) VALUES (@sID, @sConsulName, @sConnectionType, @sTankNumber, @sDataBitrate, @sTank1, @sTank2, @sTank3, @sTank4, @sTank5, @sTank6, @sBitNumber, @sPriority, @sBitStop, @sControlsignal, @sSamplespeed, @sTank1Capacity, @sTank2Capacity, @sTank3Capacity, @sTank4Capacity, @sTank5Capacity, @sTank6Capacity, @sPortName);\r\nSELECT sID, sConsulName, sConnectionType, sTankNumber, sDataBitrate, sTank1, sTank2, sTank3, sTank4, sTank5, sTank6, sBitNumber, sPriority, sBitStop, sControlsignal, sSamplespeed, sTank1Capacity, sTank2Capacity, sTank3Capacity, sTank4Capacity, sTank5Capacity, sTank6Capacity, sPortName FROM TSeting WHERE (sID = @sID)";
		_adapter.InsertCommand.CommandType = CommandType.Text;
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sID", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sConsulName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sConsulName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sConnectionType", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sConnectionType", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTankNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sDataBitrate", SqlDbType.BigInt, 0, ParameterDirection.Input, 0, 0, "sDataBitrate", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank1", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank2", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank3", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank4", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank5", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank6", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sBitNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sPriority", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sPriority", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sBitStop", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitStop", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sControlsignal", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sControlsignal", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sSamplespeed", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sSamplespeed", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank1Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank1Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank2Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank2Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank3Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank3Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank4Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank4Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank5Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank5Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sTank6Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank6Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.InsertCommand.Parameters.Add(new SqlParameter("@sPortName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sPortName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand = new SqlCommand();
		_adapter.UpdateCommand.Connection = Connection;
		_adapter.UpdateCommand.CommandText = "UPDATE [TSeting] SET [sID] = @sID, [sConsulName] = @sConsulName, [sConnectionType] = @sConnectionType, [sTankNumber] = @sTankNumber, [sDataBitrate] = @sDataBitrate, [sTank1] = @sTank1, [sTank2] = @sTank2, [sTank3] = @sTank3, [sTank4] = @sTank4, [sTank5] = @sTank5, [sTank6] = @sTank6, [sBitNumber] = @sBitNumber, [sPriority] = @sPriority, [sBitStop] = @sBitStop, [sControlsignal] = @sControlsignal, [sSamplespeed] = @sSamplespeed, [sTank1Capacity] = @sTank1Capacity, [sTank2Capacity] = @sTank2Capacity, [sTank3Capacity] = @sTank3Capacity, [sTank4Capacity] = @sTank4Capacity, [sTank5Capacity] = @sTank5Capacity, [sTank6Capacity] = @sTank6Capacity, [sPortName] = @sPortName WHERE (([sID] = @Original_sID) AND ((@IsNull_sConsulName = 1 AND [sConsulName] IS NULL) OR ([sConsulName] = @Original_sConsulName)) AND ((@IsNull_sConnectionType = 1 AND [sConnectionType] IS NULL) OR ([sConnectionType] = @Original_sConnectionType)) AND ((@IsNull_sTankNumber = 1 AND [sTankNumber] IS NULL) OR ([sTankNumber] = @Original_sTankNumber)) AND ((@IsNull_sDataBitrate = 1 AND [sDataBitrate] IS NULL) OR ([sDataBitrate] = @Original_sDataBitrate)) AND ((@IsNull_sTank1 = 1 AND [sTank1] IS NULL) OR ([sTank1] = @Original_sTank1)) AND ((@IsNull_sTank2 = 1 AND [sTank2] IS NULL) OR ([sTank2] = @Original_sTank2)) AND ((@IsNull_sTank3 = 1 AND [sTank3] IS NULL) OR ([sTank3] = @Original_sTank3)) AND ((@IsNull_sTank4 = 1 AND [sTank4] IS NULL) OR ([sTank4] = @Original_sTank4)) AND ((@IsNull_sTank5 = 1 AND [sTank5] IS NULL) OR ([sTank5] = @Original_sTank5)) AND ((@IsNull_sTank6 = 1 AND [sTank6] IS NULL) OR ([sTank6] = @Original_sTank6)) AND ((@IsNull_sBitNumber = 1 AND [sBitNumber] IS NULL) OR ([sBitNumber] = @Original_sBitNumber)) AND ((@IsNull_sPriority = 1 AND [sPriority] IS NULL) OR ([sPriority] = @Original_sPriority)) AND ((@IsNull_sBitStop = 1 AND [sBitStop] IS NULL) OR ([sBitStop] = @Original_sBitStop)) AND ((@IsNull_sControlsignal = 1 AND [sControlsignal] IS NULL) OR ([sControlsignal] = @Original_sControlsignal)) AND ((@IsNull_sSamplespeed = 1 AND [sSamplespeed] IS NULL) OR ([sSamplespeed] = @Original_sSamplespeed)) AND ((@IsNull_sTank1Capacity = 1 AND [sTank1Capacity] IS NULL) OR ([sTank1Capacity] = @Original_sTank1Capacity)) AND ((@IsNull_sTank2Capacity = 1 AND [sTank2Capacity] IS NULL) OR ([sTank2Capacity] = @Original_sTank2Capacity)) AND ((@IsNull_sTank3Capacity = 1 AND [sTank3Capacity] IS NULL) OR ([sTank3Capacity] = @Original_sTank3Capacity)) AND ((@IsNull_sTank4Capacity = 1 AND [sTank4Capacity] IS NULL) OR ([sTank4Capacity] = @Original_sTank4Capacity)) AND ((@IsNull_sTank5Capacity = 1 AND [sTank5Capacity] IS NULL) OR ([sTank5Capacity] = @Original_sTank5Capacity)) AND ((@IsNull_sTank6Capacity = 1 AND [sTank6Capacity] IS NULL) OR ([sTank6Capacity] = @Original_sTank6Capacity)) AND ((@IsNull_sPortName = 1 AND [sPortName] IS NULL) OR ([sPortName] = @Original_sPortName)));\r\nSELECT sID, sConsulName, sConnectionType, sTankNumber, sDataBitrate, sTank1, sTank2, sTank3, sTank4, sTank5, sTank6, sBitNumber, sPriority, sBitStop, sControlsignal, sSamplespeed, sTank1Capacity, sTank2Capacity, sTank3Capacity, sTank4Capacity, sTank5Capacity, sTank6Capacity, sPortName FROM TSeting WHERE (sID = @sID)";
		_adapter.UpdateCommand.CommandType = CommandType.Text;
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sID", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sConsulName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sConsulName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sConnectionType", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sConnectionType", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTankNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sDataBitrate", SqlDbType.BigInt, 0, ParameterDirection.Input, 0, 0, "sDataBitrate", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank1", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank2", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank3", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank4", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank5", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank6", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sBitNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sPriority", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sPriority", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sBitStop", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitStop", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sControlsignal", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sControlsignal", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sSamplespeed", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sSamplespeed", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank1Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank1Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank2Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank2Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank3Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank3Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank4Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank4Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank5Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank5Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sTank6Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank6Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@sPortName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sPortName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sConsulName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sConsulName", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sConsulName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sConsulName", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sConnectionType", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sConnectionType", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sConnectionType", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sConnectionType", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTankNumber", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTankNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTankNumber", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sDataBitrate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sDataBitrate", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sDataBitrate", SqlDbType.BigInt, 0, ParameterDirection.Input, 0, 0, "sDataBitrate", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank1", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank1", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank2", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank2", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank3", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank3", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank4", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank4", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank5", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank5", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank6", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sTank6", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sBitNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitNumber", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sBitNumber", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitNumber", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sPriority", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sPriority", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sPriority", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sPriority", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sBitStop", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitStop", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sBitStop", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sBitStop", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sControlsignal", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sControlsignal", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sControlsignal", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sControlsignal", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sSamplespeed", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sSamplespeed", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sSamplespeed", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sSamplespeed", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank1Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank1Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank1Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank1Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank2Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank2Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank2Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank2Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank3Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank3Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank3Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank3Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank4Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank4Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank4Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank4Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank5Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank5Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank5Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank5Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sTank6Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank6Capacity", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sTank6Capacity", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sTank6Capacity", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sPortName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sPortName", DataRowVersion.Original, sourceColumnNullMapping: true, null, "", "", ""));
		_adapter.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sPortName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sPortName", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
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
		_commandCollection = new SqlCommand[3];
		_commandCollection[0] = new SqlCommand();
		_commandCollection[0].Connection = Connection;
		_commandCollection[0].CommandText = "SELECT     sID, sConsulName, sConnectionType, sTankNumber, sDataBitrate, sTank1, sTank2, sTank3, sTank4, sTank5, sTank6, sBitNumber, sPriority, sBitStop, \r\n                      sControlsignal, sSamplespeed, sTank1Capacity, sTank2Capacity, sTank3Capacity, sTank4Capacity, sTank5Capacity, sTank6Capacity, \r\n                      sPortName\r\nFROM         TSeting";
		_commandCollection[0].CommandType = CommandType.Text;
		_commandCollection[1] = new SqlCommand();
		_commandCollection[1].Connection = Connection;
		_commandCollection[1].CommandText = "SELECT     sTankNumber\r\nFROM         TSeting";
		_commandCollection[1].CommandType = CommandType.Text;
		_commandCollection[2] = new SqlCommand();
		_commandCollection[2].Connection = Connection;
		_commandCollection[2].CommandText = "UPDATE [TSeting] SET [sConsulName] = @sConsulName, [sConnectionType] = @sConnectionType, [sTankNumber] = @sTankNumber, [sDataBitrate] = @sDataBitrate, [sTank1] = @sTank1, [sTank2] = @sTank2, [sTank3] = @sTank3, [sTank4] = @sTank4, [sTank5] = @sTank5, [sTank6] = @sTank6, [sBitNumber] = @sBitNumber, [sPriority] = @sPriority, [sBitStop] = @sBitStop, [sControlsignal] = @sControlsignal, [sSamplespeed] = @sSamplespeed, [sTank1Capacity] = @sTank1Capacity, [sTank2Capacity] = @sTank2Capacity, [sTank3Capacity] = @sTank3Capacity, [sTank4Capacity] = @sTank4Capacity, [sTank5Capacity] = @sTank5Capacity, [sTank6Capacity] = @sTank6Capacity, [sPortName] = @sPortName WHERE (([sID] = @Original_sID))";
		_commandCollection[2].CommandType = CommandType.Text;
		_commandCollection[2].Parameters.Add(new SqlParameter("@sConsulName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sConsulName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sConnectionType", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sConnectionType", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTankNumber", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sTankNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sDataBitrate", SqlDbType.BigInt, 8, ParameterDirection.Input, 0, 0, "sDataBitrate", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank1", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sTank1", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank2", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sTank2", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank3", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sTank3", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank4", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sTank4", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank5", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sTank5", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank6", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sTank6", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sBitNumber", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sBitNumber", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sPriority", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sPriority", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sBitStop", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sBitStop", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sControlsignal", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sControlsignal", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sSamplespeed", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sSamplespeed", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank1Capacity", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sTank1Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank2Capacity", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sTank2Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank3Capacity", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sTank3Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank4Capacity", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sTank4Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank5Capacity", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sTank5Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sTank6Capacity", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sTank6Capacity", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@sPortName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, "sPortName", DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2].Parameters.Add(new SqlParameter("@Original_sID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "sID", DataRowVersion.Original, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Fill(DataSet1.TSetingDataTable dataTable)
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
	public virtual DataSet1.TSetingDataTable GetData()
	{
		Adapter.SelectCommand = CommandCollection[0];
		DataSet1.TSetingDataTable tSetingDataTable = new DataSet1.TSetingDataTable();
		Adapter.Fill(tSetingDataTable);
		return tSetingDataTable;
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Update(DataSet1.TSetingDataTable dataTable)
	{
		return Adapter.Update(dataTable);
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(DataSet1 dataSet)
	{
		return Adapter.Update(dataSet, "TSeting");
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
	public virtual int Delete(int Original_sID, string Original_sConsulName, string Original_sConnectionType, int? Original_sTankNumber, long? Original_sDataBitrate, string Original_sTank1, string Original_sTank2, string Original_sTank3, string Original_sTank4, string Original_sTank5, string Original_sTank6, int? Original_sBitNumber, string Original_sPriority, int? Original_sBitStop, string Original_sControlsignal, int? Original_sSamplespeed, int? Original_sTank1Capacity, int? Original_sTank2Capacity, int? Original_sTank3Capacity, int? Original_sTank4Capacity, int? Original_sTank5Capacity, int? Original_sTank6Capacity, string Original_sPortName)
	{
		Adapter.DeleteCommand.Parameters[0].Value = Original_sID;
		if (Original_sConsulName == null)
		{
			Adapter.DeleteCommand.Parameters[1].Value = 1;
			Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[1].Value = 0;
			Adapter.DeleteCommand.Parameters[2].Value = Original_sConsulName;
		}
		if (Original_sConnectionType == null)
		{
			Adapter.DeleteCommand.Parameters[3].Value = 1;
			Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[3].Value = 0;
			Adapter.DeleteCommand.Parameters[4].Value = Original_sConnectionType;
		}
		if (Original_sTankNumber.HasValue)
		{
			Adapter.DeleteCommand.Parameters[5].Value = 0;
			Adapter.DeleteCommand.Parameters[6].Value = Original_sTankNumber.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[5].Value = 1;
			Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
		}
		if (Original_sDataBitrate.HasValue)
		{
			Adapter.DeleteCommand.Parameters[7].Value = 0;
			Adapter.DeleteCommand.Parameters[8].Value = Original_sDataBitrate.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[7].Value = 1;
			Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
		}
		if (Original_sTank1 == null)
		{
			Adapter.DeleteCommand.Parameters[9].Value = 1;
			Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[9].Value = 0;
			Adapter.DeleteCommand.Parameters[10].Value = Original_sTank1;
		}
		if (Original_sTank2 == null)
		{
			Adapter.DeleteCommand.Parameters[11].Value = 1;
			Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[11].Value = 0;
			Adapter.DeleteCommand.Parameters[12].Value = Original_sTank2;
		}
		if (Original_sTank3 == null)
		{
			Adapter.DeleteCommand.Parameters[13].Value = 1;
			Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[13].Value = 0;
			Adapter.DeleteCommand.Parameters[14].Value = Original_sTank3;
		}
		if (Original_sTank4 == null)
		{
			Adapter.DeleteCommand.Parameters[15].Value = 1;
			Adapter.DeleteCommand.Parameters[16].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[15].Value = 0;
			Adapter.DeleteCommand.Parameters[16].Value = Original_sTank4;
		}
		if (Original_sTank5 == null)
		{
			Adapter.DeleteCommand.Parameters[17].Value = 1;
			Adapter.DeleteCommand.Parameters[18].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[17].Value = 0;
			Adapter.DeleteCommand.Parameters[18].Value = Original_sTank5;
		}
		if (Original_sTank6 == null)
		{
			Adapter.DeleteCommand.Parameters[19].Value = 1;
			Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[19].Value = 0;
			Adapter.DeleteCommand.Parameters[20].Value = Original_sTank6;
		}
		if (Original_sBitNumber.HasValue)
		{
			Adapter.DeleteCommand.Parameters[21].Value = 0;
			Adapter.DeleteCommand.Parameters[22].Value = Original_sBitNumber.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[21].Value = 1;
			Adapter.DeleteCommand.Parameters[22].Value = DBNull.Value;
		}
		if (Original_sPriority == null)
		{
			Adapter.DeleteCommand.Parameters[23].Value = 1;
			Adapter.DeleteCommand.Parameters[24].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[23].Value = 0;
			Adapter.DeleteCommand.Parameters[24].Value = Original_sPriority;
		}
		if (Original_sBitStop.HasValue)
		{
			Adapter.DeleteCommand.Parameters[25].Value = 0;
			Adapter.DeleteCommand.Parameters[26].Value = Original_sBitStop.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[25].Value = 1;
			Adapter.DeleteCommand.Parameters[26].Value = DBNull.Value;
		}
		if (Original_sControlsignal == null)
		{
			Adapter.DeleteCommand.Parameters[27].Value = 1;
			Adapter.DeleteCommand.Parameters[28].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[27].Value = 0;
			Adapter.DeleteCommand.Parameters[28].Value = Original_sControlsignal;
		}
		if (Original_sSamplespeed.HasValue)
		{
			Adapter.DeleteCommand.Parameters[29].Value = 0;
			Adapter.DeleteCommand.Parameters[30].Value = Original_sSamplespeed.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[29].Value = 1;
			Adapter.DeleteCommand.Parameters[30].Value = DBNull.Value;
		}
		if (Original_sTank1Capacity.HasValue)
		{
			Adapter.DeleteCommand.Parameters[31].Value = 0;
			Adapter.DeleteCommand.Parameters[32].Value = Original_sTank1Capacity.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[31].Value = 1;
			Adapter.DeleteCommand.Parameters[32].Value = DBNull.Value;
		}
		if (Original_sTank2Capacity.HasValue)
		{
			Adapter.DeleteCommand.Parameters[33].Value = 0;
			Adapter.DeleteCommand.Parameters[34].Value = Original_sTank2Capacity.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[33].Value = 1;
			Adapter.DeleteCommand.Parameters[34].Value = DBNull.Value;
		}
		if (Original_sTank3Capacity.HasValue)
		{
			Adapter.DeleteCommand.Parameters[35].Value = 0;
			Adapter.DeleteCommand.Parameters[36].Value = Original_sTank3Capacity.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[35].Value = 1;
			Adapter.DeleteCommand.Parameters[36].Value = DBNull.Value;
		}
		if (Original_sTank4Capacity.HasValue)
		{
			Adapter.DeleteCommand.Parameters[37].Value = 0;
			Adapter.DeleteCommand.Parameters[38].Value = Original_sTank4Capacity.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[37].Value = 1;
			Adapter.DeleteCommand.Parameters[38].Value = DBNull.Value;
		}
		if (Original_sTank5Capacity.HasValue)
		{
			Adapter.DeleteCommand.Parameters[39].Value = 0;
			Adapter.DeleteCommand.Parameters[40].Value = Original_sTank5Capacity.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[39].Value = 1;
			Adapter.DeleteCommand.Parameters[40].Value = DBNull.Value;
		}
		if (Original_sTank6Capacity.HasValue)
		{
			Adapter.DeleteCommand.Parameters[41].Value = 0;
			Adapter.DeleteCommand.Parameters[42].Value = Original_sTank6Capacity.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[41].Value = 1;
			Adapter.DeleteCommand.Parameters[42].Value = DBNull.Value;
		}
		if (Original_sPortName == null)
		{
			Adapter.DeleteCommand.Parameters[43].Value = 1;
			Adapter.DeleteCommand.Parameters[44].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[43].Value = 0;
			Adapter.DeleteCommand.Parameters[44].Value = Original_sPortName;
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
	[DataObjectMethod(DataObjectMethodType.Insert, true)]
	[DebuggerNonUserCode]
	public virtual int Insert(int sID, string sConsulName, string sConnectionType, int? sTankNumber, long? sDataBitrate, string sTank1, string sTank2, string sTank3, string sTank4, string sTank5, string sTank6, int? sBitNumber, string sPriority, int? sBitStop, string sControlsignal, int? sSamplespeed, int? sTank1Capacity, int? sTank2Capacity, int? sTank3Capacity, int? sTank4Capacity, int? sTank5Capacity, int? sTank6Capacity, string sPortName)
	{
		Adapter.InsertCommand.Parameters[0].Value = sID;
		if (sConsulName == null)
		{
			Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[1].Value = sConsulName;
		}
		if (sConnectionType == null)
		{
			Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[2].Value = sConnectionType;
		}
		if (sTankNumber.HasValue)
		{
			Adapter.InsertCommand.Parameters[3].Value = sTankNumber.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
		}
		if (sDataBitrate.HasValue)
		{
			Adapter.InsertCommand.Parameters[4].Value = sDataBitrate.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
		}
		if (sTank1 == null)
		{
			Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[5].Value = sTank1;
		}
		if (sTank2 == null)
		{
			Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[6].Value = sTank2;
		}
		if (sTank3 == null)
		{
			Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[7].Value = sTank3;
		}
		if (sTank4 == null)
		{
			Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[8].Value = sTank4;
		}
		if (sTank5 == null)
		{
			Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[9].Value = sTank5;
		}
		if (sTank6 == null)
		{
			Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[10].Value = sTank6;
		}
		if (sBitNumber.HasValue)
		{
			Adapter.InsertCommand.Parameters[11].Value = sBitNumber.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
		}
		if (sPriority == null)
		{
			Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[12].Value = sPriority;
		}
		if (sBitStop.HasValue)
		{
			Adapter.InsertCommand.Parameters[13].Value = sBitStop.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
		}
		if (sControlsignal == null)
		{
			Adapter.InsertCommand.Parameters[14].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[14].Value = sControlsignal;
		}
		if (sSamplespeed.HasValue)
		{
			Adapter.InsertCommand.Parameters[15].Value = sSamplespeed.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[15].Value = DBNull.Value;
		}
		if (sTank1Capacity.HasValue)
		{
			Adapter.InsertCommand.Parameters[16].Value = sTank1Capacity.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[16].Value = DBNull.Value;
		}
		if (sTank2Capacity.HasValue)
		{
			Adapter.InsertCommand.Parameters[17].Value = sTank2Capacity.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[17].Value = DBNull.Value;
		}
		if (sTank3Capacity.HasValue)
		{
			Adapter.InsertCommand.Parameters[18].Value = sTank3Capacity.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[18].Value = DBNull.Value;
		}
		if (sTank4Capacity.HasValue)
		{
			Adapter.InsertCommand.Parameters[19].Value = sTank4Capacity.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[19].Value = DBNull.Value;
		}
		if (sTank5Capacity.HasValue)
		{
			Adapter.InsertCommand.Parameters[20].Value = sTank5Capacity.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[20].Value = DBNull.Value;
		}
		if (sTank6Capacity.HasValue)
		{
			Adapter.InsertCommand.Parameters[21].Value = sTank6Capacity.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[21].Value = DBNull.Value;
		}
		if (sPortName == null)
		{
			Adapter.InsertCommand.Parameters[22].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[22].Value = sPortName;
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

	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Update, true)]
	[DebuggerNonUserCode]
	public virtual int Update(int sID, string sConsulName, string sConnectionType, int? sTankNumber, long? sDataBitrate, string sTank1, string sTank2, string sTank3, string sTank4, string sTank5, string sTank6, int? sBitNumber, string sPriority, int? sBitStop, string sControlsignal, int? sSamplespeed, int? sTank1Capacity, int? sTank2Capacity, int? sTank3Capacity, int? sTank4Capacity, int? sTank5Capacity, int? sTank6Capacity, string sPortName, int Original_sID, string Original_sConsulName, string Original_sConnectionType, int? Original_sTankNumber, long? Original_sDataBitrate, string Original_sTank1, string Original_sTank2, string Original_sTank3, string Original_sTank4, string Original_sTank5, string Original_sTank6, int? Original_sBitNumber, string Original_sPriority, int? Original_sBitStop, string Original_sControlsignal, int? Original_sSamplespeed, int? Original_sTank1Capacity, int? Original_sTank2Capacity, int? Original_sTank3Capacity, int? Original_sTank4Capacity, int? Original_sTank5Capacity, int? Original_sTank6Capacity, string Original_sPortName)
	{
		Adapter.UpdateCommand.Parameters[0].Value = sID;
		if (sConsulName == null)
		{
			Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[1].Value = sConsulName;
		}
		if (sConnectionType == null)
		{
			Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[2].Value = sConnectionType;
		}
		if (sTankNumber.HasValue)
		{
			Adapter.UpdateCommand.Parameters[3].Value = sTankNumber.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
		}
		if (sDataBitrate.HasValue)
		{
			Adapter.UpdateCommand.Parameters[4].Value = sDataBitrate.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
		}
		if (sTank1 == null)
		{
			Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[5].Value = sTank1;
		}
		if (sTank2 == null)
		{
			Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[6].Value = sTank2;
		}
		if (sTank3 == null)
		{
			Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[7].Value = sTank3;
		}
		if (sTank4 == null)
		{
			Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[8].Value = sTank4;
		}
		if (sTank5 == null)
		{
			Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[9].Value = sTank5;
		}
		if (sTank6 == null)
		{
			Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[10].Value = sTank6;
		}
		if (sBitNumber.HasValue)
		{
			Adapter.UpdateCommand.Parameters[11].Value = sBitNumber.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
		}
		if (sPriority == null)
		{
			Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[12].Value = sPriority;
		}
		if (sBitStop.HasValue)
		{
			Adapter.UpdateCommand.Parameters[13].Value = sBitStop.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
		}
		if (sControlsignal == null)
		{
			Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[14].Value = sControlsignal;
		}
		if (sSamplespeed.HasValue)
		{
			Adapter.UpdateCommand.Parameters[15].Value = sSamplespeed.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
		}
		if (sTank1Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[16].Value = sTank1Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[16].Value = DBNull.Value;
		}
		if (sTank2Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[17].Value = sTank2Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[17].Value = DBNull.Value;
		}
		if (sTank3Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[18].Value = sTank3Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[18].Value = DBNull.Value;
		}
		if (sTank4Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[19].Value = sTank4Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[19].Value = DBNull.Value;
		}
		if (sTank5Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[20].Value = sTank5Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
		}
		if (sTank6Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[21].Value = sTank6Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[21].Value = DBNull.Value;
		}
		if (sPortName == null)
		{
			Adapter.UpdateCommand.Parameters[22].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[22].Value = sPortName;
		}
		Adapter.UpdateCommand.Parameters[23].Value = Original_sID;
		if (Original_sConsulName == null)
		{
			Adapter.UpdateCommand.Parameters[24].Value = 1;
			Adapter.UpdateCommand.Parameters[25].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[24].Value = 0;
			Adapter.UpdateCommand.Parameters[25].Value = Original_sConsulName;
		}
		if (Original_sConnectionType == null)
		{
			Adapter.UpdateCommand.Parameters[26].Value = 1;
			Adapter.UpdateCommand.Parameters[27].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[26].Value = 0;
			Adapter.UpdateCommand.Parameters[27].Value = Original_sConnectionType;
		}
		if (Original_sTankNumber.HasValue)
		{
			Adapter.UpdateCommand.Parameters[28].Value = 0;
			Adapter.UpdateCommand.Parameters[29].Value = Original_sTankNumber.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[28].Value = 1;
			Adapter.UpdateCommand.Parameters[29].Value = DBNull.Value;
		}
		if (Original_sDataBitrate.HasValue)
		{
			Adapter.UpdateCommand.Parameters[30].Value = 0;
			Adapter.UpdateCommand.Parameters[31].Value = Original_sDataBitrate.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[30].Value = 1;
			Adapter.UpdateCommand.Parameters[31].Value = DBNull.Value;
		}
		if (Original_sTank1 == null)
		{
			Adapter.UpdateCommand.Parameters[32].Value = 1;
			Adapter.UpdateCommand.Parameters[33].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[32].Value = 0;
			Adapter.UpdateCommand.Parameters[33].Value = Original_sTank1;
		}
		if (Original_sTank2 == null)
		{
			Adapter.UpdateCommand.Parameters[34].Value = 1;
			Adapter.UpdateCommand.Parameters[35].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[34].Value = 0;
			Adapter.UpdateCommand.Parameters[35].Value = Original_sTank2;
		}
		if (Original_sTank3 == null)
		{
			Adapter.UpdateCommand.Parameters[36].Value = 1;
			Adapter.UpdateCommand.Parameters[37].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[36].Value = 0;
			Adapter.UpdateCommand.Parameters[37].Value = Original_sTank3;
		}
		if (Original_sTank4 == null)
		{
			Adapter.UpdateCommand.Parameters[38].Value = 1;
			Adapter.UpdateCommand.Parameters[39].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[38].Value = 0;
			Adapter.UpdateCommand.Parameters[39].Value = Original_sTank4;
		}
		if (Original_sTank5 == null)
		{
			Adapter.UpdateCommand.Parameters[40].Value = 1;
			Adapter.UpdateCommand.Parameters[41].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[40].Value = 0;
			Adapter.UpdateCommand.Parameters[41].Value = Original_sTank5;
		}
		if (Original_sTank6 == null)
		{
			Adapter.UpdateCommand.Parameters[42].Value = 1;
			Adapter.UpdateCommand.Parameters[43].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[42].Value = 0;
			Adapter.UpdateCommand.Parameters[43].Value = Original_sTank6;
		}
		if (Original_sBitNumber.HasValue)
		{
			Adapter.UpdateCommand.Parameters[44].Value = 0;
			Adapter.UpdateCommand.Parameters[45].Value = Original_sBitNumber.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[44].Value = 1;
			Adapter.UpdateCommand.Parameters[45].Value = DBNull.Value;
		}
		if (Original_sPriority == null)
		{
			Adapter.UpdateCommand.Parameters[46].Value = 1;
			Adapter.UpdateCommand.Parameters[47].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[46].Value = 0;
			Adapter.UpdateCommand.Parameters[47].Value = Original_sPriority;
		}
		if (Original_sBitStop.HasValue)
		{
			Adapter.UpdateCommand.Parameters[48].Value = 0;
			Adapter.UpdateCommand.Parameters[49].Value = Original_sBitStop.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[48].Value = 1;
			Adapter.UpdateCommand.Parameters[49].Value = DBNull.Value;
		}
		if (Original_sControlsignal == null)
		{
			Adapter.UpdateCommand.Parameters[50].Value = 1;
			Adapter.UpdateCommand.Parameters[51].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[50].Value = 0;
			Adapter.UpdateCommand.Parameters[51].Value = Original_sControlsignal;
		}
		if (Original_sSamplespeed.HasValue)
		{
			Adapter.UpdateCommand.Parameters[52].Value = 0;
			Adapter.UpdateCommand.Parameters[53].Value = Original_sSamplespeed.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[52].Value = 1;
			Adapter.UpdateCommand.Parameters[53].Value = DBNull.Value;
		}
		if (Original_sTank1Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[54].Value = 0;
			Adapter.UpdateCommand.Parameters[55].Value = Original_sTank1Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[54].Value = 1;
			Adapter.UpdateCommand.Parameters[55].Value = DBNull.Value;
		}
		if (Original_sTank2Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[56].Value = 0;
			Adapter.UpdateCommand.Parameters[57].Value = Original_sTank2Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[56].Value = 1;
			Adapter.UpdateCommand.Parameters[57].Value = DBNull.Value;
		}
		if (Original_sTank3Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[58].Value = 0;
			Adapter.UpdateCommand.Parameters[59].Value = Original_sTank3Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[58].Value = 1;
			Adapter.UpdateCommand.Parameters[59].Value = DBNull.Value;
		}
		if (Original_sTank4Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[60].Value = 0;
			Adapter.UpdateCommand.Parameters[61].Value = Original_sTank4Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[60].Value = 1;
			Adapter.UpdateCommand.Parameters[61].Value = DBNull.Value;
		}
		if (Original_sTank5Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[62].Value = 0;
			Adapter.UpdateCommand.Parameters[63].Value = Original_sTank5Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[62].Value = 1;
			Adapter.UpdateCommand.Parameters[63].Value = DBNull.Value;
		}
		if (Original_sTank6Capacity.HasValue)
		{
			Adapter.UpdateCommand.Parameters[64].Value = 0;
			Adapter.UpdateCommand.Parameters[65].Value = Original_sTank6Capacity.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[64].Value = 1;
			Adapter.UpdateCommand.Parameters[65].Value = DBNull.Value;
		}
		if (Original_sPortName == null)
		{
			Adapter.UpdateCommand.Parameters[66].Value = 1;
			Adapter.UpdateCommand.Parameters[67].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[66].Value = 0;
			Adapter.UpdateCommand.Parameters[67].Value = Original_sPortName;
		}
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
	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Update, true)]
	public virtual int Update(string sConsulName, string sConnectionType, int? sTankNumber, long? sDataBitrate, string sTank1, string sTank2, string sTank3, string sTank4, string sTank5, string sTank6, int? sBitNumber, string sPriority, int? sBitStop, string sControlsignal, int? sSamplespeed, int? sTank1Capacity, int? sTank2Capacity, int? sTank3Capacity, int? sTank4Capacity, int? sTank5Capacity, int? sTank6Capacity, string sPortName, int Original_sID, string Original_sConsulName, string Original_sConnectionType, int? Original_sTankNumber, long? Original_sDataBitrate, string Original_sTank1, string Original_sTank2, string Original_sTank3, string Original_sTank4, string Original_sTank5, string Original_sTank6, int? Original_sBitNumber, string Original_sPriority, int? Original_sBitStop, string Original_sControlsignal, int? Original_sSamplespeed, int? Original_sTank1Capacity, int? Original_sTank2Capacity, int? Original_sTank3Capacity, int? Original_sTank4Capacity, int? Original_sTank5Capacity, int? Original_sTank6Capacity, string Original_sPortName)
	{
		return Update(Original_sID, sConsulName, sConnectionType, sTankNumber, sDataBitrate, sTank1, sTank2, sTank3, sTank4, sTank5, sTank6, sBitNumber, sPriority, sBitStop, sControlsignal, sSamplespeed, sTank1Capacity, sTank2Capacity, sTank3Capacity, sTank4Capacity, sTank5Capacity, sTank6Capacity, sPortName, Original_sID, Original_sConsulName, Original_sConnectionType, Original_sTankNumber, Original_sDataBitrate, Original_sTank1, Original_sTank2, Original_sTank3, Original_sTank4, Original_sTank5, Original_sTank6, Original_sBitNumber, Original_sPriority, Original_sBitStop, Original_sControlsignal, Original_sSamplespeed, Original_sTank1Capacity, Original_sTank2Capacity, Original_sTank3Capacity, Original_sTank4Capacity, Original_sTank5Capacity, Original_sTank6Capacity, Original_sPortName);
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int? GetTankNo()
	{
		SqlCommand sqlCommand = CommandCollection[1];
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
	[DataObjectMethod(DataObjectMethodType.Update, false)]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int UpdateQuery(string sConsulName, string sConnectionType, int? sTankNumber, long? sDataBitrate, string sTank1, string sTank2, string sTank3, string sTank4, string sTank5, string sTank6, int? sBitNumber, string sPriority, int? sBitStop, string sControlsignal, int? sSamplespeed, int? sTank1Capacity, int? sTank2Capacity, int? sTank3Capacity, int? sTank4Capacity, int? sTank5Capacity, int? sTank6Capacity, string sPortName, int Original_sID)
	{
		SqlCommand sqlCommand = CommandCollection[2];
		if (sConsulName == null)
		{
			sqlCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[0].Value = sConsulName;
		}
		if (sConnectionType == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = sConnectionType;
		}
		if (sTankNumber.HasValue)
		{
			sqlCommand.Parameters[2].Value = sTankNumber.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (sDataBitrate.HasValue)
		{
			sqlCommand.Parameters[3].Value = sDataBitrate.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (sTank1 == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = sTank1;
		}
		if (sTank2 == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = sTank2;
		}
		if (sTank3 == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = sTank3;
		}
		if (sTank4 == null)
		{
			sqlCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[7].Value = sTank4;
		}
		if (sTank5 == null)
		{
			sqlCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[8].Value = sTank5;
		}
		if (sTank6 == null)
		{
			sqlCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[9].Value = sTank6;
		}
		if (sBitNumber.HasValue)
		{
			sqlCommand.Parameters[10].Value = sBitNumber.Value;
		}
		else
		{
			sqlCommand.Parameters[10].Value = DBNull.Value;
		}
		if (sPriority == null)
		{
			sqlCommand.Parameters[11].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[11].Value = sPriority;
		}
		if (sBitStop.HasValue)
		{
			sqlCommand.Parameters[12].Value = sBitStop.Value;
		}
		else
		{
			sqlCommand.Parameters[12].Value = DBNull.Value;
		}
		if (sControlsignal == null)
		{
			sqlCommand.Parameters[13].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[13].Value = sControlsignal;
		}
		if (sSamplespeed.HasValue)
		{
			sqlCommand.Parameters[14].Value = sSamplespeed.Value;
		}
		else
		{
			sqlCommand.Parameters[14].Value = DBNull.Value;
		}
		if (sTank1Capacity.HasValue)
		{
			sqlCommand.Parameters[15].Value = sTank1Capacity.Value;
		}
		else
		{
			sqlCommand.Parameters[15].Value = DBNull.Value;
		}
		if (sTank2Capacity.HasValue)
		{
			sqlCommand.Parameters[16].Value = sTank2Capacity.Value;
		}
		else
		{
			sqlCommand.Parameters[16].Value = DBNull.Value;
		}
		if (sTank3Capacity.HasValue)
		{
			sqlCommand.Parameters[17].Value = sTank3Capacity.Value;
		}
		else
		{
			sqlCommand.Parameters[17].Value = DBNull.Value;
		}
		if (sTank4Capacity.HasValue)
		{
			sqlCommand.Parameters[18].Value = sTank4Capacity.Value;
		}
		else
		{
			sqlCommand.Parameters[18].Value = DBNull.Value;
		}
		if (sTank5Capacity.HasValue)
		{
			sqlCommand.Parameters[19].Value = sTank5Capacity.Value;
		}
		else
		{
			sqlCommand.Parameters[19].Value = DBNull.Value;
		}
		if (sTank6Capacity.HasValue)
		{
			sqlCommand.Parameters[20].Value = sTank6Capacity.Value;
		}
		else
		{
			sqlCommand.Parameters[20].Value = DBNull.Value;
		}
		if (sPortName == null)
		{
			sqlCommand.Parameters[21].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[21].Value = sPortName;
		}
		sqlCommand.Parameters[22].Value = Original_sID;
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
