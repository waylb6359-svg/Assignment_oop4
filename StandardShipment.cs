using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_oop4
{
    internal class StandardShipment : Shipment, IInsurable
    {
        public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
           : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }



        public override string GetTrackingStatus()
        {
            return "Standard shipment is in transit.";
        }


        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

    }
}
