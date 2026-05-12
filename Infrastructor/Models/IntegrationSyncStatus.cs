using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("IntegrationSyncStatus")]
public partial class IntegrationSyncStatus
{
    [Key]
    public int StatusId { get; set; }

    [StringLength(250)]
    public string Name { get; set; } = null!;

    [InverseProperty("Status")]
    public virtual ICollection<MasterSync> MasterSyncs { get; set; } = new List<MasterSync>();

    [InverseProperty("Status")]
    public virtual ICollection<SyncDetail> SyncDetails { get; set; } = new List<SyncDetail>();
}
