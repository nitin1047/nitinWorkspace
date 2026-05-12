using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("ProductSyncLog")]
[Index("StoreIntegrationId", "LogTimeStamp", Name = "IX_ProductSyncLog_StoreIntegrationId_LogTimeStamp")]
public partial class ProductSyncLog
{
    [Key]
    public int ProductSyncLogId { get; set; }

    public int UserId { get; set; }

    public int StoreIntegrationId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string StoreName { get; set; } = null!;

    public short PlatformSource { get; set; }

    public DateTime LogTimeStamp { get; set; }

    public short ProductSyncLogTypeId { get; set; }

    public bool IsSuccessful { get; set; }

    public int? FailedProductsCount { get; set; }

    [ForeignKey("ProductSyncLogTypeId")]
    [InverseProperty("ProductSyncLogs")]
    public virtual ProductSyncLogType ProductSyncLogType { get; set; } = null!;
}
