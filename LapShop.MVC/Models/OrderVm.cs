namespace LapShop.MVC.Models;

public class OrderVm
{
	// Customer info
	public string CustomerName { get; set; }
	public string Address { get; set; }
	public string Phone { get; set; }
	public string City { get; set; }

	public string Notes { get; set; }


	// Invoice details
	public ShoppingCart Cart { get; set; }
}
