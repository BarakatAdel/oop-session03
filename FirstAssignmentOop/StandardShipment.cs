using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAssignmentOop
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override void PrintShipment()
        {
            Console.Write($"trackingCode:{TrackingCode}\n,description:{Description}\n,weight:{Weight}\n,deliveryFee:{DeliveryFee}\n,destination:{destination}\n,estimatedCost:{EstimatedCost}\n");
        }
        public override decimal EstimatedCost()
        {
            return DeliveryFee + (Weight * 5);

        }

        public override string GetTrackingStatus()
        {
            return $"Standerd Shipment {TrackingCode} is Ready.";
        }

        public override decimal CalculateInsurance()
        {
            
            return EstimatedCost()*0.05m;
        }
    }
}
