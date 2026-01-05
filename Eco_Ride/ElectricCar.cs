
using System;

// Eclectric Car Class
public class ElectricCar : Vehicle
{
    public int seatingCapacity { get; set; }

    public ElectricCar(int id, string model, int battery, int seats)
        : base(id, model, battery)
    {
        seatingCapacity = seats;
    }


    public override double CalculateTrip(double distance)
    {
        return 5 + (0.5 * distance);
    }
}
