using System;
using System.Collections.Generic;

namespace LapShop.MVC.Models;

public partial class TbBusinessInfo
{
    public int BusinessInfoId { get; set; }

    public string? BusinessCardNumber { get; set; }

    public string? OfficePhone { get; set; }

    public decimal Budget { get; set; }

    public string UserId { get; set; }
    
    public virtual ApplicationUser User { get; set; } = null!;
}
