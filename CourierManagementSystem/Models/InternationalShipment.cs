
using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class InternationalShipment : Shipment,
        ITrackable, IInsurable, IDeliverable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsCharge { get; set; }
        public decimal InternationalShippingCharge { get; set; }

        public InternationalShipment(
            int shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            string destinationCountry,
            decimal customsCharge,
            decimal internationalShippingCharge
        ) : base(shipmentId, senderName, receiverName,
                 source, destination, weight)
        {
            DestinationCountry = destinationCountry;
            CustomsCharge = customsCharge;
            InternationalShippingCharge = internationalShippingCharge;
        }

        public override decimal CalculateDeliveryCharge()
        {
            return ((decimal)Weight * 500) + CustomsCharge;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine($"Country         : {DestinationCountry}");
            Console.WriteLine($"Customs Charge  : Rs. {CustomsCharge}");
            Console.WriteLine($"International Shipping Charge : Rs. {InternationalShippingCharge}");
            Console.WriteLine($"Delivery Charge : Rs. {CalculateDeliveryCharge()}");
        }

        // ITrackable
        public void TrackShipment()
        {
            Console.WriteLine($"Tracking Shipment ID: {ShipmentId}");
            Console.WriteLine($"Current Status: {DeliveryStatus}");
        }

        public string GetCurrentLocation()
        {
            return Destination;
        }

        // IInsurable
        public decimal CalculateInsurance()
        {
            return (decimal)Weight * 10;
        }

        public void DisplayInsuranceDetails()
        {
            Console.WriteLine($"Insurance Charge: Rs. {CalculateInsurance()}");
        }

        // IDeliverable
        public void DeliverShipment()
        {
            DeliveryStatus = "Delivered";
            Console.WriteLine("International shipment delivered!");
        }

        public void UpdateDeliveryStatus()
        {
            DeliveryStatus = "In Transit";
            Console.WriteLine("International shipment status updated!");
        }
    }
}
