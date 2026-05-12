using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("AmazonDelayOrder")]
[Index("ReleaseAt", "IsProcessed", Name = "IX_AmazonDelayOrder_ReleaseAt_IsProcessed", IsDescending = new[] { true, false })]
public partial class AmazonDelayOrder
{
    [Key]
    public int AmazonDelayOrderId { get; set; }

    public int StoreIntegrationId { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string StoreReferenceId { get; set; } = null!;

    public DateTime ReleaseAt { get; set; }

    public bool IsProcessed { get; set; }

    public int OrderPullTypeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? OperationId { get; set; }
}
