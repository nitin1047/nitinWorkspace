using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Index("InsertDateTime", "SyncType", Name = "NCI_IntegrationSyncMetrics_InsertDateTime_SyncType")]
[Index("SyncStartDateTime", Name = "NCI_IntegrationSyncMetrics_SyncStartDateTime")]
[Index("UserId", "InsertDateTime", "SyncType", Name = "NCI_IntegrationSyncMetrics_UserId_InsertDateTime_SyncType")]
[Index("StoreIntegrationId", "SyncStartDateTime", "SyncType", "OrderId", "OrderStatus", "OrderSubStatus", "SyncCount", "ErrorType", Name = "NCI_IntegrationsSyncMetrics_StoreIntegrationId_SyncStartDateTime_SyncType_OrderId_OrderStatus_OrderSubStatus_SyncCount_ErrorType")]
public partial class IntegrationsSyncMetric
{
    [Key]
    public long Id { get; set; }

    public int UserId { get; set; }

    public int StoreIntegrationId { get; set; }

    [StringLength(200)]
    public string? StoreName { get; set; }

    public short PlatformSource { get; set; }

    public bool IsSuccessMetric { get; set; }

    public DateTime SyncStartDateTime { get; set; }

    public int SyncType { get; set; }

    public int? OrderId { get; set; }

    [StringLength(300)]
    public string? StoreReferenceId { get; set; }

    [StringLength(20)]
    public string? OrderStatus { get; set; }

    [StringLength(50)]
    public string? OrderSubStatus { get; set; }

    public int? SyncCount { get; set; }

    public int ErrorType { get; set; }

    public DateTime? ErrorTimeStamp { get; set; }

    public DateTime InsertDateTime { get; set; }

    public int? RetryCount { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    [ForeignKey("ErrorType")]
    [InverseProperty("IntegrationsSyncMetrics")]
    public virtual SyncFailureErrorType ErrorTypeNavigation { get; set; } = null!;

    [ForeignKey("SyncType")]
    [InverseProperty("IntegrationsSyncMetrics")]
    public virtual SyncType SyncTypeNavigation { get; set; } = null!;
}
