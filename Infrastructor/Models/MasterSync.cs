using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("MasterSync")]
public partial class MasterSync
{
    [Key]
    public long MasterSyncId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CompletionTime { get; set; }

    public int IntegrationTypeId { get; set; }

    public int StatusId { get; set; }

    public int InitiatedBy { get; set; }

    [StringLength(250)]
    public string TenantName { get; set; } = null!;

    [StringLength(500)]
    public string? ErrorMessage { get; set; }

    [ForeignKey("IntegrationTypeId")]
    [InverseProperty("MasterSyncs")]
    public virtual IntegrationType IntegrationType { get; set; } = null!;

    [ForeignKey("StatusId")]
    [InverseProperty("MasterSyncs")]
    public virtual IntegrationSyncStatus Status { get; set; } = null!;

    [InverseProperty("MasterSync")]
    public virtual ICollection<SyncDetail> SyncDetails { get; set; } = new List<SyncDetail>();
}
