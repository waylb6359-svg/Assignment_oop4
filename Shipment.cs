using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_oop4
{
    internal abstract class Shipment : ITrackable
    {

        private string DescriPtion = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;
        private string trackingCode;
        private DeliveryAddress destination;


        public Shipment(string TrackingCode)
        {
            trackingCode = TrackingCode;
        }

        public Shipment(string TrackingCode, string descriPtion, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
        {
            trackingCode = TrackingCode;
            DescriPtion = descriPtion;
            weight = Weight;
            deliveryFee = DeliveryFee;
            destination = Destination;

        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;

            }

        }
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            Weight = newWeight + packingWeight;
        }



        public string Description
        {
            get { return DescriPtion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }
                DescriPtion = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                {
                    return;
                }
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value <= 0)
                {
                    return;
                }
                deliveryFee = value;
            }
        }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }
                trackingCode = value;
            }

        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }


        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        public abstract string GetTrackingStatus();

    }
}
