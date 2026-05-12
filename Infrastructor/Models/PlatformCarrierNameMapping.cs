using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("PlatformCarrierNameMapping")]
[Index("PlatformSourceId", "VendorCarrierName", Name = "_dta_index_PlatformCarrierNameMapping", IsUnique = true)]
public partial class PlatformCarrierNameMapping
{
    [Key]
    public int PlatformCarrierNameMappingId { get; set; }

    public int PlatformSourceId { get; set; }

    [StringLength(255)]
    public string VendorCarrierName { get; set; } = null!;

    [StringLength(255)]
    public string PlatformCarrierName { get; set; } = null!;

    public bool Active { get; set; }

    public bool Archived { get; set; }

    public int ModifiedBy { get; set; }
}
