
using System.Threading;

namespace LapShop.MVC.Controllers;

[Authorize]
public class OrderController(
	IItemService itemService,
	ISalesInvoiceService salesInvoiceService,
	ICartService cartService) : Controller
{
	private readonly IItemService _itemService = itemService;
	private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;
	private readonly ICartService _cartService = cartService;

	#region Session - Cookie - Databae
	//private readonly string _stateManagementKey = "Cart";

	// session when you need to save the data during the session with the user opening the system [server side]
	// cookies when you need to save data for a long time, around [10-15] days [client side]
	// DB for Persistent Storing 

	// No Login : saved At Cookies
	// Login : get data from Db And Store it into cookies 

	// mustn't store sensitive data at cookies  
	#endregion

	public IActionResult Cart()
	{
		ShoppingCart shoppingCart = _cartService.Get();
		return View(nameof(Cart), shoppingCart);
	}

	public async Task<IActionResult> AddToCart(int itemId, CancellationToken cancellationToken = default)
	{
		await _cartService.AddToCart(itemId, cancellationToken);
		return RedirectToAction(actionName:"Index", controllerName:"Home");
	}


	

	[HttpPost]
	[ValidateAntiForgeryToken] /* jQuery AJAX call must also include the Anti-Forgery Token, otherwise MVC will reject the request with a 400 Bad Request.*/
	public IActionResult UpdateQty(int itemId, int quantity, CancellationToken cancellationToken = default)
	{
		if (quantity <= 0)
		{
			_cartService.Delete(itemId);

			// Return JSON telling JS to refresh the page
			return Json(new { success = true, refresh = true });
		}

		var updated = _cartService.UpdateQuantity(itemId, quantity, cancellationToken);
		return Json(new { success = true, message = "Quantity updated successfully!" });

	}

	// : remove from cart
	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Delete(int itemId)
	{

		var deleted = _cartService.Delete(itemId);
		return Json(new { success = true, redirectUrl = Url.Action("Cart", "Order") });
	}


	[Authorize]
	public async Task<IActionResult> OrderSuccess(CancellationToken cancellationToken = default)
	{
		var cart = _cartService.Get();
		await _cartService.SaveOrderAsync(cart,this.User.GetUserId(), cancellationToken);

		// todo: after making order we need to clear the cart
		// todo: handle response
		OrderResponse orderResponse = new OrderResponse(new Random().Next(), DateTime.UtcNow, cart.Total);

		return View(orderResponse);
	}


	public IActionResult MyOrders()
	{
		return View();
	}


}


