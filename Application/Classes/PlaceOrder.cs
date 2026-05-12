using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public record PlaceOrderCommand(
      string OrderId,
      string CustomerId,
      List<(string Sku, int Qty)> Lines,
      string DestinationZip
  ) : IRequest<PlaceOrderResult>;

    public record PlaceOrderResult(
        string OrderId,
        string FulfillmentCenterId,
        string CarrierService
    );
}
