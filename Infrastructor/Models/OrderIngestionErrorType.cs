using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("OrderIngestionErrorType")]
public partial class OrderIngestionErrorType
{
    [Key]
    public short OrderIngestionErrorTypeId { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }

    [InverseProperty("OrderIngestionErrorType")]
    public virtual ICollection<OrderIngestionError> OrderIngestionErrors { get; set; } = new List<OrderIngestionError>();

    [InverseProperty("OrderIngestionErrorType")]
    public virtual ICollection<SourceOrder> SourceOrders { get; set; } = new List<SourceOrder>();
}
