using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Table("DatabaseVersion", Schema = "ips")]
[Index("Ipsticket", Name = "NCI_IPSTicket")]
public partial class DatabaseVersion2
{
    [Key]
    public int DatabaseVersionId { get; set; }

    [Column("IPSTicket")]
    [StringLength(50)]
    [Unicode(false)]
    public string Ipsticket { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedOn { get; set; }
}
