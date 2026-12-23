
using System;

public class Vehicle
{
    // Instance Fields
    private int vehicleId;
    private string vehicleName;
    private string registrationNumber;
    private decimal rentalPricePerDay;
    private bool isAvailable;

    // Static Fields
    public static string companyName;
    public static int totalVehicles;
    public static int totalBookings;
    public static decimal totalRevenue;

    // Constant Fields
    public const decimal GST_RATE = 18;
    public const int MAX_RENTAL_DAYS = 30;

    // Readonly Field
    public readonly DateTime registrationDate;

    // Read-Only Property
    public int VehicleId
    {
        get { return vehicleId; }
    }

    // Read-Write Property
    public decimal RentalPricePerDay
    {
        get { return rentalPricePerDay; }
        set
        {
            if (value > 0)
                rentalPricePerDay = value;
            else
                Console.WriteLine("Invalid rental price!");
        }
    }

    // Auto Properties
    public string VehicleName { get; set; }
    public string VehicleColor { get; set; }

    // Init-Only Property
    public string RegistrationNumber
    {
        get { return registrationNumber; }
        init { registrationNumber = value; }
    }

    // Availability Property
    public bool IsAvailable
    {
        get { return isAvailable; }
        set { isAvailable = value; }
    }

    // Static Constructor
    static Vehicle()
    {
        companyName = "ABC Vehicle Rentals";
        totalVehicles = 0;
        totalBookings = 0;
        totalRevenue = 0;

        Console.WriteLine("Vehicle Static Constructor Executed");
    }

    // Parameterless Constructor
    public Vehicle() : this(0, "Unknown", 1000)
    {
        Console.WriteLine("Parameterless Constructor Executed");
    }

    // Two Parameter Constructor
    public Vehicle(int vehicleId, string vehicleName)
        : this(vehicleId, vehicleName, 1000)
    {
        Console.WriteLine("Two Parameter Constructor Executed");
    }

    // Three Parameter Constructor
    public Vehicle(int vehicleId, string vehicleName,
                   decimal rentalPricePerDay)
    {
        this.vehicleId = vehicleId;
        this.vehicleName = vehicleName;
        this.rentalPricePerDay = rentalPricePerDay;

        VehicleName = vehicleName;
        isAvailable = true;
        registrationDate = DateTime.Now;

        totalVehicles++;

        Console.WriteLine("Three Parameter Constructor Executed");
    }

    // Copy Constructor
    public Vehicle(Vehicle obj)
        : this(totalVehicles + 101, obj.vehicleName,
               obj.rentalPricePerDay)
    {
        VehicleName = obj.VehicleName;
        VehicleColor = obj.VehicleColor;

        Console.WriteLine("Copy Constructor Executed");
    }

    // Computed Methods
    public decimal TotalRentalAmount(int rentalDays)
    {
        return RentalPricePerDay * rentalDays;
    }

    public decimal GSTAmount(int rentalDays)
    {
        return TotalRentalAmount(rentalDays) * GST_RATE / 100;
    }

    // Display Vehicle Details
    public virtual void DisplayVehicleDetails()
    {
        Console.WriteLine("\n========== VEHICLE DETAILS ==========");
        Console.WriteLine("Vehicle ID      : " + vehicleId);
        Console.WriteLine("Vehicle Name    : " + VehicleName);
        Console.WriteLine("Vehicle Color   : " + VehicleColor);
        Console.WriteLine("Registration No : " + RegistrationNumber);
        Console.WriteLine("Rental Price    : Rs. " + RentalPricePerDay);
        Console.WriteLine("Availability    : " +
            (isAvailable ? "Available" : "Rented"));
        Console.WriteLine("Registration Date: " + registrationDate);
    }

    // IMPORTANT: virtual keyword
    public virtual decimal CalculateRental(int days)
    {
        return RentalPricePerDay * days;
    }

    // Rent Vehicle
    public void RentVehicle()
    {
        if (isAvailable)
        {
            isAvailable = false;
            Console.WriteLine("Vehicle rented successfully!");
        }
        else
        {
            Console.WriteLine("Vehicle is already rented!");
        }
    }

    // Return Vehicle
    public void ReturnVehicle()
    {
        isAvailable = true;
        //Console.WriteLine("Vehicle returned successfully!");
    }

    // Update Rental Price
    public void UpdateRentalPrice(decimal price)
    {
        RentalPricePerDay = price;
    }
}
