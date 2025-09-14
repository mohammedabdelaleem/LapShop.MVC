namespace LapShop.MVC.Models;

[Keyless]
public partial class VwSalesInvoice
{
	public int InvoiceId { get; set; }
	public string UserId { get; set; }

	public string? Name { get; set; }

	public string Email { get; set; }
	public string OrderStatus { get; set; }
	public string Phone { get; set; }
	public string? Address { get; set; }
	public string? City { get; set; }
	public string? TrackingNumber { get; set; }

	public string? SessionId { get; set; }
	public string? PaymentIntentId { get; set; }
	public string? PaymentStatus { get; set; }
	public DateTime PaymentDate { get; set; }

	public DateTime InvoiceDate { get; set; }

    public DateTime DelivryDate { get; set; }

    public string? DelivryManId { get; set; }

    public string? Notes { get; set; }

	public decimal Total { get; set; }
}
