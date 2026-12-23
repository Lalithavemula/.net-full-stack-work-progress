
using System;

public class Truck : Vehicle
{
    // Truck-specific Properties
    public decimal LoadingCapacity { get; set; }
    public int NumberOfWheels { get; set; }
    public decimal MaximumLoad { get; set; }

    // Parameterized Constructor
    public Truck(int vehicleId, string vehicleName,
                 decimal rentalPricePerDay,
                 decimal loadingCapacity,
                 int numberOfWheels, decimal maximumLoad)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        LoadingCapacity = loadingCapacity;
        NumberOfWheels = numberOfWheels;
        MaximumLoad = maximumLoad;
    }

    // Method Overriding
    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);

        return baseAmount + 1000;
    }

    // Display Vehicle Details
    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine("Vehicle Type    : Truck");
        Console.WriteLine("Loading Capacity: " + LoadingCapacity);
        Console.WriteLine("Number of Wheels: " + NumberOfWheels);
        Console.WriteLine("Maximum Load    : " + MaximumLoad);
        Console.WriteLine("Loading Charge  : Rs. 1000");
    }
}
