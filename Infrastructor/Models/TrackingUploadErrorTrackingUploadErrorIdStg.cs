using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("TrackingUploadError_TrackingUploadErrorId_stg", Schema = "archive")]
public partial class TrackingUploadErrorTrackingUploadErrorIdStg
{
    public int? TrackingUploadErrorId { get; set; }
}
