using System.Threading;

namespace LapShop.MVC.Services;

public class CartService(
	IHttpContextAccessor httpContextAccessor,
	IItemService itemService,
	ISalesInvoiceService salesInvoiceService) : ICartService
{
	private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
	private readonly IItemService _itemService = itemService;
	private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;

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

	public async Task AddToCart(int itemId, CancellationToken cancellationToken=default)
	{
		try
		{
			var item = await _itemService.GetAsync(itemId, cancellationToken);

			//ShoppingCart cart;
			//if (_httpContextAccessor.HttpContext.Request.Cookies[SharedData.StateManagementKey] == null)
			//{
			//	cart = new ShoppingCart();
			//}
			//else
			//{
			//	cart = JsonConvert.DeserializeObject<ShoppingCart>(_httpContextAccessor.HttpContext.Request.Cookies[SharedData.StateManagementKey]);
			//}

			ShoppingCart cart = Get();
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


			UpdateCart(cart);
		}
		catch (Exception ex)
		{
			//log 
		}
	}

	public bool UpdateQuantity(int itemId, int quantity, CancellationToken cancellationToken = default)
	{
		ShoppingCart cart = Get();
		if(cart.Items.FirstOrDefault(x=>x.ItemId == itemId) is { } cartItem)
		{
			cartItem.Quantity = quantity;
			cartItem.Total = cartItem.Price * cartItem.Quantity;
		}

		UpdateCart(cart);

		return true;
	}


	public async Task SaveOrderAsync(ShoppingCart? cart, string userId, CancellationToken cancellationToken = default)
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
				DelivryDate = DateTime.UtcNow.AddDays(5),

				//TbSalesInvoiceItems = lstInvoiceItems, // when adding sales invoice it will adding this list , but this ok when adding new invoice but what if we need to update [comparing 2 lists]
			};

			await _salesInvoiceService.Save(salesInvoiceObj, lstInvoiceItems, true, _httpContextAccessor.HttpContext?.User.GetUserId(), cancellationToken);

		}
		catch (Exception e)
		{
			//return new OrderResponse(0,DateTime.MinValue,0);
		}
	}
	public bool Delete(int itemId)
	{
		var cart = Get();

		var cartItem = cart.Items.FirstOrDefault(x => x.ItemId == itemId);
		cart.Items.Remove(cartItem);
		UpdateCart(cart);
		return true;
	}

	private void UpdateCart(ShoppingCart cart)
	{
		//todo
		// when we remove item image during the app lifecycle 
		// the shopping cart still has the old one 
		// so when you need to show the item at the shopping cart unfortionatly the image name not found at the server storage 
		// when update or remove the item image , i need to update the shopping cart items default image's
		cart.Total = cart.Items.Sum(x => x.Total);
		_httpContextAccessor.HttpContext.Response.Cookies.Append(SharedData.StateManagementKey, JsonConvert.SerializeObject(cart),
					new CookieOptions
					{
						Expires = DateTimeOffset.Now.AddDays(7),
						HttpOnly = true, // optional for added security
						Secure = true // optional if you use HTTPS
					});
	}

	
}


