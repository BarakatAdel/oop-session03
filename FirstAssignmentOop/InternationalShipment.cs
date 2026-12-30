using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FirstAssignmentOop
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
                else
                {
                    Console.WriteLine("you should enter destinationCountry");
                }
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }
        public InternationalShipment(string trackingCode,string description,decimal weight ,decimal deliveryFee,DeliveryAddress destination,string destinationCountry,decimal customsFee):base(trackingCode,description,weight,deliveryFee,destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override decimal EstimatedCost()
        {
            
            {
                return DeliveryFee+(Weight*5) + customsFee;
            }
        }
        public override void PrintShipment()
        {
            Console.Write($"trackingCode:{TrackingCode}\n,description:{Description}\n,weight:{Weight}\n,deliveryFee:{DeliveryFee}\n,destination:{destination}\n,estimatedCost:{EstimatedCost}\n");
            Console.WriteLine($"Destination Country :${DestinationCountry}\n,Custom Fee :{CustomsFee}");
        }
        public void PrintCustomFee(decimal customeFee)
        {
            CustomsFee = customeFee;
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("General Custom Report InternationalShipment");
        }

        public override string GetTrackingStatus()
        {
            return $"International Shipment {TrackingCode} has been Delivered.";
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost() * 0.12m;
        }
    }
}   
