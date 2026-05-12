using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("FulfillmentProgram")]
public partial class FulfillmentProgram
{
    [Key]
    public int FulfillmentProgramId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [StringLength(200)]
    public string? Description { get; set; }

    public bool Active { get; set; }

    public int ModifiedBy { get; set; }

    [InverseProperty("FulfillmentProgram")]
    public virtual ICollection<PlatformProgramMapping> PlatformProgramMappings { get; set; } = new List<PlatformProgramMapping>();
}
