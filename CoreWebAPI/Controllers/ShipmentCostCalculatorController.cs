using Application;
using CoreWebAPI.Filters;
using Infrastructor;
using Infrastructor.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ShipmentCostCalculatorController
    {
        private ShpimentCostStrategyService _shipmentCostStrategyService;

        private readonly ILogger<ShipmentCostCalculatorController> _logger;


        public ShipmentCostCalculatorController(ShpimentCostStrategyService shipmentCostStrategyService, ILogger<ShipmentCostCalculatorController> logger)
        {
            _shipmentCostStrategyService = shipmentCostStrategyService;
            _logger = logger;   
        }

        [HttpPost]
        public decimal CalculateShipmentCost(Shipment shipment)
        {
            _logger.LogInformation("Calculating shipment cost for shipment ID: {ShipmentId}", shipment.Id);
            NotificationService ns = new NotificationService();
            TrackingService ts = new TrackingService();
            SLAMonitoringService sla = new SLAMonitoringService();
            ShipmentService shipmentService = new ShipmentService();

            shipmentService.ShipmentUpdated += ns.Notify;
            shipmentService.ShipmentUpdated += ts.Tracking;
            shipmentService.ShipmentUpdated += sla.UpdateSLAState;

            shipmentService.UpdateShipment(shipment, "Calculating Cost");
           
            return _shipmentCostStrategyService.CalculateShipmentCost(shipment);
        }
    }
}
