using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

/// <summary>
/// Bulk operation requests with support for both external and internal request tracking. Includes Type classification for different operation categories.
/// </summary>
[Table("BulkOperationRequest")]
public partial class BulkOperationRequest
{
    [Key]
    public long Id { get; set; }

    [StringLength(255)]
    public string? ExternalRequestId { get; set; }

    [StringLength(255)]
    public string? InternalRequestId { get; set; }

    [StringLength(50)]
    public string Type { get; set; } = null!;

    public short Status { get; set; }

    [Precision(3)]
    public DateTime RequestedAt { get; set; }

    public int StoreIntegrationId { get; set; }

    [Precision(3)]
    public DateTime? CompletedAt { get; set; }

    public int? TotalObjectCount { get; set; }

    [Precision(3)]
    public DateTime? ExternalCreatedAt { get; set; }

    [Precision(3)]
    public DateTime? ExternalCompletedAt { get; set; }

    [StringLength(255)]
    public string? Notes { get; set; }

    public int PlatformSource { get; set; }
}
