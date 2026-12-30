
using System;
using CourierManagement.Models;
using CourierManagement.Interfaces;

namespace CourierManagement.Services
{
    public class DeliveryService
    {
        // Late Binding
        public void CalculateDelivery(Shipment shipment)
        {
            Console.WriteLine(
                $"Delivery Charge: Rs. {shipment.CalculateDeliveryCharge()}"
            );
        }

        // Interface Reference - Tracking
        public void TrackDelivery(ITrackable shipment)
        {
            shipment.TrackShipment();

            Console.WriteLine(
                "Current Location: " + shipment.GetCurrentLocation()
            );
        }

        // Interface Reference - Delivery
        public void CompleteDelivery(IDeliverable shipment)
        {
            shipment.DeliverShipment();
        }

        // Interface Reference - Insurance
        public void ShowInsurance(IInsurable shipment)
        {
            Console.WriteLine(
                "Insurance Amount: Rs. " + shipment.CalculateInsurance()
            );

            shipment.DisplayInsuranceDetails();
        }

        // Shipment Statistics using Tuple
        public (int TotalShipments, int DeliveredShipments,
                int PendingShipments, int CancelledShipments)
            GetShipmentStatistics(Shipment[] shipments)
        {
            int total = shipments.Length;
            int delivered = 0;
            int pending = 0;
            int cancelled = 0;

            foreach (Shipment shipment in shipments)
            {
                if (shipment.DeliveryStatus == "Delivered")
                    delivered++;
                else if (shipment.DeliveryStatus == "Cancelled")
                    cancelled++;
                else
                    pending++;
            }

            return (total, delivered, pending, cancelled);
        }

        // Tuple Deconstruction
        public void DisplayStatistics(Shipment[] shipments)
        {
            var (total, delivered, pending, cancelled) =
                GetShipmentStatistics(shipments);

            Console.WriteLine("\n===== SHIPMENT STATISTICS =====");
            Console.WriteLine($"Total Shipments     : {total}");
            Console.WriteLine($"Delivered Shipments : {delivered}");
            Console.WriteLine($"Pending Shipments   : {pending}");
            Console.WriteLine($"Cancelled Shipments : {cancelled}");
        }
    }
}
