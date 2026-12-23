
using System;

public class RentalConfiguration
{
    // Static Read-Only Field
    public static readonly string CompanyName;

    // Instance Read-Only Properties
    public int MaximumRentalDays { get; }
    public decimal LateFeePerDay { get; }
    public decimal ServiceCharge { get; }

    // Static Constructor
    static RentalConfiguration()
    {
        CompanyName = "ABC Vehicle Rentals";

        Console.WriteLine(
            "RentalConfiguration Static Constructor Executed"
        );
    }

    // Private Constructor
    private RentalConfiguration(
        int maximumRentalDays,
        decimal lateFeePerDay,
        decimal serviceCharge)
    {
        MaximumRentalDays = maximumRentalDays;
        LateFeePerDay = lateFeePerDay;
        ServiceCharge = serviceCharge;
    }

    // Public Static Factory Method
    // This method can call the private constructor.
    public static RentalConfiguration CreateDefault()
    {
        return new RentalConfiguration(
            30,
            200,
            100
        );
    }

    // Display Configuration
    public void DisplayConfiguration()
    {
        Console.WriteLine("\n========== RENTAL CONFIGURATION ==========");

        Console.WriteLine("Company Name        : " + CompanyName);
        Console.WriteLine("Maximum Rental Days : " + MaximumRentalDays);
        Console.WriteLine("Late Fee Per Day    : Rs. " + LateFeePerDay);
        Console.WriteLine("Service Charge      : Rs. " + ServiceCharge);
    }
}
