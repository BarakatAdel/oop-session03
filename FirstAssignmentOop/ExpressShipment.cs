using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAssignmentOop
{
  public class ExpressShipment:Shipment
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }
        public ExpressShipment(string trackingCode,string description,decimal weight,decimal deliveryFee,DeliveryAddress destination,decimal extraFee):base(trackingCode,description,weight,deliveryFee,destination)
        {
                ExtraFee=extraFee;
        }
        public override decimal EstimatedCost()
        {
            
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
        public override void PrintShipment()
        {
            Console.Write($"trackingCode:{TrackingCode}\n,description:{Description}\n,weight:{Weight}\n,deliveryFee:{DeliveryFee}\n,destination:{destination}\n,estimatedCost:{EstimatedCost}\n");
            Console.WriteLine($"Extra Fee :{extraFee}");
        }
        public void PrintExtraFee(decimal ExtraFee)
        {
            extraFee = ExtraFee;
        }

        public override string GetTrackingStatus()
        {
            return $"Express Shipment {TrackingCode} is Out for Delivery. ";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost() * 0.08m;
        }
    }
}
