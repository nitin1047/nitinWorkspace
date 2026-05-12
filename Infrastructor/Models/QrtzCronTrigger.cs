using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[PrimaryKey("SchedName", "TriggerName", "TriggerGroup")]
[Table("QRTZ_CRON_TRIGGERS", Schema = "qrtz")]
public partial class QrtzCronTrigger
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

    [Column("CRON_EXPRESSION")]
    [StringLength(120)]
    public string CronExpression { get; set; } = null!;

    [Column("TIME_ZONE_ID")]
    [StringLength(80)]
    public string? TimeZoneId { get; set; }

    [ForeignKey("SchedName, TriggerName, TriggerGroup")]
    [InverseProperty("QrtzCronTrigger")]
    public virtual QrtzTrigger QrtzTrigger { get; set; } = null!;
}
