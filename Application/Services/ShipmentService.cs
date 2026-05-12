using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class ShipmentService
    {
        public event EventHandler<Shipment>? ShipmentUpdated;

        public void UpdateShipment(Shipment shipment, string newStatus)
        {
            shipment.Status = newStatus;
            ShipmentUpdated?.Invoke(this, shipment);
        }
    }
}
