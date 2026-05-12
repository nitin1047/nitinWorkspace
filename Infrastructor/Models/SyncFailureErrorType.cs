using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("SyncFailureErrorType")]
public partial class SyncFailureErrorType
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string ErrorDescription { get; set; } = null!;

    [InverseProperty("ErrorTypeNavigation")]
    public virtual ICollection<IntegrationsSyncMetric> IntegrationsSyncMetrics { get; set; } = new List<IntegrationsSyncMetric>();
}
