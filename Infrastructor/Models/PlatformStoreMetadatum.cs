using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[PrimaryKey("StoreIntegrationId", "MetadataKey")]
public partial class PlatformStoreMetadatum
{
    [Key]
    public int StoreIntegrationId { get; set; }

    [Key]
    [StringLength(100)]
    public string MetadataKey { get; set; } = null!;

    [StringLength(500)]
    public string MetadataValue { get; set; } = null!;

    public DateTime ModifiedDate { get; set; }
}
