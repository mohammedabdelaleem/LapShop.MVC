using System;
using System.Collections.Generic;

namespace LapShop.MVC.Models;

public partial class TbSalesInvoice
{
    public int Id { get; set; }

    public DateTime InvoiceDate { get; set; }


    // carrier 
    public int? DelivryManId { get; set; }
	public DateTime DelivryDate { get; set; }

	// sign in user 
	public string UserId { get; set; }
	public virtual ApplicationUser User { get; set; }

	// user data
	public string? UserName { get; set; }
    public string? Address { get; set; }
	public string? City { get; set; }

	public string? Phone { get; set; }
	public string? Notes { get; set; }

	
	// security columns 
    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public int CurrentState { get; set; } = 1;

    public string? UpdatedBy { get; set; }
    
    public DateTime? UpdatedDate { get; set; }

	//////
	public string? OrderStatus { get; set; }
	public string? PaymentStatus { get; set; }
	public DateTime PaymentDate { get; set; }
	public string?  TrackingNumber { get; set; }


	// 2 stripe info
	public string? SessionId { get; set; }
	public string? PaymentIntentId { get; set; }


	public decimal? Total { get; set; }

	public virtual ICollection<TbSalesInvoiceItem> TbSalesInvoiceItems { get; set; } = new List<TbSalesInvoiceItem>();
}
