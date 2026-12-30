
using System;

namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        // Read Integer
        public static int ReadInt(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    return int.Parse(Console.ReadLine()!);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter numbers only.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is too large. Try again.");
                }
            }
        }

        // Read Double
        public static double ReadDouble(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    return double.Parse(Console.ReadLine()!);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is too large. Try again.");
                }
            }
        }

        // Read Decimal
        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    return decimal.Parse(Console.ReadLine()!);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid amount.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Amount is too large. Try again.");
                }
            }
        }

        // Read String
        public static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? value = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }

                Console.WriteLine("Input cannot be empty. Try again.");
            }
        }
    }
}
