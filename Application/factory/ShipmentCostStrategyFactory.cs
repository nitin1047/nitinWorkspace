using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class ShipmentCostStrategyFactory
    {
        IServiceProvider sp;
        
        public ShipmentCostStrategyFactory(IServiceProvider sp)
        {
            this.sp = sp;
        }

        public IShipmentCostStrategy Create(string Carrier)
        {
            if (Carrier == "UPS") // UPS
            {
                return new UPSShpimentCostStrategy();
            }
            else if (Carrier == "Fedex") // FedEx
            {
                return new FedexShipmentCostStrategy();
            }
            else
            {
                throw new NotSupportedException("Unsupported carrier");
            }
        }
    }
}
