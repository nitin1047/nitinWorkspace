using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Index("StoreIntegrationId", Name = "IX_InvQuantSyncStat_StoreItegrationId")]
[Index("Status", "LastUpdateTime", Name = "IX_Status_LastUpdateTime")]
[Index("StoreIntegrationId", "Status", Name = "IX_StoreIntegration_Status")]
public partial class StoreInventoryQuantitySyncStatus
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    public int StoreIntegrationId { get; set; }

    public int Status { get; set; }

    public DateTime? StartProcessingTime { get; set; }

    public DateTime? EndProcessingTime { get; set; }

    public DateTime? LastUpdateTime { get; set; }

    public bool? IsFullSync { get; set; }
}
