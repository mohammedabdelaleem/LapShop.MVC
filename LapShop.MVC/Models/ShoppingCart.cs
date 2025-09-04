namespace LapShop.MVC.Models;

public class ShoppingCart
{
	public string UserId { get; set; } = string.Empty;

	public List<ShoppingCartItem> Items { get; set; } = [];
	public decimal Total { get; set; }
}
