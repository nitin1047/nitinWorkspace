using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("InventorySyncLogType")]
public partial class InventorySyncLogType
{
    [Key]
    public short InventorySyncLogTypeId { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }

    [InverseProperty("InventorySyncLogType")]
    public virtual ICollection<InventorySyncLog1> InventorySyncLog1s { get; set; } = new List<InventorySyncLog1>();

    [InverseProperty("InventorySyncLogType")]
    public virtual ICollection<InventorySyncLog> InventorySyncLogs { get; set; } = new List<InventorySyncLog>();
}
