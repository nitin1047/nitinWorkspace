using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("CostAnalysis")]
[Index("UsageDate", Name = "IX_CostAnalysis_UsageDate")]
public partial class CostAnalysis
{
    [Key]
    public int Id { get; set; }

    [StringLength(20)]
    public string UsageDate { get; set; } = null!;

    [StringLength(500)]
    public string ResourceId { get; set; } = null!;

    [StringLength(200)]
    public string ResourceType { get; set; } = null!;

    [StringLength(100)]
    public string ResourceLocation { get; set; } = null!;

    [StringLength(200)]
    public string ResourceGroupName { get; set; } = null!;

    [StringLength(100)]
    public string ServiceName { get; set; } = null!;

    [StringLength(200)]
    public string Meter { get; set; } = null!;

    [Column("CostUSD", TypeName = "decimal(18, 10)")]
    public decimal CostUsd { get; set; }

    [Column(TypeName = "decimal(18, 10)")]
    public decimal Cost { get; set; }

    [StringLength(10)]
    public string Currency { get; set; } = null!;
}
