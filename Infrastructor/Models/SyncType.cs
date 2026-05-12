using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("SyncType")]
public partial class SyncType
{
    [Key]
    public int SyncTypeId { get; set; }

    [StringLength(250)]
    public string? Name { get; set; }

    [InverseProperty("SyncTypeNavigation")]
    public virtual ICollection<IntegrationsSyncMetric> IntegrationsSyncMetrics { get; set; } = new List<IntegrationsSyncMetric>();

    [InverseProperty("SyncType")]
    public virtual ICollection<SyncDetail> SyncDetails { get; set; } = new List<SyncDetail>();
}
