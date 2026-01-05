
using System;

using System;

// Electric Scooter Class
public class ElectricScooter : Vehicle
{
    public int maxSpeedLimit { get; set; }

    public ElectricScooter(int id, string model, int battery, int speed)
        : base(id, model, battery)
    {
        maxSpeedLimit = speed;
    }


    public override double CalculateTrip(double perMinuteCost)
    {
        return 1 + (0.15 * perMinuteCost);
    }
}
