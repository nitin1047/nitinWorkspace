using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[PrimaryKey("SchedName", "InstanceName")]
[Table("QRTZ_SCHEDULER_STATE", Schema = "qrtz")]
public partial class QrtzSchedulerState
{
    [Key]
    [Column("SCHED_NAME")]
    [StringLength(120)]
    public string SchedName { get; set; } = null!;

    [Key]
    [Column("INSTANCE_NAME")]
    [StringLength(200)]
    public string InstanceName { get; set; } = null!;

    [Column("LAST_CHECKIN_TIME")]
    public long LastCheckinTime { get; set; }

    [Column("CHECKIN_INTERVAL")]
    public long CheckinInterval { get; set; }
}
