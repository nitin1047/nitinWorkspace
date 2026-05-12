using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

/// <summary>
/// Many-to-many junction table: Tracks which line items are in which shipments. Supports partial fulfillment where one line item spans multiple shipments.
/// </summary>
[Index("ShipmentTrackingId", "SourceOrderLineItemId", Name = "UQ_ShipmentLineItems_ShipmentLineItem", IsUnique = true)]
public partial class ShipmentLineItem
{
    [Key]
    public long Id { get; set; }

    public long ShipmentTrackingId { get; set; }

    public long SourceOrderLineItemId { get; set; }

    public int ShippedQuantity { get; set; }

    [Precision(3)]
    public DateTime InsertDate { get; set; }

    [ForeignKey("ShipmentTrackingId")]
    [InverseProperty("ShipmentLineItems")]
    public virtual ShipmentTracking ShipmentTracking { get; set; } = null!;

    [ForeignKey("SourceOrderLineItemId")]
    [InverseProperty("ShipmentLineItems")]
    public virtual SourceOrderLineItem SourceOrderLineItem { get; set; } = null!;
}
