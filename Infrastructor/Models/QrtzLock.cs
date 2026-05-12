using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[PrimaryKey("SchedName", "LockName")]
[Table("QRTZ_LOCKS", Schema = "qrtz")]
public partial class QrtzLock
{
    [Key]
    [Column("SCHED_NAME")]
    [StringLength(120)]
    public string SchedName { get; set; } = null!;

    [Key]
    [Column("LOCK_NAME")]
    [StringLength(40)]
    public string LockName { get; set; } = null!;
}
