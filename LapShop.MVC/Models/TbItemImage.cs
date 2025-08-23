using System;
using System.Collections.Generic;

namespace LapShop.MVC.Models;

public partial class TbItemImage
{
    public int ImageId { get; set; }

    public string ImageName { get; set; } = null!;

    public int ItemId { get; set; }

    public bool IsDefault { get; set; }
    public virtual TbItem Item { get; set; } = null!;
}
