using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class SLAMonitoringService
    {
        public SLAMonitoringService() { }

        public void UpdateSLAState(object? sender, Shipment shipment)
        {
            Debug.WriteLine($"Updating SLA state for Shipment ID: {shipment.Id}");
        }
    }
}
