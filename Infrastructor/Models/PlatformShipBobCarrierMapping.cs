using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("PlatformShipBobCarrierMapping")]
[Index("PlatformSourceId", "ShipBobCarrierId", Name = "IX_PlatformShipBobCarrierMapping_PlatformSourceId_ShipBobCarrierId")]
public partial class PlatformShipBobCarrierMapping
{
    [Key]
    public int PlatformShipBobCarrierMappingId { get; set; }

    public int PlatformSourceId { get; set; }

    public int ShipBobCarrierId { get; set; }

    [StringLength(200)]
    public string? PlatformCarrierName { get; set; }

    public bool Active { get; set; }

    public int ModifiedBy { get; set; }
}
