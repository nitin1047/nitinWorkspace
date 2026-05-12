using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

/// <summary>
/// Tracks delayed inventory quantities from orders for accurate inventory level syncing back to platforms. Links to SourceOrders for order details.
/// </summary>
[Table("DelayedInventoryQuantityTracking")]
[Index("UserId", "StoreIntegrationId", "StoreReferenceId", "InventoryId", Name = "UQ_DelayedInventory_Natural", IsUnique = true)]
public partial class DelayedInventoryQuantityTracking
{
    [Key]
    public long Id { get; set; }

    public int UserId { get; set; }

    public int StoreIntegrationId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string StoreReferenceId { get; set; } = null!;

    public long InventoryId { get; set; }

    [StringLength(100)]
    public string? LocationId { get; set; }

    public int Quantity { get; set; }

    public byte Source { get; set; }

    [Precision(3)]
    public DateTime CreatedTimestamp { get; set; }

    [Precision(3)]
    public DateTime ReleaseTimestamp { get; set; }

    public bool IsActive { get; set; }

    [Precision(3)]
    public DateTime ModifiedAt { get; set; }
}
