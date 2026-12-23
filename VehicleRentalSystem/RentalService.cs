
using System;
using System.Collections.Generic;

public class RentalService
{
    // Collections
    private List<Vehicle> vehicles = new List<Vehicle>();
    private List<Customer> customers = new List<Customer>();
    private List<Rental> rentals = new List<Rental>();
    private List<string> transactions = new List<string>();

    // Stores returned booking IDs
    private HashSet<int> returnedBookings = new HashSet<int>();

    // Booking and financial details
    private int nextBookingId = 1001;
    private int totalBookings = 0;
    private decimal totalRevenue = 0;

    // 1. ADD VEHICLE
    public void AddVehicle(Vehicle vehicle)
    {
        if (vehicle == null)
        {
            Console.WriteLine("Invalid vehicle!");
            return;
        }

        if (SearchVehicle(vehicle.VehicleId) != null)
        {
            Console.WriteLine("Vehicle ID already exists!");
            return;
        }

        vehicles.Add(vehicle);
        Console.WriteLine("Vehicle added successfully!");
    }

    // 2. DISPLAY ALL VEHICLES
    public void DisplayAllVehicles()
    {
        Console.WriteLine("\n========== ALL VEHICLES ==========");

        if (vehicles.Count == 0)
        {
            Console.WriteLine("No vehicles available.");
            return;
        }

        foreach (Vehicle vehicle in vehicles)
        {
            vehicle.DisplayVehicleDetails();
        }
    }

    // 3. SEARCH VEHICLE BY ID
    public Vehicle SearchVehicle(int vehicleId)
    {
        foreach (Vehicle vehicle in vehicles)
        {
            if (vehicle.VehicleId == vehicleId)
            {
                return vehicle;
            }
        }

        return null;
    }

    // 4. REGISTER CUSTOMER
    public void RegisterCustomer(Customer customer)
    {
        if (customer == null)
        {
            Console.WriteLine("Invalid customer!");
            return;
        }

        if (SearchCustomer(customer.CustomerEmail) != null)
        {
            Console.WriteLine("Customer email already registered!");
            return;
        }

        customers.Add(customer);
        Console.WriteLine("Customer registered successfully!");
    }

    // 5. DISPLAY CUSTOMERS
    public void DisplayCustomers()
    {
        Console.WriteLine("\n========== REGISTERED CUSTOMERS ==========");

        if (customers.Count == 0)
        {
            Console.WriteLine("No customers registered.");
            return;
        }

        foreach (Customer customer in customers)
        {
            customer.DisplayCustomerDetails();
        }
    }

    // 6. SEARCH CUSTOMER BY EMAIL
    public Customer SearchCustomer(string email)
    {
        foreach (Customer customer in customers)
        {
            if (customer.CustomerEmail.Equals(
                email,
                StringComparison.OrdinalIgnoreCase))
            {
                return customer;
            }
        }

        return null;
    }

    // 7. BOOK VEHICLE
    public void BookVehicle(
        int vehicleId,
        string customerEmail,
        int days)
    {
        Vehicle vehicle = SearchVehicle(vehicleId);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found!");
            return;
        }

        Customer customer = SearchCustomer(customerEmail);

        if (customer == null)
        {
            Console.WriteLine("Customer not found!");
            return;
        }

        if (!vehicle.IsAvailable)
        {
            Console.WriteLine("Vehicle is already rented!");
            return;
        }

        if (days <= 0 || days > 30)
        {
            Console.WriteLine("Rental days must be between 1 and 30.");
            return;
        }

        // Mark vehicle as rented
        vehicle.RentVehicle();

        // Create rental record
        Rental rental = new Rental(
            nextBookingId,
            customer,
            vehicle,
            days
        );

        rentals.Add(rental);

        // Update booking statistics
        totalBookings++;
        totalRevenue += rental.FinalRentalAmount;

        // Record transaction
        transactions.Add(
            "Booking ID: " + nextBookingId +
            " | Customer: " + customer.CustomerName +
            " | Vehicle: " + vehicle.VehicleName +
            " | Amount: Rs. " + rental.FinalRentalAmount
        );

        Console.WriteLine("\nVehicle booked successfully!");
        Console.WriteLine("Booking ID: " + nextBookingId);

        rental.DisplayRentalDetails();

