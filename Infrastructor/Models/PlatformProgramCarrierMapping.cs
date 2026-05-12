using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("PlatformProgramCarrierMapping")]
[Index("ShipBobCarrierId", "PlatformProgramMappingId", Name = "IX_PlatformProgramCarrierMapping_ShipBobCarrierId_PlatformProgramMappingId")]
public partial class PlatformProgramCarrierMapping
{
    [Key]
    public int PlatformProgramCarrierMappingId { get; set; }

    public int ShipBobCarrierId { get; set; }

    public int PlatformProgramMappingId { get; set; }

    public bool Active { get; set; }

    public int ModifiedBy { get; set; }

    [ForeignKey("PlatformProgramMappingId")]
    [InverseProperty("PlatformProgramCarrierMappings")]
    public virtual PlatformProgramMapping PlatformProgramMapping { get; set; } = null!;
}
