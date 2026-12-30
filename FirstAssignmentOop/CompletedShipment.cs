using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAssignmentOop
{
    public sealed class CompletedShipment : Shipment
    {
        public override decimal CalculateInsurance()
        {
            throw new NotImplementedException();
        }

        public override decimal EstimatedCost()
        {
            throw new NotImplementedException();
        }

        public override string GetTrackingStatus()
        {
            throw new NotImplementedException();
        }

        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }
    }
}
