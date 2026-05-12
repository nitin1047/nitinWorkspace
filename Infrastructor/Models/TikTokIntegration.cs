using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastructor.Models;

[Index("SellerName", Name = "IX_TikTokIntegrations_SellerName")]
public partial class TikTokIntegration
{
    [Key]
    public int StoreIntegrationId { get; set; }

    [StringLength(512)]
    public string ShopCipher { get; set; } = null!;

    [StringLength(200)]
    public string SellerName { get; set; } = null!;

    public int TokenStatus { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Region { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SellerType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Code { get; set; }

    public DateTime UpdatedAt { get; set; }
}
