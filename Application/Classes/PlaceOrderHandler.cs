using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class PlaceOrderHandler : IRequestHandler<PlaceOrderCommand, PlaceOrderResult>
    {
        //private readonly IInventoryService _inventory;
        //private readonly IRateShoppingService _rateShop;
        //private readonly IFulfillmentService _fulfillment;
        //private readonly IEventBus _eventBus;

        //public PlaceOrderHandler(
        //    IInventoryService inventory,
        //    IRateShoppingService rateShop,
        //    IFulfillmentService fulfillment,
        //    IEventBus eventBus)
        //{
        //    _inventory = inventory;
        //    _rateShop = rateShop;
        //    _fulfillment = fulfillment;
        //    _eventBus = eventBus;
        //}

        public async Task<PlaceOrderResult> Handle(PlaceOrderCommand cmd, CancellationToken ct)
        {
            //// 1) Reserve inventory (across FCs)
            //var fcId = await _inventory.ReserveAsync(cmd.Lines, ct);

            //// 2) Rate shop + choose service (UPS Ground, FedEx 2Day, etc.)
            //var carrierService = await _rateShop.SelectBestServiceAsync(fcId, cmd.DestinationZip, ct);

            //// 3) Create fulfillment task
            //await _fulfillment.CreatePickPackTaskAsync(cmd.OrderId, fcId, cmd.Lines, carrierService, ct);

            //// 4) Publish event for downstream systems
            //await _eventBus.PublishAsync(new OrderPlacedEvent(cmd.OrderId, cmd.CustomerId, fcId, carrierService), ct);

            return new PlaceOrderResult(cmd.OrderId, "1", "carrierService");
        }
    }
}
