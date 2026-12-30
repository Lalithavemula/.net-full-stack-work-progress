/*using System;
using System.IO;
using CourierManagement.Models;
using CourierManagement.Interfaces;
using CourierManagement.Services;
using CourierManagement.Exceptions;
using CourierManagement.Utilities;

namespace CourierManagementSystem
{
    class Program
    {
        // Arrays
        static Customer[] customers = new Customer[100];
        static Shipment[] shipments = new Shipment[100];
        static TrackingDetails[] trackingRecords = new TrackingDetails[100];

        // Counters
        static int customerCount = 0;
        static int shipmentCount = 0;
        static int trackingCount = 0;

        // ID values
        static int nextCustomerId = 101;
        static int nextShipmentId = 1001;

        static int dailyBookingCount = 0;

        // =========================================
        // MAIN METHOD
        // =========================================

        static void Main(string[] args)
        {
            // Uncomment this line to demonstrate all C# concepts.
            // DemonstrateAllConcepts();

            int choice;

            do
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("     COURIER AND LOGISTICS SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Register Customer");
                Console.WriteLine("2. Book Domestic Shipment");
                Console.WriteLine("3. Book International Shipment");
                Console.WriteLine("4. Book Express Shipment");
                Console.WriteLine("5. Display All Shipments");
                Console.WriteLine("6. Track Shipment");
                Console.WriteLine("7. Calculate Delivery Charges");
                Console.WriteLine("8. Calculate Package Dimensions");
                Console.WriteLine("9. Update Delivery Status");
                Console.WriteLine("10. Cancel Shipment");
                Console.WriteLine("11. Display Shipment Statistics");
                Console.WriteLine("12. Exit");
                Console.WriteLine("========================================");

                choice = InputHelper.ReadInt("Enter Your Choice: ");

                switch (choice)
                {
                    case 1:
                        RegisterCustomer();
                        break;

                    case 2:
                        BookDomesticShipment();
                        break;

                    case 3:
                        BookInternationalShipment();
                        break;

                    case 4:
                        BookExpressShipment();
                        break;

                    case 5:
                        DisplayAllShipments();
                        break;

                    case 6:
                        TrackShipment();
                        break;

                    case 7:
                        CalculateDeliveryCharges();
                        break;

                    case 8:
                        CalculatePackageDimensions();
                        break;

                    case 9:
                        UpdateDeliveryStatus();
                        break;

                    case 10:
                        CancelShipment();
                        break;

                    case 11:
                        DisplayShipmentStatistics();
                        break;

                    case 12:
                        Console.WriteLine(
                            "Thank you for using Courier Management System!");
                        break;

                    default:
                        Console.WriteLine(
                            "Invalid choice! Please select between 1 and 12.");
                        break;
                }

            } while (choice != 12);
        }

        // =========================================
        // 1. REGISTER CUSTOMER
        // =========================================

        static void RegisterCustomer()
        {
            try
            {
                Console.WriteLine("\n===== CUSTOMER REGISTRATION =====");

                if (customerCount >= customers.Length)
                {
                    Console.WriteLine("Customer storage is full.");
                    return;
                }

                string name = InputHelper.ReadString("Enter Customer Name: ");
                string email = InputHelper.ReadString("Enter Email: ");
                string phone = InputHelper.ReadString("Enter Phone Number: ");
                string address = InputHelper.ReadString("Enter Address: ");

                Customer customer = new Customer(
                    nextCustomerId,
                    name,
                    email,
                    phone,
                    address
                );

                customers[customerCount++] = customer;
                nextCustomerId++;

                Console.WriteLine("\nCustomer registered successfully!");
                Console.WriteLine(customer);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Customer registration error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nCustomer registration operation completed.");
            }
        }

        // =========================================
        // 2. BOOK DOMESTIC SHIPMENT
        // =========================================

        static void BookDomesticShipment()
        {
            try
            {
                Console.WriteLine("\n===== DOMESTIC SHIPMENT BOOKING =====");

                if (shipmentCount >= shipments.Length)
                {
                    Console.WriteLine("Shipment storage is full.");
                    return;
                }

                if (dailyBookingCount >= 20)
                {
                    throw new DeliveryLimitExceededException(
                        "Daily shipment booking limit exceeded.");
                }

                string sender = InputHelper.ReadString("Enter Sender Name: ");
                string receiver = InputHelper.ReadString("Enter Receiver Name: ");
                string source = InputHelper.ReadString("Enter Source: ");
                string destination = InputHelper.ReadString("Enter Destination: ");

                if (source.Equals(destination,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDestinationException(
                        "Please provide a valid shipment destination.");
                }

                double weight = InputHelper.ReadDouble("Enter Package Weight (kg): ");

                if (weight <= 0 || weight > 50)
                {
                    throw new InvalidWeightException(
                        "Package weight must be greater than 0 and not exceed 50 kg.");
                }

                double distance = InputHelper.ReadDouble("Enter Distance (km): ");

                if (distance <= 0)
                {
                    throw new ArgumentException(
                        "Distance must be greater than zero.");
                }

                string state = InputHelper.ReadString("Enter State: ");

                DomesticShipment shipment = new DomesticShipment(
                    nextShipmentId,
                    sender,
                    receiver,
                    source,
                    destination,
                    weight,
                    distance,
                    state
                );

                shipments[shipmentCount++] = shipment;
                AddTrackingRecord(shipment);

                decimal deliveryCharge = shipment.CalculateDeliveryCharge();

                ShipmentService service = new ShipmentService();

                var bill = service.CalculateShipmentBill(
                    deliveryCharge, 0, 0);

                Console.WriteLine("\n===== SHIPMENT BOOKING DETAILS =====");
                shipment.DisplayShipmentDetails();

                Console.WriteLine("\n===== SHIPMENT INVOICE =====");
                Console.WriteLine($"Delivery Charge : Rs. {deliveryCharge}");
                Console.WriteLine("Insurance Charge: Rs. 0");
                Console.WriteLine("Customs Charge  : Rs. 0");
                Console.WriteLine($"Subtotal        : Rs. {bill.Subtotal}");
                Console.WriteLine($"GST (18%)       : Rs. {bill.GSTAmount}");
                Console.WriteLine($"Final Amount    : Rs. {bill.FinalAmount}");

                Console.WriteLine("\nDomestic Shipment Booked Successfully!");

                nextShipmentId++;
                dailyBookingCount++;
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine("Invalid Weight: " + ex.Message);
            }
            catch (InvalidDestinationException ex)
            {
                Console.WriteLine("Invalid Destination: " + ex.Message);
            }
            catch (DeliveryLimitExceededException ex)
            {
                Console.WriteLine("Booking Limit Error: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Invalid Input: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nDomestic booking operation completed.");
            }
        }

        // =========================================
        // 3. BOOK INTERNATIONAL SHIPMENT
        // =========================================

        static void BookInternationalShipment()
        {
            try
            {
                Console.WriteLine("\n===== INTERNATIONAL SHIPMENT BOOKING =====");

                if (shipmentCount >= shipments.Length)
                {
                    Console.WriteLine("Shipment storage is full.");
                    return;
                }

                if (dailyBookingCount >= 20)
                {
                    throw new DeliveryLimitExceededException(
                        "Daily shipment booking limit exceeded.");
                }

                string sender = InputHelper.ReadString("Enter Sender Name: ");
                string receiver = InputHelper.ReadString("Enter Receiver Name: ");
                string source = InputHelper.ReadString("Enter Source: ");
                string destination = InputHelper.ReadString("Enter Destination: ");

                if (source.Equals(destination,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDestinationException(
                        "Please provide a valid shipment destination.");
                }

                double weight = InputHelper.ReadDouble("Enter Package Weight (kg): ");

                if (weight <= 0 || weight > 50)
                {
                    throw new InvalidWeightException(
                        "Package weight must be greater than 0 and not exceed 50 kg.");
                }

                string country = InputHelper.ReadString("Enter Destination Country: ");

                decimal customsCharge =
                    InputHelper.ReadDecimal("Enter Customs Charge: ");

                decimal internationalCharge =
                    InputHelper.ReadDecimal("Enter International Shipping Charge: ");

                if (customsCharge < 0 || internationalCharge < 0)
                {
                    throw new ArgumentException(
                        "Charges cannot be negative.");
                }

                InternationalShipment shipment = new InternationalShipment(
                    nextShipmentId,
                    sender,
                    receiver,
                    source,
                    destination,
                    weight,
                    country,
                    customsCharge,
                    internationalCharge
                );

                shipments[shipmentCount++] = shipment;
                AddTrackingRecord(shipment);

                decimal insuranceCharge = shipment.CalculateInsurance();

                // International shipping charge and customs charge
                // are shown separately in this invoice.
                decimal deliveryCharge =
                    ((decimal)weight * 500) + internationalCharge;

                ShipmentService service = new ShipmentService();

                var bill = service.CalculateShipmentBill(
                    deliveryCharge,
                    insuranceCharge,
                    customsCharge
                );

                Console.WriteLine("\n===== SHIPMENT BOOKING DETAILS =====");
                shipment.DisplayShipmentDetails();

                Console.WriteLine("\n===== SHIPMENT INVOICE =====");
                Console.WriteLine($"Delivery Charge : Rs. {deliveryCharge}");
                Console.WriteLine($"Insurance Charge: Rs. {insuranceCharge}");
                Console.WriteLine($"Customs Charge  : Rs. {customsCharge}");
                Console.WriteLine($"Subtotal        : Rs. {bill.Subtotal}");
                Console.WriteLine($"GST (18%)       : Rs. {bill.GSTAmount}");
                Console.WriteLine($"Final Amount    : Rs. {bill.FinalAmount}");

                Console.WriteLine("\n===== TRACKING INFORMATION =====");
                shipment.TrackShipment();
                Console.WriteLine("Current Location: " +
                    shipment.GetCurrentLocation());

                shipment.DisplayInsuranceDetails();

                Console.WriteLine(
                    "\nInternational Shipment Booked Successfully!");

                nextShipmentId++;
                dailyBookingCount++;
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine("Invalid Weight: " + ex.Message);
            }
            catch (InvalidDestinationException ex)
            {
                Console.WriteLine("Invalid Destination: " + ex.Message);
            }
            catch (DeliveryLimitExceededException ex)
            {
                Console.WriteLine("Booking Limit Error: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Invalid Input: " + ex.Message);
            }
            finally
            {
                Console.WriteLine(
                    "\nInternational booking operation completed.");
            }
        }

        // =========================================
        // 4. BOOK EXPRESS SHIPMENT
        // =========================================

        static void BookExpressShipment()
        {
            try
            {
                Console.WriteLine("\n===== EXPRESS SHIPMENT BOOKING =====");

                if (shipmentCount >= shipments.Length)
                {
                    Console.WriteLine("Shipment storage is full.");
                    return;
                }

                if (dailyBookingCount >= 20)
                {
                    throw new DeliveryLimitExceededException(
                        "Daily shipment booking limit exceeded.");
                }

                string sender = InputHelper.ReadString("Enter Sender Name: ");
                string receiver = InputHelper.ReadString("Enter Receiver Name: ");
                string source = InputHelper.ReadString("Enter Source: ");
                string destination = InputHelper.ReadString("Enter Destination: ");

                if (source.Equals(destination,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDestinationException(
                        "Please provide a valid shipment destination.");
                }

                double weight = InputHelper.ReadDouble("Enter Package Weight (kg): ");

                if (weight <= 0 || weight > 50)
                {
                    throw new InvalidWeightException(
                        "Package weight must be greater than 0 and not exceed 50 kg.");
                }

                double distance = InputHelper.ReadDouble("Enter Distance (km): ");

                if (distance <= 0)
                {
                    throw new ArgumentException(
                        "Distance must be greater than zero.");
                }

                string state = InputHelper.ReadString("Enter State: ");
                string priority = InputHelper.ReadString("Enter Priority Level: ");

                int hours = InputHelper.ReadInt("Enter Expected Delivery Hours: ");

                if (hours <= 0)
                {
                    throw new ArgumentException(
                        "Expected delivery hours must be greater than zero.");
                }

                ExpressShipment shipment = new ExpressShipment(
                    nextShipmentId,
                    sender,
                    receiver,
                    source,
                    destination,
                    weight,
                    distance,
                    state,
                    priority,
                    hours
                );

                shipments[shipmentCount++] = shipment;
                AddTrackingRecord(shipment);

                decimal deliveryCharge = shipment.CalculateDeliveryCharge();

                ShipmentService service = new ShipmentService();

                var bill = service.CalculateShipmentBill(
                    deliveryCharge, 0, 0);

                Console.WriteLine("\n===== SHIPMENT BOOKING DETAILS =====");
                shipment.DisplayShipmentDetails();

                Console.WriteLine("\n===== SHIPMENT INVOICE =====");
                Console.WriteLine($"Delivery Charge : Rs. {deliveryCharge}");
                Console.WriteLine("Insurance Charge: Rs. 0");
                Console.WriteLine("Customs Charge  : Rs. 0");
                Console.WriteLine($"Subtotal        : Rs. {bill.Subtotal}");
                Console.WriteLine($"GST (18%)       : Rs. {bill.GSTAmount}");
                Console.WriteLine($"Final Amount    : Rs. {bill.FinalAmount}");

                Console.WriteLine("\n===== EXPRESS TRACKING =====");
                shipment.TrackShipment();
                Console.WriteLine("Current Location: " +
                    shipment.GetCurrentLocation());

                Console.WriteLine("\nExpress Shipment Booked Successfully!");

                nextShipmentId++;
                dailyBookingCount++;
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine("Invalid Weight: " + ex.Message);
            }
            catch (InvalidDestinationException ex)
            {
                Console.WriteLine("Invalid Destination: " + ex.Message);
            }
            catch (DeliveryLimitExceededException ex)
            {
                Console.WriteLine("Booking Limit Error: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Invalid Input: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nExpress booking operation completed.");
            }
        }

        // =========================================
        // 5. DISPLAY ALL SHIPMENTS
        // =========================================

        static void DisplayAllShipments()
        {
            Console.WriteLine("\n===== ALL SHIPMENTS =====");

            if (shipmentCount == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < shipmentCount; i++)
            {
                shipments[i].DisplayShipmentDetails();
            }
        }

        // =========================================
        // 6. TRACK SHIPMENT
        // =========================================

        static void TrackShipment()
        {
            try
            {
                Console.WriteLine("\n===== TRACK SHIPMENT =====");

                int id = InputHelper.ReadInt("Enter Shipment ID: ");

                Shipment? shipment = FindShipment(id);

                if (shipment == null)
                {
                    throw new ShipmentNotFoundException(
                        "Shipment not found. Please enter a valid shipment ID.");
                }

                shipment.DisplayShipmentDetails();

                if (shipment is ITrackable trackable)
                {
                    trackable.TrackShipment();

                    Console.WriteLine(
                        "Current Location: " +
                        trackable.GetCurrentLocation());
                }
                else
                {
                    Console.WriteLine(
                        "Tracking interface is not available for this shipment.");
                }

                Console.WriteLine("\n===== TRACKING RECORD =====");

                bool recordFound = false;

                for (int i = 0; i < trackingCount; i++)
                {
                    if (trackingRecords[i].TrackingId == id)
                    {
                        Console.WriteLine(trackingRecords[i]);
                        recordFound = true;
                        break;
                    }
                }

                if (!recordFound)
                {
                    Console.WriteLine("Tracking record not found.");
                }
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("\nTracking operation completed.");
            }
        }

        // =========================================
        // 7. CALCULATE DELIVERY CHARGES
        // =========================================

        static void CalculateDeliveryCharges()
        {
            try
            {
                Console.WriteLine("\n===== CALCULATE DELIVERY CHARGES =====");

                int id = InputHelper.ReadInt("Enter Shipment ID: ");

                Shipment? shipment = FindShipment(id);

                if (shipment == null)
                {
                    throw new ShipmentNotFoundException(
                        "Shipment not found. Please enter a valid shipment ID.");
                }

                DeliveryService deliveryService = new DeliveryService();

                shipment.DisplayShipmentDetails();

                // Runtime polymorphism
                deliveryService.CalculateDelivery(shipment);
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("\nCharge calculation completed.");
            }
        }

        // =========================================
        // 8. PACKAGE DIMENSIONS
        // =========================================

        static void CalculatePackageDimensions()
        {
            try
            {
                Console.WriteLine("\n===== PACKAGE DIMENSIONS =====");

                double length = InputHelper.ReadDouble("Enter Length (cm): ");
                double width = InputHelper.ReadDouble("Enter Width (cm): ");
                double height = InputHelper.ReadDouble("Enter Height (cm): ");

                if (length <= 0 || width <= 0 || height <= 0)
                {
                    throw new ArgumentException(
                        "All dimensions must be greater than zero.");
                }

                PackageDimensions package1 =
                    new PackageDimensions(length, width, height);

                Console.WriteLine("\n===== ORIGINAL PACKAGE =====");
                package1.DisplayDimensions();

                // Struct value-copy demonstration
                PackageDimensions package2 = package1;

                package2.Length += 10;

                Console.WriteLine("\n===== AFTER MODIFYING COPIED PACKAGE =====");

                Console.WriteLine("\nOriginal Package:");
                package1.DisplayDimensions();

                Console.WriteLine("\nCopied Package:");
                package2.DisplayDimensions();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Invalid Dimensions: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nDimension calculation completed.");
            }
        }

        // =========================================
        // 9. UPDATE DELIVERY STATUS
        // =========================================

        static void UpdateDeliveryStatus()
        {
            try
            {
                Console.WriteLine("\n===== UPDATE DELIVERY STATUS =====");

                int id = InputHelper.ReadInt("Enter Shipment ID: ");

                Shipment? shipment = FindShipment(id);

                if (shipment == null)
                {
                    throw new ShipmentNotFoundException(
                        "Shipment not found. Please enter a valid shipment ID.");
                }

                Console.WriteLine("\n1. Booked");
                Console.WriteLine("2. In Transit");
                Console.WriteLine("3. Out for Delivery");
                Console.WriteLine("4. Delivered");

                int choice = InputHelper.ReadInt("Select New Status: ");

                string status;

                switch (choice)
                {
                    case 1:
                        status = "Booked";
                        break;

                    case 2:
                        status = "In Transit";
                        break;

                    case 3:
                        status = "Out for Delivery";
                        break;

                    case 4:
                        status = "Delivered";
                        break;

                    default:
                        throw new ArgumentException(
                            "Invalid status selection.");
                }

                shipment.UpdateDeliveryStatus(status);

                UpdateTrackingRecord(shipment);
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("\nStatus update operation completed.");
            }
        }

        // =========================================
        // 10. CANCEL SHIPMENT
        // =========================================

        static void CancelShipment()
        {
            try
            {
                Console.WriteLine("\n===== CANCEL SHIPMENT =====");

                int id = InputHelper.ReadInt("Enter Shipment ID: ");

                Shipment? shipment = FindShipment(id);

                if (shipment == null)
                {
                    throw new ShipmentNotFoundException(
                        "Shipment not found. Please enter a valid shipment ID.");
                }

                if (shipment.DeliveryStatus == "Delivered")
                {
                    Console.WriteLine(
                        "Delivered shipment cannot be cancelled.");
                    return;
                }

                if (shipment.DeliveryStatus == "Cancelled")
                {
                    Console.WriteLine(
                        "Shipment is already cancelled.");
                    return;
                }

                shipment.UpdateDeliveryStatus("Cancelled");

                UpdateTrackingRecord(shipment);

                Console.WriteLine("Shipment cancelled successfully!");
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("\nCancellation operation completed.");
            }
        }

        // =========================================
        // 11. DISPLAY SHIPMENT STATISTICS
        // =========================================

        static void DisplayShipmentStatistics()
        {
            try
            {
                Console.WriteLine("\n===== SHIPMENT STATISTICS =====");

                DeliveryService service = new DeliveryService();

                Shipment[] bookedShipments = new Shipment[shipmentCount];

                for (int i = 0; i < shipmentCount; i++)
                {
                    bookedShipments[i] = shipments[i];
                }

                var statistics =
                    service.GetShipmentStatistics(bookedShipments);

                Console.WriteLine(
                    "\nTotal Shipments     : " + statistics.TotalShipments);

                Console.WriteLine(
                    "Delivered Shipments : " + statistics.DeliveredShipments);

                Console.WriteLine(
                    "Pending Shipments   : " + statistics.PendingShipments);

                Console.WriteLine(
                    "Cancelled Shipments : " + statistics.CancelledShipments);

                // Tuple deconstruction
                var (total, delivered, pending, cancelled) = statistics;

                Console.WriteLine("\n===== DECONSTRUCTED VALUES =====");
                Console.WriteLine($"Total     : {total}");
                Console.WriteLine($"Delivered : {delivered}");
                Console.WriteLine($"Pending   : {pending}");
                Console.WriteLine($"Cancelled : {cancelled}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error displaying statistics: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nStatistics operation completed.");
            }
        }

        // =========================================
        // COMMON SHIPMENT SEARCH
        // =========================================

        static Shipment? FindShipment(int id)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].ShipmentId == id)
                {
                    return shipments[i];
                }
            }

            return null;
        }

        // =========================================
        // TRACKING RECORD METHODS
        // =========================================

        static void AddTrackingRecord(Shipment shipment)
        {
            if (trackingCount >= trackingRecords.Length)
            {
                Console.WriteLine("Tracking storage is full.");
                return;
            }

            TrackingDetails tracking = new TrackingDetails(
                shipment.ShipmentId,
                shipment.Source,
                shipment.DeliveryStatus,
                DateTime.Now
            );

            trackingRecords[trackingCount++] = tracking;
        }

        static void UpdateTrackingRecord(Shipment shipment)
        {
            for (int i = 0; i < trackingCount; i++)
            {
                if (trackingRecords[i].TrackingId == shipment.ShipmentId)
                {
                    trackingRecords[i] = trackingRecords[i] with
                    {
                        CurrentLocation = shipment.Destination,
                        DeliveryStatus = shipment.DeliveryStatus,
                        UpdatedDate = DateTime.Now
                    };

                    Console.WriteLine("Tracking record updated!");
                    return;
                }
            }

            Console.WriteLine("Tracking record not found.");
        }

        static void DisplayTrackingRecords()
        {
            Console.WriteLine("\n===== TRACKING RECORDS =====");

            if (trackingCount == 0)
            {
                Console.WriteLine("No tracking records available.");
                return;
            }

            for (int i = 0; i < trackingCount; i++)
            {
                Console.WriteLine(trackingRecords[i]);
            }
        }

        // =========================================
        // STEP 22: DYNAMIC TYPE
        // =========================================

        static void DisplayTrackingInformation(dynamic value)
        {
            try
            {
                Console.WriteLine("\nValue: " + value);
                Console.WriteLine("Runtime Type: " + value.GetType().Name);
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void DemonstrateDynamicTracking()
        {
            Console.WriteLine("\n===== DYNAMIC TYPE DEMONSTRATION =====");

            dynamic trackingInfo = 1001;
            DisplayTrackingInformation(trackingInfo);

            trackingInfo = "TRACK1001";
            DisplayTrackingInformation(trackingInfo);

            trackingInfo = new TrackingDetails(
                1001,
                "Vijayawada",
                "In Transit",
                DateTime.Now
            );

            DisplayTrackingInformation(trackingInfo);

            trackingInfo = true;
            DisplayTrackingInformation(trackingInfo);

            Console.WriteLine("\n===== INVALID MEMBER ACCESS =====");

            try
            {
                dynamic invalidValue = "TRACK1001";

                Console.WriteLine(invalidValue.InvalidProperty);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException ex)
            {
                Console.WriteLine("Runtime Binding Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Dynamic operation completed.");
            }
        }

        // =========================================
        // STEP 23: BUILT-IN EXCEPTIONS
        // =========================================

        static void DemonstrateBuiltInExceptions()
        {
            Console.WriteLine(
                "\n===== BUILT-IN EXCEPTION DEMONSTRATION =====");

            // DivideByZeroException
            try
            {
                int deliveryCharge = 100;
                int divisor = 0;

                int result = deliveryCharge / divisor;

                Console.WriteLine(result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine(
                    "DivideByZeroException: Cannot divide by zero.");
            }
            finally
            {
                Console.WriteLine("Division operation completed.");
            }

            // NullReferenceException
            try
            {
                Shipment? shipment = null;

                shipment!.DisplayShipmentDetails();
            }
            catch (NullReferenceException)
            {
                Console.WriteLine(
                    "NullReferenceException: Shipment object is not initialized.");
            }
            finally
            {
                Console.WriteLine("Null reference test completed.");
            }

            // IndexOutOfRangeException
            try
            {
                int[] numbers = { 10, 20, 30 };

                Console.WriteLine(numbers[5]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine(
                    "IndexOutOfRangeException: Invalid array index.");
            }
            finally
            {
                Console.WriteLine("Array operation completed.");
            }
        }

        // =========================================
        // STEP 24: MORE BUILT-IN EXCEPTIONS
        // =========================================

        static void DemonstrateMoreExceptions()
        {
            Console.WriteLine(
                "\n===== MORE EXCEPTION DEMONSTRATIONS =====");

            // FormatException
            try
            {
                string input = "Hello";
                int weight = int.Parse(input);
            }
            catch (FormatException)
            {
                Console.WriteLine(
                    "FormatException: Please enter numbers instead of text.");
            }
            finally
            {
                Console.WriteLine("Format validation completed.");
            }

            // OverflowException
            try
            {
                string input = "999999999999999999999999999999";
                int number = int.Parse(input);
            }
            catch (OverflowException)
            {
                Console.WriteLine(
                    "OverflowException: Number is beyond the allowed range.");
            }
            finally
            {
                Console.WriteLine("Overflow validation completed.");
            }

            // ArgumentException
            try
            {
                string destination = "";

                if (string.IsNullOrWhiteSpace(destination))
                {
                    throw new ArgumentException(
                        "Destination cannot be empty.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("ArgumentException: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Argument validation completed.");
            }

            // FileNotFoundException
            try
            {
                string filePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid() + ".txt"
                );

                string report = File.ReadAllText(filePath);

                Console.WriteLine(report);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine(
                    "FileNotFoundException: Shipment report file not found.");
            }
            finally
            {
                Console.WriteLine("File reading operation completed.");
            }
        }

        // =========================================
        // STEP 25: EXCEPTION FILTERS
        // =========================================

        static void DemonstrateExceptionFilters()
        {
            Console.WriteLine(
                "\n===== EXCEPTION FILTER DEMONSTRATION =====");

            try
            {
                Console.Write("Enter a number: ");

                int number = int.Parse(Console.ReadLine()!);

                Console.WriteLine("Number: " + number);
            }
            catch (FormatException ex) when (ex.Message != null)
            {
                Console.WriteLine(
                    "Format Error: Please enter numbers only.");
            }
            catch (OverflowException)
            {
                Console.WriteLine(
                    "Overflow Error: Number is too large.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine(
                    "Exception filter operation completed.");
            }
        }

        // =========================================
        // STEP 26: EARLY BINDING
        // =========================================

        static void DemonstrateMethodOverloading()
        {
            Console.WriteLine(
                "\n===== EARLY BINDING DEMONSTRATION =====");

            ShipmentService service = new ShipmentService();

            double weight = 10;
            double distance = 100;
            decimal insurance = 200;

            decimal charge1 = service.CalculateCharge(weight);

            decimal charge2 =
                service.CalculateCharge(weight, distance);

            decimal charge3 =
                service.CalculateCharge(weight, distance, insurance);

            Console.WriteLine("Weight: " + weight + " kg");
            Console.WriteLine("Distance: " + distance + " km");
            Console.WriteLine("Insurance: Rs. " + insurance);

            Console.WriteLine("\nCharge 1 (Weight): Rs. " + charge1);
            Console.WriteLine(
                "Charge 2 (Weight + Distance): Rs. " + charge2);

            Console.WriteLine(
                "Charge 3 (Weight + Distance + Insurance): Rs. " + charge3);
        }

        // =========================================
        // STEP 27: LATE BINDING
        // =========================================

        static void DemonstrateLateBinding()
        {
            Console.WriteLine(
                "\n===== LATE BINDING DEMONSTRATION =====");

            Shipment domestic = new DomesticShipment(
                1001,
                "Ravi",
                "Kumar",
                "Vijayawada",
                "Hyderabad",
                10,
                300,
                "Telangana"
            );

            Shipment international = new InternationalShipment(
                1002,
                "Sai",
                "John",
                "India",
                "USA",
                5,
                "USA",
                500,
                200
            );

            Shipment express = new ExpressShipment(
                1003,
                "Ram",
                "Sita",
                "Guntur",
                "Vijayawada",
                2,
                50,
                "Andhra Pradesh",
                "High",
                12
            );

            Shipment[] shipmentList =
            {
                domestic,
                international,
                express
            };

            foreach (Shipment shipment in shipmentList)
            {
                Console.WriteLine(
                    "\nShipment ID: " + shipment.ShipmentId);

                Console.WriteLine(
                    "Delivery Charge: Rs. " +
                    shipment.CalculateDeliveryCharge());
            }
        }

        // =========================================
        // STEP 28: CUSTOMER RECORDS
        // =========================================

        static void DemonstrateCustomerRecords()
        {
            Console.WriteLine(
                "\n===== CUSTOMER RECORD DEMONSTRATION =====");

            Customer customer1 = new Customer(
                101,
                "Ravi Kumar",
                "ravi@gmail.com",
                "9876543210",
                "Vijayawada"
            );

            Customer customer2 = new Customer(
                101,
                "Ravi Kumar",
                "ravi@gmail.com",
                "9876543210",
                "Vijayawada"
            );

            Console.WriteLine("\nCustomer 1: " + customer1);
            Console.WriteLine("Customer 2: " + customer2);

            Console.WriteLine(
                "\nRecord Equality: " + (customer1 == customer2));

            Customer updatedCustomer = customer1 with
            {
                Address = "Hyderabad"
            };

            Console.WriteLine(
                "\nOriginal Address: " + customer1.Address);

            Console.WriteLine(
                "Updated Address: " + updatedCustomer.Address);
        }

        // =========================================
        // STEP 30 AND 31: INTERFACE REFERENCES
        // =========================================

        static void DemonstrateInterfaceReferences()
        {
            Console.WriteLine(
                "\n===== INTERFACE DEMONSTRATION =====");

            InternationalShipment international =
                new InternationalShipment(
                    2001,
                    "Ravi",
                    "John",
                    "India",
                    "USA",
                    5,
                    "USA",
                    500,
                    200
                );

            ExpressShipment express = new ExpressShipment(
                2002,
                "Sai",
                "Kumar",
                "Vijayawada",
                "Hyderabad",
                2,
                300,
                "Telangana",
                "High",
                12
            );

            // International shipment interface references
            ITrackable trackable = international;
            IInsurable insurable = international;
            IDeliverable deliverable = international;

            DeliveryService service = new DeliveryService();

            service.TrackDelivery(trackable);
            service.ShowInsurance(insurable);
            service.CompleteDelivery(deliverable);

            // Explicit interface method calls
            trackable.TrackShipment();
            deliverable.UpdateDeliveryStatus();

            // Express shipment interface references
            ITrackable expressTracking = express;
            IDeliverable expressDelivery = express;

            service.TrackDelivery(expressTracking);
            service.CompleteDelivery(expressDelivery);

            expressTracking.TrackShipment();
            expressDelivery.UpdateDeliveryStatus();
        }

        // =========================================
        // RUN ALL CONCEPT DEMONSTRATIONS
        // =========================================

        static void DemonstrateAllConcepts()
        {
            DemonstrateDynamicTracking();

            DemonstrateBuiltInExceptions();

            DemonstrateMoreExceptions();

            DemonstrateExceptionFilters();

            DemonstrateMethodOverloading();

            DemonstrateLateBinding();

            DemonstrateCustomerRecords();

            DemonstrateInterfaceReferences();

            DisplayTrackingRecords();
        }
    }
}*/