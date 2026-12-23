
using System;

public class Bike : Vehicle
{
    // Bike-specific Properties
    public int EngineCapacity { get; set; }
    public bool HelmetAvailable { get; set; }
    public decimal Mileage { get; set; }

    // Parameterized Constructor
    public Bike(int vehicleId, string vehicleName,
                decimal rentalPricePerDay,
                int engineCapacity, bool helmetAvailable,
                decimal mileage)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        EngineCapacity = engineCapacity;
        HelmetAvailable = helmetAvailable;
        Mileage = mileage;
    }

    // Method Overriding
    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);

        return baseAmount + 100;
    }

    // Display Vehicle Details
    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine("Vehicle Type    : Bike");
        Console.WriteLine("Engine Capacity : " + EngineCapacity + " CC");
        Console.WriteLine("Helmet Available: " +
            (HelmetAvailable ? "Yes" : "No"));
        Console.WriteLine("Mileage         : " + Mileage + " km/l");
        Console.WriteLine("Helmet Charge   : Rs. 100");
    }
}
