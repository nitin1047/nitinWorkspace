using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("IntegrationType")]
public partial class IntegrationType
{
    [Key]
    public int IntegrationTypeId { get; set; }

    [StringLength(250)]
    public string IntegrationName { get; set; } = null!;

    [InverseProperty("IntegrationType")]
    public virtual ICollection<MasterSync> MasterSyncs { get; set; } = new List<MasterSync>();
}
