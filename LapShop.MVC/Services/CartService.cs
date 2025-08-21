namespace LapShop.MVC.Services;

public class CartService(IHttpContextAccessor httpContextAccessor) : ICartService
{
	private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

	public ShoppingCart Get()
	{
		var cart =  _httpContextAccessor.HttpContext.Request.Cookies[SharedData.StateManagementKey] ?? string.Empty;
		ShoppingCart shoppingCart;

		if (cart == string.Empty)
		{
			shoppingCart = new ShoppingCart();
		}
		else
		{
			shoppingCart = JsonConvert.DeserializeObject<ShoppingCart>(cart);
		}
		return shoppingCart;
	}
}
