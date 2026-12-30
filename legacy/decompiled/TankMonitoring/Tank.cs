using System;
using TankMonitoring.DataSet1TableAdapters;

namespace TankMonitoring;

public class Tank
{
	private TSetingTableAdapter setting = new TSetingTableAdapter();

	private TEvensTableAdapter events = new TEvensTableAdapter();

	public int getTankNumber()
	{
		return setting.GetTankNo().Value;
	}

	public int UpdateData(string sConsulName, string sConnectionType, int sTankNumber, int sDataBitrate, string sTank1, string sTank2, string sTank3, string sTank4, string sTank5, string sTank6, int sBitNumber, string sPriority, int sBitStop, string scontrolsignal, int sSamplespeed, int TankCapacity1, int TankCapacity2, int TankCapacity3, int TankCapacity4, int TankCapacity5, int TankCapacity6, string PortName)
	{
		return setting.UpdateQuery(sConsulName, sConnectionType, sTankNumber, sDataBitrate, sTank1, sTank2, sTank3, sTank4, sTank5, sTank6, sBitNumber, sPriority, sBitStop, scontrolsignal, sSamplespeed, TankCapacity1, TankCapacity2, TankCapacity3, TankCapacity4, TankCapacity5, TankCapacity6, PortName, 1);
	}

	public int insertevents(DateTime date, float volum, int number, float temp, float water)
	{
		return events.InsertQuery(date, volum, number, temp, water);
	}

	public DateTime getMaxDate()
	{
		try
		{
			int value = events.GetMaxID().Value;
			return events.GetDate(value).Value;
		}
		catch (Exception)
		{
			return DateTime.Today;
		}
	}

	public DateTime getMinDate()
	{
		try
		{
			int value = events.GetMinID().Value;
			return events.GetDate(value).Value;
		}
		catch (Exception)
		{
			return DateTime.Today;
		}
	}
}
