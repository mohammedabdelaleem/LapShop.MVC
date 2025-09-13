namespace LapShop.MVC.Models;

[Keyless]
public partial class VwSalesInvoice
{
	public int Id { get; set; }
	public string UserId { get; set; }

	public string? FirstName { get; set; }

    public string? LastName { get; set; }
	public string Email { get; set; }
	public string OrderStatus { get; set; }
	public string Phone { get; set; }



	public DateTime InvoiceDate { get; set; }

    public DateTime DelivryDate { get; set; }

    public int? DelivryManId { get; set; }

    public string? Notes { get; set; }

	public decimal Total { get; set; }
}
