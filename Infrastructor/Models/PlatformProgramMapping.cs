using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("PlatformProgramMapping")]
public partial class PlatformProgramMapping
{
    [Key]
    public int PlatformProgramMappingId { get; set; }

    public int PlatformSourceId { get; set; }

    public int FulfillmentProgramId { get; set; }

    public bool Active { get; set; }

    public int ModifiedBy { get; set; }

    [ForeignKey("FulfillmentProgramId")]
    [InverseProperty("PlatformProgramMappings")]
    public virtual FulfillmentProgram FulfillmentProgram { get; set; } = null!;

    [InverseProperty("PlatformProgramMapping")]
    public virtual ICollection<PlatformProgramCarrierMapping> PlatformProgramCarrierMappings { get; set; } = new List<PlatformProgramCarrierMapping>();
}
