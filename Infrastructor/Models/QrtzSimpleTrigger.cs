using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[PrimaryKey("SchedName", "TriggerName", "TriggerGroup")]
[Table("QRTZ_SIMPLE_TRIGGERS", Schema = "qrtz")]
public partial class QrtzSimpleTrigger
{
    [Key]
    [Column("SCHED_NAME")]
    [StringLength(120)]
    public string SchedName { get; set; } = null!;

    [Key]
    [Column("TRIGGER_NAME")]
    [StringLength(200)]
    public string TriggerName { get; set; } = null!;

    [Key]
    [Column("TRIGGER_GROUP")]
    [StringLength(200)]
    public string TriggerGroup { get; set; } = null!;

    [Column("REPEAT_COUNT")]
    public int RepeatCount { get; set; }

    [Column("REPEAT_INTERVAL")]
    public long RepeatInterval { get; set; }

    [Column("TIMES_TRIGGERED")]
    public int TimesTriggered { get; set; }

    [ForeignKey("SchedName, TriggerName, TriggerGroup")]
    [InverseProperty("QrtzSimpleTrigger")]
    public virtual QrtzTrigger QrtzTrigger { get; set; } = null!;
}
