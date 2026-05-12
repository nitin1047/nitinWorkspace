using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("TrackingEventStatus")]
public partial class TrackingEventStatus
{
    [Key]
    public short TrackingEventStatusId { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public short PlatformId { get; set; }

    [InverseProperty("TrackingEventStatus")]
    public virtual ICollection<TrackingUploadStatus> TrackingUploadStatuses { get; set; } = new List<TrackingUploadStatus>();
}
