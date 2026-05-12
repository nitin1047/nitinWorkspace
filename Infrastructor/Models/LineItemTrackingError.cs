using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("LineItemTrackingError")]
[Index("TrackingUploadErrorId", "LineItemId", Name = "IX_LineItemTrackingError_TrackingUploadErrorId_LineItemId")]
public partial class LineItemTrackingError
{
    [Key]
    public int LineItemTrackingErrorId { get; set; }

    public int TrackingUploadErrorId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LineItemId { get; set; } = null!;

    public short ErrorTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Sku { get; set; } = null!;

    public DateTime? Timestamp { get; set; }

    public short RetryCount { get; set; }

    public bool IsTrackUploaded { get; set; }

    [ForeignKey("ErrorTypeId")]
    [InverseProperty("LineItemTrackingErrors")]
    public virtual TrackingUploadErrorType ErrorType { get; set; } = null!;

    [ForeignKey("TrackingUploadErrorId")]
    [InverseProperty("LineItemTrackingErrors")]
    public virtual TrackingUploadError TrackingUploadError { get; set; } = null!;
}
