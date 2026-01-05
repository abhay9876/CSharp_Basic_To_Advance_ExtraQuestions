using System;

// Vehicle Class
public abstract class Vehicle
{
	public int vehicle_id { get; set; }
	public string vehicle_Model { get; set; }
	private int battery;
	private string maintainStatus;

	public Vehicle(int id, string model,int battery)
	{
		vehicle_id = id;
		vehicle_Model = model;
		SetBattery(battery);
	}

	// Getter
	public string GetMaintain()
	{
		return maintainStatus;
	}

	// setter
	public void SetMaintain(string status)
	{
		maintainStatus = status;
	}

	public void SetBattery(int bat)
	{
		if(bat <0 || bat > 100)
		{
			Console.WriteLine("Battery must be between 0 to 100");
		}
		else
		{
			battery = bat;
		}
	}

	// Abstract Method for Calculate the trip cost 
	public abstract double CalculateTrip(double value);
}
