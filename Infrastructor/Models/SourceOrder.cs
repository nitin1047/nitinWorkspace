using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

/// <summary>
/// External order references from ecommerce platforms. UserId and StoreIntegrationId identify the merchant.
/// </summary>
[Index("StoreIntegrationId", "StoreReferenceId", "IsActive", Name = "UQ_SourceOrders_StoreReference", IsUnique = true)]
public partial class SourceOrder
{
    [Key]
    public long Id { get; set; }

    public int UserId { get; set; }

    public int StoreIntegrationId { get; set; }

    public int PlatformSource { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string StoreReferenceId { get; set; } = null!;

    [StringLength(255)]
    public string? StoreOrderNumber { get; set; }

    [Precision(3)]
    public DateTime CreatedDate { get; set; }

    public byte ProcessingStatus { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public short OrderIngestionErrorTypeId { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DeActivatedAt { get; set; }

    [Precision(3)]
    public DateTime InsertDate { get; set; }

    [ForeignKey("OrderIngestionErrorTypeId")]
    [InverseProperty("SourceOrders")]
    public virtual OrderIngestionErrorType OrderIngestionErrorType { get; set; } = null!;

    [InverseProperty("SourceOrder")]
    public virtual ICollection<ShipmentTracking> ShipmentTrackings { get; set; } = new List<ShipmentTracking>();

    [InverseProperty("SourceOrder")]
    public virtual ICollection<SourceOrderLineItem> SourceOrderLineItems { get; set; } = new List<SourceOrderLineItem>();
}
