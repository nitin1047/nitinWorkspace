using Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class ShpimentCostStrategyService
    {
        private ShipmentCostStrategyFactory _shipmentcostStrategyfactory;

        public ShpimentCostStrategyService(ShipmentCostStrategyFactory shipmentcostStrategyfactory)
        {
            _shipmentcostStrategyfactory = shipmentcostStrategyfactory;
        }   

        public decimal CalculateShipmentCost(Shipment shipment)
        {
            IShipmentCostStrategy _strategy =  _shipmentcostStrategyfactory.Create(shipment.Carrier);

            return _strategy.CalculateShipmentCost(shipment);
        }        
    }

}
