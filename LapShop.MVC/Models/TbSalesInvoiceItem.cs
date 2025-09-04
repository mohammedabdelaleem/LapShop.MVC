using System;
using System.Collections.Generic;

namespace LapShop.MVC.Models;

public partial class TbSalesInvoiceItem
{
    public int InvoiceItemId { get; set; }

    public int ItemId { get; set; }

    public int InvoiceId { get; set; }

    public int Qty { get; set; }

    public decimal InvoicePrice { get; set; }
    public decimal Total {  get; set; }
    public string? Notes { get; set; }

    public virtual TbSalesInvoice Invoice { get; set; } = null!;

    public virtual TbItem Item { get; set; } = null!;
}
