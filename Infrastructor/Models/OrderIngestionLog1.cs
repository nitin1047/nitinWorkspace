using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("OrderIngestionLog", Schema = "telemetry")]
[Index("CorrelationId", Name = "IX_OrderIngestionLog_CorrelationId")]
[Index("EventTimestamp", "UserId", "StoreIntegrationId", Name = "IX_OrderIngestionLog_EventTimestamp_UserId_StoreIntegrationId")]
[Index("StoreReferenceId", Name = "IX_OrderIngestionLog_StoreReferenceId")]
public partial class OrderIngestionLog1
{
    [Key]
    public long Id { get; set; }

    public long UserId { get; set; }

    public long StoreIntegrationId { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string StoreReferenceId { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? EventName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? EventStage { get; set; }

    public int? IntegrationDelayMinutes { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CorrelationId { get; set; }

    public bool? OrderIngested { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? OrderPullType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PlatformSource { get; set; }

    public int? RetryCount { get; set; }

    public short? ErrorTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? StageState { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? StageStatus { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? StoreName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? StoreOrderId { get; set; }

    public DateTime EventTimestamp { get; set; }

    public DateTime InsertTimestamp { get; set; }
}
