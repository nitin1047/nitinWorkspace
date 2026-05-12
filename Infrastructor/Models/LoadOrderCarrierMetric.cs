using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("Load_OrderCarrierMetrics")]
public partial class LoadOrderCarrierMetric
{
    public int? OrderId { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? Carrier { get; set; }

    public int? BillableWeightOunces { get; set; }

    public int? FulfillmentCenterId { get; set; }

    public int? ShipbobZoneUsed { get; set; }

    public int? ChosenShipOptionsId { get; set; }

    public int? IsSignatureRequired { get; set; }

    public DateTime? InsertDate { get; set; }
}
