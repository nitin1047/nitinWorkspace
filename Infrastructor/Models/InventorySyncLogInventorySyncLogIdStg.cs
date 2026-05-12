using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("InventorySyncLog_InventorySyncLogId_stg", Schema = "archive")]
public partial class InventorySyncLogInventorySyncLogIdStg
{
    public int? InventorySyncLogId { get; set; }
}
