
using System;
using CourierManagement.Models;

namespace CourierManagement.Services
{
    public class ShipmentService
    {
        // Method 1: Calculate charge using weight
        public decimal CalculateCharge(double weight)
        {
            return (decimal)weight * 50;
        }

        // Method 2: Calculate charge using weight and distance
        public decimal CalculateCharge(double weight, double distance)
        {
            return (decimal)(weight * 50 + distance * 2);
        }

        // Method 3: Calculate charge using weight,
        // distance and insurance
        public decimal CalculateCharge(
            double weight,
            double distance,
            decimal insuranceCharge)
        {
            return (decimal)(weight * 50 + distance * 2)
                   + insuranceCharge;
        }

        // Calculate shipment bill using named tuple
        public (decimal Subtotal, decimal GSTAmount,
                decimal FinalAmount) CalculateShipmentBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            decimal subtotal = deliveryCharge
                             + insuranceCharge
                             + customsCharge;

            decimal gstAmount = subtotal * 0.18m;

            decimal finalAmount = subtotal + gstAmount;

            return (subtotal, gstAmount, finalAmount);
        }
    }
}
