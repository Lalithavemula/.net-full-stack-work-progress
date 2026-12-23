
using System;

public class Rental
{
    private int bookingId;
    private Customer customer;
    private Vehicle vehicle;
    private int rentalDays;

    public decimal DiscountPercentage { get; set; }
    public decimal AdditionalCharges { get; set; }

    // Read-only properties
    public int BookingId => bookingId;
    public Customer Customer => customer;
    public Vehicle Vehicle => vehicle;
    public int RentalDays => rentalDays;

    // Computed properties
    // Uses Car/Bike/Truck overridden rental calculation.
    public decimal TotalRentalAmount =>
        Vehicle.CalculateRental(RentalDays);

    public decimal GSTAmount =>
        TotalRentalAmount * Vehicle.GST_RATE / 100;

    public decimal DiscountAmount =>
        TotalRentalAmount * DiscountPercentage / 100;

    public decimal FinalRentalAmount =>
        TotalRentalAmount + GSTAmount
        + AdditionalCharges - DiscountAmount;

    // Constructor
    public Rental(
        int bookingId,
        Customer customer,
        Vehicle vehicle,
        int rentalDays)
    {
        this.bookingId = bookingId;
        this.customer = customer;
        this.vehicle = vehicle;
        this.rentalDays = rentalDays;

        DiscountPercentage = 0;
        AdditionalCharges = 0;
    }

    // Display Bill
    public void DisplayRentalDetails()
    {
        Console.WriteLine("\n========== RENTAL INVOICE ==========");
        Console.WriteLine("Booking ID          : " + BookingId);
        Console.WriteLine("Customer Name       : " + Customer.CustomerName);
        Console.WriteLine("Vehicle Name        : " + Vehicle.VehicleName);
        Console.WriteLine("Rental Days         : " + RentalDays);
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Rental Amount       : Rs. " + TotalRentalAmount);
        Console.WriteLine("Additional Charges  : Rs. " + AdditionalCharges);
        Console.WriteLine("Discount            : Rs. " + DiscountAmount);
        Console.WriteLine("GST Amount          : Rs. " + GSTAmount);
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Final Amount        : Rs. " + FinalRentalAmount);
        Console.WriteLine("====================================");
    }
}
