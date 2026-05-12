using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class FedexShipmentCostStrategy : IShipmentCostStrategy
    {
        public decimal CalculateShipmentCost(Shipment shipment)
        {
            return shipment.Weight * 0.85m * shipment.ServiceTypeID  * 1.5m; // Example cost calculation for FedEx
        }
    }
}
