
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        RentalService service = new RentalService();

        bool running = true;

        Console.WriteLine("==========================================");
        Console.WriteLine("       VEHICLE RENTAL MANAGEMENT SYSTEM");
        Console.WriteLine("==========================================");

        while (running)
        {
            Console.WriteLine("\n============== MAIN MENU ==============");
            Console.WriteLine("1.  Add Vehicle");
            Console.WriteLine("2.  Display All Vehicles");
            Console.WriteLine("3.  Search Vehicle");
            Console.WriteLine("4.  Register Customer");
            Console.WriteLine("5.  Display Customers");
            Console.WriteLine("6.  Book Vehicle");
            Console.WriteLine("7.  Return Vehicle");
            Console.WriteLine("8.  Generate Bill");
            Console.WriteLine("9.  Display Rental History");
            Console.WriteLine("10. Display Transaction History");
            Console.WriteLine("11. Display Statistics");
            Console.WriteLine("12. Exit");
            Console.WriteLine("=======================================");

            int choice = ReadInt("Enter Your Choice: ");

            switch (choice)
            {
                case 1:
                    AddVehicle(service);
                    break;

                case 2:
                    service.DisplayAllVehicles();
                    break;

                case 3:
                    SearchVehicle(service);
                    break;

                case 4:
                    RegisterCustomer(service);
                    break;

                case 5:
                    service.DisplayCustomers();
                    break;

                case 6:
                    BookVehicle(service);
                    break;

                case 7:
                    ReturnVehicle(service);
                    break;

                case 8:
                    GenerateBill(service);
                    break;

                case 9:
                    service.DisplayRentalHistory();
                    break;

                case 10:
                    service.DisplayTransactionHistory();
                    break;

                case 11:
                    service.DisplayStatistics();
                    break;

                case 12:
                    running = false;
                    Console.WriteLine("Thank you for using our system!");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Please select 1 to 12.");
                    break;
            }
        }
    }

    // ADD VEHICLE
    static void AddVehicle(RentalService service)
    {
        Console.WriteLine("\n========== ADD VEHICLE ==========");
        Console.WriteLine("1. Car");
        Console.WriteLine("2. Bike");
        Console.WriteLine("3. Truck");

        int type = ReadInt("Select Vehicle Type: ");

        int id = ReadInt("Enter Vehicle ID: ");
        string name = ReadString("Enter Vehicle Name: ");
        decimal price = ReadDecimal("Enter Rental Price Per Day: ");

        Vehicle vehicle = null;

        switch (type)
        {
            case 1:
                int seats = ReadInt("Enter Number of Seats: ");
                string fuel = ReadString("Enter Fuel Type: ");
                bool ac = ReadYesNo("Is AC Available? (y/n): ");

                vehicle = new Car(
                    id, name, price, seats, fuel, ac
                );
                break;

            case 2:
                int engine = ReadInt("Enter Engine Capacity: ");
                bool helmet = ReadYesNo("Is Helmet Available? (y/n): ");
                int mileage = ReadInt("Enter Mileage: ");

                vehicle = new Bike(
                    id, name, price, engine, helmet, mileage
                );
                break;

            case 3:
                int capacity = ReadInt("Enter Loading Capacity: ");
                int wheels = ReadInt("Enter Number of Wheels: ");
                int maximumLoad = ReadInt("Enter Maximum Load: ");

                vehicle = new Truck(
                    id, name, price, capacity, wheels, maximumLoad
                );
                break;

            default:
                Console.WriteLine("Invalid vehicle type!");
                return;
        }

        vehicle.VehicleColor = ReadString("Enter Vehicle Color: ");

        service.AddVehicle(vehicle);
    }

    // SEARCH VEHICLE
    static void SearchVehicle(RentalService service)
    {
        Console.WriteLine("\n========== SEARCH VEHICLE ==========");

        int id = ReadInt("Enter Vehicle ID: ");

        Vehicle vehicle = service.SearchVehicle(id);

        if (vehicle != null)
        {
            Console.WriteLine("Vehicle Found!");
            vehicle.DisplayVehicleDetails();
        }
        else
        {
            Console.WriteLine("Vehicle not found!");
        }
    }

    // REGISTER CUSTOMER
    static void RegisterCustomer(RentalService service)
    {
        Console.WriteLine("\n========== CUSTOMER REGISTRATION ==========");

        string name = ReadString("Enter Customer Name: ");
        string email = ReadString("Enter Email: ");
        string phone = ReadString("Enter Phone Number: ");
        int age = ReadInt("Enter Age: ");
        string city = ReadString("Enter City: ");

        Customer customer = new Customer(
            name, email, phone, age, city
        );

        string pin = ReadString("Create 4-Digit PIN: ");
        customer.CustomerPin = pin;

        service.RegisterCustomer(customer);
    }

    // BOOK VEHICLE
    static void BookVehicle(RentalService service)
    {
        Console.WriteLine("\n========== BOOK VEHICLE ==========");

        int vehicleId = ReadInt("Enter Vehicle ID: ");
        string email = ReadString("Enter Customer Email: ");
        int days = ReadInt("Enter Number of Rental Days: ");

        service.BookVehicle(vehicleId, email, days);
    }

    // RETURN VEHICLE
    static void ReturnVehicle(RentalService service)
    {
        Console.WriteLine("\n========== RETURN VEHICLE ==========");

        int bookingId = ReadInt("Enter Booking ID: ");

        service.ReturnVehicle(bookingId);
    }

    // GENERATE BILL
    static void GenerateBill(RentalService service)
    {
        Console.WriteLine("\n========== GENERATE BILL ==========");

        int bookingId = ReadInt("Enter Booking ID: ");

        service.GenerateBill(bookingId);
    }

    // READ INTEGER SAFELY
    static int ReadInt(string message)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }

            Console.WriteLine("Invalid input! Please enter a valid number.");
        }
    }

    // READ DECIMAL SAFELY
    static decimal ReadDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }

            Console.WriteLine("Invalid input! Please enter a valid amount.");
        }
    }

    // READ STRING
    static string ReadString(string message)
    {
        while (true)
        {
            Console.Write(message);

            string value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Input cannot be empty!");
        }
    }

    // READ YES OR NO
    static bool ReadYesNo(string message)
    {
        while (true)
        {
            Console.Write(message);

            string value = Console.ReadLine();

            if (value != null)
            {
                value = value.Trim().ToLower();

                if (value == "y")
                    return true;

                if (value == "n")
                    return false;
            }

            Console.WriteLine("Please enter y or n.");
        }
    }
}
