using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("InventoryLastSyncCounts_CLONE")]
public partial class InventoryLastSyncCountsClone
{
    [Column("ID")]
    public int? Id { get; set; }

    public bool? IsActive { get; set; }

    public int? StoreIntegrationId { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? StoreReferenceId { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? InventoryId { get; set; }

    public int? Quantity { get; set; }

    public DateTime? Timestamp { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ProductHash { get; set; }

    public DateTime? ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public DateTime? LastPostTime { get; set; }
}
