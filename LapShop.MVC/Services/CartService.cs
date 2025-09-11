namespace LapShop.MVC.Services;

// cart is temporarly 
// when user make an order we grap the cart item from temp(cart) to DB (persistant: Order == SalesInvoice) Table
public class CartService(
	IHttpContextAccessor httpContextAccessor,
	IItemService itemService,
	ISalesInvoiceService salesInvoiceService) : ICartService
{
	private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
	private readonly IItemService _itemService = itemService;
	private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;

	// Helper to build unique cookie key per user
	private string GetCartKey(string userId)
	{
		return $"{SharedData.StateManagementKey}_{userId}";
	}

	public ShoppingCart Get(string userId)
	{
		var key = GetCartKey(userId);
		var cart = _httpContextAccessor.HttpContext.Request.Cookies[key] ?? string.Empty;
		ShoppingCart shoppingCart;

		if (cart == string.Empty)
		{
			shoppingCart = new ShoppingCart { UserId = userId };
		}
		else
		{
			shoppingCart = JsonConvert.DeserializeObject<ShoppingCart>(cart)!;
			shoppingCart.UserId = userId; // ensure userId is set
		}
		return shoppingCart;
	}

	public async Task AddToCart(int itemId, string userId, CancellationToken cancellationToken = default)
	{
		try
		{
			var item = await _itemService.GetAsync(itemId, cancellationToken);

			ShoppingCart cart = Get(userId);
			if (cart.Items.FirstOrDefault(x => x.ItemId == itemId) is { } cartItem)
			{
				cartItem.Quantity++;
				cartItem.Total = cartItem.Price * cartItem.Quantity;
			}
			else
			{
				cart.Items.Add(
					new ShoppingCartItem()
					{
						ItemId = itemId,
						ItemName = item.ItemName,
						IamgeName = item.ImageName,
						Quantity = 1,
						Price = item.SalesPrice,
						Total = item.SalesPrice,  // Qty = 1 at first 
					});
			}

			UpdateCart(cart, userId);
		}
		catch (Exception ex)
		{
			//log 
		}
	}

	public bool UpdateQuantity(int itemId, int quantity, string userId, CancellationToken cancellationToken = default)
	{
		ShoppingCart cart = Get(userId);
		if (cart.Items.FirstOrDefault(x => x.ItemId == itemId) is { } cartItem)
		{
			cartItem.Quantity = quantity;
			cartItem.Total = cartItem.Price * cartItem.Quantity;
		}

		UpdateCart(cart, userId);

		return true;
	}


	// when saving an order we need address, username , phone,..
	public async Task<int> SaveOrderAsync(ShoppingCart? cart, OrderVm model, string userId, CancellationToken cancellationToken = default)
	{
		try
		{
		
			// fill sales invoice items List
			// order details
			var lstInvoiceItems = new List<TbSalesInvoiceItem>();
			foreach (var cartItem in cart?.Items!)
			{
				lstInvoiceItems.Add(new TbSalesInvoiceItem
				{
					ItemId = cartItem.ItemId,
					Qty = cartItem.Quantity,
					InvoicePrice = cartItem.Price,
				});
			}

			// assign sales items into a new invoice
			var salesInvoiceObj = new TbSalesInvoice()
			{
				CreatedDate = DateTime.UtcNow,
				CreatedBy = _httpContextAccessor.HttpContext?.User.GetUserId()!,
				UserId = userId,
				InvoiceDate = DateTime.UtcNow,
				DelivryDate = DateTime.UtcNow.AddDays(5),		//////
				Address = model.Address,
				Phone = model.Phone,
				Notes = model.Notes,
				City = model.City,
				UserName = model.CustomerName,

				//TbSalesInvoiceItems = lstInvoiceItems, // when adding sales invoice it will adding this list , but this ok when adding new invoice but what if we need to update [comparing 2 lists]
			};

			await _salesInvoiceService.SaveAsync(salesInvoiceObj, lstInvoiceItems, true, userId, cancellationToken);

			
			// clear cart after ckecking out the order 
			ClearCart(userId);
			return salesInvoiceObj.Id;
		}
		catch (Exception e)
		{
			return -1;
		}
	}

	public bool Delete(int itemId, string userId)
	{
		var cart = Get(userId);

		var cartItem = cart.Items.FirstOrDefault(x => x.ItemId == itemId);
		cart.Items.Remove(cartItem);
		UpdateCart(cart, userId);
		return true;
	}

	public bool ClearCart(string userId)
	{
		try
		{
			var key = GetCartKey(userId);

			// reset cart
			var emptyCart = new ShoppingCart
			{
				UserId = userId,
				Items = [],
				Total = 0
			};

			// overwrite cookie with empty cart
			_httpContextAccessor.HttpContext.Response.Cookies.Append(
				key,
				JsonConvert.SerializeObject(emptyCart),
				new CookieOptions
				{
					Expires = DateTimeOffset.Now.AddDays(7),
					HttpOnly = true, // optional for added security
					Secure = true // optional if you use HTTPS
				});

			return true;
		}
		catch (Exception ex)
		{
			//log 
			return false;
		}
	}

	private void UpdateCart(ShoppingCart cart, string userId)
	{
		//todo
		// when we remove item image during the app lifecycle 
		// the shopping cart still has the old one 
		// so when you need to show the item at the shopping cart unfortionatly the image name not found at the server storage 
		// when update or remove the item image , i need to update the shopping cart items default image's

		cart.Total = cart.Items.Sum(x => x.Total);
		var key = GetCartKey(userId);

		_httpContextAccessor.HttpContext.Response.Cookies.Append(
			key,
			JsonConvert.SerializeObject(cart),
			new CookieOptions
			{
				Expires = DateTimeOffset.Now.AddDays(10),
				HttpOnly = true, // optional for added security
				Secure = true // optional if you use HTTPS
			});
	}

	public async Task<bool> UpdateSalesInvoiceStatus(int InvoiceId, string statusId, string paymentStatus,CancellationToken cancellationToken=default)
	{

		if(await _salesInvoiceService.Get(InvoiceId, cancellationToken) is { } invoice)
		{
			invoice.OrderStatus = statusId;
			if(paymentStatus != null )
				invoice.PaymentStatus = paymentStatus;

			return true;	
		}

		return false;
		
	}

	public int GetCartCount(string userId) => Get(userId).Items.Count();
	
}
