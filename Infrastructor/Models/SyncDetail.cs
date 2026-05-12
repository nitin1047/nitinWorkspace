using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("SyncDetail")]
public partial class SyncDetail
{
    [Key]
    public long SyncId { get; set; }

    public long MasterSyncId { get; set; }

    public int SyncTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CompletionTime { get; set; }

    public int StatusId { get; set; }

    [StringLength(500)]
    public string? ErrorMessage { get; set; }

    [ForeignKey("MasterSyncId")]
    [InverseProperty("SyncDetails")]
    public virtual MasterSync MasterSync { get; set; } = null!;

    [ForeignKey("StatusId")]
    [InverseProperty("SyncDetails")]
    public virtual IntegrationSyncStatus Status { get; set; } = null!;

    [ForeignKey("SyncTypeId")]
    [InverseProperty("SyncDetails")]
    public virtual SyncType SyncType { get; set; } = null!;
}
