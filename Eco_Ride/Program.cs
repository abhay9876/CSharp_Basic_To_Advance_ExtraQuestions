using System;
namespace Eco_Ride
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Eco-Ride Urban Mobility System");

            // Instances of Vehicles
            Vehicle car = new ElectricCar(01, "Mahindra BE-6 ", 80, 5);
            Vehicle scooter = new ElectricScooter(02, "Ola", 70, 60);

            // List of created instances of vehicles
            List<Vehicle> fleet = new List<Vehicle> { car, scooter };
            foreach (Vehicle v in fleet)
            {
                // Calculate trip cost of per unit
                double cost = v.CalculateTrip(100);
                Console.WriteLine($"Vehicle ID: {v.vehicle_id}, Vehicle Model: {v.vehicle_Model} Trip Cost: {cost} ");
            }
        }
    }
}