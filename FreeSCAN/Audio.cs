
using System.Data;

namespace FreeSCAN
{
	static class Audio
	{
		public static DataTable getSoundDeviceStructure()
		{
			var dt = new DataTable();
			dt.Columns.Add(new DataColumn("Manufacturer"));
			dt.Columns.Add(new DataColumn("Name"));
			dt.Columns.Add(new DataColumn("PNPDeviceID"));
			dt.Columns.Add(new DataColumn("ProductName"));
			return dt;
		}
		public static void addSoundDevice(ref DataTable dt, string Manufacturer, string Name, string PNPDeviceID, string ProductName)
		{
			DataRow dr;
			dr = dt.NewRow();
			dr["Manufacturer"] = Manufacturer;
			dr["Name"] = Name;
			dr["PNPDeviceID"] = PNPDeviceID;
			dr["ProductName"] = ProductName;
			dt.Rows.Add(dr);
		}

		public static void addMotherBoardDevice(ref DataTable dt, string DeviceID, string PrimaryBusType, string SecondaryBusType)
		{
			DataRow dr;
			dr = dt.NewRow();
			dr["DeviceID"] = DeviceID;
			dr["PrimaryBusType"] = PrimaryBusType;
			dr["SecondaryBusType"] = SecondaryBusType;
			dt.Rows.Add(dr);
		}
		public static DataTable getBusStructure()
		{
			var dt = new DataTable();
			dt.Columns.Add(new DataColumn("BusType"));
			dt.Columns.Add(new DataColumn("DeviceID"));
			dt.Columns.Add(new DataColumn("PNPDeviceID"));
			dt.Columns.Add(new DataColumn("SystemName"));
			return dt;
		}
		public static void addBus(ref DataTable dt, string BusType, string DeviceID, string PNPDeviceID, string SystemName)
		{
			DataRow dr;
			dr = dt.NewRow();
			dr["BusType"] = BusType;
			dr["DeviceID"] = DeviceID;
			dr["PNPDeviceID"] = PNPDeviceID;
			dr["SystemName"] = SystemName;
			dt.Rows.Add(dr);
		}

		public static void addRow(ref DataTable dt, string p, string v)
		{
			DataRow dr;
			dr = dt.NewRow();
			dr["Property"] = p;
			dr["Value"] = v;
			dt.Rows.Add(dr);
		}
		public static DataTable getStructure()
		{
			var dt = new DataTable();
			dt.Columns.Add(new DataColumn("Property"));
			dt.Columns.Add(new DataColumn("Value"));
			return dt;
		}

	}
}