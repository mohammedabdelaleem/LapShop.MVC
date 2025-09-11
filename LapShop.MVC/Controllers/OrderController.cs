using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using Stripe.Checkout;
using System.Security.Claims;

namespace LapShop.MVC.Controllers;

[Authorize]
public class OrderController(
	IItemService itemService,
	ISalesInvoiceService salesInvoiceService,
	ICartService cartService,
	AppDBContext context 
	) : Controller
{
	private readonly IItemService _itemService = itemService;
	private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;
	private readonly ICartService _cartService = cartService;
	private readonly AppDBContext _context = context;

	#region Session - Cookie - Database
	// private readonly string _stateManagementKey = "Cart";

	// session: when you need to save the data during the session with the user opening the system [server side]
	// cookies: when you need to save data for a long time, around [10-15] days [client side]
	// DB: for persistent storing 

	// No Login : saved at Cookies
	// Login : get data from Db and store it into cookies 

	// mustn't store sensitive data at cookies  
	#endregion

	public IActionResult Cart()
	{
		ShoppingCart shoppingCart = _cartService.Get(User.GetUserId());
		return View(nameof(Cart), shoppingCart);
	}

	public async Task<IActionResult> AddToCart(int itemId, CancellationToken cancellationToken = default)
	{
		await _cartService.AddToCart(itemId, User.GetUserId(), cancellationToken);
		return RedirectToAction(actionName: "Index", controllerName: "Home");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult UpdateQty(int itemId, int quantity, CancellationToken cancellationToken = default)
	{
		if (quantity <= 0)
		{
			_cartService.Delete(itemId, User.GetUserId());
			return Json(new { success = true, refresh = true });
		}

		var updated = _cartService.UpdateQuantity(itemId, quantity, User.GetUserId(), cancellationToken);
		return Json(new { success = true, message = "Quantity updated successfully!" });
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Delete(int itemId)
	{
		var deleted = _cartService.Delete(itemId, User.GetUserId());
		return Json(new { success = true, redirectUrl = Url.Action("Cart", "Order") });
	}

	public IActionResult Checkout()
	{
		var userId = User.GetUserId();
		var cart = _cartService.Get(userId);

		var model = new OrderVm
		{
			Cart = cart
		};

		return View(model);
	}

	// summary == place order
	// Place order from checkout
	[HttpPost]
	public async Task<IActionResult> PlaceOrder(OrderVm model, CancellationToken cancellationToken)
	{
		var userId = User.GetUserId();
		var cart = _cartService.Get(userId);

		if (cart.Items.Count == 0)
		{
			ModelState.AddModelError("", "Your cart is empty!");
			return View("Checkout", model);
		}


	int invoiceId = await _cartService.SaveOrderAsync(cart, model, userId, cancellationToken);

		// 4. Clear cart
		_cartService.ClearCart(userId);

		#region old

		// 5. Redirect to OrderSuccess with real invoice ID
		// Show success page with invoice details
		//return RedirectToAction("OrderSuccess", new { id = invoiceId });

		#endregion

		// stripe details 

		var domain = "https://localhost:7128/";
		var options = new SessionCreateOptions
		{
			LineItems = new List<SessionLineItemOptions>(),

			Mode = "payment",
			SuccessUrl = domain + $"Order/OrderSuccess?id={invoiceId}",
			CancelUrl = domain + $"Order/Cart",
		};

		foreach (var item in cart.Items)
		{
			var sessionlineoption = new SessionLineItemOptions
			{
				PriceData = new SessionLineItemPriceDataOptions
				{
					UnitAmount = (long)(item.Price * 100),
					Currency = "usd",
					ProductData = new SessionLineItemPriceDataProductDataOptions
					{
						Name = item.ItemName,
					},
				},
				Quantity = item.Quantity,
			};
			options.LineItems.Add(sessionlineoption);
		}


		var service = new SessionService();
		Session session = service.Create(options);
		await _salesInvoiceService.UpdateSalesInvoiceSession(invoiceId, sessionsId: session.Id);


		Response.Headers.Add("Location", session.Url);
		return new StatusCodeResult(303);

	}

	#region create blank order : 
	//// Show blank order form (not from cart)
	//[HttpGet]
	//public IActionResult Create()
	//{
	//	return View(new OrderVm());
	//}

	//[HttpPost]
	//public async Task<IActionResult> Create(OrderVm model, CancellationToken cancellationToken)
	//{
	//	if (!ModelState.IsValid)
	//		return View(model);

	//	var userId = User.GetUserId();
	//	var cart = _cartService.Get(userId);

	//	// Save the order via cart service
	//	var invoiceId = await _cartService.SaveOrderAsync(cart, userId, cancellationToken);


	//	// Redirect to success page
	//	return RedirectToAction("OrderSuccess", new { id = invoiceId });
	//}

	#endregion

	// Show success page with invoice details
	[Authorize]
	public async Task<IActionResult> OrderSuccess(int id, CancellationToken cancellationToken = default)
	{
		// Load invoice with items and user
		var invoice = await _context.TbSalesInvoices
			.Include(i => i.TbSalesInvoiceItems)
			.Include(i => i.User)
			.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

		if (invoice == null)
			return NotFound();

		var service = new SessionService();
		Session session = service.Get(invoice.SessionId);

		if (session.PaymentStatus.ToLower() == "paid")
		{
			await _salesInvoiceService.UpdateSalesInvoiceStatus(id, Status.Approve, Status.Approve);
		    await _salesInvoiceService.UpdateSalesInvoiceSession( id, paymentIntentId: session.PaymentIntentId, cancellationToken: cancellationToken);
		}
		

		return View(invoice); 
	}

	[Authorize]
	public async Task<IActionResult> MyOrders(CancellationToken cancellationToken = default)
	{
		var userId = User.GetUserId();

		var orders = await _salesInvoiceService
			.GetAllByUserIdAsync(userId, cancellationToken);

		return View(orders);
	}

	[Authorize]
	public async Task<IActionResult> OrderDetails(int id, CancellationToken cancellationToken = default)
	{
		var userId = User.GetUserId();

		var order = await _salesInvoiceService.GetByIdAsync(id, cancellationToken);

		if (order == null || order.UserId != userId)
			return NotFound();

		return View(order);
	}





	/*
	

        

   
		public IActionResult Plus(int cartid)
        {
            var shoppingcart = _unitOfWork.ShoppingCart.GetFirstorDefault(x => x.Id == cartid);
            _unitOfWork.ShoppingCart.IncreaseCount(shoppingcart, 1);
            _unitOfWork.Complete();
            return RedirectToAction("Index");
        }

		public IActionResult Minus(int cartid)
		{
			var shoppingcart = _unitOfWork.ShoppingCart.GetFirstorDefault(x => x.Id == cartid);

            if (shoppingcart.Count <= 1)
            {
                _unitOfWork.ShoppingCart.Remove(shoppingcart);
                var count = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == shoppingcart.ApplicationUserId).ToList().Count() -1;
                HttpContext.Session.SetInt32(SD.SessionKey, count);
            }
            else {
				_unitOfWork.ShoppingCart.DecreaseCount(shoppingcart, 1);

			}
			_unitOfWork.Complete();
			return RedirectToAction("Index");
		}

		public IActionResult Remove(int cartid)
		{
			var shoppingcart = _unitOfWork.ShoppingCart.GetFirstorDefault(x => x.Id == cartid);
            _unitOfWork.ShoppingCart.Remove(shoppingcart);
			_unitOfWork.Complete();
            var count = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == shoppingcart.ApplicationUserId).ToList().Count();
            HttpContext.Session.SetInt32(SD.SessionKey, count);
            return RedirectToAction("Index");			
		}


	 * */


}
