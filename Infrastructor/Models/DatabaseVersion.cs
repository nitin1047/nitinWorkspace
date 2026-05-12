using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Keyless]
[Table("DatabaseVersion")]
[Index("AssemblyVersion", Name = "PKDatabaseVersion", IsUnique = true)]
public partial class DatabaseVersion
{
    public int VersionId { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string AssemblyVersion { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime AppliedDate { get; set; }
}
