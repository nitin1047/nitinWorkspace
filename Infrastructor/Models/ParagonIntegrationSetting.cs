using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("ParagonIntegrationSetting")]
[Index("IntegrationName", Name = "AK_IntegrationName", IsUnique = true)]
public partial class ParagonIntegrationSetting
{
    [Key]
    public int IntegrationId { get; set; }

    [StringLength(100)]
    public string IntegrationName { get; set; } = null!;

    [StringLength(255)]
    public string ClientId { get; set; } = null!;

    [StringLength(255)]
    public string ClientSecretAzureKey { get; set; } = null!;

    [StringLength(100)]
    public string InsertBy { get; set; } = null!;

    public DateTime InsertDate { get; set; }

    [StringLength(100)]
    public string? LastUpdatedBy { get; set; }

    public DateTime? LastUpdatedDate { get; set; }
}
