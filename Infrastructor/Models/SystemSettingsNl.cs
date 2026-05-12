using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("SystemSettingsNL")]
public partial class SystemSettingsNl
{
    [Key]
    public int SystemSettingId { get; set; }

    public string Name { get; set; } = null!;

    public bool Enabled { get; set; }

    public string Value { get; set; } = null!;
}
