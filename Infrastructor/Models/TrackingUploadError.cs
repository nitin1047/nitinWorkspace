using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("TrackingUploadError")]
[Index("UserId", "OrderId", Name = "IX_TrackingUploadError_UserId_OrderId")]
public partial class TrackingUploadError
{
    [Key]
    public int TrackingUploadErrorId { get; set; }

    public int UserId { get; set; }

    public int StoreIntegrationId { get; set; }

    public int OrderId { get; set; }

    public DateTime ErrorTime { get; set; }

    public short TrackingUploadErrorTypeId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string StoreName { get; set; } = null!;

    public short PlatformSource { get; set; }

    public short RetryCount { get; set; }

    public bool IsTrackingUploaded { get; set; }

    [InverseProperty("TrackingUploadError")]
    public virtual ICollection<LineItemTrackingError> LineItemTrackingErrors { get; set; } = new List<LineItemTrackingError>();

    [ForeignKey("TrackingUploadErrorTypeId")]
    [InverseProperty("TrackingUploadErrors")]
    public virtual TrackingUploadErrorType TrackingUploadErrorType { get; set; } = null!;
}
