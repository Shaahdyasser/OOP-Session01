using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Session01.DeliveryAddress;

namespace OOP_Session01
{
    internal class Shipment
    {

        

        struct Shipment
        {
            private string trackingCode;
            private string description;
            private double weight;
            private decimal deliveryfee;

            public decimal EstimatedCost
            {
                get
                {
                    return Deliveryfee + (decimal)(weight * 5);
                }
            }

            public string Description
            {
                get
                {
                    return description;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }

            }

            public double Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal Deliveryfee
            {
                get { return deliveryfee; }
                set
                {
                    if (value > 0)
                        deliveryfee = value;
                }
            }

            public string TrackingCode 
            {
                get
                {
                    return trackingCode;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public Shipment(string trackingCode)
            {
                trackingCode = string.IsNullOrWhiteSpace(trackingCode ? "Unknown" :trackingCode;

                description = "Unknown";
                weight = 1;
                deliveryfee = 50; 
                Destination = default;
            }

            public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
            {
                trackingCode = string.IsNullOrWhiteSpace(trackingCode)? "Unknown": trackingCode;

                description = "Unknown";
                weight = 1;
                deliveryFee = 50;
                Destination = default;

                Description = description;
                Weight = weight;
                Deliveryfee = deliveryFee;
                Destination = destination;
            }

            public void UpdateDeliveryfee(decimal newFee)
            {
                if(newFee > 0)
                {
                    deliveryfee = newFee;
                }
            }


            public void PrintShipment()
            {
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight);
                Console.WriteLine("Delivery Fee: " + Deliveryfee);
                Console.WriteLine("Destination: " + Destination.GetFullAddress());
                Console.WriteLine("Estimated Cost: " + EstimatedCost);
            }

        }

       







    }
}
