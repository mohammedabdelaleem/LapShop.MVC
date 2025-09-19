namespace LapShop.MVC.ViewModels;

public class OrderVm
{
	// Customer info
	[Required]
	public string CustomerName { get; set; }

	[Required]
	public string Address { get; set; }

	[Required]
	public string Phone { get; set; }

	[Required]
	public string City { get; set; }


	[Required]
	public string Notes { get; set; }


	// Invoice details
	public ShoppingCart Cart { get; set; }
}
