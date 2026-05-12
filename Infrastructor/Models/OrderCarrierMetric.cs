using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

public partial class OrderCarrierMetric
{
    [Key]
    [Column("OrderID")]
    public int OrderId { get; set; }

    public DateTime InsertDate { get; set; }

    public int FulfillmentCenterId { get; set; }

    public bool IsSignatureRequired { get; set; }

    public int? ChosenShipOptionsId { get; set; }

    public int? ShipbobZoneUsed { get; set; }

    public int? BillableWeightOunces { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string Carrier { get; set; } = null!;
}
