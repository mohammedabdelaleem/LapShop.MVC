namespace LapShop.MVC.Services;

public interface IItemImagesService
{
	Task<List<TbItemImage>> GetImagesAsync(int itemId, CancellationToken cancellationToken = default);
	Task<int> SaveAsync(int itemId, string image, CancellationToken cancellationToken = default);
	Task<bool> SaveAsync(int itemId, List<string> images, CancellationToken cancellationToken = default);
	Task<bool> SetDefaultAsync(int imageId, int itemId, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(int imageId, CancellationToken cancellationToken = default);
	Task<bool> DeleteAllAsync(int itemId, CancellationToken cancellationToken = default);

}

