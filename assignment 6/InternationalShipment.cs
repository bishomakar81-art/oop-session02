using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_6
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry;}
            set
            { if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;

            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                customsFee = value;
            }
        }
        public InternationalShipment(
       string trackingCode,
       string description,
       decimal weight,
       decimal deliveryFee,
       DeliveryAddress destination,
       string destinationCountry,
       decimal customsFee)
       : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Invalid Country");

            if (customsFee < 0)
                throw new ArgumentException("Invalid Customs Fee");

            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");
            base.PrintShipment();
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee);
        }
    }
}
    


