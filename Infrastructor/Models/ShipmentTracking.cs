using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

/// <summary>
/// Shipment tracking header. Line items tracked via ShipmentLineItems junction table. Jobs query by ShipmentTrackingStatus=2 and UpdatedAt.
/// </summary>
[Table("ShipmentTracking")]
public partial class ShipmentTracking
{
    [Key]
    public long Id { get; set; }

    public long SourceOrderId { get; set; }

    public long ShipmentId { get; set; }

    [StringLength(255)]
    public string? TrackingUrl { get; set; }

    [StringLength(255)]
    public string? TrackingId { get; set; }

    [StringLength(50)]
    public string? CarrierCode { get; set; }

    [StringLength(50)]
    public string? ResolvedCarrierCode { get; set; }

    public byte ShipmentTrackingStatus { get; set; }

    [Precision(3)]
    public DateTime? TrackingPushedAt { get; set; }

    [Precision(3)]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("ShipmentTracking")]
    public virtual ICollection<ShipmentLineItem> ShipmentLineItems { get; set; } = new List<ShipmentLineItem>();

    [ForeignKey("SourceOrderId")]
    [InverseProperty("ShipmentTrackings")]
    public virtual SourceOrder SourceOrder { get; set; } = null!;
}
