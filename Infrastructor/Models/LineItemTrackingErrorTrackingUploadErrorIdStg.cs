using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("LineItemTrackingError_TrackingUploadErrorId_stg", Schema = "archive")]
public partial class LineItemTrackingErrorTrackingUploadErrorIdStg
{
    public int? LineItemTrackingErrorId { get; set; }
}
