
using System;
using System.Linq;

public class Customer
{
    // Private Field for PIN
    private string customerPin = "";

    // Auto-Implemented Properties
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public string PhoneNumber { get; set; }
    public int Age { get; set; }
    public string City { get; set; }

    // Write-Only Property
    public string CustomerPin
    {
        set
        {
            if (value.Length == 4 &&
                value.All(char.IsDigit))
            {
                customerPin = value;
                Console.WriteLine("Customer PIN accepted.");
            }
            else
            {
                Console.WriteLine("Invalid PIN! Enter exactly 4 digits.");
            }
        }
    }

    // Parameterless Constructor
    public Customer()
    {
        CustomerName = "Unknown";
        CustomerEmail = "Not Provided";
        PhoneNumber = "Not Provided";
        Age = 0;
        City = "Unknown";
    }

    // Parameterized Constructor
    public Customer(string customerName, string email,
                    string phoneNumber, int age, string city)
    {
        CustomerName = customerName;
        CustomerEmail = email;
        PhoneNumber = phoneNumber;
        Age = age;
        City = city;
    }

    // Display Customer Details
    public void DisplayCustomerDetails()
    {
        Console.WriteLine("\n========== CUSTOMER DETAILS ==========");
        Console.WriteLine("Customer Name  : " + CustomerName);
        Console.WriteLine("Email          : " + CustomerEmail);
        Console.WriteLine("Phone Number   : " + PhoneNumber);
        Console.WriteLine("Age            : " + Age);
        Console.WriteLine("City           : " + City);

        // PIN is intentionally not displayed
    }
}
