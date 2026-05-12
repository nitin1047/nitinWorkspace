using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[PrimaryKey("SchedName", "TriggerName", "TriggerGroup")]
[Table("QRTZ_TRIGGERS", Schema = "qrtz")]
public partial class QrtzTrigger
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

    [Column("JOB_NAME")]
    [StringLength(200)]
    public string JobName { get; set; } = null!;

    [Column("JOB_GROUP")]
    [StringLength(200)]
    public string JobGroup { get; set; } = null!;

    [Column("DESCRIPTION")]
    [StringLength(250)]
    public string? Description { get; set; }

    [Column("NEXT_FIRE_TIME")]
    public long? NextFireTime { get; set; }

    [Column("PREV_FIRE_TIME")]
    public long? PrevFireTime { get; set; }

    [Column("PRIORITY")]
    public int? Priority { get; set; }

    [Column("TRIGGER_STATE")]
    [StringLength(16)]
    public string TriggerState { get; set; } = null!;

    [Column("TRIGGER_TYPE")]
    [StringLength(8)]
    public string TriggerType { get; set; } = null!;

    [Column("START_TIME")]
    public long StartTime { get; set; }

    [Column("END_TIME")]
    public long? EndTime { get; set; }

    [Column("CALENDAR_NAME")]
    [StringLength(200)]
    public string? CalendarName { get; set; }

    [Column("MISFIRE_INSTR")]
    public int? MisfireInstr { get; set; }

    [Column("JOB_DATA")]
    public byte[]? JobData { get; set; }

    [InverseProperty("QrtzTrigger")]
    public virtual QrtzBlobTrigger? QrtzBlobTrigger { get; set; }

    [InverseProperty("QrtzTrigger")]
    public virtual QrtzCronTrigger? QrtzCronTrigger { get; set; }

    [ForeignKey("SchedName, JobName, JobGroup")]
    [InverseProperty("QrtzTriggers")]
    public virtual QrtzJobDetail QrtzJobDetail { get; set; } = null!;

    [InverseProperty("QrtzTrigger")]
    public virtual QrtzSimpleTrigger? QrtzSimpleTrigger { get; set; }

    [InverseProperty("QrtzTrigger")]
    public virtual QrtzSimpropTrigger? QrtzSimpropTrigger { get; set; }
}
