
using System;

public class Car : Vehicle
{
    // Car-specific Properties
    public int NumberOfSeats { get; set; }
    public string FuelType { get; set; }
    public bool IsACAvailable { get; set; }

    // Parameterized Constructor
    public Car(int vehicleId, string vehicleName,
               decimal rentalPricePerDay,
               int numberOfSeats, string fuelType,
               bool isACAvailable)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        NumberOfSeats = numberOfSeats;
        FuelType = fuelType;
        IsACAvailable = isACAvailable;
    }

    // Method Overriding
    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);

        return baseAmount + 500;
    }

    // Display Vehicle Details
    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine("Vehicle Type    : Car");
        Console.WriteLine("Number of Seats : " + NumberOfSeats);
        Console.WriteLine("Fuel Type       : " + FuelType);
        Console.WriteLine("AC Available    : " +
            (IsACAvailable ? "Yes" : "No"));
        Console.WriteLine("Insurance Charge: Rs. 500");
    }
}
