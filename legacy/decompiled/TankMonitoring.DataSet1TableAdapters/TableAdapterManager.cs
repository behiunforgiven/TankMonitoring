#define DEBUG
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;

namespace TankMonitoring.DataSet1TableAdapters;

[DesignerCategory("code")]
[HelpKeyword("vs.data.TableAdapterManager")]
[ToolboxItem(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
public class TableAdapterManager : Component
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public enum UpdateOrderOption
	{
		InsertUpdateDelete,
		UpdateInsertDelete
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	private class SelfReferenceComparer : IComparer<DataRow>
	{
		private DataRelation _relation;

		private int _childFirst;

		[DebuggerNonUserCode]
		internal SelfReferenceComparer(DataRelation relation, bool childFirst)
		{
			_relation = relation;
			if (childFirst)
			{
				_childFirst = -1;
			}
			else
			{
				_childFirst = 1;
			}
		}

		[DebuggerNonUserCode]
		private bool IsChildAndParent(DataRow child, DataRow parent)
		{
			Debug.Assert(child != null);
			Debug.Assert(parent != null);
			DataRow parentRow = child.GetParentRow(_relation, DataRowVersion.Default);
			while (parentRow != null && !object.ReferenceEquals(parentRow, child) && !object.ReferenceEquals(parentRow, parent))
			{
				parentRow = parentRow.GetParentRow(_relation, DataRowVersion.Default);
			}
			if (parentRow == null)
			{
				parentRow = child.GetParentRow(_relation, DataRowVersion.Original);
				while (parentRow != null && !object.ReferenceEquals(parentRow, child) && !object.ReferenceEquals(parentRow, parent))
				{
					parentRow = parentRow.GetParentRow(_relation, DataRowVersion.Original);
				}
			}
			if (object.ReferenceEquals(parentRow, parent))
			{
				return true;
			}
			return false;
		}

		[DebuggerNonUserCode]
		public int Compare(DataRow row1, DataRow row2)
		{
			if (object.ReferenceEquals(row1, row2))
			{
				return 0;
			}
			if (row1 == null)
			{
				return -1;
			}
			if (row2 == null)
			{
				return 1;
			}
			if (IsChildAndParent(row1, row2))
			{
				return _childFirst;
			}
			if (IsChildAndParent(row2, row1))
			{
				return -1 * _childFirst;
			}
			return 0;
		}
	}

	private UpdateOrderOption _updateOrder;

	private TEvensTableAdapter _tEvensTableAdapter;

	private TSetingTableAdapter _tSetingTableAdapter;

	private TDeliveryTableAdapter _tDeliveryTableAdapter;

	private bool _backupDataSetBeforeUpdate;

	private IDbConnection _connection;

	[DebuggerNonUserCode]
	public UpdateOrderOption UpdateOrder
	{
		get
		{
			return _updateOrder;
		}
		set
		{
			_updateOrder = value;
		}
	}

	[Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
	[DebuggerNonUserCode]
	public TEvensTableAdapter TEvensTableAdapter
	{
		get
		{
			return _tEvensTableAdapter;
		}
		set
		{
			_tEvensTableAdapter = value;
		}
	}

	[DebuggerNonUserCode]
	[Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
	public TSetingTableAdapter TSetingTableAdapter
	{
		get
		{
			return _tSetingTableAdapter;
		}
		set
		{
			_tSetingTableAdapter = value;
		}
	}

	[DebuggerNonUserCode]
	[Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
	public TDeliveryTableAdapter TDeliveryTableAdapter
	{
		get
		{
			return _tDeliveryTableAdapter;
		}
		set
		{
			_tDeliveryTableAdapter = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BackupDataSetBeforeUpdate
	{
		get
		{
			return _backupDataSetBeforeUpdate;
		}
		set
		{
			_backupDataSetBeforeUpdate = value;
		}
	}

	[DebuggerNonUserCode]
	[Browsable(false)]
	public IDbConnection Connection
	{
		get
		{
			if (_connection != null)
			{
				return _connection;
			}
			if (_tEvensTableAdapter != null && _tEvensTableAdapter.Connection != null)
			{
				return _tEvensTableAdapter.Connection;
			}
			if (_tSetingTableAdapter != null && _tSetingTableAdapter.Connection != null)
			{
				return _tSetingTableAdapter.Connection;
			}
			if (_tDeliveryTableAdapter != null && _tDeliveryTableAdapter.Connection != null)
			{
				return _tDeliveryTableAdapter.Connection;
			}
			return null;
		}
		set
		{
			_connection = value;
		}
	}

	[DebuggerNonUserCode]
	[Browsable(false)]
	public int TableAdapterInstanceCount
	{
		get
		{
			int num = 0;
			if (_tEvensTableAdapter != null)
			{
				num++;
			}
			if (_tSetingTableAdapter != null)
			{
				num++;
			}
			if (_tDeliveryTableAdapter != null)
			{
				num++;
			}
			return num;
		}
	}

	[DebuggerNonUserCode]
	private int UpdateUpdatedRows(DataSet1 dataSet, List<DataRow> allChangedRows, List<DataRow> allAddedRows)
	{
		int num = 0;
		if (_tDeliveryTableAdapter != null)
		{
			DataRow[] updatedRows = dataSet.TDelivery.Select(null, null, DataViewRowState.ModifiedCurrent);
			updatedRows = GetRealUpdatedRows(updatedRows, allAddedRows);
			if (updatedRows != null && 0 < updatedRows.Length)
			{
				num += _tDeliveryTableAdapter.Update(updatedRows);
				allChangedRows.AddRange(updatedRows);
			}
		}
		if (_tEvensTableAdapter != null)
		{
			DataRow[] updatedRows = dataSet.TEvens.Select(null, null, DataViewRowState.ModifiedCurrent);
			updatedRows = GetRealUpdatedRows(updatedRows, allAddedRows);
			if (updatedRows != null && 0 < updatedRows.Length)
			{
				num += _tEvensTableAdapter.Update(updatedRows);
				allChangedRows.AddRange(updatedRows);
			}
		}
		if (_tSetingTableAdapter != null)
		{
			DataRow[] updatedRows = dataSet.TSeting.Select(null, null, DataViewRowState.ModifiedCurrent);
			updatedRows = GetRealUpdatedRows(updatedRows, allAddedRows);
			if (updatedRows != null && 0 < updatedRows.Length)
			{
				num += _tSetingTableAdapter.Update(updatedRows);
				allChangedRows.AddRange(updatedRows);
			}
		}
		return num;
	}

	[DebuggerNonUserCode]
	private int UpdateInsertedRows(DataSet1 dataSet, List<DataRow> allAddedRows)
	{
		int num = 0;
		if (_tDeliveryTableAdapter != null)
		{
			DataRow[] array = dataSet.TDelivery.Select(null, null, DataViewRowState.Added);
			if (array != null && 0 < array.Length)
			{
				num += _tDeliveryTableAdapter.Update(array);
				allAddedRows.AddRange(array);
			}
		}
		if (_tEvensTableAdapter != null)
		{
			DataRow[] array = dataSet.TEvens.Select(null, null, DataViewRowState.Added);
			if (array != null && 0 < array.Length)
			{
				num += _tEvensTableAdapter.Update(array);
				allAddedRows.AddRange(array);
			}
		}
		if (_tSetingTableAdapter != null)
		{
			DataRow[] array = dataSet.TSeting.Select(null, null, DataViewRowState.Added);
			if (array != null && 0 < array.Length)
			{
				num += _tSetingTableAdapter.Update(array);
				allAddedRows.AddRange(array);
			}
		}
		return num;
	}

	[DebuggerNonUserCode]
	private int UpdateDeletedRows(DataSet1 dataSet, List<DataRow> allChangedRows)
	{
		int num = 0;
		if (_tSetingTableAdapter != null)
		{
			DataRow[] array = dataSet.TSeting.Select(null, null, DataViewRowState.Deleted);
			if (array != null && 0 < array.Length)
			{
				num += _tSetingTableAdapter.Update(array);
				allChangedRows.AddRange(array);
			}
		}
		if (_tEvensTableAdapter != null)
		{
			DataRow[] array = dataSet.TEvens.Select(null, null, DataViewRowState.Deleted);
			if (array != null && 0 < array.Length)
			{
				num += _tEvensTableAdapter.Update(array);
				allChangedRows.AddRange(array);
			}
		}
		if (_tDeliveryTableAdapter != null)
		{
			DataRow[] array = dataSet.TDelivery.Select(null, null, DataViewRowState.Deleted);
			if (array != null && 0 < array.Length)
			{
				num += _tDeliveryTableAdapter.Update(array);
				allChangedRows.AddRange(array);
			}
		}
		return num;
	}

	[DebuggerNonUserCode]
	private DataRow[] GetRealUpdatedRows(DataRow[] updatedRows, List<DataRow> allAddedRows)
	{
		if (updatedRows == null || updatedRows.Length < 1)
		{
			return updatedRows;
		}
		if (allAddedRows == null || allAddedRows.Count < 1)
		{
			return updatedRows;
		}
		List<DataRow> list = new List<DataRow>();
		foreach (DataRow item in updatedRows)
		{
			if (!allAddedRows.Contains(item))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	[DebuggerNonUserCode]
	public virtual int UpdateAll(DataSet1 dataSet)
	{
		if (dataSet == null)
		{
			throw new ArgumentNullException("dataSet");
		}
		if (!dataSet.HasChanges())
		{
			return 0;
		}
		if (_tEvensTableAdapter != null && !MatchTableAdapterConnection(_tEvensTableAdapter.Connection))
		{
			throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
		}
		if (_tSetingTableAdapter != null && !MatchTableAdapterConnection(_tSetingTableAdapter.Connection))
		{
			throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
		}
		if (_tDeliveryTableAdapter != null && !MatchTableAdapterConnection(_tDeliveryTableAdapter.Connection))
		{
			throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
		}
		IDbConnection connection = Connection;
		if (connection == null)
		{
			throw new ApplicationException("TableAdapterManager contains no connection information. Set each TableAdapterManager TableAdapter property to a valid TableAdapter instance.");
		}
		bool flag = false;
		if ((connection.State & ConnectionState.Broken) == ConnectionState.Broken)
		{
			connection.Close();
		}
		if (connection.State == ConnectionState.Closed)
		{
			connection.Open();
			flag = true;
		}
		IDbTransaction dbTransaction = connection.BeginTransaction();
		if (dbTransaction == null)
		{
			throw new ApplicationException("The transaction cannot begin. The current data connection does not support transactions or the current state is not allowing the transaction to begin.");
		}
		List<DataRow> list = new List<DataRow>();
		List<DataRow> list2 = new List<DataRow>();
		List<DataAdapter> list3 = new List<DataAdapter>();
		Dictionary<object, IDbConnection> dictionary = new Dictionary<object, IDbConnection>();
		int num = 0;
		DataSet dataSet2 = null;
		if (BackupDataSetBeforeUpdate)
		{
			dataSet2 = new DataSet();
			dataSet2.Merge(dataSet);
		}
		try
		{
			if (_tEvensTableAdapter != null)
			{
				dictionary.Add(_tEvensTableAdapter, _tEvensTableAdapter.Connection);
				_tEvensTableAdapter.Connection = (SqlConnection)connection;
				_tEvensTableAdapter.Transaction = (SqlTransaction)dbTransaction;
				if (_tEvensTableAdapter.Adapter.AcceptChangesDuringUpdate)
				{
					_tEvensTableAdapter.Adapter.AcceptChangesDuringUpdate = false;
					list3.Add(_tEvensTableAdapter.Adapter);
				}
			}
			if (_tSetingTableAdapter != null)
			{
				dictionary.Add(_tSetingTableAdapter, _tSetingTableAdapter.Connection);
				_tSetingTableAdapter.Connection = (SqlConnection)connection;
				_tSetingTableAdapter.Transaction = (SqlTransaction)dbTransaction;
				if (_tSetingTableAdapter.Adapter.AcceptChangesDuringUpdate)
				{
					_tSetingTableAdapter.Adapter.AcceptChangesDuringUpdate = false;
					list3.Add(_tSetingTableAdapter.Adapter);
				}
			}
			if (_tDeliveryTableAdapter != null)
			{
				dictionary.Add(_tDeliveryTableAdapter, _tDeliveryTableAdapter.Connection);
				_tDeliveryTableAdapter.Connection = (SqlConnection)connection;
				_tDeliveryTableAdapter.Transaction = (SqlTransaction)dbTransaction;
				if (_tDeliveryTableAdapter.Adapter.AcceptChangesDuringUpdate)
				{
					_tDeliveryTableAdapter.Adapter.AcceptChangesDuringUpdate = false;
					list3.Add(_tDeliveryTableAdapter.Adapter);
				}
			}
			if (UpdateOrder == UpdateOrderOption.UpdateInsertDelete)
			{
				num += UpdateUpdatedRows(dataSet, list, list2);
				num += UpdateInsertedRows(dataSet, list2);
			}
			else
			{
				num += UpdateInsertedRows(dataSet, list2);
				num += UpdateUpdatedRows(dataSet, list, list2);
			}
			num += UpdateDeletedRows(dataSet, list);
			dbTransaction.Commit();
			if (0 < list2.Count)
			{
				DataRow[] array = new DataRow[list2.Count];
				list2.CopyTo(array);
				foreach (DataRow dataRow in array)
				{
					dataRow.AcceptChanges();
				}
			}
			if (0 < list.Count)
			{
				DataRow[] array = new DataRow[list.Count];
				list.CopyTo(array);
				foreach (DataRow dataRow in array)
				{
					dataRow.AcceptChanges();
				}
			}
		}
		catch (Exception ex)
		{
			dbTransaction.Rollback();
			if (BackupDataSetBeforeUpdate)
			{
				Debug.Assert(dataSet2 != null);
				dataSet.Clear();
				dataSet.Merge(dataSet2);
			}
			else if (0 < list2.Count)
			{
				DataRow[] array = new DataRow[list2.Count];
				list2.CopyTo(array);
				foreach (DataRow dataRow in array)
				{
					dataRow.AcceptChanges();
					dataRow.SetAdded();
				}
			}
			throw ex;
		}
		finally
		{
			if (flag)
			{
				connection.Close();
			}
			if (_tEvensTableAdapter != null)
			{
				_tEvensTableAdapter.Connection = (SqlConnection)dictionary[_tEvensTableAdapter];
				_tEvensTableAdapter.Transaction = null;
			}
			if (_tSetingTableAdapter != null)
			{
				_tSetingTableAdapter.Connection = (SqlConnection)dictionary[_tSetingTableAdapter];
				_tSetingTableAdapter.Transaction = null;
			}
			if (_tDeliveryTableAdapter != null)
			{
				_tDeliveryTableAdapter.Connection = (SqlConnection)dictionary[_tDeliveryTableAdapter];
				_tDeliveryTableAdapter.Transaction = null;
			}
			if (0 < list3.Count)
			{
				DataAdapter[] array2 = new DataAdapter[list3.Count];
				list3.CopyTo(array2);
				foreach (DataAdapter dataAdapter in array2)
				{
					dataAdapter.AcceptChangesDuringUpdate = true;
				}
			}
		}
		return num;
	}

	[DebuggerNonUserCode]
	protected virtual void SortSelfReferenceRows(DataRow[] rows, DataRelation relation, bool childFirst)
	{
		Array.Sort(rows, new SelfReferenceComparer(relation, childFirst));
	}

	[DebuggerNonUserCode]
	protected virtual bool MatchTableAdapterConnection(IDbConnection inputConnection)
	{
		if (_connection != null)
		{
			return true;
		}
		if (Connection == null || inputConnection == null)
		{
			return true;
		}
		if (string.Equals(Connection.ConnectionString, inputConnection.ConnectionString, StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}
}
