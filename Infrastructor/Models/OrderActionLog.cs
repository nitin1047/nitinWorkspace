using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("OrderActionLog")]
[Index("UserId", "EventTimeStamp", Name = "IX_OrderActionLog_UserId_EventTime")]
[Index("UserId", "InsertTimeStamp", Name = "IX_OrderActionLog_UserId_InsertTime")]
public partial class OrderActionLog
{
    [Key]
    public long OrderActionLogId { get; set; }

    public int UserId { get; set; }

    public int OrderTypeId { get; set; }

    public int OrderId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? SubStatus { get; set; }

    public DateTime EventTimeStamp { get; set; }

    public DateTime InsertTimeStamp { get; set; }

    [StringLength(500)]
    public string Email { get; set; } = null!;

    [StringLength(1000)]
    public string? StoreOrderId { get; set; }

    [StringLength(1000)]
    public string? SubStatusDescription { get; set; }

    [StringLength(1000)]
    public string? Address1 { get; set; }

    [StringLength(1000)]
    public string? Address2 { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? State { get; set; }

    [StringLength(100)]
    public string? Zip { get; set; }

    [StringLength(100)]
    public string? Country { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [StringLength(500)]
    public string? Company { get; set; }

    [StringLength(250)]
    public string? Tracking { get; set; }

    [StringLength(250)]
    public string? Carrier { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("OrderActionLogs")]
    public virtual Merchant User { get; set; } = null!;
}
