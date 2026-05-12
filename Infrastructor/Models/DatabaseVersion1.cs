using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("DatabaseVersion", Schema = "internal")]
public partial class DatabaseVersion1
{
    [Key]
    public int DatabaseVersionId { get; set; }

    public int Major { get; set; }

    public int Minor { get; set; }

    public int Build { get; set; }

    public int Revision { get; set; }

    [StringLength(256)]
    public string CreatedBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedOn { get; set; }

    [StringLength(256)]
    public string ModifiedBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ModifiedOn { get; set; }

    [Column("SBNugetPackageVersionGeneratedForMigration")]
    [StringLength(200)]
    public string? SbnugetPackageVersionGeneratedForMigration { get; set; }
}
