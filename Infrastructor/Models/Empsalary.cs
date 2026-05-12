using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("EMPSalary")]
public partial class Empsalary
{
    [Column("EmpID")]
    public int EmpId { get; set; }

    [StringLength(50)]
    public string? Name { get; set; }

    public int? Salary { get; set; }
}
