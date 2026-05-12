using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Index("StoreIntegrationId", Name = "IX_BulkImpReqStat_StoreIntegrationId")]
[Index("StoreIntegrationId", "RequestId", Name = "NCI_BulkOrderImportRequests_StoreIntegrationId_RequestId")]
[Index("StoreIntegrationId", "RequestedAt", Name = "NCI_BulkOrderImportRequests_StoreIntegrationId_RequestedAt")]
public partial class BulkOrderImportRequest
{
    [Key]
    public int Id { get; set; }

    public short Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime RequestedAt { get; set; }

    public int StoreIntegrationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CompletedAt { get; set; }

    [StringLength(255)]
    public string? RequestId { get; set; }

    [StringLength(255)]
    public string? Notes { get; set; }

    public int PlatformSource { get; set; }
}
