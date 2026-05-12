using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("Merchant")]
public partial class Merchant
{
    [Key]
    public int MerchantId { get; set; }

    public DateTime LastEventProcessedTimestamp { get; set; }

    public bool IsRegistered { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime LastUpdatedDateTime { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<OrderActionLog> OrderActionLogs { get; set; } = new List<OrderActionLog>();
}
