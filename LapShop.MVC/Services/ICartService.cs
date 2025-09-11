namespace LapShop.MVC.Services;

public interface ICartService
{
	ShoppingCart Get(string userId);
	Task AddToCart(int itemId, string userId, CancellationToken cancellationToken = default);
	Task<int> SaveOrderAsync(ShoppingCart? cart, OrderVm model,string userId, CancellationToken cancellationToken = default);
	bool UpdateQuantity(int itemId, int quantity, string userId, CancellationToken cancellationToken = default);
	Task<bool> UpdateSalesInvoiceStatus(int orderId, string statusId, string paymentId, CancellationToken cancellationToken=default);
	bool Delete(int itemId, string userId);
	bool ClearCart(string userId);
	int GetCartCount(string userId);
}
