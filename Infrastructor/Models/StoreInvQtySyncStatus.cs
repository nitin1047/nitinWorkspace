using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Index("StoreIntegrationId", "FullSyncStatus", Name = "IX_InvQtySyncStat_StoreIntegration_Status")]
[Index("StoreIntegrationId", Name = "UQ_InvQtySyncStat_StoreItegrationId", IsUnique = true)]
public partial class StoreInvQtySyncStatus
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    public int StoreIntegrationId { get; set; }

    public int FullSyncStatus { get; set; }

    public DateTime? FullSyncTime { get; set; }

    public DateTime? PartialSyncTime { get; set; }

    public DateTime? LastUpdateTime { get; set; }
}
