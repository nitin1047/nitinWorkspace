using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("PlatformOrderStatus")]
[Index("ShipmentStatusId", "StatusUpdateTime", Name = "IX_PlatformOrderStatus_ShipmentStatusId_StatusUpdateTime")]
[Index("OrderId", "PlatformReferenceId", Name = "UQ_PlatformOrderStatus_OrderId_PlatformReferenceId", IsUnique = true)]
public partial class PlatformOrderStatus
{
    [Key]
    public int PlatformOrderStatusId { get; set; }

    public int PlatformSourceId { get; set; }

    public int OrderId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string PlatformReferenceId { get; set; } = null!;

    public DateTime StatusUpdateTime { get; set; }

    public int ShipmentStatusId { get; set; }
}
