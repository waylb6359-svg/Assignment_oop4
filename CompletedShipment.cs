using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_oop4
{
    internal class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode) : base(trackingCode)
        {
        }

        public override decimal EstimatedCost
        {
            get
            {
                return 0;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
        }

        public override string GetTrackingStatus()
        {
            return "Shipment has been completed.";
        }
    }
}
