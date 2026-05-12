using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[PrimaryKey("SchedName", "CalendarName")]
[Table("QRTZ_CALENDARS", Schema = "qrtz")]
public partial class QrtzCalendar
{
    [Key]
    [Column("SCHED_NAME")]
    [StringLength(120)]
    public string SchedName { get; set; } = null!;

    [Key]
    [Column("CALENDAR_NAME")]
    [StringLength(200)]
    public string CalendarName { get; set; } = null!;

    [Column("CALENDAR")]
    public byte[] Calendar { get; set; } = null!;
}
