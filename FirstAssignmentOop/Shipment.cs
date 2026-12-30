using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FirstAssignmentOop
{
    public abstract class Shipment:ITrackable,IInsurable
    {   
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress destination { get; set; }
        public Shipment(string TrackingCode, string Description, decimal DeliveryFee, decimal Weight, DeliveryAddress Destination)
        {
            trackingCode = TrackingCode;
            description = Description;
            weight = Weight;
            deliveryFee = DeliveryFee;
            destination = Destination;
        }
        public Shipment(string TrackingCode)
        {
            trackingCode = TrackingCode;
            description = "Unkown";
            weight = 1;
            deliveryFee = 50;
            destination = default;
        }
        public Shipment() { }
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Unknown trackingCode");
                }
                else
                {
                    trackingCode = value;
                }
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
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Unknown description");
                }
                else
                {
                    description = value;
                }
            }


        }
        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
                else
                {
                    Console.WriteLine("invalid deliveryFee ");
                }
            }
        }
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
                else
                {
                    Console.WriteLine("invalid Weight ");
                }
            }
        }
        public abstract decimal EstimatedCost();
        public decimal UpadateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                return newFee;
            }else
            {
                return -1;
            }
        }
        public abstract void PrintShipment();
        public void UpdataWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }
        public void UpdataWeight(decimal newWeight,decimal ExtraPackingWeight)
        {
            weight = newWeight + ExtraPackingWeight;
        }
        public virtual void GeneralCustomReport()
        {
            Console.WriteLine("General Custom Report Shipment");
        }

        public abstract string GetTrackingStatus();

        public abstract decimal CalculateInsurance();

    }
    }
