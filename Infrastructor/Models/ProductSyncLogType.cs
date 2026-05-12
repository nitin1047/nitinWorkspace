using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("ProductSyncLogType")]
public partial class ProductSyncLogType
{
    [Key]
    public short ProductSyncLogTypeId { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }

    [InverseProperty("ProductSyncLogType")]
    public virtual ICollection<ProductSyncLog> ProductSyncLogs { get; set; } = new List<ProductSyncLog>();
}
