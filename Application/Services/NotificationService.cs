using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class NotificationService
    {
        public NotificationService() { }

        public void Notify(object? sender, Shipment shipment)
        {
            Debug.WriteLine($"Notifying status change for Shipment ID: {shipment.Id}");
        }
    }
}
