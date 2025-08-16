namespace LapShop.MVC.Services;

public interface IPageService
{
	Task<List<TbPage>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<TbPage> GetAsync(int id, CancellationToken cancellationToken = default);
	Task<bool> SaveAsync(TbPage page, string userId, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
	Task<string> GetImageFileAsync(int id, CancellationToken cancellationToken);
}
