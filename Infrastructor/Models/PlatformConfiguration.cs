using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("PlatformConfiguration")]
[Index("PlatformSourceId", "ConfigurationType", Name = "UQ_PlatformConfiguration_PlatformSourceId_ConfigurationType", IsUnique = true)]
public partial class PlatformConfiguration
{
    [Key]
    public long PlatformConfigurationId { get; set; }

    public int PlatformSourceId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ConfigurationType { get; set; } = null!;

    [StringLength(100)]
    public string PlatformName { get; set; } = null!;

    public bool Enabled { get; set; }

    [StringLength(4000)]
    public string Configuration { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }

    public int ModifiedBy { get; set; }
}
