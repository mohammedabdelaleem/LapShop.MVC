using Microsoft.EntityFrameworkCore;

namespace LapShop.MVC.Services;

public interface IReviewService
{
	 Task<List<TbReview>> GetAllAsync(CancellationToken cancellationToken = default);

	 Task<TbReview> GetAsync(int id, CancellationToken cancellationToken = default);
	 Task<bool> SaveAsync(TbReview review, CancellationToken cancellationToken = default);
}
