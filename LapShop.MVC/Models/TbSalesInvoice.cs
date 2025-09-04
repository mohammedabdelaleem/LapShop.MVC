using System;
using System.Collections.Generic;

namespace LapShop.MVC.Models;

public partial class TbSalesInvoice
{
    public int InvoiceId { get; set; }

    public DateTime InvoiceDate { get; set; }

    public DateTime DelivryDate { get; set; }

    public int? DelivryManId { get; set; }

    public string? Notes { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
	public string? UserName { get; set; }


	public decimal ? Total { get; set; }
    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public int CurrentState { get; set; } = 1;

    public string? UpdatedBy { get; set; }
    
    public DateTime? UpdatedDate { get; set; }
	public string UserId { get; set; }
    public virtual ApplicationUser User { get; set; }
	public virtual ICollection<TbSalesInvoiceItem> TbSalesInvoiceItems { get; set; } = new List<TbSalesInvoiceItem>();
}
