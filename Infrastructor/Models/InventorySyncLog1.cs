using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("InventorySyncLog", Schema = "telemetry")]
[Index("StoreIntegrationId", "StoreReferenceId", "LogTimeStamp", Name = "IX_telemetry_InventorySyncLog_StoreIntegrationId_StoreReferenceId_LogTimeStamp")]
public partial class InventorySyncLog1
{
    [Key]
    public long InventorySyncLogId { get; set; }

    public int UserId { get; set; }

    public int StoreIntegrationId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string StoreName { get; set; } = null!;

    public short PlatformSource { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string StoreReferenceId { get; set; } = null!;

    public DateTime LogTimeStamp { get; set; }

    public short InventorySyncLogTypeId { get; set; }

    public bool IsSuccessful { get; set; }

    public bool IsFullSync { get; set; }

    [Column("SKU")]
    [StringLength(400)]
    [Unicode(false)]
    public string? Sku { get; set; }

    [ForeignKey("InventorySyncLogTypeId")]
    [InverseProperty("InventorySyncLog1s")]
    public virtual InventorySyncLogType InventorySyncLogType { get; set; } = null!;
}
