using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("TrackingUploadErrorType")]
public partial class TrackingUploadErrorType
{
    [Key]
    public short TrackingUploadErrorTypeId { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }

    [InverseProperty("ErrorType")]
    public virtual ICollection<LineItemTrackingError> LineItemTrackingErrors { get; set; } = new List<LineItemTrackingError>();

    [InverseProperty("TrackingUploadErrorType")]
    public virtual ICollection<TrackingUploadError> TrackingUploadErrors { get; set; } = new List<TrackingUploadError>();
}
