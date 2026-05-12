using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("LogNLBigINT")]
public partial class LogNlbigInt
{
    [Key]
    [Column("LogID")]
    public long LogId { get; set; }

    [Column("LogTypeID")]
    public int LogTypeId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P1 { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P2 { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P3 { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P4 { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P5 { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P6 { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P7 { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P8 { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? P9 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateUpdated { get; set; }

    public int OrderId { get; set; }

    public int EmployeeId { get; set; }

    public int? ShelfId { get; set; }
}
