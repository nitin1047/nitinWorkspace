using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[PrimaryKey("SchedName", "TriggerGroup")]
[Table("QRTZ_PAUSED_TRIGGER_GRPS", Schema = "qrtz")]
public partial class QrtzPausedTriggerGrp
{
    [Key]
    [Column("SCHED_NAME")]
    [StringLength(120)]
    public string SchedName { get; set; } = null!;

    [Key]
    [Column("TRIGGER_GROUP")]
    [StringLength(200)]
    public string TriggerGroup { get; set; } = null!;
}
