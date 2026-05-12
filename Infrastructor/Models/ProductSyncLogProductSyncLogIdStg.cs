using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("ProductSyncLog_ProductSyncLogId_stg", Schema = "archive")]
public partial class ProductSyncLogProductSyncLogIdStg
{
    public int? ProductSyncLogId { get; set; }
}
