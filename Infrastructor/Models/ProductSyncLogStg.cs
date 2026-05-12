using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("ProductSyncLog_stg", Schema = "archive")]
public partial class ProductSyncLogStg
{
    public int? ProductSyncLogId { get; set; }
}
