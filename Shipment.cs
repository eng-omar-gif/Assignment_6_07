using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP02
{
    public class Shipment
    {
       

        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        { get { return _trackingCode; } }
        
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }
        public DeliveryAddress Destination { get; set; }
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1m, 50m, default(DeliveryAddress)) { }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            _trackingCode = string.IsNullOrWhiteSpace(trackingCode)? "UNKNOWN": trackingCode;
            _description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            _weight = weight > 0 ? weight : 1m;
            _deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;
            Destination = destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);

            Console.WriteLine("Description: " + Description);

            Console.WriteLine("Weight: " + Weight);

            Console.WriteLine("Delivery Fee: " + DeliveryFee);

            Console.WriteLine("Destination: " + Destination.GetFullAddress());

            Console.WriteLine("Estimated Cost: " + EstimatedCost);
        }
    }
}