        nextBookingId++;
    }

    // 8. RETURN VEHICLE
    public void ReturnVehicle(int bookingId)
    {
        foreach (Rental rental in rentals)
        {
            if (rental.BookingId == bookingId)
            {
                if (returnedBookings.Contains(bookingId))
                {
                    Console.WriteLine(
                        "This vehicle has already been returned."
                    );
                    return;
                }

                rental.Vehicle.ReturnVehicle();

                returnedBookings.Add(bookingId);

                transactions.Add(
                    "Booking ID: " + bookingId +
                    " | Vehicle Returned: " +
                    rental.Vehicle.VehicleName
                );

                Console.WriteLine("Vehicle returned successfully!");
                Console.WriteLine(
                    "Vehicle Name: " + rental.Vehicle.VehicleName
                );

                return;
            }
        }

        Console.WriteLine("Booking ID not found!");
    }

    // 9. GENERATE BILL
    public void GenerateBill(int bookingId)
    {
        foreach (Rental rental in rentals)
        {
            if (rental.BookingId == bookingId)
            {
                rental.DisplayRentalDetails();
                return;
            }
        }

        Console.WriteLine("Booking ID not found!");
    }

    // 10. APPLY DISCOUNT
    public void ApplyDiscount(
        int bookingId,
        decimal percentage)
    {
        if (percentage < 0 || percentage > 100)
        {
            Console.WriteLine(
                "Discount must be between 0 and 100."
            );
            return;
        }

        foreach (Rental rental in rentals)
        {
            if (rental.BookingId == bookingId)
            {
                rental.DiscountPercentage = percentage;

                // Recalculate total revenue
                totalRevenue = 0;

                foreach (Rental item in rentals)
                {
                    totalRevenue += item.FinalRentalAmount;
                }

                transactions.Add(
                    "Discount applied: " + percentage +
                    "% | Booking ID: " + bookingId
                );

                Console.WriteLine("Discount applied successfully!");
                return;
            }
        }

        Console.WriteLine("Booking ID not found!");
    }

    // 11. DISPLAY RENTAL HISTORY
    public void DisplayRentalHistory()
    {
        Console.WriteLine("\n========== RENTAL HISTORY ==========");

        if (rentals.Count == 0)
        {
            Console.WriteLine("No rental records found.");
            return;
        }

        foreach (Rental rental in rentals)
        {
            rental.DisplayRentalDetails();

            string status = returnedBookings.Contains(rental.BookingId)
                ? "Returned"
                : "Currently Rented";

            Console.WriteLine("Booking Status: " + status);
        }
    }

    // 12. DISPLAY TRANSACTION HISTORY
    public void DisplayTransactionHistory()
    {
        Console.WriteLine("\n========== TRANSACTION HISTORY ==========");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions available.");
            return;
        }

        foreach (string transaction in transactions)
        {
            Console.WriteLine(transaction);
        }
    }

    // 13. DISPLAY STATISTICS
    public void DisplayStatistics()
    {
        int availableVehicles = 0;
        int rentedVehicles = 0;

        foreach (Vehicle vehicle in vehicles)
        {
            if (vehicle.IsAvailable)
            {
                availableVehicles++;
            }
            else
            {
                rentedVehicles++;
            }
        }

        Console.WriteLine("\n========== RENTAL STATISTICS ==========");
        Console.WriteLine("Total Vehicles       : " + vehicles.Count);
        Console.WriteLine("Available Vehicles   : " + availableVehicles);
        Console.WriteLine("Rented Vehicles      : " + rentedVehicles);
        Console.WriteLine("Total Bookings       : " + totalBookings);
        Console.WriteLine("Total Revenue        : Rs. " + totalRevenue);
        Console.WriteLine("Total Transactions   : " + transactions.Count);
        Console.WriteLine("=======================================");
    }

    // 14. STATIC METHOD
    public static decimal CalculatePlatformFee(decimal amount)
    {
        return amount * 2 / 100;
    }

    // 15. METHOD OVERLOADING - FIRST VERSION
    public void DisplayVehicleInfo(Vehicle vehicle)
    {
        Console.WriteLine("\nVehicle Name: " + vehicle.VehicleName);
        Console.WriteLine(
            "Rental Price: Rs. " + vehicle.RentalPricePerDay
        );
    }

    // METHOD OVERLOADING - SECOND VERSION
    public void DisplayVehicleInfo(Vehicle vehicle, int days)
    {
        Console.WriteLine("\nVehicle Name: " + vehicle.VehicleName);
        Console.WriteLine("Rental Days: " + days);
        Console.WriteLine(
            "Rental Amount: Rs. " + vehicle.CalculateRental(days)
        );
    }

    // 16. NON-STATIC METHOD
    public void DisplayRentalSummary(Vehicle vehicle, int days)
    {
        Console.WriteLine("\n========== RENTAL SUMMARY ==========");
        Console.WriteLine("Vehicle: " + vehicle.VehicleName);
        Console.WriteLine("Days: " + days);
        Console.WriteLine(
            "Amount: Rs. " + vehicle.CalculateRental(days)
        );
    }

    // 17. PARAMS PARAMETER
    public void DisplayVehicleNames(params string[] names)
    {
        Console.WriteLine("\nVehicle Names:");

        foreach (string name in names)
        {
            Console.WriteLine("- " + name);
        }
    }

    // 18. OPTIONAL PARAMETER
    public decimal CalculateDiscount(
        decimal amount,
        decimal discountPercentage = 0)
    {
        return amount * discountPercentage / 100;
    }

    // 19. IN PARAMETER
    public void DisplayAmount(in decimal amount)
    {
        Console.WriteLine("Amount: Rs. " + amount);
    }

    // 20. OUT PARAMETERS
    public void CalculateBill(
        Vehicle vehicle,
        int days,
        out decimal rentalAmount,
        out decimal gstAmount,
        out decimal finalAmount)
    {
        rentalAmount = vehicle.CalculateRental(days);

        gstAmount =
            rentalAmount * Vehicle.GST_RATE / 100;

        finalAmount = rentalAmount + gstAmount;
    }
}
