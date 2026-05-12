using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Index("LocationId", Name = "IX_InventoryLastSyncCounts_LocationId")]
[Index("StoreIntegrationId", "StoreReferenceId", Name = "NCI_InventoryLastSyncCounts_StoreIntegrationId_StoreReferenceId_Covering")]
public partial class InventoryLastSyncCount
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    public bool IsActive { get; set; }

    public int StoreIntegrationId { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string StoreReferenceId { get; set; } = null!;

    public int? Quantity { get; set; }

    public DateTime? Timestamp { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ProductHash { get; set; }

    public DateTime? LastPostTime { get; set; }

    public int? UserId { get; set; }

    [StringLength(400)]
    [Unicode(false)]
    public string? Sku { get; set; }

    public DateTime? InventoryInActiveTime { get; set; }

    [StringLength(1000)]
    public string? ActivityLog { get; set; }

    public int? IncomingQuantity { get; set; }

    public int? DelayQuantity { get; set; }

    [StringLength(100)]
    public string? LocationId { get; set; }
}
