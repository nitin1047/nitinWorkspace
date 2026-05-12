using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

/// <summary>
/// Maps source line items to internal inventory. If COUNT(*)&gt;1 for a SourceOrderLineItemId, its a bundle. ResolutionType in SourceOrderLineItems indicates the type.
/// </summary>
public partial class ExternalLineItemInventoryMapping
{
    [Key]
    public long Id { get; set; }

    public long SourceOrderLineItemId { get; set; }

    public long InventoryId { get; set; }

    public int QuantityPerSourceUnit { get; set; }

    public int IngestedQuantity { get; set; }

    public int FulfilledQuantity { get; set; }

    [Precision(3)]
    public DateTime InsertDate { get; set; }

    [ForeignKey("SourceOrderLineItemId")]
    [InverseProperty("ExternalLineItemInventoryMappings")]
    public virtual SourceOrderLineItem SourceOrderLineItem { get; set; } = null!;
}
