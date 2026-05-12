using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("OrderIngestionError_stg", Schema = "archive")]
public partial class OrderIngestionErrorStg
{
    public int? OrderIngestionErrorId { get; set; }
}
