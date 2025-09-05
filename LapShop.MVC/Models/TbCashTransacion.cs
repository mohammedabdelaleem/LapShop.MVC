using System;
using System.Collections.Generic;

namespace LapShop.MVC.Models;

public partial class TbCashTransacion
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public DateTime CashDate { get; set; }

    public decimal CashValue { get; set; }
}
