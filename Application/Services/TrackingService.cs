using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class TrackingService
    {
        public TrackingService() { }

        public void Tracking(object? sender, Shipment shipment)
        {
            Debug.WriteLine($"Tracking for Shipment ID: {shipment.Id}");
        }
    }
}
