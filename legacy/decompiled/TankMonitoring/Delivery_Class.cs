using System;
using System.Data;
using TankMonitoring.DataSet1TableAdapters;

namespace TankMonitoring;

internal class Delivery_Class
{
	private TDeliveryTableAdapter delivery = new TDeliveryTableAdapter();

	public DataTable GetDelivery(int id)
	{
		return delivery.GetDeliveryById(id);
	}

	public void insertDelivery(string dStartVol, string dStartTcVol, string dStartWater, string dStartTemp, string dEndVol, string dEndTcVol, string dEndWater, string dEndTemp, string dStartHeight, string dEndHeight, int dTankNo, string DriverName, string TruckNo, string TruckVol, string StartTime, string EndTime, string TotalDelivery, DateTime StartDateTime, DateTime EndDateTime)
	{
		delivery.InsertQuery(dStartVol, dStartTcVol, dStartWater, dStartTemp, dEndVol, dEndTcVol, dEndWater, dEndTemp, dStartHeight, dEndHeight, dTankNo, DriverName, TruckNo, TruckVol, StartTime, EndTime, TotalDelivery, StartDateTime, EndDateTime);
	}

	public void deleteDelivery(int id)
	{
		delivery.DeleteQuery(id);
	}

	public void updateUserInfo(string dDriverName, string dTruckNo, string dTruckVol, int id)
	{
		delivery.UpdateUserInfo(dDriverName, dTruckNo, dTruckVol, id);
	}

	public int checkDelivery(string startTime, string EndTime, int tankNo)
	{
		int.TryParse(delivery.GetDataByTimes(startTime, EndTime, tankNo).ToString(), out var result);
		return result;
	}

	public DataTable GetDeliveryByDateFilter(DateTime date, int TankNumber)
	{
		DateTime now = DateTime.Now;
		return delivery.GetDataByDateFilter(TankNumber, date, now);
	}
}
