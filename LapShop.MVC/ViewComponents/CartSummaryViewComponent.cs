using Microsoft.AspNetCore.Mvc;

namespace LapShop.MVC.ViewComponents;

public class CartSummaryViewComponent(ICartService cartService) : ViewComponent
{
	private readonly ICartService _cartService = cartService;

	public IViewComponentResult Invoke()
	{
		var userId = UserClaimsPrincipal.GetUserId();

		var cart = userId is null ? new ShoppingCart() : _cartService.Get(userId);

		return View(cart);
	}
}
