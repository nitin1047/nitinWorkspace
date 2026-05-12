using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("OrderIngestionError")]
[Index("ErrorTime", Name = "IX_OrderIngestionError_ErrorTime")]
[Index("StoreIntegrationId", "StoreReferenceId", Name = "IX_OrderIngestionError_StoreIntegrationId_StoreReferenceId")]
public partial class OrderIngestionError
{
    [Key]
    public int OrderIngestionErrorId { get; set; }

    public int UserId { get; set; }

    public int StoreIntegrationId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string StoreReferenceId { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string StoreOrderId { get; set; } = null!;

    public DateTime ErrorTime { get; set; }

    public short OrderIngestionErrorTypeId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string StoreName { get; set; } = null!;

    public short PlatformSource { get; set; }

    public short RetryCount { get; set; }

    public byte OrderPullTypeId { get; set; }

    public bool IsOrderIngested { get; set; }

    [ForeignKey("OrderIngestionErrorTypeId")]
    [InverseProperty("OrderIngestionErrors")]
    public virtual OrderIngestionErrorType OrderIngestionErrorType { get; set; } = null!;

    [ForeignKey("OrderPullTypeId")]
    [InverseProperty("OrderIngestionErrors")]
    public virtual OrderPullType OrderPullType { get; set; } = null!;
}
