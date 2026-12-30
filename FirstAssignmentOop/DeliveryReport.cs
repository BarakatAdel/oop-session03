using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAssignmentOop
{
    public class DeliveryReport
    {
        public void PrintShiment(ITrackable Shipment)
        {
            Console.WriteLine($"All tracking status of any shipment:  {Shipment.GetTrackingStatus()} ");
        }
        public void PrintInsurance(IInsurable Shipment)
        {
            Console.WriteLine($"Print all insurance Costs : {Shipment.CalculateInsurance()}");
        }
    }
}
