using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("TrackingUploadStatus")]
[Index("OrderId", "PlatformTrackingReferenceId", Name = "IX_TrackingUploadStatus_OrderId_PlatformTrackingReferenceId")]
[Index("OrderId", "PlatformTrackingReferenceId", Name = "UQ_TrackingUploadStatus_OrderId_PlatformTrackingReferenceId", IsUnique = true)]
public partial class TrackingUploadStatus
{
    [Key]
    public int TrackingUploadStatusId { get; set; }

    public int OrderId { get; set; }

    public bool IsTrackingUploaded { get; set; }

    public DateTime? TrackingUploadTimeStamp { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string PlatformTrackingReferenceId { get; set; } = null!;

    public short? TrackingEventStatusId { get; set; }

    public DateTime? TrackingEventPostTime { get; set; }

    [ForeignKey("TrackingEventStatusId")]
    [InverseProperty("TrackingUploadStatuses")]
    public virtual TrackingEventStatus? TrackingEventStatus { get; set; }
}
