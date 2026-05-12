using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("LineItemTrackingError_stg", Schema = "archive")]
public partial class LineItemTrackingErrorStg
{
    public int? LineItemTrackingErrorId { get; set; }
}
