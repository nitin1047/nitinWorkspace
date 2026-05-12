using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("OrderPullType")]
public partial class OrderPullType
{
    [Key]
    public byte OrderPullTypeId { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    [InverseProperty("OrderPullType")]
    public virtual ICollection<OrderIngestionError> OrderIngestionErrors { get; set; } = new List<OrderIngestionError>();
}
