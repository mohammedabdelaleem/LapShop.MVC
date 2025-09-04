namespace LapShop.MVC.Services;

public interface ICartService
{
	ShoppingCart Get();
	Task AddToCart(int itemId, CancellationToken cancellationToken = default);
	Task SaveOrderAsync(ShoppingCart? cart,string userId, CancellationToken cancellationToken = default);
	bool UpdateQuantity(int itemId, int quantity, CancellationToken cancellationToken = default);
	bool Delete(int itemId);

}
