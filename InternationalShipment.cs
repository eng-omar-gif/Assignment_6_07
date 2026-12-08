using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP02
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

         public string DestinationCountry
         {

            get{ return destinationCountry ;}

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Destination country cannot be empty.");
                destinationCountry = value;

            }

        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException(
                        "Customs fee cannot be negative.");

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

            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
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
    }
}
