using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

/// <summary>
/// Line items from external orders. FulfilledQuantity is updated after pushing to Shopify.
/// </summary>
[Index("SourceOrderId", "ExternalLineItemId", Name = "UQ_SourceOrderLineItems_OrderExternal", IsUnique = true)]
public partial class SourceOrderLineItem
{
    [Key]
    public long Id { get; set; }

    public long SourceOrderId { get; set; }

    [StringLength(255)]
    public string ExternalLineItemId { get; set; } = null!;

    [StringLength(255)]
    public string? ExternalProductId { get; set; }

    [StringLength(255)]
    public string? ExternalVariantId { get; set; }

    [StringLength(255)]
    public string? Sku { get; set; }

    public byte ResolutionType { get; set; }

    public int OrderedQuantity { get; set; }

    public int FulfillableQuantity { get; set; }

    public int FulfilledQuantity { get; set; }

    public int RefundedQuantity { get; set; }

    public bool IsIncluded { get; set; }

    [StringLength(255)]
    public string? ExclusionReason { get; set; }

    [Precision(3)]
    public DateTime InsertDate { get; set; }

    [InverseProperty("SourceOrderLineItem")]
    public virtual ICollection<ExternalLineItemInventoryMapping> ExternalLineItemInventoryMappings { get; set; } = new List<ExternalLineItemInventoryMapping>();

    [InverseProperty("SourceOrderLineItem")]
    public virtual ICollection<ShipmentLineItem> ShipmentLineItems { get; set; } = new List<ShipmentLineItem>();

    [ForeignKey("SourceOrderId")]
    [InverseProperty("SourceOrderLineItems")]
    public virtual SourceOrder SourceOrder { get; set; } = null!;
}
