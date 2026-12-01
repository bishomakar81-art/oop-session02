using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_6
{
    public class ExpressShipment:Shipment
    {
        private decimal extraFee;
        
        public decimal Extrafee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }

        }
        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            :base (trackingCode,description,weight,deliveryFee,destination)

        {
            if (extraFee < 0)
                throw new ArgumentException("Invalid Extra Fee");

            extraFee = extraFee;


        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + extraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");
            base.PrintShipment();
            Console.WriteLine("Extra Fee: " + extraFee);
        }
    }
}
