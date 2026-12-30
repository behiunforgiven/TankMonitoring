using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace TankMonitoring;

[Serializable]
[DesignerCategory("code")]
[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[XmlRoot("DataSet1")]
[HelpKeyword("vs.data.DataSet")]
[ToolboxItem(true)]
public class DataSet1 : DataSet
{
	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class TDeliveryDataTable : TypedTableBase<TDeliveryRow>
	{
		private DataColumn columndID;

		private DataColumn columndStartVol;

		private DataColumn columndStartTcVol;

		private DataColumn columndStartWater;

		private DataColumn columndStartTemp;

		private DataColumn columndEndVol;

		private DataColumn columndEndTcVol;

		private DataColumn columndEndWater;

		private DataColumn columndEndTemp;

		private DataColumn columndStartHeight;

		private DataColumn columndEndHeight;

		private DataColumn columndTankNo;

		private DataColumn columndDriverName;

		private DataColumn columndTruckNo;

		private DataColumn columndTruckVol;

		private DataColumn columndStartTime;

		private DataColumn columndEndTime;

		private DataColumn columndTotalDelivery;

		private DataColumn columndStartDateTime;

		private DataColumn columndEndDateTime;

		[DebuggerNonUserCode]
		public DataColumn dIDColumn => columndID;

		[DebuggerNonUserCode]
		public DataColumn dStartVolColumn => columndStartVol;

		[DebuggerNonUserCode]
		public DataColumn dStartTcVolColumn => columndStartTcVol;

		[DebuggerNonUserCode]
		public DataColumn dStartWaterColumn => columndStartWater;

		[DebuggerNonUserCode]
		public DataColumn dStartTempColumn => columndStartTemp;

		[DebuggerNonUserCode]
		public DataColumn dEndVolColumn => columndEndVol;

		[DebuggerNonUserCode]
		public DataColumn dEndTcVolColumn => columndEndTcVol;

		[DebuggerNonUserCode]
		public DataColumn dEndWaterColumn => columndEndWater;

		[DebuggerNonUserCode]
		public DataColumn dEndTempColumn => columndEndTemp;

		[DebuggerNonUserCode]
		public DataColumn dStartHeightColumn => columndStartHeight;

		[DebuggerNonUserCode]
		public DataColumn dEndHeightColumn => columndEndHeight;

		[DebuggerNonUserCode]
		public DataColumn dTankNoColumn => columndTankNo;

		[DebuggerNonUserCode]
		public DataColumn dDriverNameColumn => columndDriverName;

		[DebuggerNonUserCode]
		public DataColumn dTruckNoColumn => columndTruckNo;

		[DebuggerNonUserCode]
		public DataColumn dTruckVolColumn => columndTruckVol;

		[DebuggerNonUserCode]
		public DataColumn dStartTimeColumn => columndStartTime;

		[DebuggerNonUserCode]
		public DataColumn dEndTimeColumn => columndEndTime;

		[DebuggerNonUserCode]
		public DataColumn dTotalDeliveryColumn => columndTotalDelivery;

		[DebuggerNonUserCode]
		public DataColumn dStartDateTimeColumn => columndStartDateTime;

		[DebuggerNonUserCode]
		public DataColumn dEndDateTimeColumn => columndEndDateTime;

		[DebuggerNonUserCode]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		public TDeliveryRow this[int index] => (TDeliveryRow)Rows[index];

		public event TDeliveryRowChangeEventHandler TDeliveryRowChanging;

		public event TDeliveryRowChangeEventHandler TDeliveryRowChanged;

		public event TDeliveryRowChangeEventHandler TDeliveryRowDeleting;

		public event TDeliveryRowChangeEventHandler TDeliveryRowDeleted;

		[DebuggerNonUserCode]
		public TDeliveryDataTable()
		{
			TableName = "TDelivery";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		internal TDeliveryDataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		protected TDeliveryDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		public void AddTDeliveryRow(TDeliveryRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		public TDeliveryRow AddTDeliveryRow(string dStartVol, string dStartTcVol, string dStartWater, string dStartTemp, string dEndVol, string dEndTcVol, string dEndWater, string dEndTemp, string dStartHeight, string dEndHeight, int dTankNo, string dDriverName, string dTruckNo, string dTruckVol, string dStartTime, string dEndTime, string dTotalDelivery, DateTime dStartDateTime, DateTime dEndDateTime)
		{
			TDeliveryRow tDeliveryRow = (TDeliveryRow)NewRow();
			object[] itemArray = new object[20]
			{
				null, dStartVol, dStartTcVol, dStartWater, dStartTemp, dEndVol, dEndTcVol, dEndWater, dEndTemp, dStartHeight,
				dEndHeight, dTankNo, dDriverName, dTruckNo, dTruckVol, dStartTime, dEndTime, dTotalDelivery, dStartDateTime, dEndDateTime
			};
			tDeliveryRow.ItemArray = itemArray;
			Rows.Add(tDeliveryRow);
			return tDeliveryRow;
		}

		[DebuggerNonUserCode]
		public TDeliveryRow FindBydID(int dID)
		{
			return (TDeliveryRow)Rows.Find(new object[1] { dID });
		}

		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			TDeliveryDataTable tDeliveryDataTable = (TDeliveryDataTable)base.Clone();
			tDeliveryDataTable.InitVars();
			return tDeliveryDataTable;
		}

		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new TDeliveryDataTable();
		}

		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columndID = Columns["dID"];
			columndStartVol = Columns["dStartVol"];
			columndStartTcVol = Columns["dStartTcVol"];
			columndStartWater = Columns["dStartWater"];
			columndStartTemp = Columns["dStartTemp"];
			columndEndVol = Columns["dEndVol"];
			columndEndTcVol = Columns["dEndTcVol"];
			columndEndWater = Columns["dEndWater"];
			columndEndTemp = Columns["dEndTemp"];
			columndStartHeight = Columns["dStartHeight"];
			columndEndHeight = Columns["dEndHeight"];
			columndTankNo = Columns["dTankNo"];
			columndDriverName = Columns["dDriverName"];
			columndTruckNo = Columns["dTruckNo"];
			columndTruckVol = Columns["dTruckVol"];
			columndStartTime = Columns["dStartTime"];
			columndEndTime = Columns["dEndTime"];
			columndTotalDelivery = Columns["dTotalDelivery"];
			columndStartDateTime = Columns["dStartDateTime"];
			columndEndDateTime = Columns["dEndDateTime"];
		}

		[DebuggerNonUserCode]
		private void InitClass()
		{
			columndID = new DataColumn("dID", typeof(int), null, MappingType.Element);
			Columns.Add(columndID);
			columndStartVol = new DataColumn("dStartVol", typeof(string), null, MappingType.Element);
			Columns.Add(columndStartVol);
			columndStartTcVol = new DataColumn("dStartTcVol", typeof(string), null, MappingType.Element);
			Columns.Add(columndStartTcVol);
			columndStartWater = new DataColumn("dStartWater", typeof(string), null, MappingType.Element);
			Columns.Add(columndStartWater);
			columndStartTemp = new DataColumn("dStartTemp", typeof(string), null, MappingType.Element);
			Columns.Add(columndStartTemp);
			columndEndVol = new DataColumn("dEndVol", typeof(string), null, MappingType.Element);
			Columns.Add(columndEndVol);
			columndEndTcVol = new DataColumn("dEndTcVol", typeof(string), null, MappingType.Element);
			Columns.Add(columndEndTcVol);
			columndEndWater = new DataColumn("dEndWater", typeof(string), null, MappingType.Element);
			Columns.Add(columndEndWater);
			columndEndTemp = new DataColumn("dEndTemp", typeof(string), null, MappingType.Element);
			Columns.Add(columndEndTemp);
			columndStartHeight = new DataColumn("dStartHeight", typeof(string), null, MappingType.Element);
			Columns.Add(columndStartHeight);
			columndEndHeight = new DataColumn("dEndHeight", typeof(string), null, MappingType.Element);
			Columns.Add(columndEndHeight);
			columndTankNo = new DataColumn("dTankNo", typeof(int), null, MappingType.Element);
			Columns.Add(columndTankNo);
			columndDriverName = new DataColumn("dDriverName", typeof(string), null, MappingType.Element);
			Columns.Add(columndDriverName);
			columndTruckNo = new DataColumn("dTruckNo", typeof(string), null, MappingType.Element);
			Columns.Add(columndTruckNo);
			columndTruckVol = new DataColumn("dTruckVol", typeof(string), null, MappingType.Element);
			Columns.Add(columndTruckVol);
			columndStartTime = new DataColumn("dStartTime", typeof(string), null, MappingType.Element);
			Columns.Add(columndStartTime);
			columndEndTime = new DataColumn("dEndTime", typeof(string), null, MappingType.Element);
			Columns.Add(columndEndTime);
			columndTotalDelivery = new DataColumn("dTotalDelivery", typeof(string), null, MappingType.Element);
			Columns.Add(columndTotalDelivery);
			columndStartDateTime = new DataColumn("dStartDateTime", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columndStartDateTime);
			columndEndDateTime = new DataColumn("dEndDateTime", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columndEndDateTime);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columndID }, isPrimaryKey: true));
			columndID.AutoIncrement = true;
			columndID.AutoIncrementSeed = -1L;
			columndID.AutoIncrementStep = -1L;
			columndID.AllowDBNull = false;
			columndID.ReadOnly = true;
			columndID.Unique = true;
			columndStartVol.MaxLength = 50;
			columndStartTcVol.MaxLength = 50;
			columndStartWater.MaxLength = 50;
			columndStartTemp.MaxLength = 50;
			columndEndVol.MaxLength = 50;
			columndEndTcVol.MaxLength = 50;
			columndEndWater.MaxLength = 50;
			columndEndTemp.MaxLength = 50;
			columndStartHeight.MaxLength = 50;
			columndEndHeight.MaxLength = 50;
			columndDriverName.MaxLength = 50;
			columndTruckNo.MaxLength = 50;
			columndTruckVol.MaxLength = 50;
			columndStartTime.MaxLength = 15;
			columndEndTime.MaxLength = 15;
			columndTotalDelivery.MaxLength = 50;
		}

		[DebuggerNonUserCode]
		public TDeliveryRow NewTDeliveryRow()
		{
			return (TDeliveryRow)NewRow();
		}

		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TDeliveryRow(builder);
		}

		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(TDeliveryRow);
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (TDeliveryRowChanged != null)
			{
				TDeliveryRowChanged(this, new TDeliveryRowChangeEvent((TDeliveryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (TDeliveryRowChanging != null)
			{
				TDeliveryRowChanging(this, new TDeliveryRowChangeEvent((TDeliveryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (TDeliveryRowDeleted != null)
			{
				TDeliveryRowDeleted(this, new TDeliveryRowChangeEvent((TDeliveryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (TDeliveryRowDeleting != null)
			{
				TDeliveryRowDeleting(this, new TDeliveryRowChangeEvent((TDeliveryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		public void RemoveTDeliveryRow(TDeliveryRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TDeliveryDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class DataTable1DataTable : TypedTableBase<DataTable1Row>
	{
		private DataColumn columnC1;

		private DataColumn columnVolum;

		private DataColumn columnTankNumber;

		private DataColumn columnTemp;

		private DataColumn columnWater;

		private DataColumn columnLoad;

		private DataColumn columnFarenheit;

		[DebuggerNonUserCode]
		public DataColumn C1Column => columnC1;

		[DebuggerNonUserCode]
		public DataColumn VolumColumn => columnVolum;

		[DebuggerNonUserCode]
		public DataColumn TankNumberColumn => columnTankNumber;

		[DebuggerNonUserCode]
		public DataColumn TempColumn => columnTemp;

		[DebuggerNonUserCode]
		public DataColumn WaterColumn => columnWater;

		[DebuggerNonUserCode]
		public DataColumn LoadColumn => columnLoad;

		[DebuggerNonUserCode]
		public DataColumn FarenheitColumn => columnFarenheit;

		[DebuggerNonUserCode]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		public DataTable1Row this[int index] => (DataTable1Row)Rows[index];

		public event DataTable1RowChangeEventHandler DataTable1RowChanging;

		public event DataTable1RowChangeEventHandler DataTable1RowChanged;

		public event DataTable1RowChangeEventHandler DataTable1RowDeleting;

		public event DataTable1RowChangeEventHandler DataTable1RowDeleted;

		[DebuggerNonUserCode]
		public DataTable1DataTable()
		{
			TableName = "DataTable1";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		internal DataTable1DataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		protected DataTable1DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		public void AddDataTable1Row(DataTable1Row row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		public DataTable1Row AddDataTable1Row(string C1, double Volum, int TankNumber, double Temp, double Water, string Load, string Farenheit)
		{
			DataTable1Row dataTable1Row = (DataTable1Row)NewRow();
			object[] itemArray = new object[7] { C1, Volum, TankNumber, Temp, Water, Load, Farenheit };
			dataTable1Row.ItemArray = itemArray;
			Rows.Add(dataTable1Row);
			return dataTable1Row;
		}

		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			DataTable1DataTable dataTable1DataTable = (DataTable1DataTable)base.Clone();
			dataTable1DataTable.InitVars();
			return dataTable1DataTable;
		}

		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new DataTable1DataTable();
		}

		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnC1 = Columns["C1"];
			columnVolum = Columns["Volum"];
			columnTankNumber = Columns["TankNumber"];
			columnTemp = Columns["Temp"];
			columnWater = Columns["Water"];
			columnLoad = Columns["Load"];
			columnFarenheit = Columns["Farenheit"];
		}

		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnC1 = new DataColumn("C1", typeof(string), null, MappingType.Element);
			Columns.Add(columnC1);
			columnVolum = new DataColumn("Volum", typeof(double), null, MappingType.Element);
			Columns.Add(columnVolum);
			columnTankNumber = new DataColumn("TankNumber", typeof(int), null, MappingType.Element);
			Columns.Add(columnTankNumber);
			columnTemp = new DataColumn("Temp", typeof(double), null, MappingType.Element);
			Columns.Add(columnTemp);
			columnWater = new DataColumn("Water", typeof(double), null, MappingType.Element);
			Columns.Add(columnWater);
			columnLoad = new DataColumn("Load", typeof(string), null, MappingType.Element);
			Columns.Add(columnLoad);
			columnFarenheit = new DataColumn("Farenheit", typeof(string), null, MappingType.Element);
			Columns.Add(columnFarenheit);
		}

		[DebuggerNonUserCode]
		public DataTable1Row NewDataTable1Row()
		{
			return (DataTable1Row)NewRow();
		}

		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DataTable1Row(builder);
		}

		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(DataTable1Row);
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (DataTable1RowChanged != null)
			{
				DataTable1RowChanged(this, new DataTable1RowChangeEvent((DataTable1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (DataTable1RowChanging != null)
			{
				DataTable1RowChanging(this, new DataTable1RowChangeEvent((DataTable1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (DataTable1RowDeleted != null)
			{
				DataTable1RowDeleted(this, new DataTable1RowChangeEvent((DataTable1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (DataTable1RowDeleting != null)
			{
				DataTable1RowDeleting(this, new DataTable1RowChangeEvent((DataTable1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		public void RemoveDataTable1Row(DataTable1Row row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DataTable1DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class TSetingDataTable : TypedTableBase<TSetingRow>
	{
		private DataColumn columnsID;

		private DataColumn columnsConsulName;

		private DataColumn columnsConnectionType;

		private DataColumn columnsTankNumber;

		private DataColumn columnsDataBitrate;

		private DataColumn columnsTank1;

		private DataColumn columnsTank2;

		private DataColumn columnsTank3;

		private DataColumn columnsTank4;

		private DataColumn columnsTank5;

		private DataColumn columnsTank6;

		private DataColumn columnsBitNumber;

		private DataColumn columnsPriority;

		private DataColumn columnsBitStop;

		private DataColumn columnsControlsignal;

		private DataColumn columnsSamplespeed;

		private DataColumn columnsTank1Capacity;

		private DataColumn columnsTank2Capacity;

		private DataColumn columnsTank3Capacity;

		private DataColumn columnsTank4Capacity;

		private DataColumn columnsTank5Capacity;

		private DataColumn columnsTank6Capacity;

		private DataColumn columnsPortName;

		[DebuggerNonUserCode]
		public DataColumn sIDColumn => columnsID;

		[DebuggerNonUserCode]
		public DataColumn sConsulNameColumn => columnsConsulName;

		[DebuggerNonUserCode]
		public DataColumn sConnectionTypeColumn => columnsConnectionType;

		[DebuggerNonUserCode]
		public DataColumn sTankNumberColumn => columnsTankNumber;

		[DebuggerNonUserCode]
		public DataColumn sDataBitrateColumn => columnsDataBitrate;

		[DebuggerNonUserCode]
		public DataColumn sTank1Column => columnsTank1;

		[DebuggerNonUserCode]
		public DataColumn sTank2Column => columnsTank2;

		[DebuggerNonUserCode]
		public DataColumn sTank3Column => columnsTank3;

		[DebuggerNonUserCode]
		public DataColumn sTank4Column => columnsTank4;

		[DebuggerNonUserCode]
		public DataColumn sTank5Column => columnsTank5;

		[DebuggerNonUserCode]
		public DataColumn sTank6Column => columnsTank6;

		[DebuggerNonUserCode]
		public DataColumn sBitNumberColumn => columnsBitNumber;

		[DebuggerNonUserCode]
		public DataColumn sPriorityColumn => columnsPriority;

		[DebuggerNonUserCode]
		public DataColumn sBitStopColumn => columnsBitStop;

		[DebuggerNonUserCode]
		public DataColumn sControlsignalColumn => columnsControlsignal;

		[DebuggerNonUserCode]
		public DataColumn sSamplespeedColumn => columnsSamplespeed;

		[DebuggerNonUserCode]
		public DataColumn sTank1CapacityColumn => columnsTank1Capacity;

		[DebuggerNonUserCode]
		public DataColumn sTank2CapacityColumn => columnsTank2Capacity;

		[DebuggerNonUserCode]
		public DataColumn sTank3CapacityColumn => columnsTank3Capacity;

		[DebuggerNonUserCode]
		public DataColumn sTank4CapacityColumn => columnsTank4Capacity;

		[DebuggerNonUserCode]
		public DataColumn sTank5CapacityColumn => columnsTank5Capacity;

		[DebuggerNonUserCode]
		public DataColumn sTank6CapacityColumn => columnsTank6Capacity;

		[DebuggerNonUserCode]
		public DataColumn sPortNameColumn => columnsPortName;

		[DebuggerNonUserCode]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		public TSetingRow this[int index] => (TSetingRow)Rows[index];

		public event TSetingRowChangeEventHandler TSetingRowChanging;

		public event TSetingRowChangeEventHandler TSetingRowChanged;

		public event TSetingRowChangeEventHandler TSetingRowDeleting;

		public event TSetingRowChangeEventHandler TSetingRowDeleted;

		[DebuggerNonUserCode]
		public TSetingDataTable()
		{
			TableName = "TSeting";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		internal TSetingDataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		protected TSetingDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		public void AddTSetingRow(TSetingRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		public TSetingRow AddTSetingRow(int sID, string sConsulName, string sConnectionType, int sTankNumber, long sDataBitrate, string sTank1, string sTank2, string sTank3, string sTank4, string sTank5, string sTank6, int sBitNumber, string sPriority, int sBitStop, string sControlsignal, int sSamplespeed, int sTank1Capacity, int sTank2Capacity, int sTank3Capacity, int sTank4Capacity, int sTank5Capacity, int sTank6Capacity, string sPortName)
		{
			TSetingRow tSetingRow = (TSetingRow)NewRow();
			object[] itemArray = new object[23]
			{
				sID, sConsulName, sConnectionType, sTankNumber, sDataBitrate, sTank1, sTank2, sTank3, sTank4, sTank5,
				sTank6, sBitNumber, sPriority, sBitStop, sControlsignal, sSamplespeed, sTank1Capacity, sTank2Capacity, sTank3Capacity, sTank4Capacity,
				sTank5Capacity, sTank6Capacity, sPortName
			};
			tSetingRow.ItemArray = itemArray;
			Rows.Add(tSetingRow);
			return tSetingRow;
		}

		[DebuggerNonUserCode]
		public TSetingRow FindBysID(int sID)
		{
			return (TSetingRow)Rows.Find(new object[1] { sID });
		}

		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			TSetingDataTable tSetingDataTable = (TSetingDataTable)base.Clone();
			tSetingDataTable.InitVars();
			return tSetingDataTable;
		}

		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new TSetingDataTable();
		}

		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnsID = Columns["sID"];
			columnsConsulName = Columns["sConsulName"];
			columnsConnectionType = Columns["sConnectionType"];
			columnsTankNumber = Columns["sTankNumber"];
			columnsDataBitrate = Columns["sDataBitrate"];
			columnsTank1 = Columns["sTank1"];
			columnsTank2 = Columns["sTank2"];
			columnsTank3 = Columns["sTank3"];
			columnsTank4 = Columns["sTank4"];
			columnsTank5 = Columns["sTank5"];
			columnsTank6 = Columns["sTank6"];
			columnsBitNumber = Columns["sBitNumber"];
			columnsPriority = Columns["sPriority"];
			columnsBitStop = Columns["sBitStop"];
			columnsControlsignal = Columns["sControlsignal"];
			columnsSamplespeed = Columns["sSamplespeed"];
			columnsTank1Capacity = Columns["sTank1Capacity"];
			columnsTank2Capacity = Columns["sTank2Capacity"];
			columnsTank3Capacity = Columns["sTank3Capacity"];
			columnsTank4Capacity = Columns["sTank4Capacity"];
			columnsTank5Capacity = Columns["sTank5Capacity"];
			columnsTank6Capacity = Columns["sTank6Capacity"];
			columnsPortName = Columns["sPortName"];
		}

		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnsID = new DataColumn("sID", typeof(int), null, MappingType.Element);
			Columns.Add(columnsID);
			columnsConsulName = new DataColumn("sConsulName", typeof(string), null, MappingType.Element);
			Columns.Add(columnsConsulName);
			columnsConnectionType = new DataColumn("sConnectionType", typeof(string), null, MappingType.Element);
			Columns.Add(columnsConnectionType);
			columnsTankNumber = new DataColumn("sTankNumber", typeof(int), null, MappingType.Element);
			Columns.Add(columnsTankNumber);
			columnsDataBitrate = new DataColumn("sDataBitrate", typeof(long), null, MappingType.Element);
			Columns.Add(columnsDataBitrate);
			columnsTank1 = new DataColumn("sTank1", typeof(string), null, MappingType.Element);
			Columns.Add(columnsTank1);
			columnsTank2 = new DataColumn("sTank2", typeof(string), null, MappingType.Element);
			Columns.Add(columnsTank2);
			columnsTank3 = new DataColumn("sTank3", typeof(string), null, MappingType.Element);
			Columns.Add(columnsTank3);
			columnsTank4 = new DataColumn("sTank4", typeof(string), null, MappingType.Element);
			Columns.Add(columnsTank4);
			columnsTank5 = new DataColumn("sTank5", typeof(string), null, MappingType.Element);
			Columns.Add(columnsTank5);
			columnsTank6 = new DataColumn("sTank6", typeof(string), null, MappingType.Element);
			Columns.Add(columnsTank6);
			columnsBitNumber = new DataColumn("sBitNumber", typeof(int), null, MappingType.Element);
			Columns.Add(columnsBitNumber);
			columnsPriority = new DataColumn("sPriority", typeof(string), null, MappingType.Element);
			Columns.Add(columnsPriority);
			columnsBitStop = new DataColumn("sBitStop", typeof(int), null, MappingType.Element);
			Columns.Add(columnsBitStop);
			columnsControlsignal = new DataColumn("sControlsignal", typeof(string), null, MappingType.Element);
			Columns.Add(columnsControlsignal);
			columnsSamplespeed = new DataColumn("sSamplespeed", typeof(int), null, MappingType.Element);
			Columns.Add(columnsSamplespeed);
			columnsTank1Capacity = new DataColumn("sTank1Capacity", typeof(int), null, MappingType.Element);
			Columns.Add(columnsTank1Capacity);
			columnsTank2Capacity = new DataColumn("sTank2Capacity", typeof(int), null, MappingType.Element);
			Columns.Add(columnsTank2Capacity);
			columnsTank3Capacity = new DataColumn("sTank3Capacity", typeof(int), null, MappingType.Element);
			Columns.Add(columnsTank3Capacity);
			columnsTank4Capacity = new DataColumn("sTank4Capacity", typeof(int), null, MappingType.Element);
			Columns.Add(columnsTank4Capacity);
			columnsTank5Capacity = new DataColumn("sTank5Capacity", typeof(int), null, MappingType.Element);
			Columns.Add(columnsTank5Capacity);
			columnsTank6Capacity = new DataColumn("sTank6Capacity", typeof(int), null, MappingType.Element);
			Columns.Add(columnsTank6Capacity);
			columnsPortName = new DataColumn("sPortName", typeof(string), null, MappingType.Element);
			Columns.Add(columnsPortName);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnsID }, isPrimaryKey: true));
			columnsID.AllowDBNull = false;
			columnsID.Unique = true;
			columnsConsulName.MaxLength = 50;
			columnsConnectionType.MaxLength = 50;
			columnsTank1.MaxLength = 50;
			columnsTank2.MaxLength = 50;
			columnsTank3.MaxLength = 50;
			columnsTank4.MaxLength = 50;
			columnsTank5.MaxLength = 50;
			columnsTank6.MaxLength = 50;
			columnsPriority.MaxLength = 50;
			columnsControlsignal.MaxLength = 50;
			columnsPortName.MaxLength = 50;
		}

		[DebuggerNonUserCode]
		public TSetingRow NewTSetingRow()
		{
			return (TSetingRow)NewRow();
		}

		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TSetingRow(builder);
		}

		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(TSetingRow);
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (TSetingRowChanged != null)
			{
				TSetingRowChanged(this, new TSetingRowChangeEvent((TSetingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (TSetingRowChanging != null)
			{
				TSetingRowChanging(this, new TSetingRowChangeEvent((TSetingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (TSetingRowDeleted != null)
			{
				TSetingRowDeleted(this, new TSetingRowChangeEvent((TSetingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (TSetingRowDeleting != null)
			{
				TSetingRowDeleting(this, new TSetingRowChangeEvent((TSetingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		public void RemoveTSetingRow(TSetingRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TSetingDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TEvensDataTable : TypedTableBase<TEvensRow>
	{
		private DataColumn columnID;

		private DataColumn columnDateAndTime;

		private DataColumn columnVolum;

		private DataColumn columnTankNumber;

		private DataColumn columnTemp;

		private DataColumn columnWater;

		[DebuggerNonUserCode]
		public DataColumn IDColumn => columnID;

		[DebuggerNonUserCode]
		public DataColumn DateAndTimeColumn => columnDateAndTime;

		[DebuggerNonUserCode]
		public DataColumn VolumColumn => columnVolum;

		[DebuggerNonUserCode]
		public DataColumn TankNumberColumn => columnTankNumber;

		[DebuggerNonUserCode]
		public DataColumn TempColumn => columnTemp;

		[DebuggerNonUserCode]
		public DataColumn WaterColumn => columnWater;

		[Browsable(false)]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		public TEvensRow this[int index] => (TEvensRow)Rows[index];

		public event TEvensRowChangeEventHandler TEvensRowChanging;

		public event TEvensRowChangeEventHandler TEvensRowChanged;

		public event TEvensRowChangeEventHandler TEvensRowDeleting;

		public event TEvensRowChangeEventHandler TEvensRowDeleted;

		[DebuggerNonUserCode]
		public TEvensDataTable()
		{
			TableName = "TEvens";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		internal TEvensDataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		protected TEvensDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		public void AddTEvensRow(TEvensRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		public TEvensRow AddTEvensRow(DateTime DateAndTime, double Volum, int TankNumber, double Temp, double Water)
		{
			TEvensRow tEvensRow = (TEvensRow)NewRow();
			object[] itemArray = new object[6] { null, DateAndTime, Volum, TankNumber, Temp, Water };
			tEvensRow.ItemArray = itemArray;
			Rows.Add(tEvensRow);
			return tEvensRow;
		}

		[DebuggerNonUserCode]
		public TEvensRow FindByID(int ID)
		{
			return (TEvensRow)Rows.Find(new object[1] { ID });
		}

		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			TEvensDataTable tEvensDataTable = (TEvensDataTable)base.Clone();
			tEvensDataTable.InitVars();
			return tEvensDataTable;
		}

		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new TEvensDataTable();
		}

		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnID = Columns["ID"];
			columnDateAndTime = Columns["DateAndTime"];
			columnVolum = Columns["Volum"];
			columnTankNumber = Columns["TankNumber"];
			columnTemp = Columns["Temp"];
			columnWater = Columns["Water"];
		}

		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnID = new DataColumn("ID", typeof(int), null, MappingType.Element);
			Columns.Add(columnID);
			columnDateAndTime = new DataColumn("DateAndTime", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnDateAndTime);
			columnVolum = new DataColumn("Volum", typeof(double), null, MappingType.Element);
			Columns.Add(columnVolum);
			columnTankNumber = new DataColumn("TankNumber", typeof(int), null, MappingType.Element);
			Columns.Add(columnTankNumber);
			columnTemp = new DataColumn("Temp", typeof(double), null, MappingType.Element);
			Columns.Add(columnTemp);
			columnWater = new DataColumn("Water", typeof(double), null, MappingType.Element);
			Columns.Add(columnWater);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnID }, isPrimaryKey: true));
			columnID.AutoIncrement = true;
			columnID.AutoIncrementSeed = -1L;
			columnID.AutoIncrementStep = -1L;
			columnID.AllowDBNull = false;
			columnID.ReadOnly = true;
			columnID.Unique = true;
		}

		[DebuggerNonUserCode]
		public TEvensRow NewTEvensRow()
		{
			return (TEvensRow)NewRow();
		}

		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TEvensRow(builder);
		}

		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(TEvensRow);
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (TEvensRowChanged != null)
			{
				TEvensRowChanged(this, new TEvensRowChangeEvent((TEvensRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (TEvensRowChanging != null)
			{
				TEvensRowChanging(this, new TEvensRowChangeEvent((TEvensRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (TEvensRowDeleted != null)
			{
				TEvensRowDeleted(this, new TEvensRowChangeEvent((TEvensRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (TEvensRowDeleting != null)
			{
				TEvensRowDeleting(this, new TEvensRowChangeEvent((TEvensRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		public void RemoveTEvensRow(TEvensRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TEvensDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public delegate void TEvensRowChangeEventHandler(object sender, TEvensRowChangeEvent e);

	public delegate void TSetingRowChangeEventHandler(object sender, TSetingRowChangeEvent e);

	public delegate void TDeliveryRowChangeEventHandler(object sender, TDeliveryRowChangeEvent e);

	public delegate void DataTable1RowChangeEventHandler(object sender, DataTable1RowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class TEvensRow : DataRow
	{
		private TEvensDataTable tableTEvens;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return (int)base[tableTEvens.IDColumn];
			}
			set
			{
				base[tableTEvens.IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public DateTime DateAndTime
		{
			get
			{
				try
				{
					return (DateTime)base[tableTEvens.DateAndTimeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'DateAndTime' in table 'TEvens' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTEvens.DateAndTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public double Volum
		{
			get
			{
				try
				{
					return (double)base[tableTEvens.VolumColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Volum' in table 'TEvens' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTEvens.VolumColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int TankNumber
		{
			get
			{
				try
				{
					return (int)base[tableTEvens.TankNumberColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TankNumber' in table 'TEvens' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTEvens.TankNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public double Temp
		{
			get
			{
				try
				{
					return (double)base[tableTEvens.TempColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Temp' in table 'TEvens' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTEvens.TempColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public double Water
		{
			get
			{
				try
				{
					return (double)base[tableTEvens.WaterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Water' in table 'TEvens' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTEvens.WaterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		internal TEvensRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTEvens = (TEvensDataTable)Table;
		}

		[DebuggerNonUserCode]
		public bool IsDateAndTimeNull()
		{
			return IsNull(tableTEvens.DateAndTimeColumn);
		}

		[DebuggerNonUserCode]
		public void SetDateAndTimeNull()
		{
			base[tableTEvens.DateAndTimeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsVolumNull()
		{
			return IsNull(tableTEvens.VolumColumn);
		}

		[DebuggerNonUserCode]
		public void SetVolumNull()
		{
			base[tableTEvens.VolumColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsTankNumberNull()
		{
			return IsNull(tableTEvens.TankNumberColumn);
		}

		[DebuggerNonUserCode]
		public void SetTankNumberNull()
		{
			base[tableTEvens.TankNumberColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsTempNull()
		{
			return IsNull(tableTEvens.TempColumn);
		}

		[DebuggerNonUserCode]
		public void SetTempNull()
		{
			base[tableTEvens.TempColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsWaterNull()
		{
			return IsNull(tableTEvens.WaterColumn);
		}

		[DebuggerNonUserCode]
		public void SetWaterNull()
		{
			base[tableTEvens.WaterColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class TSetingRow : DataRow
	{
		private TSetingDataTable tableTSeting;

		[DebuggerNonUserCode]
		public int sID
		{
			get
			{
				return (int)base[tableTSeting.sIDColumn];
			}
			set
			{
				base[tableTSeting.sIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sConsulName
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sConsulNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sConsulName' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sConsulNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sConnectionType
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sConnectionTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sConnectionType' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sConnectionTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sTankNumber
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sTankNumberColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTankNumber' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTankNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public long sDataBitrate
		{
			get
			{
				try
				{
					return (long)base[tableTSeting.sDataBitrateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sDataBitrate' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sDataBitrateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sTank1
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sTank1Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank1' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sTank2
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sTank2Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank2' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sTank3
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sTank3Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank3' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank3Column] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sTank4
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sTank4Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank4' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank4Column] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sTank5
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sTank5Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank5' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank5Column] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sTank6
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sTank6Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank6' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank6Column] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sBitNumber
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sBitNumberColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sBitNumber' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sBitNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sPriority
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sPriorityColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sPriority' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sPriorityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sBitStop
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sBitStopColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sBitStop' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sBitStopColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sControlsignal
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sControlsignalColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sControlsignal' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sControlsignalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sSamplespeed
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sSamplespeedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sSamplespeed' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sSamplespeedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sTank1Capacity
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sTank1CapacityColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank1Capacity' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank1CapacityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sTank2Capacity
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sTank2CapacityColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank2Capacity' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank2CapacityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sTank3Capacity
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sTank3CapacityColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank3Capacity' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank3CapacityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sTank4Capacity
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sTank4CapacityColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank4Capacity' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank4CapacityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sTank5Capacity
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sTank5CapacityColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank5Capacity' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank5CapacityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int sTank6Capacity
		{
			get
			{
				try
				{
					return (int)base[tableTSeting.sTank6CapacityColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sTank6Capacity' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sTank6CapacityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string sPortName
		{
			get
			{
				try
				{
					return (string)base[tableTSeting.sPortNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'sPortName' in table 'TSeting' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTSeting.sPortNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		internal TSetingRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTSeting = (TSetingDataTable)Table;
		}

		[DebuggerNonUserCode]
		public bool IssConsulNameNull()
		{
			return IsNull(tableTSeting.sConsulNameColumn);
		}

		[DebuggerNonUserCode]
		public void SetsConsulNameNull()
		{
			base[tableTSeting.sConsulNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssConnectionTypeNull()
		{
			return IsNull(tableTSeting.sConnectionTypeColumn);
		}

		[DebuggerNonUserCode]
		public void SetsConnectionTypeNull()
		{
			base[tableTSeting.sConnectionTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTankNumberNull()
		{
			return IsNull(tableTSeting.sTankNumberColumn);
		}

		[DebuggerNonUserCode]
		public void SetsTankNumberNull()
		{
			base[tableTSeting.sTankNumberColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssDataBitrateNull()
		{
			return IsNull(tableTSeting.sDataBitrateColumn);
		}

		[DebuggerNonUserCode]
		public void SetsDataBitrateNull()
		{
			base[tableTSeting.sDataBitrateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank1Null()
		{
			return IsNull(tableTSeting.sTank1Column);
		}

		[DebuggerNonUserCode]
		public void SetsTank1Null()
		{
			base[tableTSeting.sTank1Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank2Null()
		{
			return IsNull(tableTSeting.sTank2Column);
		}

		[DebuggerNonUserCode]
		public void SetsTank2Null()
		{
			base[tableTSeting.sTank2Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank3Null()
		{
			return IsNull(tableTSeting.sTank3Column);
		}

		[DebuggerNonUserCode]
		public void SetsTank3Null()
		{
			base[tableTSeting.sTank3Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank4Null()
		{
			return IsNull(tableTSeting.sTank4Column);
		}

		[DebuggerNonUserCode]
		public void SetsTank4Null()
		{
			base[tableTSeting.sTank4Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank5Null()
		{
			return IsNull(tableTSeting.sTank5Column);
		}

		[DebuggerNonUserCode]
		public void SetsTank5Null()
		{
			base[tableTSeting.sTank5Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank6Null()
		{
			return IsNull(tableTSeting.sTank6Column);
		}

		[DebuggerNonUserCode]
		public void SetsTank6Null()
		{
			base[tableTSeting.sTank6Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssBitNumberNull()
		{
			return IsNull(tableTSeting.sBitNumberColumn);
		}

		[DebuggerNonUserCode]
		public void SetsBitNumberNull()
		{
			base[tableTSeting.sBitNumberColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssPriorityNull()
		{
			return IsNull(tableTSeting.sPriorityColumn);
		}

		[DebuggerNonUserCode]
		public void SetsPriorityNull()
		{
			base[tableTSeting.sPriorityColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssBitStopNull()
		{
			return IsNull(tableTSeting.sBitStopColumn);
		}

		[DebuggerNonUserCode]
		public void SetsBitStopNull()
		{
			base[tableTSeting.sBitStopColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssControlsignalNull()
		{
			return IsNull(tableTSeting.sControlsignalColumn);
		}

		[DebuggerNonUserCode]
		public void SetsControlsignalNull()
		{
			base[tableTSeting.sControlsignalColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssSamplespeedNull()
		{
			return IsNull(tableTSeting.sSamplespeedColumn);
		}

		[DebuggerNonUserCode]
		public void SetsSamplespeedNull()
		{
			base[tableTSeting.sSamplespeedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank1CapacityNull()
		{
			return IsNull(tableTSeting.sTank1CapacityColumn);
		}

		[DebuggerNonUserCode]
		public void SetsTank1CapacityNull()
		{
			base[tableTSeting.sTank1CapacityColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank2CapacityNull()
		{
			return IsNull(tableTSeting.sTank2CapacityColumn);
		}

		[DebuggerNonUserCode]
		public void SetsTank2CapacityNull()
		{
			base[tableTSeting.sTank2CapacityColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank3CapacityNull()
		{
			return IsNull(tableTSeting.sTank3CapacityColumn);
		}

		[DebuggerNonUserCode]
		public void SetsTank3CapacityNull()
		{
			base[tableTSeting.sTank3CapacityColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank4CapacityNull()
		{
			return IsNull(tableTSeting.sTank4CapacityColumn);
		}

		[DebuggerNonUserCode]
		public void SetsTank4CapacityNull()
		{
			base[tableTSeting.sTank4CapacityColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank5CapacityNull()
		{
			return IsNull(tableTSeting.sTank5CapacityColumn);
		}

		[DebuggerNonUserCode]
		public void SetsTank5CapacityNull()
		{
			base[tableTSeting.sTank5CapacityColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssTank6CapacityNull()
		{
			return IsNull(tableTSeting.sTank6CapacityColumn);
		}

		[DebuggerNonUserCode]
		public void SetsTank6CapacityNull()
		{
			base[tableTSeting.sTank6CapacityColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IssPortNameNull()
		{
			return IsNull(tableTSeting.sPortNameColumn);
		}

		[DebuggerNonUserCode]
		public void SetsPortNameNull()
		{
			base[tableTSeting.sPortNameColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class TDeliveryRow : DataRow
	{
		private TDeliveryDataTable tableTDelivery;

		[DebuggerNonUserCode]
		public int dID
		{
			get
			{
				return (int)base[tableTDelivery.dIDColumn];
			}
			set
			{
				base[tableTDelivery.dIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dStartVol
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dStartVolColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dStartVol' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dStartVolColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dStartTcVol
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dStartTcVolColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dStartTcVol' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dStartTcVolColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dStartWater
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dStartWaterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dStartWater' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dStartWaterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dStartTemp
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dStartTempColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dStartTemp' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dStartTempColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dEndVol
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dEndVolColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dEndVol' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dEndVolColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dEndTcVol
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dEndTcVolColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dEndTcVol' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dEndTcVolColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dEndWater
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dEndWaterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dEndWater' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dEndWaterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dEndTemp
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dEndTempColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dEndTemp' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dEndTempColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dStartHeight
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dStartHeightColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dStartHeight' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dStartHeightColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dEndHeight
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dEndHeightColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dEndHeight' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dEndHeightColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int dTankNo
		{
			get
			{
				try
				{
					return (int)base[tableTDelivery.dTankNoColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dTankNo' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dTankNoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dDriverName
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dDriverNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dDriverName' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dDriverNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dTruckNo
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dTruckNoColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dTruckNo' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dTruckNoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dTruckVol
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dTruckVolColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dTruckVol' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dTruckVolColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dStartTime
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dStartTimeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dStartTime' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dStartTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dEndTime
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dEndTimeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dEndTime' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dEndTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string dTotalDelivery
		{
			get
			{
				try
				{
					return (string)base[tableTDelivery.dTotalDeliveryColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dTotalDelivery' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dTotalDeliveryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public DateTime dStartDateTime
		{
			get
			{
				try
				{
					return (DateTime)base[tableTDelivery.dStartDateTimeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dStartDateTime' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dStartDateTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public DateTime dEndDateTime
		{
			get
			{
				try
				{
					return (DateTime)base[tableTDelivery.dEndDateTimeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'dEndDateTime' in table 'TDelivery' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTDelivery.dEndDateTimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		internal TDeliveryRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTDelivery = (TDeliveryDataTable)Table;
		}

		[DebuggerNonUserCode]
		public bool IsdStartVolNull()
		{
			return IsNull(tableTDelivery.dStartVolColumn);
		}

		[DebuggerNonUserCode]
		public void SetdStartVolNull()
		{
			base[tableTDelivery.dStartVolColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdStartTcVolNull()
		{
			return IsNull(tableTDelivery.dStartTcVolColumn);
		}

		[DebuggerNonUserCode]
		public void SetdStartTcVolNull()
		{
			base[tableTDelivery.dStartTcVolColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdStartWaterNull()
		{
			return IsNull(tableTDelivery.dStartWaterColumn);
		}

		[DebuggerNonUserCode]
		public void SetdStartWaterNull()
		{
			base[tableTDelivery.dStartWaterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdStartTempNull()
		{
			return IsNull(tableTDelivery.dStartTempColumn);
		}

		[DebuggerNonUserCode]
		public void SetdStartTempNull()
		{
			base[tableTDelivery.dStartTempColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdEndVolNull()
		{
			return IsNull(tableTDelivery.dEndVolColumn);
		}

		[DebuggerNonUserCode]
		public void SetdEndVolNull()
		{
			base[tableTDelivery.dEndVolColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdEndTcVolNull()
		{
			return IsNull(tableTDelivery.dEndTcVolColumn);
		}

		[DebuggerNonUserCode]
		public void SetdEndTcVolNull()
		{
			base[tableTDelivery.dEndTcVolColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdEndWaterNull()
		{
			return IsNull(tableTDelivery.dEndWaterColumn);
		}

		[DebuggerNonUserCode]
		public void SetdEndWaterNull()
		{
			base[tableTDelivery.dEndWaterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdEndTempNull()
		{
			return IsNull(tableTDelivery.dEndTempColumn);
		}

		[DebuggerNonUserCode]
		public void SetdEndTempNull()
		{
			base[tableTDelivery.dEndTempColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdStartHeightNull()
		{
			return IsNull(tableTDelivery.dStartHeightColumn);
		}

		[DebuggerNonUserCode]
		public void SetdStartHeightNull()
		{
			base[tableTDelivery.dStartHeightColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdEndHeightNull()
		{
			return IsNull(tableTDelivery.dEndHeightColumn);
		}

		[DebuggerNonUserCode]
		public void SetdEndHeightNull()
		{
			base[tableTDelivery.dEndHeightColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdTankNoNull()
		{
			return IsNull(tableTDelivery.dTankNoColumn);
		}

		[DebuggerNonUserCode]
		public void SetdTankNoNull()
		{
			base[tableTDelivery.dTankNoColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdDriverNameNull()
		{
			return IsNull(tableTDelivery.dDriverNameColumn);
		}

		[DebuggerNonUserCode]
		public void SetdDriverNameNull()
		{
			base[tableTDelivery.dDriverNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdTruckNoNull()
		{
			return IsNull(tableTDelivery.dTruckNoColumn);
		}

		[DebuggerNonUserCode]
		public void SetdTruckNoNull()
		{
			base[tableTDelivery.dTruckNoColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdTruckVolNull()
		{
			return IsNull(tableTDelivery.dTruckVolColumn);
		}

		[DebuggerNonUserCode]
		public void SetdTruckVolNull()
		{
			base[tableTDelivery.dTruckVolColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdStartTimeNull()
		{
			return IsNull(tableTDelivery.dStartTimeColumn);
		}

		[DebuggerNonUserCode]
		public void SetdStartTimeNull()
		{
			base[tableTDelivery.dStartTimeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdEndTimeNull()
		{
			return IsNull(tableTDelivery.dEndTimeColumn);
		}

		[DebuggerNonUserCode]
		public void SetdEndTimeNull()
		{
			base[tableTDelivery.dEndTimeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdTotalDeliveryNull()
		{
			return IsNull(tableTDelivery.dTotalDeliveryColumn);
		}

		[DebuggerNonUserCode]
		public void SetdTotalDeliveryNull()
		{
			base[tableTDelivery.dTotalDeliveryColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdStartDateTimeNull()
		{
			return IsNull(tableTDelivery.dStartDateTimeColumn);
		}

		[DebuggerNonUserCode]
		public void SetdStartDateTimeNull()
		{
			base[tableTDelivery.dStartDateTimeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsdEndDateTimeNull()
		{
			return IsNull(tableTDelivery.dEndDateTimeColumn);
		}

		[DebuggerNonUserCode]
		public void SetdEndDateTimeNull()
		{
			base[tableTDelivery.dEndDateTimeColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class DataTable1Row : DataRow
	{
		private DataTable1DataTable tableDataTable1;

		[DebuggerNonUserCode]
		public string C1
		{
			get
			{
				try
				{
					return (string)base[tableDataTable1.C1Column];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'C1' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDataTable1.C1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		public double Volum
		{
			get
			{
				try
				{
					return (double)base[tableDataTable1.VolumColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Volum' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDataTable1.VolumColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public int TankNumber
		{
			get
			{
				try
				{
					return (int)base[tableDataTable1.TankNumberColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TankNumber' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDataTable1.TankNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public double Temp
		{
			get
			{
				try
				{
					return (double)base[tableDataTable1.TempColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Temp' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDataTable1.TempColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public double Water
		{
			get
			{
				try
				{
					return (double)base[tableDataTable1.WaterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Water' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDataTable1.WaterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string Load
		{
			get
			{
				try
				{
					return (string)base[tableDataTable1.LoadColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Load' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDataTable1.LoadColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string Farenheit
		{
			get
			{
				try
				{
					return (string)base[tableDataTable1.FarenheitColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'Farenheit' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDataTable1.FarenheitColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		internal DataTable1Row(DataRowBuilder rb)
			: base(rb)
		{
			tableDataTable1 = (DataTable1DataTable)Table;
		}

		[DebuggerNonUserCode]
		public bool IsC1Null()
		{
			return IsNull(tableDataTable1.C1Column);
		}

		[DebuggerNonUserCode]
		public void SetC1Null()
		{
			base[tableDataTable1.C1Column] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsVolumNull()
		{
			return IsNull(tableDataTable1.VolumColumn);
		}

		[DebuggerNonUserCode]
		public void SetVolumNull()
		{
			base[tableDataTable1.VolumColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsTankNumberNull()
		{
			return IsNull(tableDataTable1.TankNumberColumn);
		}

		[DebuggerNonUserCode]
		public void SetTankNumberNull()
		{
			base[tableDataTable1.TankNumberColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsTempNull()
		{
			return IsNull(tableDataTable1.TempColumn);
		}

		[DebuggerNonUserCode]
		public void SetTempNull()
		{
			base[tableDataTable1.TempColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsWaterNull()
		{
			return IsNull(tableDataTable1.WaterColumn);
		}

		[DebuggerNonUserCode]
		public void SetWaterNull()
		{
			base[tableDataTable1.WaterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsLoadNull()
		{
			return IsNull(tableDataTable1.LoadColumn);
		}

		[DebuggerNonUserCode]
		public void SetLoadNull()
		{
			base[tableDataTable1.LoadColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		public bool IsFarenheitNull()
		{
			return IsNull(tableDataTable1.FarenheitColumn);
		}

		[DebuggerNonUserCode]
		public void SetFarenheitNull()
		{
			base[tableDataTable1.FarenheitColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class TEvensRowChangeEvent : EventArgs
	{
		private TEvensRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		public TEvensRow Row => eventRow;

		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		public TEvensRowChangeEvent(TEvensRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class TSetingRowChangeEvent : EventArgs
	{
		private TSetingRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		public TSetingRow Row => eventRow;

		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		public TSetingRowChangeEvent(TSetingRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class TDeliveryRowChangeEvent : EventArgs
	{
		private TDeliveryRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		public TDeliveryRow Row => eventRow;

		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		public TDeliveryRowChangeEvent(TDeliveryRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class DataTable1RowChangeEvent : EventArgs
	{
		private DataTable1Row eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		public DataTable1Row Row => eventRow;

		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		public DataTable1RowChangeEvent(DataTable1Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TEvensDataTable tableTEvens;

	private TSetingDataTable tableTSeting;

	private TDeliveryDataTable tableTDelivery;

	private DataTable1DataTable tableDataTable1;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[DebuggerNonUserCode]
	public TEvensDataTable TEvens => tableTEvens;

	[DebuggerNonUserCode]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public TSetingDataTable TSeting => tableTSeting;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[DebuggerNonUserCode]
	[Browsable(false)]
	public TDeliveryDataTable TDelivery => tableTDelivery;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public DataTable1DataTable DataTable1 => tableDataTable1;

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[DebuggerNonUserCode]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new DataTableCollection Tables => base.Tables;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[DebuggerNonUserCode]
	public new DataRelationCollection Relations => base.Relations;

	[DebuggerNonUserCode]
	public DataSet1()
	{
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	protected DataSet1(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = (string)info.GetValue("XmlSchema", typeof(string));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["TEvens"] != null)
			{
				base.Tables.Add(new TEvensDataTable(dataSet.Tables["TEvens"]));
			}
			if (dataSet.Tables["TSeting"] != null)
			{
				base.Tables.Add(new TSetingDataTable(dataSet.Tables["TSeting"]));
			}
			if (dataSet.Tables["TDelivery"] != null)
			{
				base.Tables.Add(new TDeliveryDataTable(dataSet.Tables["TDelivery"]));
			}
			if (dataSet.Tables["DataTable1"] != null)
			{
				base.Tables.Add(new DataTable1DataTable(dataSet.Tables["DataTable1"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[DebuggerNonUserCode]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	public override DataSet Clone()
	{
		DataSet1 dataSet = (DataSet1)base.Clone();
		dataSet.InitVars();
		dataSet.SchemaSerializationMode = SchemaSerializationMode;
		return dataSet;
	}

	[DebuggerNonUserCode]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["TEvens"] != null)
			{
				base.Tables.Add(new TEvensDataTable(dataSet.Tables["TEvens"]));
			}
			if (dataSet.Tables["TSeting"] != null)
			{
				base.Tables.Add(new TSetingDataTable(dataSet.Tables["TSeting"]));
			}
			if (dataSet.Tables["TDelivery"] != null)
			{
				base.Tables.Add(new TDeliveryDataTable(dataSet.Tables["TDelivery"]));
			}
			if (dataSet.Tables["DataTable1"] != null)
			{
				base.Tables.Add(new DataTable1DataTable(dataSet.Tables["DataTable1"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	internal void InitVars(bool initTable)
	{
		tableTEvens = (TEvensDataTable)base.Tables["TEvens"];
		if (initTable && tableTEvens != null)
		{
			tableTEvens.InitVars();
		}
		tableTSeting = (TSetingDataTable)base.Tables["TSeting"];
		if (initTable && tableTSeting != null)
		{
			tableTSeting.InitVars();
		}
		tableTDelivery = (TDeliveryDataTable)base.Tables["TDelivery"];
		if (initTable && tableTDelivery != null)
		{
			tableTDelivery.InitVars();
		}
		tableDataTable1 = (DataTable1DataTable)base.Tables["DataTable1"];
		if (initTable && tableDataTable1 != null)
		{
			tableDataTable1.InitVars();
		}
	}

	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "DataSet1";
		Prefix = "";
		Namespace = "http://tempuri.org/DataSet1.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTEvens = new TEvensDataTable();
		base.Tables.Add(tableTEvens);
		tableTSeting = new TSetingDataTable();
		base.Tables.Add(tableTSeting);
		tableTDelivery = new TDeliveryDataTable();
		base.Tables.Add(tableTDelivery);
		tableDataTable1 = new DataTable1DataTable();
		base.Tables.Add(tableDataTable1);
	}

	[DebuggerNonUserCode]
	private bool ShouldSerializeTEvens()
	{
		return false;
	}

	[DebuggerNonUserCode]
	private bool ShouldSerializeTSeting()
	{
		return false;
	}

	[DebuggerNonUserCode]
	private bool ShouldSerializeTDelivery()
	{
		return false;
	}

	[DebuggerNonUserCode]
	private bool ShouldSerializeDataTable1()
	{
		return false;
	}

	[DebuggerNonUserCode]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		DataSet1 dataSet = new DataSet1();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
